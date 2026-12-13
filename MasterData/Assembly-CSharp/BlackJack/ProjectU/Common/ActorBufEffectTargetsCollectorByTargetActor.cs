using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorByTargetActor : ActorBufEffectTargetsCollectorBySelf
{
	protected BattleActorBase m_checkTargetActor;

	protected BattleActorBase m_targetActor;

	public ActorBufEffectTargetsCollectorByTargetActor(ActorBufBase _1, BattleActorBase _1, BattleActorBase _1, int _1, int _1, int _1 = 1, bool _1 = false)
		: base(_1, _1, _1, _1, _1)
	{
		m_targetActor = _1;
		m_checkTargetActor = _1;
	}

	protected override BattleDir _0024WlC()
	{
		return m_buf._0024al()._0024mFC(m_checkTargetActor._0024lFC());
	}

	protected override BattleGrid _0024ylC()
	{
		return m_targetActor._0024SFC();
	}

	public void _0024FO(BattleActorBase _1, BattleActorBase _1)
	{
		m_targetActor = _1;
		m_checkTargetActor = _1;
		if (m_checkTargetActor == null)
		{
			m_checkTargetActor = _1;
		}
	}

	public Grid2D _0024gO()
	{
		return _0024ylC()._0024DH();
	}
}
