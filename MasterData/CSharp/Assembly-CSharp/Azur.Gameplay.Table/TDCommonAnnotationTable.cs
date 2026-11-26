using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCommonAnnotationTable : TDBaseTable<TDCommonAnnotationTable, TDCommonAnnotation, int>
{
	protected override string tableName => "common_annotation";

	protected override string fingerprint => "20f7f587b0b5911eb3a2159afc0447d3";

	protected override TDCommonAnnotation OnGenData(TDCommonAnnotation data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "Desc", 2 }
		};
	}
}
