using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.KiboDuelArena;

public class SettleStage : BaseStage
{
	private bool m_SettleComplete;

	public override EKiboDuelStageType StageType => EKiboDuelStageType.Settle;

	public override void OnEnter()
	{
		base.OnEnter();
		m_SettleComplete = false;
		AzurWorld.KiboArenaSystemMgr.ChangeToFinishState();
		AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.EnterSettlement);
	}

	public void SetSettleComplete()
	{
		m_SettleComplete = true;
	}

	public override bool CanTransition()
	{
		return false;
	}
}
