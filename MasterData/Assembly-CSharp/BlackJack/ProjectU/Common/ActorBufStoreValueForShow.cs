using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufStoreValueForShow : ActorBufBase, IActorBufStoreValueForShow
{
	public ActorBufStoreValueForShow(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024CKC(BattleActorChar _1)
	{
		if (m_owner._0024mgC(_0024bMC()) is IActorBufStoreValue actorBufStoreValue)
		{
			m_owner._0024rab(m_owner, this, actorBufStoreValue._0024NmC());
		}
	}

	public int _0024bMC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
