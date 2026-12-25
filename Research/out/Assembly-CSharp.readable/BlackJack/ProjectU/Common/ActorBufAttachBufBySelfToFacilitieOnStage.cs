using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufBySelfToFacilitieOnStage : ActorBufAttachBuf2Targets
{
	public ActorBufAttachBufBySelfToFacilitieOnStage(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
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

	protected override void _0024FlC()
	{
		base._0024FlC();
		int num = _0024Nk();
		if (num <= 0)
		{
			return;
		}
		foreach (BattleActorBase item in _0024hlC())
		{
			item._0024hbb(item._0024wgC(), num);
		}
	}

	protected override int _0024llC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024LlC()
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
