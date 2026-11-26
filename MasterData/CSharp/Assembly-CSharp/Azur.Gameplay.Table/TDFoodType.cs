using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDFoodType
{
	public int rowOffset;

	public int id => TDBaseTable<TDFoodTypeTable, TDFoodType, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString typeName => Singleton<TableMgr>.Instance.GetLangStr("food_type", TDBaseTable<TDFoodTypeTable, TDFoodType, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] typeIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDFoodTypeTable, TDFoodType, int>.GetInstance().GetVString(rowOffset, 2));

	public string[] titleIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDFoodTypeTable, TDFoodType, int>.GetInstance().GetVString(rowOffset, 3));

	public string[] buttonIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDFoodTypeTable, TDFoodType, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDFoodType left, TDFoodType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDFoodType left, TDFoodType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDFoodType? left, TDFoodType? right)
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

	public static bool operator !=(TDFoodType? left, TDFoodType? right)
	{
		return !(left == right);
	}
}
