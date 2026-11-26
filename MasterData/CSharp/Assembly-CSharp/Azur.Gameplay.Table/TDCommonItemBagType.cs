using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCommonItemBagType
{
	public int rowOffset;

	public int id => TDBaseTable<TDCommonItemBagTypeTable, TDCommonItemBagType, int>.GetInstance().GetInt(rowOffset, 0);

	public int order => TDBaseTable<TDCommonItemBagTypeTable, TDCommonItemBagType, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("common_item_bag_type", TDBaseTable<TDCommonItemBagTypeTable, TDCommonItemBagType, int>.GetInstance().GetVString(rowOffset, 2));

	public int show => TDBaseTable<TDCommonItemBagTypeTable, TDCommonItemBagType, int>.GetInstance().GetInt(rowOffset, 3);

	public int commonTabId => TDBaseTable<TDCommonItemBagTypeTable, TDCommonItemBagType, int>.GetInstance().GetInt(rowOffset, 4);

	public string unlockCondition => TDBaseTable<TDCommonItemBagTypeTable, TDCommonItemBagType, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString unlockConditionVStr => TDBaseTable<TDCommonItemBagTypeTable, TDCommonItemBagType, int>.GetInstance().GetVString(rowOffset, 5);

	public List<int> subType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDCommonItemBagTypeTable, TDCommonItemBagType, int>.GetInstance().GetVString(rowOffset, 6));

	public int sortFilter => TDBaseTable<TDCommonItemBagTypeTable, TDCommonItemBagType, int>.GetInstance().GetInt(rowOffset, 7);

	public string nameEn => TDBaseTable<TDCommonItemBagTypeTable, TDCommonItemBagType, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString nameEnVStr => TDBaseTable<TDCommonItemBagTypeTable, TDCommonItemBagType, int>.GetInstance().GetVString(rowOffset, 8);

	public static bool operator ==(TDCommonItemBagType left, TDCommonItemBagType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCommonItemBagType left, TDCommonItemBagType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCommonItemBagType? left, TDCommonItemBagType? right)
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

	public static bool operator !=(TDCommonItemBagType? left, TDCommonItemBagType? right)
	{
		return !(left == right);
	}
}
