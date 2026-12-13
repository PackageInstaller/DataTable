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

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		m_owner._0024Sab(m_owner._0024AFC(), _0024fj);
	}

	public override void _0024LkC()
	{
		ActorSign value = m_owner._0024cFC();
		m_owner._0024Sab(m_owner._0024AFC(), value);
		base._0024LkC();
	}
}
