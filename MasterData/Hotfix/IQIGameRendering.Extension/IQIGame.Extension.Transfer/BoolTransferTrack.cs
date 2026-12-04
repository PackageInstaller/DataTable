using IQIGame.Rendering;
using UnityEngine.Timeline;

namespace IQIGame.Extension.Transfer;

[TrackColor(0.6f, 0.2f, 0.8f)]
[TrackClipType(typeof(BoolTransferClip))]
public class BoolTransferTrack : DataTransferTrackBase
{
	public override GameRender.PropertyType ValueType => GameRender.PropertyType.Bool;
}
