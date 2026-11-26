using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTemplateLevelpressureTable : TDBaseTable<TDTemplateLevelpressureTable, TDTemplateLevelpressure, int>
{
	protected override string tableName => "template_levelpressure";

	protected override string fingerprint => "77405b8ea09b738167e393279af6974e";

	protected override TDTemplateLevelpressure OnGenData(TDTemplateLevelpressure data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "levelpressure", 1 },
			{ "break_levelpressure", 2 }
		};
	}
}
