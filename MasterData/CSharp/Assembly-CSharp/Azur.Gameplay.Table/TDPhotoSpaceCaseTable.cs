using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPhotoSpaceCaseTable : TDBaseTable<TDPhotoSpaceCaseTable, TDPhotoSpaceCase, int>
{
	protected override string tableName => "photo_space_case";

	protected override string fingerprint => "7ca81c3e31f57b2a0171450c7f51ba3b";

	protected override TDPhotoSpaceCase OnGenData(TDPhotoSpaceCase data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "caseName", 1 },
			{ "defaultParam", 2 },
			{ "unlock", 3 }
		};
	}
}
