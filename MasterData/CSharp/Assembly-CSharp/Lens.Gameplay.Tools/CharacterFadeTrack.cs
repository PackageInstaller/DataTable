using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(CharacterFadeClip))]
[TrackBindingType(typeof(CharacterFadeGroup))]
public class CharacterFadeTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		foreach (TimelineClip clip in m_Clips)
		{
			CharacterFadeClip characterFadeClip = clip.asset as CharacterFadeClip;
			clip.displayName = characterFadeClip.fadeMode.ToString();
		}
		ScriptPlayable<CharacterFadeMixer> scriptPlayable = ScriptPlayable<CharacterFadeMixer>.Create(graph, inputCount);
		CharacterFadeMixer behaviour = scriptPlayable.GetBehaviour();
		if (behaviour != null)
		{
			PlayableDirector component = go.GetComponent<PlayableDirector>();
			behaviour.Initialize(component, GetClips(), (CharacterFadeGroup)component.GetGenericBinding(this));
		}
		return scriptPlayable;
	}

	protected override void OnCreateClip(TimelineClip clip)
	{
	}

	public override void OnCreateTrack(PlayableDirector playableDirector)
	{
	}
}
