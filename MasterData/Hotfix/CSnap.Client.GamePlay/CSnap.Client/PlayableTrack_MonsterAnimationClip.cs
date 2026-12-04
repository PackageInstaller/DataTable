using System.ComponentModel;
using UnityEngine.Timeline;

namespace CSnap.Client;

[DisplayName("自定义轨道/怪物动画")]
[TrackClipType(typeof(PlayableAsset_MonsterAnimationClip))]
public class PlayableTrack_MonsterAnimationClip : TrackAsset
{
}
