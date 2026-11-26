using System.Collections.Generic;
using Lens.Gameplay.UI;
using Protocal.Cs;
using XLua;

namespace Azur.Gameplay.UI;

public class DungeonRewardStore : BaseStore
{
	private List<EntrustRewardData> m_EntrustRewardDatas;

	private List<Lens.Gameplay.UI.CommonItem> m_commonRewardItems;

	private List<Lens.Gameplay.UI.CommonItem> m_extraRewardItems;

	private List<Lens.Gameplay.UI.CommonItem> m_firstRewardItems;

	public List<EntrustRewardData> entrustRewardDatas => m_EntrustRewardDatas;

	public List<Lens.Gameplay.UI.CommonItem> commonRewardItems => m_commonRewardItems;

	public List<Lens.Gameplay.UI.CommonItem> extraRewardItems => m_extraRewardItems;

	public List<Lens.Gameplay.UI.CommonItem> firstRewardItems => m_firstRewardItems;

	public override void Initialize()
	{
		m_EntrustRewardDatas = new List<EntrustRewardData>();
		m_commonRewardItems = new List<Lens.Gameplay.UI.CommonItem>();
		m_extraRewardItems = new List<Lens.Gameplay.UI.CommonItem>();
		m_firstRewardItems = new List<Lens.Gameplay.UI.CommonItem>();
	}

	public override void Clear()
	{
		m_EntrustRewardDatas.Clear();
		m_commonRewardItems.Clear();
		m_extraRewardItems.Clear();
		m_firstRewardItems.Clear();
	}

	public void PrepareDummyValue()
	{
		m_commonRewardItems.Add(new Lens.Gameplay.UI.CommonItem
		{
			itemId = 300000u,
			itemType = 3u,
			itemNum = 10u
		});
		m_commonRewardItems.Add(new Lens.Gameplay.UI.CommonItem
		{
			itemId = 300001u,
			itemType = 3u,
			itemNum = 10u
		});
		EntrustRewardData entrustRewardData = new EntrustRewardData();
		entrustRewardData.star = 1u;
		entrustRewardData.items = new List<Lens.Gameplay.UI.CommonItem>();
		entrustRewardData.items.Add(new Lens.Gameplay.UI.CommonItem
		{
			itemId = 300000u,
			itemType = 3u,
			itemNum = 10u
		});
		entrustRewardData.items.Add(new Lens.Gameplay.UI.CommonItem
		{
			itemId = 300001u,
			itemType = 3u,
			itemNum = 10u
		});
		m_EntrustRewardDatas.Add(entrustRewardData);
	}

	public void HandleReceiveEntrustRewards(OverStarRewardSync overStarRewardSync)
	{
		foreach (OverStarReward data in overStarRewardSync.datas)
		{
			HandleReceiveEntrustReward(data);
		}
	}

	public void HandleReceiveEntrustReward(OverStarReward overStarReward)
	{
		EntrustRewardData entrustRewardData = new EntrustRewardData();
		entrustRewardData.Populate(overStarReward);
		m_EntrustRewardDatas.Add(entrustRewardData);
	}

	public void HandleReceiveReward(Rewards rewards, bool isExtra)
	{
		foreach (Protocal.Cs.CommonItem reward in rewards.rewards)
		{
			Lens.Gameplay.UI.CommonItem commonItem = new Lens.Gameplay.UI.CommonItem();
			commonItem.Populate(reward);
			if (isExtra)
			{
				m_extraRewardItems.Add(commonItem);
			}
			else
			{
				m_commonRewardItems.Add(commonItem);
			}
		}
	}

	public void HandleReceiveRewards(List<Protocal.Cs.CommonItem> commonItems, bool isExtra)
	{
		if (commonItems == null)
		{
			return;
		}
		foreach (Protocal.Cs.CommonItem commonItem2 in commonItems)
		{
			Lens.Gameplay.UI.CommonItem commonItem = new Lens.Gameplay.UI.CommonItem();
			commonItem.Populate(commonItem2);
			if (isExtra)
			{
				m_extraRewardItems.Add(commonItem);
			}
			else
			{
				m_commonRewardItems.Add(commonItem);
			}
		}
	}

	public void HandleReceiveLuaReward(LuaTable luaRewards, bool isExtra)
	{
		for (int i = 1; i <= luaRewards.Length; i++)
		{
			LuaTable luaTable = luaRewards.Get<int, LuaTable>(i);
			if (luaTable != null)
			{
				Lens.Gameplay.UI.CommonItem commonItem = new Lens.Gameplay.UI.CommonItem();
				commonItem.itemId = luaTable.Get<string, uint>("itemid");
				commonItem.itemNum = luaTable.Get<string, uint>("itemnum");
				commonItem.itemType = luaTable.Get<string, uint>("itemtype");
				if (luaTable.ContainsKey("guid"))
				{
					commonItem.guid = luaTable.Get<string, ulong>("guid");
				}
				if (isExtra)
				{
					m_extraRewardItems.Add(commonItem);
				}
				else
				{
					m_commonRewardItems.Add(commonItem);
				}
			}
		}
	}

	public void HandleRepeatEventFirstPassRewards(RepeatEventFirstPassReward firstPassRewards)
	{
		foreach (Protocal.Cs.CommonItem reward in firstPassRewards.rewards.rewards)
		{
			Lens.Gameplay.UI.CommonItem commonItem = new Lens.Gameplay.UI.CommonItem();
			commonItem.Populate(reward);
			m_firstRewardItems.Add(commonItem);
		}
	}
}
