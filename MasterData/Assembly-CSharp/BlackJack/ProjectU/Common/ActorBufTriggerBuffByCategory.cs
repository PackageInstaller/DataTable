using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufTriggerBuffByCategory : ActorBufTriggerBuff
{
	private List<BufCategory> _0024Nj;

	protected ActorBufTriggerBuffByCategory(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	private int _0024ru()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private List<BufCategory> _0024Ru()
	{
		if (_0024Nj == null)
		{
			int num = _0024ru();
			ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(num);
			if (configDataBufCategorySetInfo != null)
			{
				_0024Nj = configDataBufCategorySetInfo.Categories;
			}
			else
			{
				_0024Nj = EnumerableEmptyRefs.EmptyBufCategoryList;
			}
		}
		return _0024Nj;
	}

	protected override bool _0024QMC()
	{
		if (m_confInfo.FuncParams.Count > 5)
		{
			return m_confInfo.FuncParams.get_Item(5) > 0;
		}
		return false;
	}

	protected override bool _0024rMC()
	{
		if (m_confInfo.FuncParams.Count > 6)
		{
			return m_confInfo.FuncParams.get_Item(6) > 0;
		}
		return true;
	}

	protected override bool _0024RMC(ActorBufBase _1)
	{
		List<BufCategory> list = _0024Ru();
		if (list.Count == 0)
		{
			return false;
		}
		return _1._0024dl(list);
	}
}
