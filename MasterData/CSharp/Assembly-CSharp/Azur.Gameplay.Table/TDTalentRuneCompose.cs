using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;

namespace Azur.Gameplay.Table;

public struct TDTalentRuneCompose
{
	private List<CommonItem> m_ItemList;

	public int rowOffset;

	public int id => TDBaseTable<TDTalentRuneComposeTable, TDTalentRuneCompose, int>.GetInstance().GetInt(rowOffset, 0);

	public List<List<int>> items => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDTalentRuneComposeTable, TDTalentRuneCompose, int>.GetInstance().GetVString(rowOffset, 1));

	public string condition => TDBaseTable<TDTalentRuneComposeTable, TDTalentRuneCompose, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString conditionVStr => TDBaseTable<TDTalentRuneComposeTable, TDTalentRuneCompose, int>.GetInstance().GetVString(rowOffset, 2);

	public List<CommonItem> OnGetItemList()
	{
		if (m_ItemList != null)
		{
			return m_ItemList;
		}
		m_ItemList = DataUtil.OnParseToCommonItemList(items);
		return m_ItemList;
	}

	public static bool operator ==(TDTalentRuneCompose left, TDTalentRuneCompose right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTalentRuneCompose left, TDTalentRuneCompose right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTalentRuneCompose? left, TDTalentRuneCompose? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDTalentRuneCompose? left, TDTalentRuneCompose? right)
	{
		return !(left == right);
	}
}
