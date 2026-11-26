using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.NestCoop;

public class NestCoopRewardPhase : BaseNestCoopPhase
{
	private bool m_RewardComplete;

	public override ENestCoopPhaseType PhaseType => ENestCoopPhaseType.Reward;

	public NestCoopRewardPhase(IPhaseTransition transition, IPhaseDataAccess dataAccess)
		: base(transition, dataAccess)
	{
	}

	public override void OnEnter()
	{
		base.OnEnter();
		m_RewardComplete = false;
		PerformReward();
	}

	private void PerformReward()
	{
		if (AzurWorld.MultiTeamMgr.GetMultiTeamExternalData<MultiNestExternalData>() != null && !UIManager.IsPageShowed("pageGetPet"))
		{
			AzurWorld.MultiTeamMgr.GetMultiTeamExternalData<MultiNestExternalData>()?.SetupPetDuel(NestCoopEndSettlementType.Success);
		}
	}

	public void SetRewardComplete()
	{
		m_RewardComplete = true;
	}

	public override bool CanTransition()
	{
		if (m_RewardComplete)
		{
			SetStatusSuccess();
			return true;
		}
		return false;
	}
}
