using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufStealBuffBySelf : ActorBufStealBufFromMultipleTarget
{
	public ActorBufStealBuffBySelf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024Us(), _0024unC(), _0024UnC());
	}

	public override int _0024rnC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	public override int _0024RnC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	public override int _0024snC()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	public override int _0024SnC()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}

	public override int _0024tnC()
	{
		if (m_confInfo.FuncParams.Count > 7)
		{
			return m_confInfo.FuncParams.get_Item(7);
		}
		return 0;
	}

	public override int _0024TnC()
	{
		if (m_confInfo.FuncParams.Count > 8)
		{
			return m_confInfo.FuncParams.get_Item(8);
		}
		return 0;
	}

	protected int _0024Us()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public override int _0024unC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	public override int _0024UnC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
