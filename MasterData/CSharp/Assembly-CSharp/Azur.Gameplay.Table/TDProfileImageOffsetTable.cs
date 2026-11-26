using System.Collections.Generic;
using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public class TDProfileImageOffsetTable : TDBaseTable<TDProfileImageOffsetTable, TDProfileImageOffset, VString>
{
	protected override string tableName => "profile_image_offset";

	protected override string fingerprint => "ae48a28c5b8b475c6347bf5ff7d5a185";

	protected override TDProfileImageOffset OnGenData(TDProfileImageOffset data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "resPath", 1 },
			{ "type", 2 },
			{ "offsetPos", 3 },
			{ "offsetScale", 4 },
			{ "distance", 5 }
		};
	}
}
