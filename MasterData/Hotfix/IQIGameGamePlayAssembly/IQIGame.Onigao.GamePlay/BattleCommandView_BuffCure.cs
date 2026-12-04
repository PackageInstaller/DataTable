using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_BuffCure : BaseBattleCommandView<BattleCommand_BuffCure>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.BuffCure;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		await base.OnPlayUpdate(unit);
		MsgDispatcher.Broadcast(MsgEventType.BattleView_TakeCure, command.cure);
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
