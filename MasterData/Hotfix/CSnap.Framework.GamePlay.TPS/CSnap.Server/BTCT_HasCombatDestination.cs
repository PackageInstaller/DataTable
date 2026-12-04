using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("是否有作战点", 0)]
[Category("行为树/实用节点")]
public class BTCT_HasCombatDestination : BT_ConditionTask
{
	protected override bool OnCheck()
	{
		MonsterInfoComponent component = Context.OwnerEntity.GetComponent<MonsterInfoComponent, Game>();
		if (!component.HasInitialized)
		{
			return false;
		}
		return AIUtility.IsValidLocation(component.SpawnInfo.CombatDestination);
	}
}
