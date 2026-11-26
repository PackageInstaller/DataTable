using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Serializable]
public class GPUSkinAnimClip : TimelineSpan
{
	[SerializeField]
	public GPUSkinAnimBehaviour config = new GPUSkinAnimBehaviour();

	protected override ClipCaps GetClipCaps()
	{
		return ClipCaps.Blending;
	}

	protected override TimelineSpanBehaviour GetBehaviour()
	{
		return config;
	}

	protected override Playable InternalCreatePlayable(PlayableGraph graph)
	{
		return ScriptPlayable<GPUSkinAnimBehaviour>.Create(graph, config);
	}
}
