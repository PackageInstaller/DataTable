using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDFormationPetsellTable : TDBaseTable<TDFormationPetsellTable, TDFormationPetsell, int>
{
	protected override string tableName => "formation_petsell";

	protected override string fingerprint => "69b4cfa081cef62471e6fe9aa5e043c8";

	protected override TDFormationPetsell OnGenData(TDFormationPetsell data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "typeName", 1 }
		};
	}
}
