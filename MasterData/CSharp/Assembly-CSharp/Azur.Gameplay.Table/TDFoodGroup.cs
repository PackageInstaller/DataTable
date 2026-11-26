using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDFoodGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDFoodGroupTable, TDFoodGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("food_group", TDBaseTable<TDFoodGroupTable, TDFoodGroup, int>.GetInstance().GetVString(rowOffset, 1));

	public int foodType => TDBaseTable<TDFoodGroupTable, TDFoodGroup, int>.GetInstance().GetInt(rowOffset, 2);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDFoodGroupTable, TDFoodGroup, int>.GetInstance().GetVString(rowOffset, 3));

	public bool isNeedPet => TDBaseTable<TDFoodGroupTable, TDFoodGroup, int>.GetInstance().GetBool(rowOffset, 4);

	public Dictionary<int, int> unlockLevel => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDFoodGroupTable, TDFoodGroup, int>.GetInstance().GetVString(rowOffset, 5));

	public static bool operator ==(TDFoodGroup left, TDFoodGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDFoodGroup left, TDFoodGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDFoodGroup? left, TDFoodGroup? right)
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

	public static bool operator !=(TDFoodGroup? left, TDFoodGroup? right)
	{
		return !(left == right);
	}
}
