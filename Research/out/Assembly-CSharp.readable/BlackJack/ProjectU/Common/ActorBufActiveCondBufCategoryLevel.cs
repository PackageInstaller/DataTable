using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondBufCategoryLevel : ActorBufActiveCondBase
{
	public ActorBufActiveCondBufCategoryLevel(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		foreach (ActorBufBase item in p1._0024al()._0024QhC((BufCategory)m_conf.CondParam1))
		{
			int p2 = 0;
			if (item != null)
			{
				p2 = item._0024xK();
			}
			if (PropertyCompare._0024Mf((PropertyCompare.CompareOperator)m_conf.CondParam2, p2, m_conf.CondParam3))
			{
				return true;
			}
		}
		return false;
	}
}
