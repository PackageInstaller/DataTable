using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Serializable]
public class StoryBlackScreenClip : TimelineSpan
{
	[SerializeField]
	public StoryBlackScreenBehaviour config = new StoryBlackScreenBehaviour();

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
		return ScriptPlayable<StoryBlackScreenBehaviour>.Create(graph, config);
	}
}
