using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufPassiveMoveActionInitiator : ActorBufPassiveMove4Targets
{
	protected ActorBufPassiveMoveActionInitiator(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificActionInitActor(this);
	}

	protected override void _0024dHC()
	{
		m_passiveMoveCenterGrid = m_passiveMoveCenterActor._0024WbC();
	}

	protected override void _0024oFC()
	{
		base._0024oFC();
		m_passiveMoveCenterActor = m_owner;
		_0024dHC();
	}

	protected override PassiveMoveType _0024DHC()
	{
		return (PassiveMoveType)m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024eHC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int? _0024fHC()
	{
		return _0024vP(2);
	}

	protected override int? _0024FHC()
	{
		return _0024vP(3);
	}
}
