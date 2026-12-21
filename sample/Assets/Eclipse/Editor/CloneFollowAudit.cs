using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using VRC.SDK3.Avatars.Components;
using VRC.SDK3.Dynamics.Constraint.Components;

namespace Eclipse.StageEffects
{
    public static class CloneFollowAudit
    {
        [MenuItem("Tools/Eclipse/Audit Selected Dance Partner")]
        private static void Run()
        {
            var selected = Selection.activeTransform;
            var lead = selected ? selected.GetComponentInParent<VRCAvatarDescriptor>() : null;
            if (!lead || selected == lead.transform)
            {
                Debug.LogWarning("Select the generated visual partner root (for example clone-1), not the avatar descriptor.");
                return;
            }

            var findings = Inspect(lead.transform, selected);
            if (findings.Count == 0)
                Debug.Log("No unresolved rotation links on the selected partner's weighted bones.", selected);
            else
                foreach (var finding in findings) Debug.LogWarning(finding, selected);
        }

        public static IReadOnlyList<string> Inspect(Transform lead, Transform partner)
        {
            if (!lead || !partner || lead == partner || !partner.IsChildOf(lead))
                throw new ArgumentException("The partner visual must be a child of the lead avatar.");

            var findings = new List<string>();
            var weighted = new HashSet<Transform>();
            foreach (var skin in partner.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (!skin.sharedMesh) continue;
                var bones = skin.bones;
                foreach (var weight in skin.sharedMesh.GetAllBoneWeights())
                {
                    if (weight.weight <= 0) continue;
                    if (weight.boneIndex >= 0 && weight.boneIndex < bones.Length && bones[weight.boneIndex])
                        weighted.Add(bones[weight.boneIndex]);
                    else
                        findings.Add("Unmapped weighted slot: " + AnimationUtility.CalculateTransformPath(skin.transform, partner));
                }
            }

            foreach (var bone in weighted.OrderBy(b => AnimationUtility.CalculateTransformPath(b, partner), StringComparer.Ordinal))
            {
                if (!bone.IsChildOf(partner))
                {
                    findings.Add("Weighted bone is outside the partner hierarchy: " + bone.name);
                    continue;
                }

                var path = AnimationUtility.CalculateTransformPath(bone, partner);
                var expected = string.IsNullOrEmpty(path) ? lead : lead.Find(path);
                var constraints = bone.GetComponents<VRCRotationConstraint>();
                bool followsExpected = expected && constraints.Any(c =>
                    Enumerable.Range(0, c.Sources.Count).Any(i => c.Sources[i].SourceTransform == expected));
                if (!expected) findings.Add("No same-path lead bone; review retargeting: " + path);
                else if (!followsExpected) findings.Add("No rotation link to the matching lead bone: " + path);
            }

            if (weighted.Count == 0) findings.Add("No valid weighted bones found. Verify the selection and mesh import settings.");
            return findings.Distinct().ToArray();
        }
    }
}
