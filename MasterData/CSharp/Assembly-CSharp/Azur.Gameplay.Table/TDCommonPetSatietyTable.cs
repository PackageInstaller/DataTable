using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCommonPetSatietyTable : TDBaseTable<TDCommonPetSatietyTable, TDCommonPetSatiety, int>
{
	protected override string tableName => "common_pet_satiety";

	protected override string fingerprint => "f525b4fa2ce03c616b61d8d1cad482f6";

	protected override void ClearExtend()
	{
		base.ClearExtend();
	}

	public static float GetSatietyMax(int id)
	{
		using (Dictionary<int, int>.Enumerator enumerator = TDBaseTable<TDCommonPetSatietyTable, TDCommonPetSatiety, int>.GetData(id).satiety.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return (float)enumerator.Current.Value / 10000f;
			}
		}
		return 0f;
	}

	protected override TDCommonPetSatiety OnGenData(TDCommonPetSatiety data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "satiety", 1 },
			{ "move_speed_sp", 2 },
			{ "fast_move_speed_mp", 3 }
		};
	}
}
