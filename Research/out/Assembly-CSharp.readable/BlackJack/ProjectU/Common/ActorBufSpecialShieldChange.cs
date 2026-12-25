using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSpecialShieldChange : ActorBufTriggerable
{
	public ActorBufSpecialShieldChange(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		m_owner._0024hKC()._0024QsC(_0024gs(), _0024Gs());
	}

	protected bool _0024gs()
	{
		return m_confInfo.FuncParams.get_Item(0) == 1;
	}

	protected int _0024Gs()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
