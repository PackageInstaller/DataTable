using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDClothingOccupyTable : TDBaseTable<TDClothingOccupyTable, TDClothingOccupy, int>
{
	protected override string tableName => "clothing_occupy";

	protected override string fingerprint => "66da96b493c89300c3d936f56fffa641";

	protected override TDClothingOccupy OnGenData(TDClothingOccupy data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "partId", 1 }
		};
	}
}
