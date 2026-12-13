using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSignChange : ActorBufBase
{
	private readonly ActorSign _0024fj;

	public ActorSign ChangedSign => _0024fj;

	public ActorBufSignChange(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		_0024fj = (ActorSign)_1.FuncParams.get_Item(0);
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		m_owner._0024rab(m_owner._0024EbC(), _0024fj);
	}

	public override void _0024pFC()
	{
		ActorSign value = m_owner._0024gbC();
		m_owner._0024rab(m_owner._0024EbC(), value);
		base._0024pFC();
	}
}
