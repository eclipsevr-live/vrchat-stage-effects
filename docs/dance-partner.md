# Stage Double: make a VRChat dance partner follow its hair and tail

Use a second visual of your own avatar. Keep it under the original avatar descriptor and drive it from the original rig. This is an authored stage effect, not a way to copy someone else's avatar.

In the Eclipse demo, use the top-level **Demo Clone** toggle. For your own avatar, the setup below uses the upstream nxclone editor tool.

## Set up the partner

1. Use a disposable copy of a PC humanoid avatar. Install [nxclone](https://github.com/nerdrx/nxclone#avatar-requirements) using upstream's instructions. In Unity open **Tools > nxclone**, add one root slot and choose **DancePartner** movement. For a first pass, keep the default placement and turn off features that are not needed for the dance.
2. Generate from the source. Check that the partner appears only when you activate its visibility control. Test one step forward, a quarter turn and a hand gesture before making changes to clothes or effects.
3. Trim only what the partner doesn't use. If you remove optional effects or duplicate physics, inspect the built partner afterward; do not infer it still moves from the source hierarchy alone.

## The failure we hit

The partner's body followed, but the hair and tail did not. The optimization pass kept humanoid rotation links and stripped others, including links the weighted hair and tail still needed.

- On the built clone, inspect each retained Skinned Mesh Renderer and identify the transforms that actually drive the frozen accessory. Compare its weighted bone paths to the lead's rig. Keep the generated rotation-follow links for those branches alongside the humanoid links.
- Regenerate from the original: match corresponding lead and clone transforms by path and confirm the source lands in the lead hierarchy. For matching local rigs, use local-space rotation follow. An accessory without a proper source should be reported as unmapped, not assigned to an arbitrary humanoid bone.
- If the lead already simulates the accessory, have the clone follow those driven bones. Avoid leaving a second PhysBone on the same clone chain to fight the follow link.
- Inspect the packaged avatar again. In the production PC build, the check found rotation links on all 10 tail and 105 weighted hair bones, with no duplicate clone PhysBones. Those are results from that rig, not target counts.

## Catch broken links before exporting

In an Avatars SDK project, copy [CloneFollowAudit.cs](../sample/Assets/Eclipse/Editor/CloneFollowAudit.cs) into an Editor folder. On a generated same-rig partner, select the visual root (for example, clone-1) and run **Tools > Eclipse > Audit Selected Dance Partner**. The read-only audit checks weighted bones against matching lead paths and reports missing rotation sources. A different rig or intentionally static accessory can legitimately produce a warning. The audit does not change the scene, estimate live motion or replace a game-client check.


## A small reproduction

Use a basic licensed humanoid, with one visible weighted accessory chain under the head or hips. Start with one partner and no dissolve. Move that chain on the lead and confirm the partner follows. In a disposable variant, remove a needed accessory link: the body should still track while the accessory stops following correctly. Restore the link, rebuild, then repeat the movement. Compare the same four checks in each variant: body, fingers, accessory, visibility toggle.

For the full PC test, look from both front and side, move and turn, hide and show the partner again, and check the SDK's bone, constraint and parameter counts. Use another client if audience visibility is important. [VRChat's constraint reference](https://creators.vrchat.com/common-components/constraints/) explains the component settings.
