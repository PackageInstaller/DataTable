using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.Util;

namespace Azur.Gameplay.Table;

public struct TDAccessoryProduct
{
	private Dictionary<int, bool> m_heroRecommendDict;

	public int rowOffset;

	public List<List<int>> UnlockConditionList => Singleton<TableMgr>.Instance.GetListListInt(unlockConditionVStr);

	public List<RewardData> MaterialRewardList => DataUtil.ParseRewardConfig(material);

	public List<RewardData> LocateCostRewardList => DataUtil.ParseRewardConfig(locateCost);

	public List<RewardData> DropRewardList => DataUtil.ParseDropRewardConfig(dropId);

	public int id => TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetInstance().GetInt(rowOffset, 0);

	public int dungeonOptionId => TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetInstance().GetInt(rowOffset, 1);

	public int difficulty => TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("accessory_product", TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetInstance().GetVString(rowOffset, 3));

	public int dungeonId => TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetInstance().GetInt(rowOffset, 4);

	public string unlockCondition => TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString unlockConditionVStr => TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetInstance().GetVString(rowOffset, 5);

	public int dropId => TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetInstance().GetInt(rowOffset, 6);

	public int time => TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetInstance().GetInt(rowOffset, 7);

	public Dictionary<int, int> technologyExp => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetInstance().GetVString(rowOffset, 8));

	public int numberLimit => TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetInstance().GetInt(rowOffset, 9);

	public int satietyScore => TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetInstance().GetInt(rowOffset, 10);

	public string locateCost => TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetInstance().GetVString(rowOffset, 11).value;

	public VString locateCostVStr => TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetInstance().GetVString(rowOffset, 11);

	public string material => TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetInstance().GetVString(rowOffset, 12).value;

	public VString materialVStr => TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetInstance().GetVString(rowOffset, 12);

	public List<int> materialSelect => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetInstance().GetVString(rowOffset, 13));

	public int group => TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetInstance().GetInt(rowOffset, 14);

	public string[] pic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetInstance().GetVString(rowOffset, 15));

	public bool IsHeroAccessoryRecommend(int heroId)
	{
		if (m_heroRecommendDict != null && m_heroRecommendDict.TryGetValue(heroId, out var value))
		{
			return value;
		}
		if (m_heroRecommendDict == null)
		{
			m_heroRecommendDict = new Dictionary<int, bool>();
		}
		m_heroRecommendDict.Add(heroId, ChecHerokAccessoryRecommend(heroId));
		return m_heroRecommendDict.get_Item(heroId);
	}

	public bool ChecHerokAccessoryRecommend(int heroId)
	{
		if (DropRewardList == null)
		{
			return false;
		}
		foreach (RewardData dropReward in DropRewardList)
		{
			if ((dropReward.itemType == 15 || dropReward.itemType == 33) && TDAccessoryProductTable.CheckHeroAccessoryRecommend(heroId, GetTDAccessory(dropReward).id))
			{
				return true;
			}
		}
		return false;
	}

	public string GetDungeonMaterialIcon()
	{
		string[] array = pic;
		if (array != null && array.Length > 0 && !string.IsNullOrEmpty(pic[0]))
		{
			return pic[0];
		}
		return string.Empty;
	}

	public static TDAccessory GetTDAccessory(RewardData data)
	{
		if (data.itemType == 15)
		{
			return TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(data.itemId);
		}
		if (data.itemType == 33)
		{
			return TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(TDBaseTable<TDAccessoryCustomedTable, TDAccessoryCustomed, int>.GetData(data.itemId).accessoryId);
		}
		return default;
	}

	public bool CheckDropAccessory(int accessoryId)
	{
		if (DropRewardList == null)
		{
			return false;
		}
		foreach (RewardData dropReward in DropRewardList)
		{
			if (GetTDAccessory(dropReward).id == accessoryId)
			{
				return true;
			}
		}
		return false;
	}

	public static bool operator ==(TDAccessoryProduct left, TDAccessoryProduct right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAccessoryProduct left, TDAccessoryProduct right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAccessoryProduct? left, TDAccessoryProduct? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDAccessoryProduct? left, TDAccessoryProduct? right)
	{
		return !(left == right);
	}
}
