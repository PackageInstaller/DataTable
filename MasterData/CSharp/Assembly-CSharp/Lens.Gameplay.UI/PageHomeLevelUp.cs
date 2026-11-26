using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("PageHomeLevelUp")]
public class PageHomeLevelUp : Page
{
	protected const string BTN_CLOSE = "btnClose";

	protected const string LST_UNLOCK_INFO = "lst_unlockInfo";

	protected const string CELL_LATEST_LEVEL = "cellLatestLevel";

	protected const string LST_REWARD = "lst_reward";

	protected const string MODULE_EXP_BAR = "moduleExpBar";

	protected const string UP_FX = "upFX";

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected LGridViewBinderModuleWrap<CellHomeLevelUnlockInfo> m_lstUnlockInfo;

	protected UIBindingBinderWrap<CellHomeLevel> m_cellLatestLevel;

	protected LTableViewBinderWrapTable m_lstReward;

	protected UIBindingBinderWrap<ModuleLevelExpBar> m_moduleExpBar;

	protected GameObjectBinderWrapBool m_upFX;

	private UnityAction<GameObject, int, bool, CellHarvestItem> m_lst_reward_CellHarvestItem_action;

	private TableComponent<CellHarvestItem> m_lst_rewardCellHarvestItemTable;

	private const string INPUT_AREA_DEFAULT = "Default";

	private const float R3_ICON_OFFSET_FROM_CONTENT_LEFT = -20f;

	private TimerComponent timerComponent;

	private HomeStoreModule_CultivationLevel module;

	private new HomeLevelUpOptions options;

	private List<RewardData> rewards;

	private List<HomeLevelComparedData> lstAttrData = new List<HomeLevelComparedData>();

	private List<CellBasicItemParams> m_rewardItemParams;

	private UIInputActionBinding.InputIconBindConfig m_rewardR3InputIconConfig;

	private TimerComponent m_timer;

	private int _latestLevel;

	private int _oldLevel;

	private bool _unlockAnimation;

	private void AddlstRewardAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellHarvestItem")
		{
			CellHarvestItem cellHarvestItem = m_lst_rewardCellHarvestItemTable.Spawn(go, index);
			if (index == 0 && cellHarvestItem.inputActionBinding != null)
			{
				cellHarvestItem.inputActionBinding.enabled = true;
			}
			m_lst_reward_CellHarvestItem_action?.Invoke(go, index, isAn, cellHarvestItem);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnClose = new LButtonBinderWrap<UnityAction>("btnClose", bind);
		m_lstUnlockInfo = new LGridViewBinderModuleWrap<CellHomeLevelUnlockInfo>("lst_unlockInfo", bind, this);
		m_cellLatestLevel = new UIBindingBinderWrap<CellHomeLevel>("cellLatestLevel", bind, this);
		m_lstReward = new LTableViewBinderWrapTable("lst_reward", bind);
		m_moduleExpBar = new UIBindingBinderWrap<ModuleLevelExpBar>("moduleExpBar", bind, this);
		m_upFX = new GameObjectBinderWrapBool("upFX", bind);
		m_lst_rewardCellHarvestItemTable = AddComponent<TableComponent<CellHarvestItem>>();
		m_lstReward.SetOnAddAction(AddlstRewardAction);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_lstUnlockInfo.Dispose();
		m_cellLatestLevel.Dispose();
		m_moduleExpBar.Dispose();
	}

	public override void Created()
	{
		timerComponent = AddComponent<TimerComponent>();
		module = StoreManager.GetStore<HomeStore>().LevelModule;
		m_lstUnlockInfo.SetOnAddAction(OnAdd_ScrollUnlockInfo);
		m_lst_reward_CellHarvestItem_action = (UnityAction<GameObject, int, bool, CellHarvestItem>)Delegate.Combine(m_lst_reward_CellHarvestItem_action, new UnityAction<GameObject, int, bool, CellHarvestItem>(OnAdd_ScrollRewardItem));
		LTableView value = m_lstReward.Value;
		value.refreshCellsFinish = (RefreshCellsFinish)Delegate.Combine(value.refreshCellsFinish, new RefreshCellsFinish(RefreshRewardR3InputIcon));
		m_timer = AddComponent<TimerComponent>();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		GameAudioManager.PlaySound("Play_SFX_System_UI_MyHome_LevelUp");
		if (options == null)
		{
			UIManager.Close(name);
			return;
		}
		_oldLevel = (int)options.OldLevel;
		_latestLevel = (int)options.LatestLevel;
		m_cellLatestLevel.Value.SetDataByLevel((int)options.OldLevel);
		TDHomeLevel data = TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetData(_latestLevel);
		if (_latestLevel != TDHomeLevelTable.MaxLevel)
		{
			m_moduleExpBar.Value.SetBasicData(data.exp, 0);
		}
		module.IsLevelChanged = false;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_timer.AddTimerOnce((float dt) =>
		{
			m_btnClose.Add = CloseSelf;
		}, 2.5f);
		UpdateDetail((int)options.OldLevel, (int)options.LatestLevel);
	}

