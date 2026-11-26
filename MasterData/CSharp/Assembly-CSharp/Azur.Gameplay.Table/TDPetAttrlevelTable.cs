using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetAttrlevelTable : TDBaseTable<TDPetAttrlevelTable, TDPetAttrlevel, int>
{
	protected override string tableName => "pet_attrlevel";

	protected override string fingerprint => "11f0d371bbe8577fd88afa330fddd208";

	protected override void ClearExtend()
	{
	}

	protected override TDPetAttrlevel OnGenData(TDPetAttrlevel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "lv", 0 },
			{ "exp", 1 }
		};
	}
}
