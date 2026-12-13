using System;
using UnityEngine.Playables;

namespace UnityEngine.Timeline;

[Serializable]
[TrackClipType(typeof(VideoScriptPlayableAsset))]
[TrackMediaType(TimelineAsset.MediaType.Script)]
[TrackColor(0.008f, 0.698f, 0.655f)]
public class VideoScriptPlayableTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph _1, GameObject _1, int _1)
	{
		PlayableDirector component = _1.GetComponent<PlayableDirector>();
		ScriptPlayable<VideoSchedulerPlayableBehaviour> scriptPlayable = ScriptPlayable<VideoSchedulerPlayableBehaviour>.Create(_1, _1);
		VideoSchedulerPlayableBehaviour behaviour = scriptPlayable.GetBehaviour();
		if (behaviour != null)
		{
			behaviour.director = component;
			behaviour.clips = GetClips();
		}
		return scriptPlayable;
	}
}
