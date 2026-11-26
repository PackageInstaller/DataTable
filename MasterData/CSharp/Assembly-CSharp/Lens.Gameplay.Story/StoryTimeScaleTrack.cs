using System.ComponentModel;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryTimeScaleClip))]
[TrackColor(0.5f, 0.7f, 0.9f)]
[DisplayName("QTE/播放变速")]
public class StoryTimeScaleTrack : TrackAsset
{
}
