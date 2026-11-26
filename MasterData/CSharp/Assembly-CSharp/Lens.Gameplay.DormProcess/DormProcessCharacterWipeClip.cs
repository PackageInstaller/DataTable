using System;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[Serializable]
[DisplayName("角色擦拭开启片段")]
public class DormProcessCharacterWipeClip : PlayableAsset, ITimelineClipAsset
{
	public CharacterWipeConfig config = new CharacterWipeConfig();

	public ClipCaps clipCaps => ClipCaps.None;

	public string GetClipType()
	{
		return "DormProcessCharacterWipeClip";
	}

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<DormProcessCharacterWipeBehaviour> scriptPlayable = ScriptPlayable<DormProcessCharacterWipeBehaviour>.Create(graph);
		scriptPlayable.GetBehaviour().config = config;
		return scriptPlayable;
	}
}
