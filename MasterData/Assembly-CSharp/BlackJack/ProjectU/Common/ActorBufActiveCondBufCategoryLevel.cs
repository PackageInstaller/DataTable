using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondBufCategoryLevel : ActorBufActiveCondBase
{
	public ActorBufActiveCondBufCategoryLevel(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		foreach (ActorBufBase item in _1._0024al()._0024UgC((BufCategory)m_conf.CondParam1))
		{
			int num = 0;
			if (item != null)
			{
				num = item._0024xK();
			}
			if (PropertyCompare._0024Mf((PropertyCompare.CompareOperator)m_conf.CondParam2, num, m_conf.CondParam3))
			{
				return true;
			}
		}
		return false;
	}
}
