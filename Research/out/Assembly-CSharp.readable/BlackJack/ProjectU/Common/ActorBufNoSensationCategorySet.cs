using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufNoSensationCategorySet : ActorBufBase, IActorBufNoSensation
{
	public ActorBufNoSensationCategorySet(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public bool _0024WMC(ActorBufBase p1)
	{
		return p1._0024dl(_0024NP());
	}

	private List<BufCategory> _0024NP()
	{
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(m_confInfo.FuncParams.get_Item(0));
		if (configDataBufCategorySetInfo != null)
		{
			return configDataBufCategorySetInfo.Categories;
		}
		return EnumerableEmptyRefs.EmptyBufCategoryList;
	}
}
