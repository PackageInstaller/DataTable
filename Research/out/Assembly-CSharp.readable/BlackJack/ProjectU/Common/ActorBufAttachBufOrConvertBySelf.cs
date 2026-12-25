using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufOrConvertBySelf : ActorBufAttachBufOrConvert
{
	public ActorBufAttachBufOrConvertBySelf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024xk(), _0024klC(), _0024KlC());
	}

	private int _0024xk()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
