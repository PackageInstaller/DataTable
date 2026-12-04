using System.Threading;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_WaitCastSkill : BaseBattleCommandView<BaseBattleCommand>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.Min;

	public override bool localCommand => true;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		CancellationTokenSource rCancel = cancel;
		await DelayTime(0.5f);
		BattleRenderQueueController rQueueCtrl = ctrl.queueCtrl;
		IBaseBattleCommandView rCmd;
		while (!rQueueCtrl.TryPeek(out rCmd))
		{
			await UniTask.Yield();
			if (rCancel.IsCancellationRequested)
			{
				rCancel.Throw();
				break;
			}
		}
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
