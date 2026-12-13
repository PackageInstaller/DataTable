using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufChangeBufAccumulateLevelBase : ActorBufTriggerable
{
	protected ActorBufChangeBufAccumulateLevelBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		List<BufCategory> list = EnumerableEmptyRefs.EmptyBufCategoryList;
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024Fm());
		if (configDataBufCategorySetInfo != null)
		{
			list = configDataBufCategorySetInfo.Categories;
		}
		m_owner._0024oGC(list, _0024gm(), _0024Gm(), _0024hm(), _0024Hm());
	}

	protected int _0024Fm()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024gm()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024Gm()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected bool _0024hm()
	{
		return m_confInfo.FuncParams.get_Item(3) == 0;
	}

	protected bool _0024Hm()
	{
		return m_confInfo.FuncParams.get_Item(4) > 0;
	}
}
