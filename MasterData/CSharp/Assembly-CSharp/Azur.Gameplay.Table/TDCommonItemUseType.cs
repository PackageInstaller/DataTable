using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCommonItemUseType
{
	public int rowOffset;

	public int id => TDBaseTable<TDCommonItemUseTypeTable, TDCommonItemUseType, int>.GetInstance().GetInt(rowOffset, 0);

	public string desc => TDBaseTable<TDCommonItemUseTypeTable, TDCommonItemUseType, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString descVStr => TDBaseTable<TDCommonItemUseTypeTable, TDCommonItemUseType, int>.GetInstance().GetVString(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("common_item_use_type", TDBaseTable<TDCommonItemUseTypeTable, TDCommonItemUseType, int>.GetInstance().GetVString(rowOffset, 2));

	public int useType => TDBaseTable<TDCommonItemUseTypeTable, TDCommonItemUseType, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDCommonItemUseType left, TDCommonItemUseType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCommonItemUseType left, TDCommonItemUseType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCommonItemUseType? left, TDCommonItemUseType? right)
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

	public static bool operator !=(TDCommonItemUseType? left, TDCommonItemUseType? right)
	{
		return !(left == right);
	}
}
