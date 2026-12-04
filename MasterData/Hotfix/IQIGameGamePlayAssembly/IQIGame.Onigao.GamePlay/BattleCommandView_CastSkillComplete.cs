using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_CastSkillComplete : BaseBattleCommandView<BattleCommand_CastSkillComplete>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.CastSkillComplete;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		await base.OnPlayUpdate(unit);
		BattleRenderQueueController rQueueCtrl = ctrl.queueCtrl;
		BattleTimelineComponent rTimelineComp = unit.GetComponent<BattleTimelineComponent>(ETComponentType.BattleTimelineComponent);
		while (rTimelineComp.curState != BattleTimelineComponent.ETimelineState.Idle || rQueueCtrl.InWaitingQueue())
		{
			rQueueCtrl.TrySealRemainingWaitingQueues();
			await UniTask.Yield();
			cancel.Token.ThrowIfCancellationRequested();
		}
		if (!rQueueCtrl.TryPeek(out var rCmd) || rCmd.localCommand)
		{
			Singleton<BattleManager>.Instance.SkillComplete();
			ctrl.cameraCtrl.ResetSkillCamera();
		}
		unit.GetComponent<BattleMoveComponent>(ETComponentType.BattleMoveComponent).aiMoveType = 0;
		await unit.GetComponent<PetViewComponent>(ETComponentType.PetViewComponent).HidePet();
		cancel.Token.ThrowIfCancellationRequested();
		if (ctrl.sceneCtrl.sceneExposureSkillId == command.skillID)
		{
			ctrl.sceneCtrl.sceneExposureSkillId = 0;
		}
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
