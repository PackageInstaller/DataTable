using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufHeal4SrcActorBySelf : ActorBufHeal4Targets
{
	public ActorBufHeal4SrcActorBySelf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		if (m_srcActorChar == null)
		{
			m_bufEffectTargetsCollector = null;
		}
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSrcActor(m_srcActorChar);
	}

	public override bool _0024VlC()
	{
		return m_confInfo.FuncParams.get_Item(0) == 1;
	}

	protected override int _0024cMC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024CMC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024dMC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024DMC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected override int _0024eMC()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected override int _0024EMC()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}

	protected override int _0024fMC()
	{
		return m_confInfo.FuncParams.get_Item(7);
	}
}
