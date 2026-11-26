using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.BattlePass;
using Lens.Gameplay.UI.Shop;
using Protocal.Cs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageBattlePassMain")]
public class PageBattlePassMain : Page, ICheckable, IEscSystem, IUISystem
{
	protected const string CUR_SELECTED_TAB_ITEM_ID = "curSelectedTabItemId";

	protected const string ON_SELECT_TAB_ID = "onSelectTabId";

	protected const string ON_SELECTED_SOUL_ESSENCE_TAB_ID = "onSelectedSoulEssenceTabId";

	protected const string ON_SELECT_SOUL_ESSENCE_TAB_ID = "onSelectSoulEssenceTabId";

	protected const string NORMAL_BG1 = "normalBg1";

	protected const string TXT_CUR_SOUL_ESSENCE_NAME_DARK = "txtCurSoulEssenceNameDark";

	protected const string TXT_CUR_SOUL_ESSENCE_NAME_LIGHT = "txtCurSoulEssenceNameLight";

	protected const string ACTIVE_PREVIEW_DARK_THEME = "activePreviewDarkTheme";

	protected const string ACTIVE_PREVIEW_LIGHT_THEME = "activePreviewLightTheme";

	protected const string ON_CLICK_SOUL_ESSENCE_PREVIEW = "onClickSoulEssencePreview";

	protected const string ULTRA_WIDE_BG1 = "ultraWideBg1";

	protected const string ACTIVE_NORMAL_BG = "activeNormalBg";

	protected const string ACTIVE_ULTRA_WIDE_BG = "activeUltraWideBg";

	protected const string NORMAL_BG2 = "normalBg2";

	protected const string ULTRA_WIDE_BG2 = "ultraWideBg2";

	protected const string TXT_SIGN_DARK = "txtSignDark";

	protected const string TXT_SIGN_LIGHT = "txtSignLight";

	protected LTabGroupBinderWrapInt m_curSelectedTabItemId;

	protected LTabGroupBinderWrap<UnityAction<int>> m_onSelectTabId;

	protected LTabGroupBinderWrapInt m_onSelectedSoulEssenceTabId;

	protected LTabGroupBinderWrap<UnityAction<int>> m_onSelectSoulEssenceTabId;

	protected LImageBinderWrap<string> m_normalBg1;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurSoulEssenceNameDark;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurSoulEssenceNameLight;

	protected GameObjectBinderWrapBool m_activePreviewDarkTheme;

	protected GameObjectBinderWrapBool m_activePreviewLightTheme;

	protected LButtonBinderWrap<UnityAction> m_onClickSoulEssencePreview;

	protected LImageBinderWrap<string> m_ultraWideBg1;

	protected GameObjectBinderWrapBool m_activeNormalBg;

	protected GameObjectBinderWrapBool m_activeUltraWideBg;

	protected LImageBinderWrap<string> m_normalBg2;

	protected LImageBinderWrap<string> m_ultraWideBg2;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSignDark;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSignLight;

	protected const string SOUL_LIGHT_THEME_ANIM = "soulLightThemeAnim";

	protected const string SOUL_DARK_THEME_ANIM = "soulDarkThemeAnim";

	protected const string ULTRA_WIDE_BG_ANIM = "ultraWideBgAnim";

	protected const string NORMAL_BG_ANIM = "normalBgAnim";

	protected const string LIST_SOUL_ESSENCE_TAB_GROUP = "listSoulEssenceTabGroup";

	protected const string RECT_MODULE_BATTLE_PASS_TIME = "rectModuleBattlePassTime";

	protected const string RECT_MODULE_BATTLE_PASS_LEVEL = "rectModuleBattlePassLevel";

	protected const string LIST_BOTTOM_TAB_GROUP = "listBottomTabGroup";

	protected const string REWARD_MODULE = "rewardModule";

	protected const string TASK_MODULE = "taskModule";

	protected const string PREVIEW_MODULE = "previewModule";

	protected Animation m_soulLightThemeAnim;

	protected Animation m_soulDarkThemeAnim;

	protected Animation m_ultraWideBgAnim;

	protected Animation m_normalBgAnim;

	protected LList m_listSoulEssenceTabGroup;

	protected RectTransform m_rectModuleBattlePassTime;

