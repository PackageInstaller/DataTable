using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDFood
{
	public int rowOffset;

	public int id => TDBaseTable<TDFoodTable, TDFood, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("food", TDBaseTable<TDFoodTable, TDFood, int>.GetInstance().GetVString(rowOffset, 1));

	public int foodType => TDBaseTable<TDFoodTable, TDFood, int>.GetInstance().GetInt(rowOffset, 2);

	public List<List<int>> foodCharge => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDFoodTable, TDFood, int>.GetInstance().GetVString(rowOffset, 3));

	public int charge => TDBaseTable<TDFoodTable, TDFood, int>.GetInstance().GetInt(rowOffset, 4);

	public int satietyScore => TDBaseTable<TDFoodTable, TDFood, int>.GetInstance().GetInt(rowOffset, 5);

	public int endurance => TDBaseTable<TDFoodTable, TDFood, int>.GetInstance().GetInt(rowOffset, 6);

	public int buffId => TDBaseTable<TDFoodTable, TDFood, int>.GetInstance().GetInt(rowOffset, 7);

	public List<int> tag => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDFoodTable, TDFood, int>.GetInstance().GetVString(rowOffset, 8));

	public static bool operator ==(TDFood left, TDFood right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDFood left, TDFood right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDFood? left, TDFood? right)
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

	public static bool operator !=(TDFood? left, TDFood? right)
	{
		return !(left == right);
	}
}
