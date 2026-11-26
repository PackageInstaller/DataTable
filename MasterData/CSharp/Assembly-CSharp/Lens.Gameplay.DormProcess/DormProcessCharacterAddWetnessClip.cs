using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[DisplayName("增加角色湿度片段")]
public class DormProcessCharacterAddWetnessClip : PlayableAsset, ITimelineClipAsset, IDormProcessClip
{
	public CharacterAddWetnessConfig config = new CharacterAddWetnessConfig();

	public ClipCaps clipCaps => ClipCaps.None;

	public string GetClipType()
	{
		return "DormProcessCharacterWetnessClip";
	}

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<DormProcessCharacterAddWetnessBehaviour> scriptPlayable = ScriptPlayable<DormProcessCharacterAddWetnessBehaviour>.Create(graph);
		scriptPlayable.GetBehaviour().config = config;
		return scriptPlayable;
	}
}
