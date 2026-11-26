using System;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
[DisplayName("Loop片段")]
public class StoryLoopClip : PlayableAsset, ITimelineClipAsset
{
	public StoryLoopBehaviour data = new StoryLoopBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public string GetClipType()
	{
		return "Loop片段";
	}

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		if (graph.GetResolver() is PlayableDirector playableDirector && (bool)playableDirector)
		{
			TimelineAsset timelineAsset = playableDirector.playableAsset as TimelineAsset;
			if ((bool)timelineAsset)
			{
				foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
				{
					bool flag = false;
					foreach (TimelineClip clip in outputTrack.GetClips())
					{
						if (clip.asset == this)
						{
							data.startTime = clip.start;
							flag = true;
							break;
						}
					}
					if (flag)
					{
						break;
					}
				}
			}
		}
		return ScriptPlayable<StoryLoopBehaviour>.Create(graph, data);
	}
}
