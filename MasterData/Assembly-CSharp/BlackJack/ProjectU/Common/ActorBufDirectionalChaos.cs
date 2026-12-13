using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDirectionalChaos : ActorBufBase
{
	private int _0024a => m_confInfo.FuncParams.get_Item(0);

	public ActorBufDirectionalChaos(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public bool _0024bo()
	{
		return _0024El()._0024NAd(10000) < _0024a;
	}
}
