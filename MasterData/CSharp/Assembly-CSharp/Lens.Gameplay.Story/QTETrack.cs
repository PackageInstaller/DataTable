using System.ComponentModel;
using UnityEngine;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(QTEClip))]
[TrackBindingType(typeof(GameObject))]
[TrackColor(0.6f, 0.8f, 0.9f)]
[DisplayName("QTE/QTE轨道")]
public class QTETrack : TrackAsset
{
}