	protected RectTransform m_rectModuleBattlePassLevel;

	protected LList m_listBottomTabGroup;

	protected LDynamicModule m_rewardModule;

	protected LDynamicModule m_taskModule;

	protected LDynamicModule m_previewModule;

	private const string MODULE_KEY_REWARD = "ModuleReward";

	private const string MODULE_KEY_TASK = "ModuleTask";

	private const string MODULE_KEY_PREVIEW = "ModulePreview";

	private ModuleBattlePassLevel m_moduleLevelInfo;

	private ModuleBattlePassTime m_moduleTimeInfo;

	private ModuleBattlePassReward m_moduleReward;

	private ModuleBattlePassTask m_moduleTask;

	private TableComponent<CellBattlePassMainBottomTab> m_TableBottomTabGroup;

	private TableComponent<CellBattlePassBgSoulEssenceTab> m_tableSoulEssenceTab;

	private bool bDelayUpdateRewardPos;

	private bool bDelayShowGetSoulEssence;

	private bool bDelayShowBuyPremiumProRewards;

	private Rewards cacheRewards;

	private List<int> moduleTypeList = new List<int> { 1, 2 };

	private List<int> cacheSoulEssenceIdList;

	private TimerComponent timerComp;

	private int timeTipTimerId;

	private bool bIsFirstShow = true;

	private int m_curTabId;

	private int m_curSoulEssenceIndex = -1;

	private float cacheAutoChangeTimer;

	private float changeTime = 3f;

