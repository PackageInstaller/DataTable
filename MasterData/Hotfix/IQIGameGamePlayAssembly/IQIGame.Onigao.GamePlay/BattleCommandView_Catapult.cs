using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_Catapult : BaseBattleCommandView<BattleCommand_Catapult>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.Catapult;

	public bool isStart => command.isStart;

	public int index => command.index;

	public int respGuid => command.respGuid;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		await base.OnPlayUpdate(unit);
		int guid = CatapultResponse.GetRespGuid(respGuid, index);
		if (isStart)
		{
			ctrl.queueCtrl.RegisterWaitingQueue(guid);
			return;
		}
		await PlayFinalBlowAfterHit(() => BattleCommandViewHelper.Action(ctrl, unit, command.resp));
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
