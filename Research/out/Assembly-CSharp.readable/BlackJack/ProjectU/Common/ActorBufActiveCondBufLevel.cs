using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondBufLevel : ActorBufActiveCondBase
{
	public ActorBufActiveCondBufLevel(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		int p2 = 0;
		ActorBufBase actorBufBase = p1._0024al()._0024ihC(m_conf.CondParam1);
		if (actorBufBase != null)
		{
			p2 = actorBufBase._0024xK();
		}
		return PropertyCompare._0024Mf((PropertyCompare.CompareOperator)m_conf.CondParam2, p2, m_conf.CondParam3);
	}
}
