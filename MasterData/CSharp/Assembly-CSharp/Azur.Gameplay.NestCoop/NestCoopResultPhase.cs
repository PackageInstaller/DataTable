using Azur.Gameplay.Core.Play;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.NestCoop;

public class NestCoopResultPhase : BaseNestCoopPhase
{
	private bool m_ResultComplete;

	private bool m_IsVictory;

	private int m_WinCallbackTimerId;

	public override ENestCoopPhaseType PhaseType => ENestCoopPhaseType.Result;

	public bool IsVictory => m_IsVictory;

	public NestCoopResultPhase(IPhaseTransition transition, IPhaseDataAccess dataAccess)
		: base(transition, dataAccess)
	{
	}

	public override void OnEnter()
	{
		base.OnEnter();
		m_ResultComplete = false;
		DisposeWinCallbackTimer();
		PerformResult();
	}

	private void PerformResult()
	{
		if (AzurWorld.NestCoopKiboDuelMgr.enableBirdView)
		{
			AzurWorld.NestCoopKiboDuelMgr.SwitchBirdView();
		}
		if (AzurWorld.NestCoopMgr.GetNestCoopStatus == NestCoopStatus.NccsLose)
		{
			if (AzurWorld.NestCoopMgr.GetCoopFinReason == NestCoopFinReason.NcfrKillClam)
			{
				AzurWorld.MultiTeamMgr.GetMultiTeamExternalData<MultiNestExternalData>()?.SetupPetDuel(NestCoopEndSettlementType.Failed);
			}
			else if (AzurWorld.NestCoopMgr.GetCoopFinReason == NestCoopFinReason.NcfrTimeout)
			{
				AzurWorld.MultiTeamMgr.GetMultiTeamExternalData<MultiNestExternalData>()?.SetupPetDuel(NestCoopEndSettlementType.FailedOutTime);
			}
		}
		if (AzurWorld.NestCoopMgr.GetNestCoopStatus == NestCoopStatus.NccsWin)
		{
			if (AzurWorld.NestCoopMgr.GetServerData.GetIsStarSettle)
			{
				AzurWorld.MultiTeamMgr.GetMultiTeamExternalData<MultiNestExternalData>()?.SetupPetDuel(NestCoopEndSettlementType.Success);
				return;
			}
			AzurWorld.MultiTeamMgr.GetMultiTeamExternalData<MultiNestExternalData>()?.SetupPetDuel(NestCoopEndSettlementType.BattleSuccess);
			StartWinCallbackTimer();
		}
	}

	public override void OnExit()
	{
		DisposeWinCallbackTimer();
		base.OnExit();
	}

	private void StartWinCallbackTimer()
	{
		if (m_WinCallbackTimerId != 0)
		{
			return;
		}
		m_WinCallbackTimerId = TimerMgr.instance.Once((float _) =>
		{
			m_WinCallbackTimerId = 0;
			if (IsRunning && AzurWorld.NestCoopMgr.GetNestCoopStatus == NestCoopStatus.NccsWin)
			{
				Callback();
			}
		}, 2f, "NestCoopResultPhase.WinCallback");
	}

	private void DisposeWinCallbackTimer()
	{
		if (m_WinCallbackTimerId != 0)
		{
			TimerMgr.instance.Stop(m_WinCallbackTimerId);
			m_WinCallbackTimerId = 0;
		}
	}

	private void Callback()
	{
		SetStatusSuccess();
		SetResultComplete();
		UIManager.OpenCutin(7, autoClose: true);
		WaitCloseSuccessPanel();
	}

	public void SetResultComplete()
	{
		m_ResultComplete = true;
	}

	public override bool CanTransition()
	{
		if (m_ResultComplete)
		{
			SetStatusSuccess();
			return true;
		}
		return false;
	}

	private async UniTask WaitCloseSuccessPanel()
	{
		await UIManager.WaitForCutin();
		AzurWorld.MultiTeamMgr.GetMultiTeamExternalData<MultiNestExternalData>()?.SetupPetDuel(NestCoopEndSettlementType.CloseBattleSuccess);
	}
}
