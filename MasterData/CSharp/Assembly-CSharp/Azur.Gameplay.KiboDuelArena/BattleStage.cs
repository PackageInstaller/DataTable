using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.KiboDuelArena;

public class BattleStage : BaseStage
{
	private bool m_BattleComplete;

	private bool m_IsVictory;

	private bool m_IsInitPickEndTriggerPending;

	public override EKiboDuelStageType StageType => EKiboDuelStageType.Battle;

	public bool IsVictory => m_IsVictory;

	public override void OnEnter()
	{
		base.OnEnter();
		m_BattleComplete = false;
		m_IsVictory = false;
		m_IsInitPickEndTriggerPending = true;
		AzurWorld.KiboArenaSystemMgr.ChangeToNormalState();
		RestoreArenaCamera();
		AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.FinishInitPick);
		TryTriggerInitPickEnd();
		PerformBattle();
	}

	private void RestoreArenaCamera()
	{
		KiboDuelArenaManager kiboDuelArenaMgr = AzurWorld.KiboDuelArenaMgr;
		if (kiboDuelArenaMgr != null)
		{
			kiboDuelArenaMgr.m_lastKillTactic?.SetEnabled(isEnable: false);
			kiboDuelArenaMgr.m_birdViewTactic?.SetEnabled(isEnable: true);
			kiboDuelArenaMgr.m_birdViewTactic?.EnsureInputRegistered();
		}
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		TryTriggerInitPickEnd();
	}

	public override void OnExit()
	{
		m_IsInitPickEndTriggerPending = false;
		base.OnExit();
		EntityManager.RemoveAllBullets();
	}

	private void TryTriggerInitPickEnd()
	{
		if (m_IsInitPickEndTriggerPending && !AzurWorld.StoryMgr.IsPlaying)
		{
			m_IsInitPickEndTriggerPending = false;
			SmartTriggerManager.Trigger(ETriggerType.KiBoArenaInitPickEnd, null);
		}
	}

	private void PerformBattle()
	{
	}

	public void SetBattleComplete(bool isVictory)
	{
		m_BattleComplete = true;
		m_IsVictory = isVictory;
	}

	public override bool CanTransition()
	{
		if (m_BattleComplete)
		{
			SetStatusSuccess();
			return true;
		}
		return false;
	}
}
