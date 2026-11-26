using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(OverlapClip))]
[TrackBindingType(typeof(VolumeProfile))]
public class OverlapTrack : TrackAsset
{
	public override void OnCreateTrack(PlayableDirector playableDirector)
	{
	}

	protected override void OnCreateClip(TimelineClip clip)
	{
		clip.duration = 0.75;
	}

	protected override void OnBeforeTrackSerialize()
	{
	}

	protected override void OnAfterTrackDeserialize()
	{
	}
}