	public override void OnHide()
	{
		base.OnHide();
		m_upFX.Value = false;
	}

	public override void OnClose()
	{
		m_lst_reward_CellHarvestItem_action = null;
		LTableView value = m_lstReward.Value;
		value.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(value.refreshCellsFinish, new RefreshCellsFinish(RefreshRewardR3InputIcon));
		ClearRewardR3InputIcon();
		options = null;
		timerComponent?.ClearTimer();
		timerComponent = null;
		rewards?.Clear();
		rewards = null;
		m_timer.ClearTimer();
		List<CellBasicItemParams> rewardItemParams = m_rewardItemParams;
		if (rewardItemParams != null && rewardItemParams.Count > 0)
		{
			for (int i = 0; i < m_rewardItemParams.Count; i++)
			{
				ClassManager.Free(m_rewardItemParams.get_Item(i));
			}
			m_rewardItemParams.Clear();
			m_rewardItemParams = null;
		}
		base.OnClose();
		module.OnHomeLevelUpPageClosed();
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		this.options = options as HomeLevelUpOptions;
	}

	private void CloseSelf()
	{
		UIManager.Close("PageHomeLevelUp");
	}

	private void OnAdd_ScrollUnlockInfo(GameObject cell, int index, bool b, CellHomeLevelUnlockInfo item)
	{
		if (lstAttrData.Count <= index)
		{
			item.SetData(null, _unlockAnimation);
		}
		else
		{
			item.SetData(lstAttrData.get_Item(index), _unlockAnimation);
		}
	}

	private void OnAdd_ScrollRewardItem(GameObject cell, int index, bool isStart, CellHarvestItem item)
	{
		if (index >= 0 && !(index >= m_rewardItemParams?.Count))
		{
			CellBasicItemParams param = m_rewardItemParams.get_Item(index);
			if (_unlockAnimation)
			{
				item.SetShow(show: false);
				item.DelaySetDataContent(param, index, _unlockAnimation, 0.066f * (float)index);
			}
			else
			{
				item.SetDataContent(param, index, _unlockAnimation);
			}
		}
	}

