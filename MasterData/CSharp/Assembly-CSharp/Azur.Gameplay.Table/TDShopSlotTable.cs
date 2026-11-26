using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDShopSlotTable : TDBaseTable<TDShopSlotTable, TDShopSlot, int>
{
	protected override string tableName => "shop_slot";

	protected override string fingerprint => "6f54ed4b550afb5a531c60ac080f4545";

	protected override TDShopSlot OnGenData(TDShopSlot data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "slotId", 0 },
			{ "slotType", 1 },
			{ "slotParam", 2 }
		};
	}
}
