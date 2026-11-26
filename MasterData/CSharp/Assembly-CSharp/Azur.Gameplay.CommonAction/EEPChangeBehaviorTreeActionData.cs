using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class EEPChangeBehaviorTreeActionData : EEPEntityGroupActionData
{
	[Tooltip("world_monster_ai_map表中的stateEnum字段")]
	public string behaviorTreeKey;

	[Tooltip("黑板参数覆写列表")]
	public List<BlackboardOverrideParam> blackboardOverrideParams;
}
