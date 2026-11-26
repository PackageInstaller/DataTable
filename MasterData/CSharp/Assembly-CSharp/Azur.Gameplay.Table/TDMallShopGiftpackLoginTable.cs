using System.Collections.Generic;
using Lens.Gameplay.UI.Util;

namespace Azur.Gameplay.Table;

public class TDMallShopGiftpackLoginTable : TDBaseTable<TDMallShopGiftpackLoginTable, TDMallShopGiftpackLogin, int>
{
	private static readonly Dictionary<int, List<TDMallShopGiftpackLogin>> s_dataByGroupId = new Dictionary<int, List<TDMallShopGiftpackLogin>>();

	private static bool s_initDone;

	protected override string tableName => "mall_shop_giftpack_login";

	protected override string fingerprint => "734feec95eb78ebd0635aeedbc9dde56";

	public static List<TDMallShopGiftpackLogin> GetDataByGroupId(int groupId)
	{
		TDBaseTable<TDMallShopGiftpackLoginTable, TDMallShopGiftpackLogin, int>.GetInstance().EnsureDataParsed();
		if (!s_initDone)
		{
			InitByGroupId();
		}
		if (!s_dataByGroupId.TryGetValue(groupId, out var value))
		{
			return new List<TDMallShopGiftpackLogin>();
		}
		return value;
	}

	private static void InitByGroupId()
	{
		s_dataByGroupId.Clear();
		foreach (KeyValuePair<int, TDMallShopGiftpackLogin> item in TDBaseTable<TDMallShopGiftpackLoginTable, TDMallShopGiftpackLogin, int>.GetInstance())
		{
			TDMallShopGiftpackLogin value = item.Value;
			int groupId = value.groupId;
			if (!s_dataByGroupId.ContainsKey(groupId))
			{
				s_dataByGroupId.Add(groupId, new List<TDMallShopGiftpackLogin>());
			}
			s_dataByGroupId.get_Item(groupId).Add(value);
		}
		foreach (List<TDMallShopGiftpackLogin> value2 in s_dataByGroupId.Values)
		{
			value2.Sort((TDMallShopGiftpackLogin a, TDMallShopGiftpackLogin b) =>
			{
				int num = a.day.CompareTo(b.day);
				return (num != 0) ? num : a.id.CompareTo(b.id);
			});
		}
		s_initDone = true;
	}

	public static bool IsContainShopKiboSkinId(int groupId, int skinId)
	{
		foreach (TDMallShopGiftpackLogin item in GetDataByGroupId(groupId))
		{
			foreach (RewardData rewardData in RewardUtil.GetRewardDataList(item.reward))
			{
				if (rewardData.itemType == 37 && rewardData.itemId == skinId)
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override TDMallShopGiftpackLogin OnGenData(TDMallShopGiftpackLogin data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "day", 2 },
			{ "reward", 3 },
			{ "showItem", 4 },
			{ "light", 5 },
			{ "bubble", 6 },
			{ "tag", 7 }
		};
	}
}
