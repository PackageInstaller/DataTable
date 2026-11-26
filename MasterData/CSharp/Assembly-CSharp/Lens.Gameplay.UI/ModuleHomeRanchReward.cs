using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleHomeRanchReward : UIModule
{
	protected const string LIST_REWARD = "list_reward";

	protected const string ON_CLICK_REWARD = "onClick_reward";

	protected const string ON_CLICK_ADD_SEED = "onClick_addSeed";

	protected const string GROUP_CHEST = "group_chest";

	protected const string ACTIVE_HARVEST_BAG_BG = "active_harvestBagBg";

	protected const string ACTIVE_REWARD_NUM_BG = "active_rewardNumBg";

	protected const string BTN_GET_REWARD = "btn_getReward";

	protected const string TXT_COLLECT = "txt_collect";

	protected const string TAB_GROUP_REWARD = "tabGroup_reward";

	protected const string TEXT_REWARD_DESC = "text_rewardDesc";

	protected const string TOGGLE_ONE_CLICK = "toggle_oneClick";

	protected const string MODULE_HOME_EXP = "module_homeExp";

	protected const string GO_HOME_EXP = "go_homeExp";

	protected LGridViewBinderModuleWrap<CellHomeRanchReward> m_listReward;

	protected LButtonBinderWrap<UnityAction> m_onClickReward;

	protected LButtonBinderWrap<UnityAction> m_onClickAddSeed;

	protected LTabGroupBinderWrapInt m_groupChest;

	protected GameObjectBinderWrapBool m_activeHarvestBagBg;

	protected GameObjectBinderWrapBool m_activeRewardNumBg;

	protected LButtonBinderWrap<UnityAction> m_btnGetReward;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCollect;

	protected LTabGroupBinderWrapInt m_tabGroupReward;

	protected LTextMeshProUGUIBinderWrap<string> m_textRewardDesc;

	protected LTabGroupBinderWrapInt m_toggleOneClick;

	protected UIBindingBinderWrap<ModuleHomeExpLabel> m_moduleHomeExp;

	protected GameObjectBinderWrapBool m_goHomeExp;

	protected const string GRID_VIEW_GRID_BAG = "grid_view_grid_bag";

	protected LGridView m_gridViewGridBag;

	private List<ulong> m_Pets;

	private List<CommonItem> m_AllItems;

	private List<int> m_AllItemsType;

	private Dictionary<long, CommonItem> m_Rewards;

	private bool m_Preview;

	private uint m_BlockId;

	private bool m_HasReward;

	public Transform GridTransform
	{
		get
		{
			if (!m_gridViewGridBag)
			{
				return null;
			}
			return m_gridViewGridBag.transform;
		}
	}

	public bool HasVisibleCells
	{
		get
		{
			if (m_gridViewGridBag != null)
			{
				return m_gridViewGridBag.usingCells.Count > 0;
			}
			return false;
		}
	}

	public Selectable FirstVisibleCellSelectable
	{
		get
		{
			if (!HasVisibleCells)
			{
				return null;
			}
			return m_gridViewGridBag.usingCells.get_Item(0).GetComponentInChildren<Selectable>(includeInactive: true);
		}
	}

	public event Action onGridRefreshFinish;

	public event Action<CellHomeRanchReward> onCellScaleValid;

	public override void BindComponent()
	{
		base.BindComponent();
		m_gridViewGridBag = bind.GetComponent<LGridView>("grid_view_grid_bag");
		m_listReward = new LGridViewBinderModuleWrap<CellHomeRanchReward>("list_reward", bind, this);
		m_onClickReward = new LButtonBinderWrap<UnityAction>("onClick_reward", bind);
		m_onClickAddSeed = new LButtonBinderWrap<UnityAction>("onClick_addSeed", bind);
		m_groupChest = new LTabGroupBinderWrapInt("group_chest", bind);
		m_activeHarvestBagBg = new GameObjectBinderWrapBool("active_harvestBagBg", bind);
		m_activeRewardNumBg = new GameObjectBinderWrapBool("active_rewardNumBg", bind);
		m_btnGetReward = new LButtonBinderWrap<UnityAction>("btn_getReward", bind);
		m_txtCollect = new LTextMeshProUGUIBinderWrap<string>("txt_collect", bind);
		m_tabGroupReward = new LTabGroupBinderWrapInt("tabGroup_reward", bind);
		m_textRewardDesc = new LTextMeshProUGUIBinderWrap<string>("text_rewardDesc", bind);
		m_toggleOneClick = new LTabGroupBinderWrapInt("toggle_oneClick", bind);
		m_moduleHomeExp = new UIBindingBinderWrap<ModuleHomeExpLabel>("module_homeExp", bind, this);
		m_goHomeExp = new GameObjectBinderWrapBool("go_homeExp", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listReward.Dispose();
		m_moduleHomeExp.Dispose();
	}

	public override void Created()
	{
		m_Rewards = AzurCollectionPool<Dictionary<long, CommonItem>, KeyValuePair<long, CommonItem>>.Get();
		m_listReward.SetOnAddAction(OnListRewardAdded);
		m_listReward.SetOnDeleteAction(OnListRewardDelete);
		m_gridViewGridBag.cellOnRefreshDelegate = OnListRewardRefresh;
		LGridView gridViewGridBag = m_gridViewGridBag;
		gridViewGridBag.refreshCellsFinish = (RefreshCellsFinish)Delegate.Combine(gridViewGridBag.refreshCellsFinish, new RefreshCellsFinish(OnGridRefreshFinish));
		m_btnGetReward.Add = OnClickGetReward;
	}

	private void OnListRewardRefresh(LTableViewCell obj)
	{
		CellHomeRanchReward cellByObject = m_listReward.ModuleTable.GetCellByObject(obj.gameObject);
		OnListRewardAdded(obj.gameObject, cellByObject.m_Index, add: false, cellByObject);
	}

	private void OnClickGetReward()
	{
		HomeStore store = StoreManager.GetStore<HomeStore>();
		store.HomeRanchDataDic.TryGetValue(m_BlockId, out var value);
		HomeUtil.ConfirmIfCurrencyExceed(HomeUtil.CheckCurrencyExceed(value?.storeItems), () =>
		{
			uint oldLevel = store.LevelModule.GetCurHomeLevel();
			uint oldExp = store.LevelModule.GetCurHomeLevelExp();
			store.ReqRanchStoredRewards(m_BlockId, (int errorCode, object data) =>
			{
				if (errorCode == 0)
				{
					m_AllItems = GetExpectedRewardItems(m_BlockId, m_Preview);
					m_HasReward = store.HomeRanchDataDic.get_Item(m_BlockId).storeItems.Count > 0;
					m_listReward.Count = m_AllItems.Count;
					m_tabGroupReward.Value = ((m_AllItems.Count != 0) ? 1 : 3);
					m_toggleOneClick.Value = ((!m_HasReward) ? 1 : 0);
					m_goHomeExp.Value = false;
					HomeUtil.OnHandleShowReapRewardsPanel(oldLevel, oldExp, data, WorldMapBuildType.WmbtRanch);
				}
			});
		});
	}

	public override void OnClose()
	{
		AzurCollectionPool<Dictionary<long, CommonItem>, KeyValuePair<long, CommonItem>>.Release(m_Rewards);
	}

	private void OnListRewardAdded(GameObject go, int idx, bool add, CellHomeRanchReward cell)
	{
		CommonItem commonItem = m_AllItems.get_Item(idx);
		long key = commonItem.itemType + commonItem.itemId;
		cell.RefreshView(idx, (int)commonItem.itemType, (int)commonItem.itemId, m_Rewards.ContainsKey(key) ? m_Rewards.get_Item(key).itemNum : 0u, m_Preview);
		cell.onScaleValid -= OnCellScaleValid;
		cell.onScaleValid += OnCellScaleValid;
	}

	private void OnListRewardDelete(GameObject go, int idx, bool add, CellHomeRanchReward cell)
	{
		cell.onScaleValid -= OnCellScaleValid;
	}

	public void RefreshView(uint blockId, List<ulong> pets, bool preview = false)
	{
		m_BlockId = blockId;
		m_Pets = pets;
		m_Preview = preview;
		List<CommonItem> list = ((m_AllItems != null) ? new List<CommonItem>(m_AllItems) : null);
		m_AllItems = GetExpectedRewardItems(blockId, preview);
		HomeRanchData homeRanchData = StoreManager.GetStore<HomeStore>().HomeRanchDataDic.get_Item(m_BlockId);
		m_HasReward = homeRanchData.storeItems.Count > 0;
		if (list != null && list.Count == m_AllItems.Count)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).itemId != m_AllItems.get_Item(i).itemId || list.get_Item(i).itemNum != m_AllItems.get_Item(i).itemNum)
				{
					m_gridViewGridBag.RefreshItemByIndex(i);
				}
			}
		}
		else
		{
			m_listReward.Count = m_AllItems.Count;
		}
		m_tabGroupReward.Value = ((m_AllItems.Count != 0) ? 1 : 3);
		m_toggleOneClick.Value = ((!m_HasReward) ? 1 : 0);
		m_textRewardDesc.Value = (preview ? TDWordsTable.GetValue("ui_property_title_3") : TDWordsTable.GetValue("ui_property_title_4"));
		if (m_HasReward && homeRanchData.HomeExp > 0)
		{
			m_goHomeExp.Value = true;
			m_moduleHomeExp.Value.SetExp(homeRanchData.HomeExp);
		}
		else
		{
			m_goHomeExp.Value = false;
		}
	}

	public List<CommonItem> GetExpectedRewardItems(uint blockId, bool preview)
	{
		Dictionary<long, CommonItem> dictionary = AzurCollectionPool<Dictionary<long, CommonItem>, KeyValuePair<long, CommonItem>>.Get();
		dictionary.Clear();
		Dictionary<ulong, PetData> petDic = StoreManager.GetStore<PetStore>().petDic;
		foreach (ulong pet in m_Pets)
		{
			if (!petDic.TryGetValue(pet, out var value))
			{
				continue;
			}
			foreach (int farmProduct in TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetData(value.configId).farmProducts)
			{
				TDHomeDrop data = TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetData(farmProduct);
				if (data == null)
				{
					continue;
				}
				foreach (int item in data.itemId)
				{
					if (!HomeUtil.IsHomeLevelExp((uint)data.itemType, (uint)item))
					{
						dictionary.TryAdd((uint)(data.itemType + item), new CommonItem
						{
							itemId = (uint)item,
							itemType = (uint)data.itemType
						});
					}
				}
			}
		}
		m_Rewards.Clear();
		if (!preview)
		{
			foreach (CommonItem storeItem in StoreManager.GetStore<HomeStore>().HomeRanchDataDic.get_Item(blockId).storeItems)
			{
				if (!HomeUtil.IsHomeLevelExp(storeItem.itemType, storeItem.itemId))
				{
					long key = storeItem.itemType + storeItem.itemId;
					if (!m_Rewards.ContainsKey(key))
					{
						m_Rewards.set_Item(key, new CommonItem
						{
							itemId = storeItem.itemId,
							itemType = storeItem.itemType
						});
					}
					m_Rewards.get_Item(key).itemNum += storeItem.itemNum;
					dictionary.TryAdd(key, new CommonItem
					{
						itemId = storeItem.itemId,
						itemType = storeItem.itemType
					});
				}
			}
		}
		List<CommonItem> list = new List<CommonItem>(dictionary.Count);
		foreach (KeyValuePair<long, CommonItem> item2 in dictionary)
		{
			list.Add(item2.Value);
		}
		list.Sort((CommonItem a, CommonItem b) =>
		{
			if (!preview)
			{
				long key2 = a.itemType + a.itemId;
				long key3 = b.itemType + b.itemId;
				int num = (m_Rewards.ContainsKey(key2) ? 1 : 0);
				int num2 = (m_Rewards.ContainsKey(key3) ? 1 : 0);
				if (num != num2)
				{
					return num2 - num;
				}
			}
			TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData((int)a.itemId);
			TDCommonItem data3 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData((int)b.itemId);
			return (data2.rarity != data3.rarity) ? (data3.rarity - data2.rarity) : ((int)(a.itemId - b.itemId));
		});
		AzurCollectionPool<Dictionary<long, CommonItem>, KeyValuePair<long, CommonItem>>.Release(dictionary);
		return list;
	}

	public int GetNumOfRewards()
	{
		return m_listReward.Count;
	}

	private void OnGridRefreshFinish()
	{
		onGridRefreshFinish?.Invoke();
	}

	private void OnCellScaleValid(CellHomeRanchReward cell)
	{
		onCellScaleValid?.Invoke(cell);
	}
}
