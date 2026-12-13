using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModify : ActorBufBase
{
	public ActorBufPropertiesModify(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		if (!_1._0024MdC() && _0024vl(true) && m_owner._0024OBC().ActionInitiator == m_owner)
		{
			_1._0024odC();
		}
	}

	public override bool _0024sgC()
	{
		return true;
	}
}
