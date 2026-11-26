using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(BlackScreenClip))]
[TrackClipType(typeof(StoryBlackScreenClip))]
[TrackBindingType(typeof(GameObject))]
public class BlackScreenTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<BlackScreenMixer> scriptPlayable = ScriptPlayable<BlackScreenMixer>.Create(graph, inputCount);
		BlackScreenMixer behaviour = scriptPlayable.GetBehaviour();
		if (behaviour != null)
		{
			behaviour.m_Clips = GetClips();
		}
		return scriptPlayable;
	}

	public override void OnCreateTrack(PlayableDirector playableDirector)
	{
	}
}
