using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Serializable]
public class StoryBlackScreenNewClip : TimelineSpan
{
	[SerializeField]
	public StoryBlackScreenNewBehaviour config = new StoryBlackScreenNewBehaviour();

	protected override ClipCaps GetClipCaps()
	{
		return ClipCaps.None;
	}

	protected override TimelineSpanBehaviour GetBehaviour()
	{
		return config;
	}

	protected override Playable InternalCreatePlayable(PlayableGraph graph)
	{
		return ScriptPlayable<StoryBlackScreenNewBehaviour>.Create(graph, config);
	}
}
