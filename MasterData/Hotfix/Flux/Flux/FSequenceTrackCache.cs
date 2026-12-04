using UnityEngine;

namespace Flux;

public class FSequenceTrackCache : FTrackCache
{
	public FSequenceTrackCache(FSequenceTrack track)
		: base(track)
	{
	}

	protected override bool BuildInternal()
	{
		foreach (FContainer container in Track.Owner.GetComponent<FSequence>().Containers)
		{
			foreach (FTimeline timeline in container.Timelines)
			{
				foreach (FTrack track in timeline.Tracks)
				{
					if ((track.RequiresForwardCache && Track.Sequence.IsPlayingForward) || (track.RequiresBackwardsCache && !Track.Sequence.IsPlayingForward) || (track.RequiresEditorCache && !Application.isPlaying))
					{
						track.CreateCache();
					}
				}
			}
		}
		return true;
	}

	protected override bool ClearInternal()
	{
		FSequence component = Track.Owner.GetComponent<FSequence>();
		foreach (FContainer container in component.Containers)
		{
			foreach (FTimeline timeline in container.Timelines)
			{
				foreach (FTrack track in timeline.Tracks)
				{
					if (track.HasCache)
					{
						track.ClearCache();
					}
				}
			}
		}
		FAnimationTrack.DeleteAnimationPreviews(component);
		return true;
	}

	public override void GetPlaybackAt(float sequenceTime)
	{
		Track.UpdateEventsEditor((int)(sequenceTime * (float)Track.Sequence.FrameRate), sequenceTime);
	}
}
