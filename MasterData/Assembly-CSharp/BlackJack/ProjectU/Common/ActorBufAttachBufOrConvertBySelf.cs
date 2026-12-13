using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufOrConvertBySelf : ActorBufAttachBufOrConvert
{
	public ActorBufAttachBufOrConvertBySelf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024xk(), _0024qFC(), _0024QFC());
	}

	private int _0024xk()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
