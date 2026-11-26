using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Serializable]
public class EffectClip : PlayableAsset, ITimelineClipAsset
{
	public EffectPlayable template = new EffectPlayable();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<EffectPlayable> scriptPlayable = ScriptPlayable<EffectPlayable>.Create(graph, template);
		scriptPlayable.GetBehaviour();
		return scriptPlayable;
	}
}
