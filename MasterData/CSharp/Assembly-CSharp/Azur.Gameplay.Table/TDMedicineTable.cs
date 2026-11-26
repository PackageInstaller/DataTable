using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDMedicineTable : TDBaseTable<TDMedicineTable, TDMedicine, int>
{
	protected override string tableName => "medicine";

	protected override string fingerprint => "881401a4382f83aa391e5f253855420c";

	protected override TDMedicine OnGenData(TDMedicine data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "desc", 2 },
			{ "medicineIcon", 3 },
			{ "medicineTarget", 4 },
			{ "medicinType", 5 },
			{ "buffType", 6 },
			{ "buffId", 7 },
			{ "coolDown", 8 }
		};
	}
}
