using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondBufLevel : ActorBufActiveCondBase
{
	public ActorBufActiveCondBufLevel(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		int num = 0;
		ActorBufBase actorBufBase = _1._0024al()._0024mgC(m_conf.CondParam1);
		if (actorBufBase != null)
		{
			num = actorBufBase._0024xK();
		}
		return PropertyCompare._0024Mf((PropertyCompare.CompareOperator)m_conf.CondParam2, num, m_conf.CondParam3);
	}
}
