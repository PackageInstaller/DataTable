using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufAttachBufBySpecialActor : ActorBufAttachBuf2Targets
{
	protected ActorBufAttachBufBySpecialActor(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySpecialActorIncludeFacilitie(this, _0024Pk(), _0024ok(), _0024Ok(), _0024pk());
	}

	protected int _0024ok()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public int _0024Ok()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024pk()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024rFC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024RFC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected int _0024Pk()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}
}
