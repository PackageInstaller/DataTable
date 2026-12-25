using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufPassiveMoveActionInitiator : ActorBufPassiveMove4Targets
{
	protected ActorBufPassiveMoveActionInitiator(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificActionInitActor(this);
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

	protected override PassiveMoveType _0024XMC()
	{
		return (PassiveMoveType)m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024yMC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int? _0024zMC()
	{
		return _0024VP(2);
	}

	protected override int? _0024ZMC()
	{
		return _0024VP(3);
	}
}
