using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSituationObjectsTable : TDBaseTable<TDSituationObjectsTable, TDSituationObjects, int>
{
	protected override string tableName => "situation_objects";

	protected override string fingerprint => "0701012f0fa4000023f9be2cc1def4f5";

	protected override TDSituationObjects OnGenData(TDSituationObjects data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "objectsName", 1 },
			{ "objResource", 2 },
			{ "objIcon", 3 },
			{ "unlock", 4 }
		};
	}
}
