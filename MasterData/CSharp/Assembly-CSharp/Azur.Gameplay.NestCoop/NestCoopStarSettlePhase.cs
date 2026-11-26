using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools.TimelineExtensions.PetCatch;

namespace Azur.Gameplay.NestCoop;

public class NestCoopStarSettlePhase : BaseNestCoopPhase
{
	private bool m_StarSettleComplete;

	public override ENestCoopPhaseType PhaseType => ENestCoopPhaseType.StarSettle;

	public NestCoopStarSettlePhase(IPhaseTransition transition, IPhaseDataAccess dataAccess)
		: base(transition, dataAccess)
	{
	}

	public override void OnEnter()
	{
		base.OnEnter();
		m_StarSettleComplete = false;
		PerformStarSettle();
		AzurWorld.PetCatchManagerMgr.RegisterPetCatchEventHandler(OnPetCatchEventHandler);
	}

	public override void OnExit()
	{
		base.OnExit();
		AzurWorld.PetCatchManagerMgr.ResetPetcatchData();
	}

	private void OnPetCatchEventHandler(EntityHandle entity, EPetCatchEventType catchEventType, EPetCatchTimelineEventType catchtTimelineEvent)
	{
		if (catchEventType == EPetCatchEventType.Catch_ExitCatchStep)
		{
			Status = ENestCoopPhaseStatus.Success;
			SetStarSettleComplete();
		}
	}

	private void PerformStarSettle()
	{
		if (EntityManager.ControllingEntity?.entity is AliveEntity aliveEntity)
		{
			AzurWorld.PetCatchManagerMgr.PlayEnterMultipleCatchTimeline(aliveEntity.BindHandle);
		}
	}

	public void SetStarSettleComplete()
	{
		m_StarSettleComplete = true;
		AzurWorld.PetCatchManagerMgr.RemovePetCatchEventHandler(OnPetCatchEventHandler);
	}

	public override bool CanTransition()
	{
		if (m_StarSettleComplete)
		{
			SetStatusSuccess();
			return true;
		}
		return false;
	}
}
