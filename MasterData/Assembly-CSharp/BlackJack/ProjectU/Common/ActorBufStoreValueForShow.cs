using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufStoreValueForShow : ActorBufBase, IActorBufStoreValueForShow
{
	public ActorBufStoreValueForShow(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override void _0024aLC(BattleActorChar p1)
	{
		if (m_owner._0024ihC(_0024YnC()) is IActorBufStoreValue actorBufStoreValue)
		{
			m_owner._0024VAb(m_owner, this, actorBufStoreValue._0024lnC());
		}
	}

	public int _0024YnC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
