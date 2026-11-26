using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.NestCoop;

public class NestCoopBattlePhase : BaseNestCoopPhase
{
	private bool m_BattleComplete;

	private bool m_IsVictory;

	public override ENestCoopPhaseType PhaseType => ENestCoopPhaseType.Battle;

	public bool IsVictory => m_IsVictory;

	public NestCoopBattlePhase(IPhaseTransition transition, IPhaseDataAccess dataAccess)
		: base(transition, dataAccess)
	{
	}

	public override void OnEnter()
	{
		base.OnEnter();
		m_BattleComplete = false;
		m_IsVictory = false;
		AzurWorld.NestCoopKiboDuelMgr.BindHeroRangeEffect(EntityManager.ControllingHeroEntity);
		PerformBattle();
	}

	public override void OnExit()
	{
		base.OnExit();
		AzurWorld.NestCoopKiboDuelMgr.OnBattleEnd();
	}

	private void PerformBattle()
	{
		AzurWorld.NestCoopKiboDuelMgr.ShowBornCollider(show: false);
		ClientKiboDuelType duelType = (AzurWorld.NestCoopMgr.GetServerData.GetIsMultiple ? ClientKiboDuelType.NestCoop_PVP : ClientKiboDuelType.NestCoop_PVE);
		AzurWorld.NestCoopKiboDuelMgr.Start(duelType);
	}

	public void SetBattleComplete(bool isVictory)
	{
		m_BattleComplete = true;
		m_IsVictory = isVictory;
		_ = m_DataAccess?.DataHandler;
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
