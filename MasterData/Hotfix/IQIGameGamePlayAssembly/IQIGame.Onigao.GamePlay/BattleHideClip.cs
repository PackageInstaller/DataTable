using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class BattleHideClip : PlayableAsset, ITimelineClipAsset
{
	[Flags]
	public enum EBattleHideType
	{
		[InspectorName("自己")]
		Self = 1,
		[InspectorName("目标")]
		Target = 2,
		[InspectorName("友军")]
		Friend = 4,
		[InspectorName("敌军")]
		Enemy = 8,
		[InspectorName("场景")]
		Scene = 0x10,
		[InspectorName("UI")]
		UI = 0x20,
		[InspectorName("默认")]
		Default = Self | Scene | UI
	}

	[Tooltip("隐藏排除类型")]
	[SerializeField]
	public EBattleHideType exceptType = EBattleHideType.Default;

	[SerializeField]
	public int effectiveIndex;

	[SerializeField]
	public bool onlyWidget;

	public override double duration => 2.0;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<BattleHideBehaviour> scriptPlayable = ScriptPlayable<BattleHideBehaviour>.Create(graph);
		BattleHideBehaviour behaviour = scriptPlayable.GetBehaviour();
		behaviour.exceptType = exceptType;
		behaviour.effectiveIndex = effectiveIndex;
		behaviour.entityDriver = owner.GetComponent<EntityDriver>();
		behaviour.onlyWidget = onlyWidget;
		return scriptPlayable;
	}
}
