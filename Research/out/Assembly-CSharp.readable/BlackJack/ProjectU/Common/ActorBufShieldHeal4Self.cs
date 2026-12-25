using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufShieldHeal4Self : ActorBufShieldHeal4Targets
{
	public ActorBufShieldHeal4Self(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
	}

	public override bool _0024VlC()
	{
		return m_confInfo.FuncParams.get_Item(0) == 1;
	}

	protected override int _0024LnC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024mnC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024MnC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024nnC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected override int _0024NnC()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected override int _0024onC()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}

	protected override int _0024OnC()
	{
		return m_confInfo.FuncParams.get_Item(7);
	}

	protected override int _0024pnC()
	{
		return m_confInfo.FuncParams.get_Item(8);
	}
}
