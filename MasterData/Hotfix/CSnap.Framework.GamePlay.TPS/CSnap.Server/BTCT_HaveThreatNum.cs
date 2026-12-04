using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("Bot HaveThreatNum", 0)]
[Category("行为树/Bot")]
public class BTCT_HaveThreatNum : BT_ConditionTask
{
	protected override bool OnCheck()
	{
		int num = 0;
		if (Context.OwnerEntity != null)
		{
			foreach (ReactionState item in Context.OwnerEntity.GetComponent<BotPerceptionComponent, Game>().EnemyQueue)
			{
				if (item.EntityId != 0)
				{
					num++;
				}
			}
		}
		return num > 0;
	}
}
