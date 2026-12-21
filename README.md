# VRChat dance partner and reversible avatar dissolve

Two recipes from Eclipse's Winter Solstice Ball avatar work: make a second figure follow your own avatar's dance, and cue a dissolve that restores the original look on reset.

| Make this | Start here |
| --- | --- |
| A second figure with its own placement that follows your motion | [Dance partner with nxclone](docs/dance-partner.md) |
| A cutout dissolve with a deliberate reset and optional particles | [Reversible dissolve](docs/dissolve.md) |

The event build used Unity 2022.3.22f1, VRChat Avatars SDK 3.10.4, and nxclone 0.3.8. The documented scope is PC. Begin on a disposable copy of an avatar you have permission to modify. Use the full live test below before show night.

**Credit:** [nxclone by nerdrx](https://github.com/nerdrx/nxclone) is the upstream MIT-licensed clone builder. Eclipse's contribution here is the stage workflow, the accessory-follow fix after trimming the partner, and the dissolve/reset recipe. This project does not redistribute the event avatar or any upstream package.


## Preview

![Two Unity demo shapes dissolve and return to their original colors](media/dissolve-preview.gif)

Four-second Unity render of neutral shapes. This shows the shader, not game-client footage.

## Verification

The original PC avatar bundle was inspected for accessory rotation links. The neutral sample shader was rendered in a separate Unity 2022.3.22f1 project: 2,304 visible pixels at cut 0, 1,136 at cut 0.5, none at cut 1, and 2,304 again after reset. A separate Unity editor test added a skinned marker to the VRChat SDK sample humanoid. The generated partner's marker had a local-space rotation link to the lead marker bone and no duplicate PhysBones. Both figures restored their distinct materials over two sampled animation cycles. The local PC SDK bundle was built and inspected: the accessory link to the lead and all three dissolve clips survived packaging. The partner was then confirmed working in the PC client. The first demo only targeted marker meshes, so a separate local revision now targets both bodies and passed the Unity checks for partial fade, full hide and restoration. Its in-client dissolve check is pending. The read-only clone audit was tested by removing and restoring the marker link.