	private void RefreshRewardR3InputIcon()
	{
		UIInputActionBinding.BindAreaConfig bindAreaConfig = inputActionBinding?.FindAreaByName("Default");
		RectTransform rectTransform = m_lstReward.Value.transform as RectTransform;
		RectTransform content = m_lstReward.Value.content;
		if (bindAreaConfig != null && !(rectTransform == null) && !(content == null))
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(content);
			float x = (0f - content.sizeDelta.x) * 0.5f + -20f;
			ClearRewardR3InputIcon(bindAreaConfig, reinitializeOtherIcons: false);
			m_rewardR3InputIconConfig = new UIInputActionBinding.InputIconBindConfig
			{
				iconInputType = EIconInputType.Key,
				inputKeyTypeName = "EGamepadUI_R3",
				anchorType = EAnchorType.Left,
				bindObject = rectTransform.gameObject,
				offset = new Vector3(x, 0f),
				scale = 1f
			};
			UIInputActionBinding.InputIconBindConfig[] array = bindAreaConfig.inputIconBindConfigs ?? Array.Empty<UIInputActionBinding.InputIconBindConfig>();
			UIInputActionBinding.InputIconBindConfig[] array2 = new UIInputActionBinding.InputIconBindConfig[array.Length + 1];
			Array.Copy(array, array2, array.Length);
			array2[array.Length] = m_rewardR3InputIconConfig;
			bindAreaConfig.inputIconBindConfigs = array2;
			bindAreaConfig.InitIconBindConfigs();
		}
	}

	private void ClearRewardR3InputIcon()
	{
		ClearRewardR3InputIcon(inputActionBinding?.FindAreaByName("Default"), reinitializeOtherIcons: true);
	}

	private void ClearRewardR3InputIcon(UIInputActionBinding.BindAreaConfig area, bool reinitializeOtherIcons)
	{
		if (area == null || m_rewardR3InputIconConfig == null)
		{
			return;
		}
		area.ClearIconBindConfigs();
		UIInputActionBinding.InputIconBindConfig[] array = area.inputIconBindConfigs ?? Array.Empty<UIInputActionBinding.InputIconBindConfig>();
		int num = Array.IndexOf(array, m_rewardR3InputIconConfig);
		if (num >= 0)
		{
			UIInputActionBinding.InputIconBindConfig[] array2 = new UIInputActionBinding.InputIconBindConfig[array.Length - 1];
			if (num > 0)
			{
				Array.Copy(array, 0, array2, 0, num);
			}
			if (num < array.Length - 1)
			{
				Array.Copy(array, num + 1, array2, num, array.Length - num - 1);
			}
			area.inputIconBindConfigs = array2;
		}
		m_rewardR3InputIconConfig = null;
		if (reinitializeOtherIcons)
		{
			area.InitIconBindConfigs();
		}
	}

	private void UpdateDetail(int oldLevel, int latestLevel)
	{
		_latestLevel = latestLevel;
		_oldLevel = oldLevel;
		int latestExp = (int)options.LatestExp;
		m_timer.RemoveTimer("LevelUp");
		m_timer.AddTimerOnce("LevelUp", (float dt) =>
		{
			m_cellLatestLevel.Value.SetDataByLevel(latestLevel);
		}, 0.833f);
		m_timer.RemoveTimer("UnlockLevelInfo");
		m_timer.AddTimerOnce("UnlockLevelInfo", (float dt) =>
		{
			lstAttrData.Clear();
			lstAttrData.AddRange(HomeLevelUtil.CalculateScrollRendererCount(oldLevel, latestLevel));
			m_lstUnlockInfo.Count = Mathf.Max(lstAttrData.Count, 1);
		}, 1.333f);
		TDHomeLevel data = TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetData(_latestLevel);
		if (_latestLevel == TDHomeLevelTable.MaxLevel)
		{
			m_moduleExpBar.Value.SetMax();
		}
		else
		{
			m_moduleExpBar.Value.SetBasicData(data.exp, 0);
		}
		m_timer.RemoveTimer("pageHomeLevelUpReward");
		m_timer.AddTimerOnce("pageHomeLevelUpReward", (float dt) =>
		{
			if (_latestLevel < TDHomeLevelTable.MaxLevel)
			{
				m_moduleExpBar.Value.SetDataHideDeltaExp(data.exp, latestExp, latestExp);
			}
			else
			{
				m_moduleExpBar.Value.SetMax();
			}
			CalculateAllReward();
			List<CellBasicItemParams> rewardItemParams = m_rewardItemParams;
			if (rewardItemParams != null && rewardItemParams.Count > 0)
			{
				for (int i = 0; i < m_rewardItemParams.Count; i++)
				{
					ClassManager.Free(m_rewardItemParams.get_Item(i));
				}
				m_rewardItemParams.Clear();
			}
			int num = rewards?.Count ?? 0;
			if (m_rewardItemParams == null)
			{
				m_rewardItemParams = new List<CellBasicItemParams>(num);
			}
			for (int j = 0; j < num; j++)
			{
				RewardData rewardData = rewards.get_Item(j);
				CellBasicItemParams cellBasicItemParams = ClassManager.Get<CellBasicItemParams>();
				cellBasicItemParams.OnReset();
				cellBasicItemParams.itemType = rewardData.itemType;
				cellBasicItemParams.itemId = rewardData.itemId;
				cellBasicItemParams.itemNum = rewardData.itemNum;
				cellBasicItemParams.noReddot = true;
				cellBasicItemParams.noTip = false;
				m_rewardItemParams.Add(cellBasicItemParams);
			}
			m_lstReward.Count = num;
		}, 1.566f);
		_unlockAnimation = true;
		m_timer.RemoveTimer("pageHomeLevelUpUnlock");
		m_timer.AddTimerOnce("pageHomeLevelUpUnlock", (float dt) =>
		{
			_unlockAnimation = false;
		}, 2.5f);
	}

	private void CalculateAllReward()
	{
		rewards?.Clear();
		for (int i = _oldLevel + 1; i <= _latestLevel; i++)
		{
			List<RewardData> l = DataUtil.ParseRewardConfig(TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetData(i).level_reward);
			if (rewards == null)
			{
				rewards = l;
			}
			else
			{
				rewards = DataUtil.MergeRewardData(rewards, l);
			}
		}
		rewards.Sort((RewardData a, RewardData b) =>
		{
			ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(a.itemType, a.itemId);
			ItemManager.ItemConfigData itemConfig2 = AzurWorld.ItemMgr.getItemConfig(b.itemType, b.itemId);
			if (itemConfig == null || itemConfig2 == null)
			{
				return 0;
			}
			return (itemConfig.quality == itemConfig2.quality) ? (itemConfig.itemID - itemConfig2.itemID) : (itemConfig2.quality - itemConfig.quality);
		});
	}
}
