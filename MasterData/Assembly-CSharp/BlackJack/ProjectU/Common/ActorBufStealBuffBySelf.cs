using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufStealBuffBySelf : ActorBufStealBufFromMultipleTarget
{
	public ActorBufStealBuffBySelf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024Ts(), _0024WmC(), _0024xmC());
	}

	public override int _0024TmC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	public override int _0024umC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	public override int _0024UmC()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	public override int _0024vmC()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}

	public override int _0024VmC()
	{
		if (m_confInfo.FuncParams.Count > 7)
		{
			return m_confInfo.FuncParams.get_Item(7);
		}
		return 0;
	}

	public override int _0024wmC()
	{
		if (m_confInfo.FuncParams.Count > 8)
		{
			return m_confInfo.FuncParams.get_Item(8);
		}
		return 0;
	}

	protected int _0024Ts()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public override int _0024WmC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	public override int _0024xmC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
