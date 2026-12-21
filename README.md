# Stage Double and reversible avatar dissolve for VRChat

Two recipes from Eclipse's Winter Solstice Ball avatar work: make a second figure follow your own avatar's dance, and cue a dissolve that restores the original look on reset.

| Make this | Start here |
| --- | --- |
| Stage Double: a second figure with its own placement that follows your motion | [Dance partner with nxclone](docs/dance-partner.md) |
| A cutout dissolve with a deliberate reset and optional particles | [Reversible dissolve](docs/dissolve.md) |

The event build used Unity 2022.3.22f1, VRChat Avatars SDK 3.10.4, and nxclone 0.3.8. The documented scope is PC. Begin on a disposable copy of an avatar you have permission to modify. Use the full live test below before show night.

**Credit:** [nxclone by nerdrx](https://github.com/nerdrx/nxclone) is the upstream MIT-licensed clone builder. Stage Double is Eclipse's stage workflow and accessory-follow check, built on nxclone. The reversible dissolve is a separate recipe. This project does not redistribute the event avatar or any upstream package.


## Quick start

- **Stage Double:** in a PC avatar copy, install upstream nxclone and follow the [dance partner guide](docs/dance-partner.md). For the optional follow checker, copy only the C# file from this repo into your Unity project's `Assets/Editor` folder after the VRChat Avatars SDK is installed.
- **Dissolve:** copy only the sample shader into your Unity project's `Assets` folder, then follow the [three-state setup](docs/dissolve.md) to wire up the toggle and reset.

The samples are a shader and an Editor audit, not a one-click avatar installer. They do not ship a VRChat avatar, Unity project, SDK, nxclone package, or generated prefab. The target is VRChat on Windows PC; Quest/Android behavior was not tested.


## Preview

![Two Unity demo shapes dissolve and return to their original colors](media/dissolve-preview.gif)

Four-second Unity render of neutral shapes. This shows the shader, not game-client footage.

## Verification

The original PC avatar bundle was inspected for accessory rotation links. The neutral sample shader was rendered in a separate Unity 2022.3.22f1 project: 2,304 visible pixels at cut 0, 1,136 at cut 0.5, none at cut 1, and 2,304 again after reset. A separate Unity editor test added a skinned marker to the VRChat SDK sample humanoid. The generated partner's marker had a local-space rotation link to the lead marker bone and no duplicate PhysBones. Both figures restored their distinct materials over two sampled animation cycles. The local PC SDK bundle was built and inspected: the accessory link to the lead and all three dissolve clips survived packaging. The clone and the corrected whole-body dissolve both passed local playback in the PC client. The read-only clone audit was tested by removing and restoring the marker link.

## License

[Eclipse files: MIT](LICENSE). Upstream dependencies and third-party assets are not included.
