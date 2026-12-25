using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSignChange : ActorBufBase
{
	private readonly ActorSign _0024Fj;

	public ActorSign ChangedSign => _0024Fj;

	public ActorBufSignChange(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		_0024Fj = (ActorSign)p2.FuncParams.get_Item(0);
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		m_owner._0024xAb(m_owner._0024wgC(), _0024Fj);
	}

	public override void _0024jlC()
	{
		ActorSign value = m_owner._0024XgC();
		m_owner._0024xAb(m_owner._0024wgC(), value);
		base._0024jlC();
	}
}
