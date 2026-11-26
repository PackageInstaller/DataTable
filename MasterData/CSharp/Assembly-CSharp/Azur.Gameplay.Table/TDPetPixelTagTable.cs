using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetPixelTagTable : TDBaseTable<TDPetPixelTagTable, TDPetPixelTag, int>
{
	protected override string tableName => "pet_pixel_tag";

	protected override string fingerprint => "2d5ba3a2acb2a415ec0176cbcfec9fbd";

	protected override TDPetPixelTag OnGenData(TDPetPixelTag data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "tagPos", 1 },
			{ "tagPriority", 2 }
		};
	}
}
