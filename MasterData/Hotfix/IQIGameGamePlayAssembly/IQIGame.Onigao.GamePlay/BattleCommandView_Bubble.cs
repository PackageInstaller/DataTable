using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_Bubble : BaseBattleCommandView<BattleCommand_Bubble>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.Bubble;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		await base.OnPlayUpdate(unit);
		if (unit != null)
		{
			ctrl.bubbleController.ShowBubble(command.bubbleCid, unit);
		}
	}
}
