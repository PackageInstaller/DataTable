using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_TriggerCombo : BaseBattleCommandView<BattleCommand_TriggerCombo>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.TriggerCombo;

	protected override UniTask OnPlayUpdate(UnitView unit)
	{
		UnitView unit2 = ctrl.data.GetUnit(command.trigger);
		if (unit2 != null)
		{
			MsgDispatcher.Broadcast(MsgEventType.BattleView_Combo, unit2);
		}
		return UniTask.CompletedTask;
	}
}
