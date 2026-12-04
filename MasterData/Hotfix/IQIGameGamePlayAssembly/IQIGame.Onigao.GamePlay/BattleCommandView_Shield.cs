using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_Shield : BaseBattleCommandView<BattleCommand_Shield>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.Shield;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		await base.OnPlayUpdate(unit);
		unit.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent).shield = command.shield;
		MsgDispatcher.Broadcast(MsgEventType.BattleView_Shield, unit);
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
