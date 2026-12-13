using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufBySelfToFacilitieOnStage : ActorBufAttachBuf2Targets
{
	public ActorBufAttachBufBySelfToFacilitieOnStage(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelfOnlyFacilitie(this, _0024mk(), _0024Mk(), _0024nk());
	}

	private int _0024mk()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024Mk()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024nk()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override void _0024LFC()
	{
		base._0024LFC();
		int num = _0024Nk();
		if (num <= 0)
		{
			return;
		}
		foreach (BattleActorBase item in _0024nFC())
		{
			item._0024bAb(item._0024EbC(), num);
		}
	}

	protected override int _0024rFC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024RFC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected int _0024Nk()
	{
		if (m_confInfo.FuncParams.Count > 5)
		{
			return m_confInfo.FuncParams.get_Item(5);
		}
		return 0;
	}
}
