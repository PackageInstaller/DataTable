using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorByTargetActor : ActorBufEffectTargetsCollectorBySelf
{
	protected BattleActorBase m_checkTargetActor;

	protected BattleActorBase m_targetActor;

	public ActorBufEffectTargetsCollectorByTargetActor(ActorBufBase p1, BattleActorBase p2, BattleActorBase p3, int p4, int p5, int p6 = 1, bool p7 = false)
		: base(p1, p4, p5, p6, p7)
	{
		m_targetActor = p2;
		m_checkTargetActor = p3;
	}

	protected override BattleDir _0024umC()
	{
		return m_buf._0024al()._0024HGC(m_checkTargetActor._0024GGC());
	}

	protected override BattleGrid _0024VmC()
	{
		return m_targetActor._0024oGC();
	}

	public void _0024FO(BattleActorBase p1, BattleActorBase p2)
	{
		m_targetActor = p1;
		m_checkTargetActor = p2;
		if (m_checkTargetActor == null)
		{
			m_checkTargetActor = p1;
		}
	}

	public Grid2D _0024gO()
	{
		return _0024VmC()._0024DH();
	}
}
