using System;
using UnityEngine.Playables;

namespace UnityEngine.Timeline;

[Serializable]
[TrackClipType(typeof(VideoScriptPlayableAsset))]
[TrackMediaType(TimelineAsset.MediaType.Script)]
[TrackColor(0.008f, 0.698f, 0.655f)]
public class VideoScriptPlayableTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph p1, GameObject p2, int p3)
	{
		PlayableDirector component = p2.GetComponent<PlayableDirector>();
		ScriptPlayable<VideoSchedulerPlayableBehaviour> scriptPlayable = ScriptPlayable<VideoSchedulerPlayableBehaviour>.Create(p1, p3);
		VideoSchedulerPlayableBehaviour behaviour = scriptPlayable.GetBehaviour();
		if (behaviour != null)
		{
			behaviour.director = component;
			behaviour.clips = GetClips();
		}
		return scriptPlayable;
	}
}
