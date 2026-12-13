using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufPassiveMoveActionInitiator : ActorBufPassiveMove4Targets
{
	protected ActorBufPassiveMoveActionInitiator(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificActionInitActor(this);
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

	protected override PassiveMoveType _0024amC()
	{
		return (PassiveMoveType)m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024AmC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int? _0024BmC()
	{
		return _0024vP(2);
	}

	protected override int? _0024cmC()
	{
		return _0024vP(3);
	}
}
