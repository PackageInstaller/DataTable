using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCommonItemTypeIcon
{
	public int rowOffset;

	public int tabId => TDBaseTable<TDCommonItemTypeIconTable, TDCommonItemTypeIcon, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("common_item_type_icon", TDBaseTable<TDCommonItemTypeIconTable, TDCommonItemTypeIcon, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDCommonItemTypeIconTable, TDCommonItemTypeIcon, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDCommonItemTypeIcon left, TDCommonItemTypeIcon right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCommonItemTypeIcon left, TDCommonItemTypeIcon right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCommonItemTypeIcon? left, TDCommonItemTypeIcon? right)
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

	public static bool operator !=(TDCommonItemTypeIcon? left, TDCommonItemTypeIcon? right)
	{
		return !(left == right);
	}
}
