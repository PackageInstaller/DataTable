using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSpecialShieldChange : ActorBufTriggerable
{
	public ActorBufSpecialShieldChange(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		m_owner._0024JJC()._0024srC(_0024fs(), _0024Fs());
	}

	protected bool _0024fs()
	{
		return m_confInfo.FuncParams.get_Item(0) == 1;
	}

	protected int _0024Fs()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
