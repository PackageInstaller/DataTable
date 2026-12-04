using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_BuffDamage : BaseBattleCommandView<BattleCommand_BuffDamage>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.BuffDamage;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		await base.OnPlayUpdate(unit);
		await PlayFinalBlowAfterHit(() =>
		{
			MsgDispatcher.Broadcast(MsgEventType.BattleView_TakeDamage, command.damage);
			return UniTask.CompletedTask;
		});
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
