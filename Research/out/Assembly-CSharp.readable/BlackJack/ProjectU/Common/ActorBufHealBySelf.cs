using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufHealBySelf : ActorBufHeal4Targets
{
	public ActorBufHealBySelf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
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

	public override bool _0024VlC()
	{
		return m_confInfo.FuncParams.get_Item(3) == 1;
	}

	protected override int _0024cMC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected override int _0024CMC()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected override int _0024dMC()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}

	protected override int _0024DMC()
	{
		return m_confInfo.FuncParams.get_Item(7);
	}

	protected override int _0024eMC()
	{
		return m_confInfo.FuncParams.get_Item(8);
	}

	protected override int _0024EMC()
	{
		return m_confInfo.FuncParams.get_Item(9);
	}

	protected override int _0024fMC()
	{
		return m_confInfo.FuncParams.get_Item(10);
	}

	protected override int _0024FMC()
	{
		if (m_confInfo.FuncParams.Count > 11)
		{
			return m_confInfo.FuncParams.get_Item(11);
		}
		return base._0024FMC();
	}
}
