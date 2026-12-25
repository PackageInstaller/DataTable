using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufAttachBufBySpecialActor : ActorBufAttachBuf2Targets
{
	protected ActorBufAttachBufBySpecialActor(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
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

	protected override int _0024llC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024LlC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected int _0024Pk()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}
}
