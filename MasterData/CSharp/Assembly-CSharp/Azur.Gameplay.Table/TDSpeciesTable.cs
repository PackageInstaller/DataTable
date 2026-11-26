using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSpeciesTable : TDBaseTable<TDSpeciesTable, TDSpecies, int>
{
	protected override string tableName => "species";

	protected override string fingerprint => "d9edc0a89876bf1ebacf48f96cd6f7cb";

	protected override TDSpecies OnGenData(TDSpecies data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "name", 1 }
		};
	}
}
