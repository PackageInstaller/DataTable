using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDMallShopGoodsSuperscriptTable : TDBaseTable<TDMallShopGoodsSuperscriptTable, TDMallShopGoodsSuperscript, int>
{
	protected override string tableName => "mall_shop_goods_superscript";

	protected override string fingerprint => "bc4131ba0b533f7f5ef2b5c2496f2b44";

	protected override TDMallShopGoodsSuperscript OnGenData(TDMallShopGoodsSuperscript data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "desc", 1 },
			{ "seconddesc", 2 },
			{ "boardPic", 3 },
			{ "boardColor", 4 },
			{ "fontMaterial", 5 },
			{ "animationSwitch", 6 }
		};
	}
}
