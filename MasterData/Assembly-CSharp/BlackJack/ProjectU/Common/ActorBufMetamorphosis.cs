using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufMetamorphosis : ActorBufTriggerable
{
	public ActorBufMetamorphosis(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		m_owner._0024oFC(_0024bP());
		_0024El()._0024qab(m_owner, _0024bP());
	}

	protected int _0024bP()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
