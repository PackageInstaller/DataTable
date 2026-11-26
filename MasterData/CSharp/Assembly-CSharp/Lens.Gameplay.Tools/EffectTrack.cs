using Lens.Gameplay.Story;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(EffectClip))]
[TrackBindingType(typeof(GameObject))]
[TrackColor(0.5f, 0.2f, 0.8f)]
public class EffectTrack : TrackAsset, IStoryStretchableTrack
{
	public EffectMixer mixerBehaviour;

	public FragStretchMode FragStretchMode => FragStretchMode.EndAligned;

	public ControlStretchMode ControlStretchMode => ControlStretchMode.Participate;

	protected override void OnCreateClip(TimelineClip clip)
	{
		base.OnCreateClip(clip);
		if (clip.asset is EffectClip)
		{
			clip.displayName = "Effect Clip";
		}
	}

	public override bool CanCreateTrackMixer()
	{
		return true;
	}

	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<EffectMixer> scriptPlayable = ScriptPlayable<EffectMixer>.Create(graph, mixerBehaviour, inputCount);
		EffectMixer behaviour = scriptPlayable.GetBehaviour();
		GameObject rootNode = (GameObject)go.GetComponent<PlayableDirector>().GetGenericBinding(this);
		if (inputCount < 2)
		{
			behaviour.InvalidPlaybackState(invalidPlaybackState: true);
		}
		behaviour.SetRootNode(rootNode);
		return scriptPlayable;
	}

	public override void OnCreateTrack(PlayableDirector playableDirector)
	{
		base.OnCreateTrack(playableDirector);
	}

	private GameObject GetGameObjectBinding(PlayableDirector director)
	{
		if (director == null)
		{
			return null;
		}
		Object genericBinding = director.GetGenericBinding(this);
		GameObject gameObject = genericBinding as GameObject;
		if (gameObject != null)
		{
			return gameObject;
		}
		Component component = genericBinding as Component;
		if (component != null)
		{
			return component.gameObject;
		}
		return null;
	}

	private static void RegisterActiveStateRecursive(GameObject go, IPropertyCollector driver)
	{
		driver.AddFromName(go, "m_IsActive");
		Transform transform = go.transform;
		int childCount = transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			RegisterActiveStateRecursive(transform.GetChild(i).gameObject, driver);
		}
	}

	public override void GatherProperties(PlayableDirector director, IPropertyCollector driver)
	{
		base.GatherProperties(director, driver);
		GameObject gameObjectBinding = GetGameObjectBinding(director);
		if (gameObjectBinding != null)
		{
			RegisterActiveStateRecursive(gameObjectBinding, driver);
		}
	}
}
