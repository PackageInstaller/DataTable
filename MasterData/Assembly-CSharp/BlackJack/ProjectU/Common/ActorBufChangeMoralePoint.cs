using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufChangeMoralePoint : ActorBufTriggerable
{
	public ActorBufChangeMoralePoint(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		((IBattleActorCompOwner)m_owner)._0024OtC()._0024DFd(_0024Nm());
	}

	protected int _0024Nm()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
