using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetDnagradeTable : TDBaseTable<TDPetDnagradeTable, TDPetDnagrade, int>
{
	protected override string tableName => "pet_dnagrade";

	protected override string fingerprint => "9e19dbdb08ce8feb3b7cdfc177cee9f8";

	protected override void ClearExtend()
	{
	}

	protected override TDPetDnagrade OnGenData(TDPetDnagrade data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "grade1", 1 },
			{ "grade2", 2 },
			{ "grade3", 3 },
			{ "grade4", 4 }
		};
	}
}
