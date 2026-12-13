using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufChangeMoralePoint : ActorBufTriggerable
{
	public ActorBufChangeMoralePoint(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		((IBattleActorCompOwner)m_owner)._0024qsC()._0024BEd(_0024Nm());
	}

	protected int _0024Nm()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
