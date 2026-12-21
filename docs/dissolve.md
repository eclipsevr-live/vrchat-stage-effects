# Make a reversible dissolve for a VRChat avatar

Use one FX toggle, three animation states, and explicit restoration of each material slot. A reset that only changes the toggle can leave the avatar using its cutout material.

## Small demo without the show assets

1. In a disposable Unity Built-in Render Pipeline scene, place two cubes. Give each an opaque material and create replacement materials that use the sample shader under `sample/Assets/Eclipse/Dissolve`. Choose `Eclipse/StageDissolve` in the Shader menu. Set the material's cut to 0, 0.3, 0.6 and 1 in four separate material assets. At a cut of 1 the sample should disappear.
2. Create three non-looping clips for an Animator: **Visible**, **Dissolving**, **Hidden**. In Visible, explicitly key each original material slot and renderer enabled state. In Dissolving, key each selected cube's material to the cutout materials in order (for example at 0.12, 0.35, 0.60 and 0.92 seconds); begin on the original material. In Hidden, key the fully cut material. Use stepped material swaps, not interpolation between assets.
3. Default to Visible. A Bool sends Visible to Dissolving; the end of the clip goes to Hidden. Turning the Bool off should return either Dissolving or Hidden to Visible. For a VRChat avatar, put this layer in FX and bind an Expressions Menu toggle to the matching Bool. Use zero-duration transitions for this recipe; match the rest of your controller's Write Defaults convention and explicitly key properties this layer owns.
4. Test full dissolve, reset halfway through, reset from Hidden, and repeat. Confirm both cubes get their own original material back. Then apply the pattern to a disposable avatar copy.

## Keep masked clothes and body layers safe

Start with one known opaque outer garment. Some body, face, hair and layered clothing materials use masks to hide geometry. Do not replace those shaders with a generic cutout. Leave their materials alone and animate the relevant renderers off before the rest of the costume opens gaps. Restore each renderer's original enabled state in Visible. Check early, middle and late frames from multiple angles. If other FX layers own those same slots or enabled flags, resolve the overlap in the copied controller and repeat the checks with outfit toggles.

Optional: add a one-shot billboard burst for each figure; start it in Dissolving and turn it off in Hidden and Visible so the next cue can replay it. World-space particles continue away from the moving dancer. Keep the emitters separate from unrelated hand trails or portfolio examples.

The show setup used a roughly 1.3-second cue and sampled original, mid-dissolve, hidden and restored materials in Unity. Test the neutral example in your own PC build before combining it with a partner. [VRChat's expression parameter guide](https://creators.vrchat.com/avatars/animator-parameters/) covers the toggle.
