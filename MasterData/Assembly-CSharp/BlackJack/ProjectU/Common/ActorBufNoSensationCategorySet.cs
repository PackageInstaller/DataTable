using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufNoSensationCategorySet : ActorBufBase, IActorBufNoSensation
{
	public ActorBufNoSensationCategorySet(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public bool _0024CHC(ActorBufBase _1)
	{
		return _1._0024dl(_0024NP());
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
