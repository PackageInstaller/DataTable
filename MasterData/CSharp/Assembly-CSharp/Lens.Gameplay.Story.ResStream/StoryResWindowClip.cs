using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story.ResStream;

[Serializable]
public class StoryResWindowClip : PlayableAsset, ITimelineClipAsset, IStoryEditorClip
{
	public List<ExposedReference<GameObject>> targets = new List<ExposedReference<GameObject>>();

	public ClipCaps clipCaps => ClipCaps.None;

	public string GetClipType()
	{
		return "StoryResWindowClip";
	}

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return Playable.Create(graph);
	}

	public void ResolveTargets(PlayableDirector director, List<GameObject> results)
	{
		if (director == null || targets == null || results == null)
		{
			return;
		}
		for (int i = 0; i < targets.Count; i++)
		{
			GameObject gameObject = targets.get_Item(i).Resolve(director);
			if (!(gameObject == null))
			{
				results.Add(gameObject);
			}
		}
	}

	public static PropertyName NewExposedName()
	{
		return new PropertyName(Guid.NewGuid().ToString("N"));
	}
}
