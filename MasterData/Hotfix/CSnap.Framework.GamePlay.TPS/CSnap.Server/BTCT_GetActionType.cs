using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("Bot 获取行动模式", 0)]
[Category("行为树/Bot")]
public class BTCT_GetActionType : BT_ConditionTask
{
	public AIActionType ActionType;

	protected override bool OnCheck()
	{
		BotPerceptionComponent component = Context.OwnerEntity.GetComponent<BotPerceptionComponent, Game>();
		if (component == null)
		{
			return false;
		}
		return ActionType == component.ActionType;
	}
}
