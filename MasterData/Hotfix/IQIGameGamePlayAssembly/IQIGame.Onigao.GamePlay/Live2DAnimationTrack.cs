using UnityEngine;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[TrackColor(0.45f, 0.75f, 1f)]
[TrackClipType(typeof(Live2DAnimationClip))]
[TrackBindingType(typeof(Animator))]
public class Live2DAnimationTrack : TrackAsset
{
}
