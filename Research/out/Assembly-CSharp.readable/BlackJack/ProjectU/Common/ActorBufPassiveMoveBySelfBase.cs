using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufPassiveMoveBySelfBase : ActorBufPassiveMove4Targets, IActorBufDirectPosChangeHandler
{
	protected ActorBufPassiveMoveBySelfBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024uP(), _0024UP(), _0024vP());
	}

	protected override void _0024xMC()
	{
		m_passiveMoveCenterGrid = m_passiveMoveCenterActor._0024oGC();
	}

	protected override void _0024ilC()
	{
		base._0024ilC();
		m_passiveMoveCenterActor = m_owner;
		_0024xMC();
	}

	public bool _0024GnC()
	{
		if (m_confInfo.FuncParams.Count > 7)
		{
			return m_confInfo.FuncParams.get_Item(7) > 0;
		}
		return false;
	}
}
