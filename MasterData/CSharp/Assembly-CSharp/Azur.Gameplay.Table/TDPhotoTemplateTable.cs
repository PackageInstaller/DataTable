using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPhotoTemplateTable : TDBaseTable<TDPhotoTemplateTable, TDPhotoTemplate, int>
{
	protected override string tableName => "photo_template";

	protected override string fingerprint => "6d9886cf584564c9d57be177d2eed36b";

	protected override TDPhotoTemplate OnGenData(TDPhotoTemplate data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "show", 2 },
			{ "fullStr", 3 },
			{ "icon", 4 }
		};
	}
}
