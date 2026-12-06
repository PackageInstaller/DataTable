using System;
using System.ComponentModel;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[Serializable]
[TrackBindingType(typeof(CutsceneInstance))]
[MenuCategory("SLG演出系统")]
[DisplayName("常规功能轨道")]
[TrackColor(65f / 255f, 105f / 255f, 225f / 255f)]
public class NormalActionTrack : TrackAsset
{
}
