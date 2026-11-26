using System.ComponentModel;
using Assets.Scripts.Gameplay.Tools.TimelineExtensions.PetCatch;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.TimelineExtensions.PetCatch;

[TrackClipType(typeof(PetCatchEventClip))]
[TrackClipType(typeof(PetCatchAudioClip))]
[TrackClipType(typeof(PetCatchAnimationClip))]
[DisplayName("抓宠/(捕捉阶段)事件轨")]
public class PetCatchEventTrack : TrackAsset
{
}
