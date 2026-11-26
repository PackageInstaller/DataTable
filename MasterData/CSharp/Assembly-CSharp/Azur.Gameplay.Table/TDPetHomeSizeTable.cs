using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetHomeSizeTable : TDBaseTable<TDPetHomeSizeTable, TDPetHomeSize, int>
{
	protected override string tableName => "pet_home_size";

	protected override string fingerprint => "dc561e446cf909101e3f5eee3b803ee5";

	protected override void ClearExtend()
	{
	}

	protected override TDPetHomeSize OnGenData(TDPetHomeSize data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "sizeType", 0 },
			{ "sizeName", 1 },
			{ "icon", 2 }
		};
	}
}
