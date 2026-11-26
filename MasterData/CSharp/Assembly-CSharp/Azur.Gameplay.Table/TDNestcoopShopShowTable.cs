using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDNestcoopShopShowTable : TDBaseTable<TDNestcoopShopShowTable, TDNestcoopShopShow, int>
{
	protected override string tableName => "nestcoop_shop_show";

	protected override string fingerprint => "95313d6cbf37f5efb6ab784271d37f90";

	protected override TDNestcoopShopShow OnGenData(TDNestcoopShopShow data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(11)
		{
			{ "id", 0 },
			{ "shopGroupId", 1 },
			{ "uiperform", 2 },
			{ "heroid", 3 },
			{ "shoptimeline", 4 },
			{ "shopUibackground", 5 },
			{ "shopTimelinePos", 6 },
			{ "shopTimelineRot", 7 },
			{ "shopCharacterPos", 8 },
			{ "shopCharacterRot", 9 },
			{ "shopvoice", 10 }
		};
	}
}
