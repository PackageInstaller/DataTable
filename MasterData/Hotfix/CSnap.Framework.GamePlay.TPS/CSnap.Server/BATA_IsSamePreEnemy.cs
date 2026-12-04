using CSnap.Core;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("Bot IsSamePreEnemy", 0)]
[Category("行为树/Bot")]
public class BATA_IsSamePreEnemy : BT_ConditionTask
{
	public BBParameter<int> currentEnemy;

	protected override bool OnCheck()
	{
		BotPerceptionComponent component = Context.OwnerEntity.GetComponent<BotPerceptionComponent, Game>();
		if (component != null && component.LastSene.EntityId != 0)
		{
			return currentEnemy.value == component.LastSene.EntityId;
		}
		return false;
	}
}
