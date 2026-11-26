using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.NestCoop;

public class NestCoopInitPhase : BaseNestCoopPhase
{
	private bool m_InitComplete;

	private bool m_BossCreated;

	public override ENestCoopPhaseType PhaseType => ENestCoopPhaseType.Init;

	public NestCoopInitPhase(IPhaseTransition transition, IPhaseDataAccess dataAccess)
		: base(transition, dataAccess)
	{
	}

	public override void OnEnter()
	{
		base.OnEnter();
		m_InitComplete = false;
		m_BossCreated = false;
		PerformInit();
	}

	private void PerformInit()
	{
		m_InitComplete = true;
		AzurWorld.NestCoopKiboDuelMgr.ShowBornCollider(show: true);
		SenServerRead();
	}

	public override bool CanTransition()
	{
		if (m_InitComplete && m_BossCreated)
		{
			SetStatusSuccess();
			return true;
		}
		return false;
	}

	private void SenServerRead()
	{
	}
}
