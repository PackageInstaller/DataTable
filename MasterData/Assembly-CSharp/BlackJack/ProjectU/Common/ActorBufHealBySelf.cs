using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufHealBySelf : ActorBufHeal4Targets
{
	public ActorBufHealBySelf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024hp(), _0024Hp(), _0024ip());
	}

	private int _0024hp()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024Hp()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024ip()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	public override bool _0024ykC()
	{
		return m_confInfo.FuncParams.get_Item(3) == 1;
	}

	protected override int _0024ELC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected override int _0024fLC()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected override int _0024FLC()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}

	protected override int _0024gLC()
	{
		return m_confInfo.FuncParams.get_Item(7);
	}

	protected override int _0024GLC()
	{
		return m_confInfo.FuncParams.get_Item(8);
	}

	protected override int _0024hLC()
	{
		return m_confInfo.FuncParams.get_Item(9);
	}

	protected override int _0024HLC()
	{
		return m_confInfo.FuncParams.get_Item(10);
	}

	protected override int _0024iLC()
	{
		if (m_confInfo.FuncParams.Count > 11)
		{
			return m_confInfo.FuncParams.get_Item(11);
		}
		return base._0024iLC();
	}
}
