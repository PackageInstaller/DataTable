using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDFoodTable : TDBaseTable<TDFoodTable, TDFood, int>
{
	protected override string tableName => "food";

	protected override string fingerprint => "22a38199347e0261c3870aeb98a4b2aa";

	public static int GetBuffElementIdByFoodId(int foodId)
	{
		if (!TDBaseTable<TDFoodTable, TDFood, int>.GetInstance().HasKey(foodId))
		{
			return 0;
		}
		int buffId = TDBaseTable<TDFoodTable, TDFood, int>.GetData(foodId, showErrorTips: false).buffId;
		if (buffId == 0 || !TDBaseTable<TDWorldBuffTable, TDWorldBuff, int>.GetInstance().HasKey(buffId))
		{
			return 0;
		}
		return TDBaseTable<TDWorldBuffTable, TDWorldBuff, int>.GetData(buffId, showErrorTips: false).buffElementId;
	}

	protected override void ClearExtend()
	{
	}

	protected override TDFood OnGenData(TDFood data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "desc", 1 },
			{ "foodType", 2 },
			{ "foodCharge", 3 },
			{ "charge", 4 },
			{ "satietyScore", 5 },
			{ "endurance", 6 },
			{ "buffId", 7 },
			{ "tag", 8 }
		};
	}
}
