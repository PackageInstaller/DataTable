using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCommonItemType
{
	public int rowOffset;

	public int id => TDBaseTable<TDCommonItemTypeTable, TDCommonItemType, int>.GetInstance().GetInt(rowOffset, 0);

	public string desc => TDBaseTable<TDCommonItemTypeTable, TDCommonItemType, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString descVStr => TDBaseTable<TDCommonItemTypeTable, TDCommonItemType, int>.GetInstance().GetVString(rowOffset, 1);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDCommonItemTypeTable, TDCommonItemType, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString typeName => Singleton<TableMgr>.Instance.GetLangStr("common_item_type", TDBaseTable<TDCommonItemTypeTable, TDCommonItemType, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDCommonItemType left, TDCommonItemType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCommonItemType left, TDCommonItemType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCommonItemType? left, TDCommonItemType? right)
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

	public static bool operator !=(TDCommonItemType? left, TDCommonItemType? right)
	{
		return !(left == right);
	}
}
