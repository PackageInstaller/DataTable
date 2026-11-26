using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(FlipScreenClip))]
[TrackBindingType(typeof(GameObject))]
public class FlipScreenTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<FlipScreenMixer> scriptPlayable = ScriptPlayable<FlipScreenMixer>.Create(graph, inputCount);
		FlipScreenMixer behaviour = scriptPlayable.GetBehaviour();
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
