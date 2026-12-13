using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModify : ActorBufBase
{
	public ActorBufPropertiesModify(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		if (!_1._0024iHC() && _0024vl(true) && m_owner._0024kgC().ActionInitiator == m_owner)
		{
			_1._0024JHC();
		}
	}

	public override bool _0024OKC()
	{
		return true;
	}
}
