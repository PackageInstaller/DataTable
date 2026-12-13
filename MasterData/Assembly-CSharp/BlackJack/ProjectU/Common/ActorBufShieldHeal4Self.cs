using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufShieldHeal4Self : ActorBufShieldHeal4Targets
{
	public ActorBufShieldHeal4Self(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
	}

	public override bool _0024BgC()
	{
		return m_confInfo.FuncParams.get_Item(0) == 1;
	}

	protected override int _0024RHC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024sHC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024SHC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024tHC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected override int _0024THC()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected override int _0024uHC()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}

	protected override int _0024UHC()
	{
		return m_confInfo.FuncParams.get_Item(7);
	}

	protected override int _0024vHC()
	{
		return m_confInfo.FuncParams.get_Item(8);
	}
}
