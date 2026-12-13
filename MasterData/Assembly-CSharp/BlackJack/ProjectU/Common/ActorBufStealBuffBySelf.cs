using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufStealBuffBySelf : ActorBufStealBufFromMultipleTarget
{
	public ActorBufStealBuffBySelf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024us(), _0024aiC(), _0024AiC());
	}

	public override int _0024xHC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	public override int _0024XHC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	public override int _0024yHC()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	public override int _0024YHC()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}

	public override int _0024zHC()
	{
		if (m_confInfo.FuncParams.Count > 7)
		{
			return m_confInfo.FuncParams.get_Item(7);
		}
		return 0;
	}

	public override int _0024ZHC()
	{
		if (m_confInfo.FuncParams.Count > 8)
		{
			return m_confInfo.FuncParams.get_Item(8);
		}
		return 0;
	}

	protected int _0024us()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public override int _0024aiC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	public override int _0024AiC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
