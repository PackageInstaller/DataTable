using System.ComponentModel;
using Assets.Scripts.Gameplay.Tools.TimelineExtensions.PetCatch;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.TimelineExtensions.PetCatch;

[TrackClipType(typeof(PetCatchResultEventClip))]
[TrackClipType(typeof(PetCatchAudioClip))]
[DisplayName("抓宠/(结果阶段)事件轨(一共要六个)")]
public class PetCatchEventResultTrack : TrackAsset
{
	public EPetCatchResultType petCatchResultType;
}
