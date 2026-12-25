using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDirectionalChaos : ActorBufBase
{
	private int _0024a => m_confInfo.FuncParams.get_Item(0);

	public ActorBufDirectionalChaos(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public bool _0024bo()
	{
		return _0024El()._0024Rgd(10000) < _0024a;
	}
}
