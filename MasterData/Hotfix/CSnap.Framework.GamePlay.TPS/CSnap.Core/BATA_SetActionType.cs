using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("Bot 设置行为模式", 0)]
[Category("行为树/Bot")]
public class BATA_SetActionType : BT_ActionTask
{
	public AIActionType ActionType;

	protected override void OnExecute()
	{
		BotPerceptionComponent component = Context.OwnerEntity.GetComponent<BotPerceptionComponent, Game>();
		if (component == null)
		{
			EndAction(success: false);
			return;
		}
		component.ActionType = ActionType;
		EndAction(success: true);
	}
}
