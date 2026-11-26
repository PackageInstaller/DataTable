using System.Collections.Generic;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story.OnLookTimeline;

public static class OnLookTimelineTrackMapUtility
{
	public static List<TrackAsset> GetMappableOutputTracks(TimelineAsset timeline)
	{
		List<TrackAsset> list = new List<TrackAsset>();
		if (timeline == null)
		{
			return list;
		}
		foreach (TrackAsset outputTrack in timeline.GetOutputTracks())
		{
			if (!(outputTrack == null) && !(outputTrack is MarkerTrack))
			{
				list.Add(outputTrack);
			}
		}
		return list;
	}
}
