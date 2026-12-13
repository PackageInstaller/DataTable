using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufStoreValueForShow : ActorBufBase, IActorBufStoreValueForShow
{
	public ActorBufStoreValueForShow(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024ggC(BattleActorChar _1)
	{
		if (m_owner._0024QBC(_0024EiC()) is IActorBufStoreValue actorBufStoreValue)
		{
			m_owner._0024Pab(m_owner, this, actorBufStoreValue._0024rHC());
		}
	}

	public int _0024EiC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