	private BattlePassStore store => StoreManager.GetStore<BattlePassStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_soulLightThemeAnim = bind.GetComponent<Animation>("soulLightThemeAnim");
		m_soulDarkThemeAnim = bind.GetComponent<Animation>("soulDarkThemeAnim");
		m_ultraWideBgAnim = bind.GetComponent<Animation>("ultraWideBgAnim");
		m_normalBgAnim = bind.GetComponent<Animation>("normalBgAnim");
		m_listSoulEssenceTabGroup = bind.GetComponent<LList>("listSoulEssenceTabGroup");
		m_rectModuleBattlePassTime = bind.GetComponent<RectTransform>("rectModuleBattlePassTime");
		m_rectModuleBattlePassLevel = bind.GetComponent<RectTransform>("rectModuleBattlePassLevel");
		m_listBottomTabGroup = bind.GetComponent<LList>("listBottomTabGroup");
		m_rewardModule = bind.GetComponent<LDynamicModule>("rewardModule");
		m_taskModule = bind.GetComponent<LDynamicModule>("taskModule");
		m_previewModule = bind.GetComponent<LDynamicModule>("previewModule");
		m_curSelectedTabItemId = new LTabGroupBinderWrapInt("curSelectedTabItemId", bind);
		m_onSelectTabId = new LTabGroupBinderWrap<UnityAction<int>>("onSelectTabId", bind);
		m_onSelectedSoulEssenceTabId = new LTabGroupBinderWrapInt("onSelectedSoulEssenceTabId", bind);
		m_onSelectSoulEssenceTabId = new LTabGroupBinderWrap<UnityAction<int>>("onSelectSoulEssenceTabId", bind);
		m_normalBg1 = new LImageBinderWrap<string>("normalBg1", bind);
		m_txtCurSoulEssenceNameDark = new LTextMeshProUGUIBinderWrap<string>("txtCurSoulEssenceNameDark", bind);
		m_txtCurSoulEssenceNameLight = new LTextMeshProUGUIBinderWrap<string>("txtCurSoulEssenceNameLight", bind);
		m_activePreviewDarkTheme = new GameObjectBinderWrapBool("activePreviewDarkTheme", bind);
		m_activePreviewLightTheme = new GameObjectBinderWrapBool("activePreviewLightTheme", bind);
		m_onClickSoulEssencePreview = new LButtonBinderWrap<UnityAction>("onClickSoulEssencePreview", bind);
		m_ultraWideBg1 = new LImageBinderWrap<string>("ultraWideBg1", bind);
		m_activeNormalBg = new GameObjectBinderWrapBool("activeNormalBg", bind);
		m_activeUltraWideBg = new GameObjectBinderWrapBool("activeUltraWideBg", bind);
		m_normalBg2 = new LImageBinderWrap<string>("normalBg2", bind);
		m_ultraWideBg2 = new LImageBinderWrap<string>("ultraWideBg2", bind);
		m_txtSignDark = new LTextMeshProUGUIBinderWrap<string>("txtSignDark", bind);
		m_txtSignLight = new LTextMeshProUGUIBinderWrap<string>("txtSignLight", bind);
	}

	public override void Created()
	{
		m_moduleLevelInfo = AddModule<ModuleBattlePassLevel, GameObject>(this, m_rectModuleBattlePassLevel.gameObject);
		m_moduleTimeInfo = AddModule<ModuleBattlePassTime, GameObject>(this, m_rectModuleBattlePassTime.gameObject);
		m_rewardModule.AddToggleModuleDef("ModuleReward", "UI/Pages/BattlePass/Modules/moduleBattlePassReward");
		m_taskModule.AddToggleModuleDef("ModuleTask", "UI/Pages/BattlePass/Modules/moduleBattlePassTask");
		m_previewModule.AddToggleModuleDef("ModulePreview", "UI/Pages/BattlePass/Modules/moduleBattlePassPreview");
		m_TableBottomTabGroup = AddComponent<TableComponent<CellBattlePassMainBottomTab>>();
		LList listBottomTabGroup = m_listBottomTabGroup;
		listBottomTabGroup.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listBottomTabGroup.onAddHandler, new Action<GameObject, int, bool>(OnList_AddBottomTabGroup));
		m_tableSoulEssenceTab = AddComponent<TableComponent<CellBattlePassBgSoulEssenceTab>>();
		LList listSoulEssenceTabGroup = m_listSoulEssenceTabGroup;
		listSoulEssenceTabGroup.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listSoulEssenceTabGroup.onAddHandler, new Action<GameObject, int, bool>(OnList_AddSoulEssenceTab));
		m_onSelectTabId.Add = OnSelectTab;
		m_onSelectSoulEssenceTabId.Add = OnSelectSoulEssenceTab;
		m_onClickSoulEssencePreview.Add = OnClickSoulEssencePreview;
		timerComp = AddComponent<TimerComponent>();
		changeTime = TDMallGameTable.GetData("BATTLEPASS_AUTO_TIME_1").intVal;
		m_txtSignDark.Value = TDWordsTable.GetValue("ui_battlepass_soulessence_sign");
		m_txtSignLight.Value = TDWordsTable.GetValue("ui_battlepass_soulessence_sign");
	}

	public bool Check(UIOptions options)
	{
		if (AzurWorld.DungeonMgr.CheckIsDungeonScene())
		{
			return false;
		}
		if (BattleManager.IsInBossBattle())
		{
			return false;
		}
		if (!BattlePassStore.CheckShowBattlePass())
		{
			return false;
		}
		if (store.CheckPlayFirstInAnim())
		{
			UIManager.Open("pageBattlePassOpenBanner");
			return false;
		}
		return true;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		BattlePassMainOptions battlePassMainOptions = ((options != null && options is BattlePassMainOptions) ? (options as BattlePassMainOptions) : null);
		RefreshBottomTabGroupList(moduleTypeList.Count);
		cacheSoulEssenceIdList = store.GetSoulEssenceIdList();
		RefreshSoulEssenceTabList(cacheSoulEssenceIdList.Count);
		int defaultSelectTabId = GetDefaultSelectTabId();
		m_curSelectedTabItemId.Value = defaultSelectTabId;
		int randomSoulEssenceIndex = GetRandomSoulEssenceIndex();
		if (randomSoulEssenceIndex != -1)
		{
			m_onSelectedSoulEssenceTabId.Value = randomSoulEssenceIndex;
		}
		if (battlePassMainOptions != null && battlePassMainOptions.jumpFromPlayAnim)
		{
			UIManager.CloseCutin();
		}
		else
		{
			StoreManager.GetStore<ShopStore>().EnterPassportStaticPoint();
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterEvents();
		timerComp.AddTimer("AutoSwitchSoulEssenceBg", OnAutoSwitchSoulEssenceBgTimer, 1f);
		if (store.CheckShowShorttermTip())
		{
			if (timeTipTimerId != 0)
			{
				TimerMgr.instance.Stop(timeTipTimerId);
			}
			timeTipTimerId = TimerMgr.instance.Once((float delta) =>
			{
				timeTipTimerId = 0;
				UIManager.Open("pageBattlePassTimeTip");
			}, 0.33f);
		}
		bIsFirstShow = true;
	}

	public override void OnShow()
	{
		base.OnShow();
		if (!bIsFirstShow)
		{
			if (m_curTabId != 0)
			{
				RefreshCurModule(m_curTabId);
			}
			OnSelectSoulEssenceTab(m_curSoulEssenceIndex);
		}
		bIsFirstShow = false;
	}

	public override void OnHide()
	{
		base.OnHide();
	}

	public override void OnClose()
	{
		if (timeTipTimerId != 0)
		{
			TimerMgr.instance.Stop(timeTipTimerId);
			timeTipTimerId = 0;
		}
		bDelayUpdateRewardPos = false;
		bDelayShowGetSoulEssence = false;
		bDelayShowBuyPremiumProRewards = false;
		cacheRewards = null;
		cacheAutoChangeTimer = 0f;
		timerComp.ClearTimer();
		UnRegisterEvents();
		base.OnClose();
	}

	public void OnEsc()
	{
		UIManager.Close(name);
	}

	private void RegisterEvents()
	{
		EventAdapter<EBattlePassStoreEvent>.instance.Listen(EBattlePassStoreEvent.FullInfoSync, OnFullInfoSync);
		EventAdapter<EBattlePassStoreEvent>.instance.Listen(EBattlePassStoreEvent.BattlePassClose, OnBattlePassClose);
		EventAdapter<EBattlePassStoreEvent>.instance.Listen(EBattlePassStoreEvent.LevelUpdate, OnLevelUpdate);
		EventAdapter<EBattlePassStoreEvent>.instance.Listen(EBattlePassStoreEvent.RewardsGainStateUpdate, OnRewardsGainStateUpdate);
		EventAdapter<EBattlePassStoreEvent>.instance.Listen(EBattlePassStoreEvent.SoulEssenceRewardGained, OnSoulEssenceRewardGained);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageClosed);
	}

	private void UnRegisterEvents()
	{
		EventAdapter<EBattlePassStoreEvent>.instance.Cancel(EBattlePassStoreEvent.FullInfoSync, OnFullInfoSync);
		EventAdapter<EBattlePassStoreEvent>.instance.Cancel(EBattlePassStoreEvent.BattlePassClose, OnBattlePassClose);
		EventAdapter<EBattlePassStoreEvent>.instance.Cancel(EBattlePassStoreEvent.LevelUpdate, OnLevelUpdate);
		EventAdapter<EBattlePassStoreEvent>.instance.Cancel(EBattlePassStoreEvent.RewardsGainStateUpdate, OnRewardsGainStateUpdate);
		EventAdapter<EBattlePassStoreEvent>.instance.Cancel(EBattlePassStoreEvent.SoulEssenceRewardGained, OnSoulEssenceRewardGained);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
	}

	private void OnSelectTab(int tabID)
	{
		m_curTabId = tabID;
		RefreshCurModule(tabID);
	}

	private void RefreshCurModule(int tabId)
	{
		bool flag = tabId == 1;
		if (flag)
		{
			ShowModule(BattlePassModuleType.rewardModule);
		}
		else
		{
			HideModule(BattlePassModuleType.rewardModule);
		}
		bool flag2 = tabId == 2;
		if (flag2)
		{
			ShowModule(BattlePassModuleType.taskModule);
		}
		else
		{
			HideModule(BattlePassModuleType.taskModule);
		}
		if (tabId == 3)
		{
			ShowModule(BattlePassModuleType.previewModule);
		}
		else
		{
			HideModule(BattlePassModuleType.previewModule);
		}
		bool active = flag | flag2;
		bool active2 = flag | flag2;
		m_rectModuleBattlePassLevel.gameObject.SetActive(active);
		m_rectModuleBattlePassTime.gameObject.SetActive(active2);
		RefreshModuleBottomShortcut(flag, flag2);
	}

	private void ShowModule(BattlePassModuleType type)
	{
		switch (type)
		{
		case BattlePassModuleType.rewardModule:
			m_rewardModule.SetCurrentModuleByKey(this, "ModuleReward", ELPrefabLoadType.ForceSync, (ModuleBattlePassReward module) =>
			{
				m_moduleReward = module;
				m_moduleReward.RefreshView();
			});
			break;
		case BattlePassModuleType.taskModule:
			m_taskModule.SetCurrentModuleByKey(this, "ModuleTask", ELPrefabLoadType.ForceSync, (ModuleBattlePassTask module) =>
			{
				m_moduleTask = module;
				m_moduleTask.RefreshView();
			});
			break;
		}
	}

	private void HideModule(BattlePassModuleType type)
	{
		switch (type)
		{
		case BattlePassModuleType.rewardModule:
			m_rewardModule.SetCurrentModule(null);
			break;
		case BattlePassModuleType.taskModule:
			m_taskModule.SetCurrentModule(null);
			break;
		case BattlePassModuleType.previewModule:
			m_previewModule.SetCurrentModule(null);
			break;
		}
	}

	private int GetDefaultSelectTabId()
	{
		BattlePassModuleType battlePassModuleType = BattlePassModuleType.rewardModule;
		string taskRootRedDotName = store.GetTaskRootRedDotName();
		bool redDotState = AzurWorld.RedDotMgr.GetRedDotState(taskRootRedDotName);
		if (redDotState)
		{
			battlePassModuleType = BattlePassModuleType.taskModule;
		}
		if (!redDotState)
		{
			string previewRootRedDotName = store.GetPreviewRootRedDotName();
			if (AzurWorld.RedDotMgr.GetRedDotState(previewRootRedDotName))
			{
				battlePassModuleType = BattlePassModuleType.previewModule;
			}
		}
		if (battlePassModuleType != BattlePassModuleType.rewardModule)
		{
			string rewardRootRedDotName = store.GetRewardRootRedDotName();
			if (AzurWorld.RedDotMgr.GetRedDotState(rewardRootRedDotName))
			{
				battlePassModuleType = BattlePassModuleType.rewardModule;
			}
		}
		return (int)battlePassModuleType;
	}

	private void OnBattlePassClose(EBattlePassStoreEvent id, VarList args)
	{
		UIManager.BackToRoot();
	}

	private void OnFullInfoSync(EBattlePassStoreEvent id, VarList args)
	{
		if (BattlePassStore.CheckShowBattlePass())
		{
			RefreshCurModule(m_curTabId);
		}
	}

	private void OnLevelUpdate(EBattlePassStoreEvent id, VarList args)
	{
		if (args != null)
		{
			int num = args.GetInt(0);
			int num2 = args.GetInt(1);
			if (num2 > num)
			{
				BattlePassLevelUpOptions battlePassLevelUpOptions = ClassManager.Get<BattlePassLevelUpOptions>();
				battlePassLevelUpOptions.oldLevel = num;
				battlePassLevelUpOptions.newLevel = num2;
				UIManager.Open("pageBattlePassLevelUp", battlePassLevelUpOptions);
			}
		}
	}

	private void OnSoulEssenceRewardGained(EBattlePassStoreEvent id, VarList args)
	{
		bDelayShowGetSoulEssence = true;
	}

	private void OnRewardsGainStateUpdate(EBattlePassStoreEvent id, VarList args)
	{
		if (bDelayUpdateRewardPos)
		{
			if (m_curTabId == 1 && m_moduleReward != null)
			{
				m_moduleReward.RefreshDefaultPos();
			}
			bDelayUpdateRewardPos = false;
		}
	}

	public void OnGetAllRewards()
	{
		bDelayUpdateRewardPos = true;
	}

	private void OnPageClosed(EUIStatus id, VarList args)
	{
		if (bDelayShowGetSoulEssence && args.GetString(0) == "pageReward")
		{
			bDelayShowGetSoulEssence = false;
			OpenSoulEssenceSelectPage();
		}
		if (bDelayShowBuyPremiumProRewards && args.GetString(0) == "pageBattlePassLevelUp")
		{
			if (cacheRewards != null)
			{
				store.CommonShowRewards(cacheRewards);
				cacheRewards = null;
			}
			bDelayShowBuyPremiumProRewards = false;
		}
	}

	private void OnList_AddBottomTabGroup(GameObject go, int index, bool isAnim)
	{
		CellBattlePassMainBottomTab cellBattlePassMainBottomTab = m_TableBottomTabGroup.Spawn(go, index);
		m_listBottomTabGroup.SetTableComponent(bAdd: true, index, cellBattlePassMainBottomTab);
		int tabId = moduleTypeList.get_Item(index);
		cellBattlePassMainBottomTab.InitData(tabId);
	}

	private void RefreshBottomTabGroupList(int count)
	{
		m_listBottomTabGroup.totalCount = count;
		m_listBottomTabGroup.ReloadData();
	}

	private void RefreshSoulEssenceTabList(int count)
	{
		m_listSoulEssenceTabGroup.totalCount = count;
		m_listSoulEssenceTabGroup.ReloadData();
	}

	private void OnList_AddSoulEssenceTab(GameObject go, int index, bool isAnim)
	{
		CellBattlePassBgSoulEssenceTab cellBattlePassBgSoulEssenceTab = m_tableSoulEssenceTab.Spawn(go, index);
		m_listSoulEssenceTabGroup.SetTableComponent(bAdd: true, index, cellBattlePassBgSoulEssenceTab);
		if (cacheSoulEssenceIdList != null)
		{
			int soulEssenceId = cacheSoulEssenceIdList.get_Item(index);
			cellBattlePassBgSoulEssenceTab.InitData(index, soulEssenceId);
		}
	}

	private void OnSelectSoulEssenceTab(int index)
	{
		cacheAutoChangeTimer = 0f;
		int curSoulEssenceIndex = m_curSoulEssenceIndex;
		m_curSoulEssenceIndex = index;
		UpdateCurSoulEssenceBg(curSoulEssenceIndex, index);
		RefreshSoulEssencePreview();
	}

	private void UpdateCurSoulEssenceBg(int oldIndex, int newIndex)
	{
		int num = cacheSoulEssenceIdList.get_Item(newIndex);
		int resIdBySoulEssenceId = BattlePassStore.GetResIdBySoulEssenceId(num);
		if (resIdBySoulEssenceId == 0)
		{
			return;
		}
		int resIdBySoulEssenceId2 = BattlePassStore.GetResIdBySoulEssenceId((oldIndex == -1) ? num : cacheSoulEssenceIdList.get_Item(oldIndex));
		TDBattlePassResource data = TDBaseTable<TDBattlePassResourceTable, TDBattlePassResource, int>.GetData(resIdBySoulEssenceId);
		TDBattlePassResource data2 = TDBaseTable<TDBattlePassResourceTable, TDBattlePassResource, int>.GetData(resIdBySoulEssenceId2);
		bool flag = false;
		LImageBinderWrap<string> lImageBinderWrap = (flag ? m_ultraWideBg1 : m_normalBg1);
		LImageBinderWrap<string> lImageBinderWrap2 = (flag ? m_ultraWideBg2 : m_normalBg2);
		Animation animation = (flag ? m_ultraWideBgAnim : m_normalBgAnim);
		bool flag2 = data.isdark == 1;
		m_moduleLevelInfo.RefreshTheme(refresh: true, flag2);
		int index = (flag ? 1 : 0);
		string valueOrDefault = data.backgroundPic.GetValueOrDefault(index);
		string valueOrDefault2 = data2.backgroundPic.GetValueOrDefault(index);
		lImageBinderWrap.Value = valueOrDefault2;
		lImageBinderWrap2.Value = valueOrDefault;
		animation.Stop();
		if (oldIndex != -1)
		{
			animation.Play("anim_battlepass_main_bg_change");
			if (oldIndex == newIndex)
			{
				animation.get_Item("anim_battlepass_main_bg_change").normalizedTime = 1f;
				animation.Sample();
			}
		}
		m_activeNormalBg.Value = !flag;
		m_activeUltraWideBg.Value = flag;
		TDSoulessence data3 = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(num);
		m_txtCurSoulEssenceNameDark.Value = data3.name.value;
		m_txtCurSoulEssenceNameLight.Value = data3.name.value;
		m_activePreviewDarkTheme.Value = flag2;
		m_activePreviewLightTheme.Value = !flag2;
		Animation animation2 = (flag2 ? m_soulDarkThemeAnim : m_soulLightThemeAnim);
		animation2.Stop();
		animation2.Play("anim_battlepass_soulinfo_in");
		if (oldIndex == newIndex)
		{
			animation2.get_Item("anim_battlepass_soulinfo_in").normalizedTime = 1f;
			animation2.Sample();
		}
	}

	private int GetRandomSoulEssenceIndex()
	{
		if (cacheSoulEssenceIdList == null || cacheSoulEssenceIdList.Count == 0)
		{
			return -1;
		}
		return Unity.Mathematics.Random.CreateFromIndex((uint)math.floor(TimeUtility.NowServer)).NextInt(0, cacheSoulEssenceIdList.Count);
	}

	private void AutoSwitchSoulEssenceBg()
	{
		if (m_curTabId != 3 && m_curSoulEssenceIndex != -1 && cacheSoulEssenceIdList != null)
		{
			int value = (m_curSoulEssenceIndex + 1) % cacheSoulEssenceIdList.Count;
			m_onSelectedSoulEssenceTabId.Value = value;
		}
	}

	private void OnAutoSwitchSoulEssenceBgTimer(float delta)
	{
		if (isShowed && m_curTabId != 3)
		{
			cacheAutoChangeTimer += delta;
			if (cacheAutoChangeTimer > changeTime)
			{
				cacheAutoChangeTimer = 0f;
				AutoSwitchSoulEssenceBg();
			}
		}
	}

	private void OnClickSoulEssencePreview()
	{
		if (m_curSoulEssenceIndex != -1)
		{
			int soulEssenceId = cacheSoulEssenceIdList.get_Item(m_curSoulEssenceIndex);
			BattlePassSoulEssencelPreviewOptions battlePassSoulEssencelPreviewOptions = ClassManager.Get<BattlePassSoulEssencelPreviewOptions>();
			battlePassSoulEssencelPreviewOptions.soulEssenceId = soulEssenceId;
			UIManager.Open("pageBattlePassSoulEssencelPreview", battlePassSoulEssencelPreviewOptions);
		}
	}

	private void RefreshSoulEssencePreview()
	{
	}

	private void OnClickPlaySoulEssenceAnim()
	{
	}

	public void SetDelayShowBuyPremiumProRewardsInfo()
	{
		bDelayShowBuyPremiumProRewards = true;
	}

	public bool IsDelayShowBuyPremiumProRewardsInfo()
	{
		return bDelayShowBuyPremiumProRewards;
	}

	public void SetDelayShowCacheRewards(Rewards rewardsInfo)
	{
		if (bDelayShowBuyPremiumProRewards)
		{
			cacheRewards = rewardsInfo;
		}
	}

	public void OpenSoulEssenceSelectPage()
	{
		int soulEssenceItemId = store.GetSoulEssenceItemId();
		if (soulEssenceItemId == 0)
		{
			MJLog.LogError("当期通行证无灵子自选奖励配置!", ELogModule.BattlePass);
		}
		else if (AzurWorld.ItemMgr.GetItemNum(3, soulEssenceItemId) > 0)
		{
			BattlePassSoulEssenceSelectOptions battlePassSoulEssenceSelectOptions = ClassManager.Get<BattlePassSoulEssenceSelectOptions>();
			battlePassSoulEssenceSelectOptions.itemId = soulEssenceItemId;
			UIManager.Open("pageBattlePassSoulEssenceSelect", battlePassSoulEssenceSelectOptions);
		}
	}

	public bool OnEscGamepad()
	{
		return m_curTabId switch
		{
			1 => m_moduleReward?.OnPageEscGamepad() ?? false, 
			2 => m_moduleTask?.OnPageEscGamepad() ?? false, 
			_ => false, 
		};
	}

	private void RefreshModuleBottomShortcut(bool showReward, bool showTask)
	{
		if (showReward)
		{
			if (m_moduleReward != null)
			{
				m_moduleReward.SetBottomShortcut(isItem: false);
			}
		}
		else if (showTask && m_moduleTask != null)
		{
			m_moduleTask.SetBottomShortcut(isItem: false);
		}
	}
}
