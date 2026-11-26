using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPurchaseSdkTable : TDBaseTable<TDPurchaseSdkTable, TDPurchaseSdk, int>
{
	protected override string tableName => "purchase_sdk";

	protected override string fingerprint => "dd7f7da302763e7598a0b2f26b1ca225";

	public static int GetSDKIdByItemId(string itemId)
	{
		foreach (KeyValuePair<int, TDPurchaseSdk> item in TDBaseTable<TDPurchaseSdkTable, TDPurchaseSdk, int>.GetInstance())
		{
			if (string.Equals(item.Value.itemId, itemId))
			{
				return item.Value.id;
			}
		}
		return 0;
	}

	protected override TDPurchaseSdk OnGenData(TDPurchaseSdk data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "itemId", 1 },
			{ "repeatPurchase", 2 }
		};
	}
}
