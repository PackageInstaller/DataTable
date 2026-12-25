using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufChangeBufAccumulateLevelBase : ActorBufTriggerable
{
	protected ActorBufChangeBufAccumulateLevelBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		List<BufCategory> p = EnumerableEmptyRefs.EmptyBufCategoryList;
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024Fm());
		if (configDataBufCategorySetInfo != null)
		{
			p = configDataBufCategorySetInfo.Categories;
		}
		m_owner._0024kHC(p, _0024gm(), _0024Gm(), _0024hm(), _0024Hm());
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
