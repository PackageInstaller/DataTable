using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufHealBySpecialActor : ActorBufHeal4Targets
{
	public ActorBufHealBySpecialActor(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySpecialActor(this, _0024mp(), _0024Kp(), _0024lp(), _0024Lp());
	}

	private int _0024Kp()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024lp()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024Lp()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	public override bool _0024BgC()
	{
		return m_confInfo.FuncParams.get_Item(3) == 1;
	}

	protected override int _0024ihC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected override int _0024IhC()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected override int _0024jhC()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}

	protected override int _0024JhC()
	{
		return m_confInfo.FuncParams.get_Item(7);
	}

	protected override int _0024khC()
	{
		return m_confInfo.FuncParams.get_Item(8);
	}

	protected override int _0024KhC()
	{
		return m_confInfo.FuncParams.get_Item(9);
	}

	protected override int _0024lhC()
	{
		return m_confInfo.FuncParams.get_Item(10);
	}

	protected int _0024mp()
	{
		return m_confInfo.FuncParams.get_Item(11);
	}
}
