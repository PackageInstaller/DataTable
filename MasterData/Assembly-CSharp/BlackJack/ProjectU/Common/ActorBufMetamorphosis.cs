using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufMetamorphosis : ActorBufTriggerable
{
	public ActorBufMetamorphosis(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		m_owner._0024JGC(_0024bP());
		_0024El()._0024UAb(m_owner, _0024bP());
	}

	protected int _0024bP()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
