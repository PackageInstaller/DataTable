using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufTriggerBuffByCategory : ActorBufTriggerBuff
{
	private List<BufCategory> _0024oj;

	protected ActorBufTriggerBuffByCategory(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	private int _0024Su()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private List<BufCategory> _0024tu()
	{
		if (_0024oj == null)
		{
			int p = _0024Su();
			ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(p);
			if (configDataBufCategorySetInfo != null)
			{
				_0024oj = configDataBufCategorySetInfo.Categories;
			}
			else
			{
				_0024oj = EnumerableEmptyRefs.EmptyBufCategoryList;
			}
		}
		return _0024oj;
	}

	protected override bool _0024pNC()
	{
		if (m_confInfo.FuncParams.Count > 5)
		{
			return m_confInfo.FuncParams.get_Item(5) > 0;
		}
		return false;
	}

	protected override bool _0024PNC()
	{
		if (m_confInfo.FuncParams.Count > 6)
		{
			return m_confInfo.FuncParams.get_Item(6) > 0;
		}
		return true;
	}

	protected override bool _0024qNC(ActorBufBase p1)
	{
		List<BufCategory> list = _0024tu();
		if (list.Count == 0)
		{
			return false;
		}
		return p1._0024dl(list);
	}
}
