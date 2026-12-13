using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufPassiveMoveBySelfBase : ActorBufPassiveMove4Targets, IActorBufDirectPosChangeHandler
{
	protected ActorBufPassiveMoveBySelfBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024TP(), _0024uP(), _0024UP());
	}

	protected override void _0024ZLC()
	{
		m_passiveMoveCenterGrid = m_passiveMoveCenterActor._0024SFC();
	}

	protected override void _0024KkC()
	{
		base._0024KkC();
		m_passiveMoveCenterActor = m_owner;
		_0024ZLC();
	}

	public bool _0024jmC()
	{
		if (m_confInfo.FuncParams.Count > 7)
		{
			return m_confInfo.FuncParams.get_Item(7) > 0;
		}
		return false;
	}
}
