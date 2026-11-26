using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCommonItemChange
{
	public int rowOffset;

	public int id => TDBaseTable<TDCommonItemChangeTable, TDCommonItemChange, int>.GetInstance().GetInt(rowOffset, 0);

	public int itemId => TDBaseTable<TDCommonItemChangeTable, TDCommonItemChange, int>.GetInstance().GetInt(rowOffset, 1);

	public int itemType => TDBaseTable<TDCommonItemChangeTable, TDCommonItemChange, int>.GetInstance().GetInt(rowOffset, 2);

	public int itemNum => TDBaseTable<TDCommonItemChangeTable, TDCommonItemChange, int>.GetInstance().GetInt(rowOffset, 3);

	public string change => TDBaseTable<TDCommonItemChangeTable, TDCommonItemChange, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString changeVStr => TDBaseTable<TDCommonItemChangeTable, TDCommonItemChange, int>.GetInstance().GetVString(rowOffset, 4);

	public LangString title => Singleton<TableMgr>.Instance.GetLangStr("common_item_change", TDBaseTable<TDCommonItemChangeTable, TDCommonItemChange, int>.GetInstance().GetVString(rowOffset, 5));

	public static bool operator ==(TDCommonItemChange left, TDCommonItemChange right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCommonItemChange left, TDCommonItemChange right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCommonItemChange? left, TDCommonItemChange? right)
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

	public static bool operator !=(TDCommonItemChange? left, TDCommonItemChange? right)
	{
		return !(left == right);
	}
}
