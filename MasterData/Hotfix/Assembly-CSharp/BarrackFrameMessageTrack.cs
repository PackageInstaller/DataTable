using System.ComponentModel;
using UnityEngine.Timeline;

[DisplayName("自定义事件")]
[MenuCategory("军营/事件")]
[TrackClipType(typeof(BarrackFrameMessageClip))]
public class BarrackFrameMessageTrack : TrackAsset
{
	protected override void OnCreateClip(TimelineClip LPGLJLFKGKP)
	{
		LPGLJLFKGKP.duration = 0.03333333507180214;
	}
}
