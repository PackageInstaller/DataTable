using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.VersionCheck;
using DG.Tweening;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Shop;
using Protocal.Cs;
using Unity.Mathematics;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleMainCityHome : UIModule
{
	private string m_parentPageName;

	private HomeManager m_cachedHomeManager = AzurWorld.HomeMgr;

	private HomeMainMode m_currMode;

	private int m_curBlockId;

	private List<GameObject> m_flyExpItems = new List<GameObject>();

	private int m_flyExpSeq;

	private float m_lastFlyExpTriggerTime;

	private const float FlyExpStaggerInterval = 0.033f;

	private const float FlyExpStaggerResetGap = 0.5f;

	private Dictionary<string, bool> m_redDotDic;

	private Dictionary<int, RectTransform> m_systemId2TransDic;

	private Dictionary<int, SystemLocker> m_systemId2LockerDic = new Dictionary<int, SystemLocker>();

	private RectTransform m_contentTrans;

	private RectTransform m_moduleHomeCropTrans;

	private ModuleHomeCrop m_moduleHomeCrop;

	private RectTransform m_moduleHomeBeltPlatformTrans;

	private ModuleHomeBeltPlatform m_moduleHomeBeltPlatform;

	private RectTransform m_moduleHomeCropHudTrans;

	private RectTransform m_moduleHomeShowPetTrans;

	private ModuleHomeCropHud m_moduleHomeCropHud;

	private ModuleMainCityShowPet m_moduleHomeShowPet;

	private RectTransform m_moduleHomeScienceTrans;

	private ModuleHomeScience m_moduleHomeScience;

	private RectTransform m_moduleHomeMainRightCenterTrans;

	private ModuleHomeMainRightCenter m_moduleHomeMainRightCenter;

	private LTextMeshProUGUI m_homeNameText;

	private RectTransform m_nameInfoTrans;

	private RectTransform m_buildLockTrans;

	private LTextMeshProUGUI m_buildLockConditionText;

	private LButton m_nameInfoBtn;

	private LButton m_homeScienceBtn;

	private LButton m_furnitureShopBtn;

	private LButton m_homeDormManageBtn;

	private RectTransform m_furnitureShopDot;

	private RectTransform m_homeDormitoryDot;

	private RectTransform m_root_furnitureShopBtn;

	private RectTransform m_trans_homeTechLevelShowReddot;

	private RectTransform m_cellHomeLevelTrans;

	private CellHomeLevel m_cellHomeLevel;

	private LSlider homeLevelExpBar;

	private RectTransform m_expFlyNodeTrans;

	private LAnimation m_homeExpAnim;

	private LAnimationCurveHolder m_expCurveHolder;

	private AnimationCurve m_expCurverX;

	private AnimationCurve m_expCurverY;

	private TimerComponent m_timerComponent;

	public override void OnOpen()
	{
		m_parentPageName = "pageMainCity";
		UpdateSource.AddUpdateEventHandler(Update, "moduleMainCityHome.update");
		LuaShitManager.L_PlayerStore.DoStoreListenCallFunc("playerStore_refreshPlayerStatus", OnRefreshPlayerStatus);
		LuaShitManager.L_HomeStore.DoStoreListenCallFunc("homeStore_syncHomeContentUnlock", OnSyncHomeContentUnlock);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeNameChanged, OnEvent_RefreshHomeName);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeLevelBaseExpSync, OnEvent_RefreshHomeLevelExp);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeLevelBaseSync, OnEvent_RefreshHomeLevel);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.CropPlayExp, OnEvent_CropPlayExp);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
		if (!HomeUtil.OnCheckIsUnLockHomePlowLand())
		{
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskAllExecuteOver, OnEventMessageRefreshTask);
		}
		UIManager.RegisterEvent(EUIStatus.Showed, OnEventMessageUIShowed);
		AzurWorld.RedDotMgr.RegistRedDot("ShopDormGoodsNew", m_furnitureShopDot.gameObject, null, OnCheckShopDormGoodsNewDot, isRefresh: true, 4411);
		AzurWorld.RedDotMgr.RegistRedDot("HomeDorm_RoleDailyTopic", m_homeDormitoryDot.gameObject, null, OnCheckDormRedDot, isRefresh: true, 53);
		RefreshHomeName();
		RefreshHomeLevel();
		RefreshState();
		InitSystem();
	}

	public override void OnHide()
	{
		m_moduleHomeBeltPlatform.TryUnRegisterShortCut(ModuleHomeBeltPlatform.ECtrlShortCutSource.ModuleMainCityHome);
	}

	public override void OnClose()
	{
		UpdateSource.RemoveUpdateEventHandler(Update);
		m_timerComponent?.ClearTimer();
		m_timerComponent = null;
		LuaShitManager.L_PlayerStore.DoStoreUnListenCallFunc("playerStore_refreshPlayerStatus", OnRefreshPlayerStatus);
		LuaShitManager.L_HomeStore.DoStoreUnListenCallFunc("homeStore_syncHomeContentUnlock", OnSyncHomeContentUnlock);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeNameChanged, OnEvent_RefreshHomeName);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeLevelBaseExpSync, OnEvent_RefreshHomeLevelExp);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeLevelBaseSync, OnEvent_RefreshHomeLevel);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.CropPlayExp, OnEvent_CropPlayExp);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
		UIManager.UnregisterEvent(EUIStatus.Showed, OnEventMessageUIShowed);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskAllExecuteOver, OnEventMessageRefreshTask);
		AzurWorld.RedDotMgr.UnRegistRedDot("ShopDormGoodsNew");
		AzurWorld.RedDotMgr.UnRegistRedDot("HomeDorm_RoleDailyTopic");
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		DestroyAllLocker();
		m_flyExpSeq = 0;
		m_lastFlyExpTriggerTime = 0f;
	}

	public void OnEvent_RefreshHomeName(EHomeStoreEvent id, VarList _)
	{
		RefreshHomeName();
	}

	private void OnEvent_RefreshHomeLevel(EHomeStoreEvent id, VarList _)
	{
		RefreshHomeLevel();
	}

	private void OnEvent_RefreshHomeLevelExp(EHomeStoreEvent id, VarList _)
	{
		RefreshHomeLevelExp();
	}

	private void OnEvent_CropPlayExp(EHomeStoreEvent id, VarList args)
	{
		Vector3 v = args.GetV3(0);
		int count = args.GetInt(1);
		AddExpFly(v, count);
	}

	private void AddExpFly(Vector3 worldPos, int count)
	{
		Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(CameraManager.mainCamera, worldPos);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(m_expFlyNodeTrans, screenPoint, CameraManager.uiCamera, out var localPoint);
		count = math.clamp(count, 1, 10);
		float time = Time.time;
		if (time - m_lastFlyExpTriggerTime > 0.5f)
		{
			m_flyExpSeq = 0;
		}
		m_lastFlyExpTriggerTime = time;
		float num = (float)m_flyExpSeq * 0.033f;
		m_flyExpSeq++;
		for (int i = 1; i <= count; i++)
		{
			GameObject item = GetFlyItem();
			DOTween.Kill(item);
			item.ActiveTrans(isActive: false);
			int num2 = UnityEngine.Random.Range(-4, 4);
			RectTransform rectTrans = item.GetComponent<RectTransform>();
			rectTrans.SetAnchoredPosition(localPoint.x + (float)num2, localPoint.y + (float)num2);
			int index = i;
			float interval = num + (float)i * 0.033f;
			m_timerComponent.AddTimerOnce((float deltaTime) =>
			{
				item.ActiveTrans(isActive: true);
				float dt = 0.165f / (float)count;
				m_timerComponent.AddTimerOnce((float num3) =>
				{
					rectTrans.DOLocalMoveX(0f, 1.667f - dt * (float)(count - index)).SetTarget(item).SetEase(m_expCurverX);
					item.transform.Find("root").DOLocalRotate(Vector3.zero, 1f);
					rectTrans.DOLocalMoveY(0f, 1.667f).SetTarget(item).SetEase(m_expCurverY)
						.OnComplete(() =>
						{
							ReturnFlyItem(item);
						});
				}, 0.666f);
				float interval2 = ((count <= 1) ? 1.5f : (1.5f + 0.6f / (float)(count - 1) * (float)(index + 1)));
				m_timerComponent.AddTimerOnce((float num3) =>
				{
					GameAudioManager.PlaySound("Play_SFX_System_UI_MyHome_Level_Collect");
					m_homeExpAnim.playAnimation = "anim_homelevel_groupInfo_addout";
				}, interval2);
			}, interval);
		}
	}

	public GameObject GetFlyItem()
	{
		int count = m_flyExpItems.Count;
		if (count > 0)
		{
			GameObject result = m_flyExpItems.get_Item(count - 1);
			m_flyExpItems.RemoveAt(count - 1);
			return result;
		}
		return PrefabManager.Instance.Instantiate("UI/UIEffect/Home/pre_cell_home_expFly.prefab", m_expFlyNodeTrans);
	}

	public void ReturnFlyItem(GameObject item)
	{
		m_timerComponent.AddTimerOnce((float deltaTime) =>
		{
			item.ActiveTrans(isActive: false);
			m_flyExpItems.Add(item);
		}, 0.5f);
	}

	public void RefreshHomeName()
	{
		m_homeNameText.text = StoreManager.GetStore<HomeStore>().LevelModule.GetHomeName();
	}

	private void RefreshHomeLevel()
	{
		int curHomeLevel = (int)StoreManager.GetStore<HomeStore>().LevelModule.GetCurHomeLevel();
		m_cellHomeLevel.SetDataByLevel(curHomeLevel, hideGot: true, smallIcon: true);
		m_cellHomeLevel.UnSelect();
		RefreshHomeLevelExp();
	}

	private void RefreshHomeLevelExp()
	{
		HomeStoreModule_CultivationLevel levelModule = StoreManager.GetStore<HomeStore>().LevelModule;
		int curHomeLevel = (int)levelModule.GetCurHomeLevel();
		TDHomeLevel data = TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetData(curHomeLevel);
		if (data != null)
		{
			homeLevelExpBar.maxValue = ((curHomeLevel == TDHomeLevelTable.MaxLevel) ? 1 : data.exp);
		}
		homeLevelExpBar.value = ((curHomeLevel == TDHomeLevelTable.MaxLevel) ? homeLevelExpBar.maxValue : ((float)levelModule.GetCurHomeLevelExp()));
	}

	private void OnSceneLoaded(EWorldEvent eWorldEvent, VarList varList)
	{
		RefreshState();
	}

	public void RefreshState()
	{
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(AzurWorld.Instance.CurWorldId);
		if (!(data == null))
		{
			m_contentTrans.ActiveTrans(data.type == 3);
		}
	}

	public void RegisterShortCut(string pageName)
	{
		m_moduleHomeBeltPlatform.TryRegisterShortCut(ModuleHomeBeltPlatform.ECtrlShortCutSource.ModuleMainCityHome);
	}

	public override void OnShow()
	{
		UpdateButtonsActive();
		m_moduleHomeCrop.Show();
		m_moduleHomeBeltPlatform.RefreshView(isCheckContentAni: false, m_currMode != HomeMainMode.Build);
		if (!string.IsNullOrEmpty(m_parentPageName))
		{
			RegisterShortCut(m_parentPageName);
		}
	}

	public bool IsCropAvailable()
	{
		return m_currMode == HomeMainMode.Crop;
	}

	public void Update()
	{
		if (m_cachedHomeManager.isInHome)
		{
			UpdateButtonsActive();
		}
	}

	public void UpdateButtonsActive(bool isForce = false)
	{
		if (!isForce && m_currMode == m_cachedHomeManager.curHomeMainMode)
		{
			return;
		}
		m_currMode = m_cachedHomeManager.curHomeMainMode;
		uint currentInteractBlockId = m_cachedHomeManager.GetCurrentInteractBlockId();
		m_moduleHomeCropTrans.ActiveTrans(m_currMode == HomeMainMode.Crop);
		m_buildLockTrans.ActiveTrans(m_currMode == HomeMainMode.BuildLock);
		if (m_currMode == HomeMainMode.Crop)
		{
			m_moduleHomeBeltPlatform.RefreshBagShow(HomeShortcutBarType.HsbtCrop);
			m_moduleHomeBeltPlatform.ActiveBelt();
			m_moduleHomeCrop.InitPage(m_moduleHomeBeltPlatform);
			m_moduleHomeMainRightCenter.OnRefreshFarmModel(isShow: true);
		}
		else if (m_currMode == HomeMainMode.Build)
		{
			m_moduleHomeMainRightCenter.OnRefreshFarmModel(isShow: true);
			m_moduleHomeBeltPlatform.ActiveBelt();
			m_curBlockId = (int)currentInteractBlockId;
			m_moduleHomeBeltPlatform.RefreshBagShow(HomeShortcutBarType.HsbtBuild);
			ModuleHomeBeltPlatformSetBeltParams moduleHomeBeltPlatformSetBeltParams = ClassManager.Get<ModuleHomeBeltPlatformSetBeltParams>();
			moduleHomeBeltPlatformSetBeltParams.OnClickCell = OnHomeBeltPlatformClickCellOfBuildType;
			m_moduleHomeBeltPlatform.SetBelt(HomeShortcutBarType.HsbtBuild, isCanSelect: false, isGamepadCanSelect: false, moduleHomeBeltPlatformSetBeltParams);
		}
		else if (m_currMode == HomeMainMode.BuildLock)
		{
			m_moduleHomeMainRightCenter.OnRefreshFarmModel(isShow: false);
			m_moduleHomeBeltPlatform.HideBelt();
			if (currentInteractBlockId != 0)
			{
				string unlockCondi = TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetData((int)currentInteractBlockId).unlockCondi;
				if (string.IsNullOrEmpty(unlockCondi))
				{
					m_buildLockTrans.ActiveTrans(isActive: false);
				}
				else
				{
					m_buildLockConditionText.text = WorldAdapter.GetConditionTipDesc(unlockCondi, isGroup: false);
				}
			}
		}
		else
		{
			m_moduleHomeMainRightCenter.OnRefreshFarmModel(isShow: false);
			m_moduleHomeBeltPlatform.HideBelt();
		}
	}

	public HomeMainMode GetCurrMode()
	{
		return m_currMode;
	}

	private void OnEventMessageRefreshTask(ETaskEvent id, VarList args)
	{
		if (HomeUtil.OnCheckIsUnLockHomePlowLand())
		{
			UpdateButtonsActive(isForce: true);
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskAllExecuteOver, OnEventMessageRefreshTask);
		}
	}

	public void OnRefreshPlayerStatus()
	{
		UpdateButtonsActive();
	}

	public void OnSyncHomeContentUnlock()
	{
		UpdateButtonsActive();
	}

	public void OnEventMessageUIShowed(EUIStatus euiStatus, VarList varList)
	{
		if (varList.GetString(0) == "pageMainCity")
		{
			UpdateButtonsActive(isForce: true);
		}
	}

	public void InitSystem()
	{
		if (m_systemId2TransDic == null)
		{
			m_systemId2TransDic = new Dictionary<int, RectTransform> { [1503] = m_homeDormManageBtn.GetComponent<RectTransform>() };
		}
		foreach (KeyValuePair<int, RectTransform> item in m_systemId2TransDic)
		{
			int key = item.Key;
			SystemLocker systemLocker = AzurWorld.IntegrateMgr.SystemUnlockModule.TryGenerateLocker(key);
			if (systemLocker != null)
			{
				m_systemId2LockerDic.set_Item(key, systemLocker);
				RefreshSystem(key, isUnlock: false);
				systemLocker.SetCallback(RefreshSystem, null, gameObject);
			}
		}
	}

	public void RefreshSystem(int systemId, bool isUnlock)
	{
		SystemLocker systemLocker = m_systemId2LockerDic.get_Item(systemId);
		RectTransform rectTransform = m_systemId2TransDic.get_Item(systemId);
		if (systemLocker != null && !(rectTransform == null))
		{
			systemLocker.TryShowOrHide(rectTransform, isUnlock);
		}
	}

	public void DestroyAllLocker()
	{
		foreach (KeyValuePair<int, SystemLocker> item in m_systemId2LockerDic)
		{
			SystemLocker value = item.Value;
			AzurWorld.IntegrateMgr.SystemUnlockModule.RemoveLocker(value);
		}
		m_systemId2LockerDic.Clear();
	}

	public void RegisterRedDot(RectTransform node, string key)
	{
		LuaShitManager.L_ReddotManager.DoAction("registerReddot", node, key);
		if (m_redDotDic == null)
		{
			m_redDotDic = new Dictionary<string, bool>();
		}
		m_redDotDic.set_Item(key, true);
	}

	public new void DisposeRedDot()
	{
		if (m_redDotDic == null)
		{
			return;
		}
		foreach (KeyValuePair<string, bool> item in m_redDotDic)
		{
			string key = item.Key;
			LuaShitManager.L_ReddotManager.DoAction("unregisterReddotByKey", key);
		}
		m_redDotDic.Clear();
	}

	private bool OnCheckShopDormGoodsNewDot(RedDotNode redDotNode)
	{
		return StoreManager.GetStore<ShopStore>().CheckShopDormGoodsNewRedDot();
	}

	private bool OnCheckDormRedDot(RedDotNode redDotNode)
	{
		return StoreManager.GetStore<HomeDormStore>().HomeRoleDailyTopicData.IsHaveRoleDailyTopic();
	}

	private void OnHomeBeltPlatformClickCellOfBuildType(int buildId, int viewIndex)
	{
		if (!HomeUtil.GetIsBlockUnlock(m_curBlockId))
		{
			return;
		}
		HomeBagBuildData homeBagBuildData = StoreManager.GetStore<HomeStore>().GetHomeBagBuildData(buildId);
		if (!homeBagBuildData.IsValid)
		{
			return;
		}
		int num = homeBagBuildData.TotalNum - homeBagBuildData.UsedNum;
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(1502))
		{
			if (num > 0)
			{
				UIManager.Open("pageHomePlayerEditNew", new PageHomePlayerEditNew.PageHomePlayerEditOptions
				{
					BuildingId = buildId
				});
			}
			else
			{
				WorldAdapter.ShowFlyMsg("notice_homeProduction_36", isWordsKey: true);
			}
		}
	}

	public override void Created()
	{
		InitBindComponents();
	}

	private void InitBindComponents()
	{
		m_timerComponent = AddComponent<TimerComponent>();
		m_contentTrans = bind.GetComponent<RectTransform>("contentTrans");
		m_moduleHomeCropTrans = bind.GetComponent<RectTransform>("moduleHomeCropTrans");
		m_moduleHomeCrop = AddModule<ModuleHomeCrop, GameObject>(this, m_moduleHomeCropTrans.gameObject);
		m_moduleHomeBeltPlatformTrans = bind.GetComponent<RectTransform>("moduleHomeBeltPlatformTrans");
		m_moduleHomeBeltPlatform = AddModule<ModuleHomeBeltPlatform, GameObject>(this, m_moduleHomeBeltPlatformTrans.gameObject);
		m_moduleHomeCropHudTrans = bind.GetComponent<RectTransform>("moduleHomeCropHudTrans");
		m_moduleHomeCropHud = AddModule<ModuleHomeCropHud, GameObject>(this, m_moduleHomeCropHudTrans.gameObject);
		m_moduleHomeShowPetTrans = bind.GetComponent<RectTransform>("moduleHomeShowPetTrans");
		m_moduleHomeShowPet = AddModule<ModuleMainCityShowPet, GameObject>(this, m_moduleHomeShowPetTrans.gameObject);
		m_moduleHomeShowPet.RegisterEvent();
		m_moduleHomeMainRightCenterTrans = bind.GetComponent<RectTransform>("moduleHomeMainRightCenterTrans");
		m_moduleHomeMainRightCenter = AddModule<ModuleHomeMainRightCenter, GameObject>(this, m_moduleHomeMainRightCenterTrans.gameObject);
		m_homeNameText = bind.GetComponent<LTextMeshProUGUI>("homeNameText");
		m_nameInfoTrans = bind.GetComponent<RectTransform>("nameInfoTrans");
		m_buildLockTrans = bind.GetComponent<RectTransform>("buildLockTrans");
		m_buildLockConditionText = bind.GetComponent<LTextMeshProUGUI>("buildLockConditionText");
		m_nameInfoBtn = bind.GetComponent<LButton>("nameInfoBtn");
		m_furnitureShopBtn = bind.GetComponent<LButton>("furnitureShopBtn");
		m_homeDormManageBtn = bind.GetComponent<LButton>("homeDormManageBtn");
		m_furnitureShopDot = bind.GetComponent<RectTransform>("furnitureShopDot");
		m_homeDormitoryDot = bind.GetComponent<RectTransform>("homeDormitoryDot");
		m_root_furnitureShopBtn = bind.GetComponent<RectTransform>("root_furnitureShopBtn");
		m_trans_homeTechLevelShowReddot = bind.GetComponent<RectTransform>("trans_homeTechLevelShowReddot");
		m_cellHomeLevelTrans = bind.GetComponent<RectTransform>("cellHomeLevel");
		m_cellHomeLevel = AddModule<CellHomeLevel, GameObject>(this, m_cellHomeLevelTrans.gameObject);
		homeLevelExpBar = bind.GetComponent<LSlider>("homeLevelExpBar");
		m_expFlyNodeTrans = bind.GetComponent<RectTransform>("expFlyNode");
		m_homeExpAnim = bind.GetComponent<LAnimation>("homeExpAnim");
		m_expCurveHolder = bind.GetComponent<LAnimationCurveHolder>("expCurveHolder");
		m_expCurverX = m_expCurveHolder.curves.get_Item(0);
		m_expCurverY = m_expCurveHolder.curves.get_Item(1);
		m_contentTrans.ActiveTrans(isActive: false);
		m_moduleHomeCropTrans.ActiveTrans(isActive: false);
		m_homeNameText.text = "";
		m_nameInfoTrans.sizeDelta = new Vector2(0f, 62f);
		m_buildLockTrans.ActiveTrans(isActive: false);
		m_buildLockConditionText.text = "";
		m_nameInfoBtn.interactable = !VersionCheckHelper.IsInLineReviewState();
		m_nameInfoBtn.onClick.AddListener(OnClickNameInfo);
		m_furnitureShopBtn.onClick.AddListener(OnClickFurnitureShop);
		m_homeDormManageBtn.onClick.AddListener(OnClickHomeDormManage);
	}

	private void OnClickNameInfo()
	{
		UIManager.Open("PageHomeLevelDetail");
	}

	private void OnClickHomeScience()
	{
		LuaTable luaTable = LuaShitManager.SystemConst.Get<LuaTable>("enum");
		LuaShitManager.SystemBreakManager.DoAction("jumpTo", luaTable.Get<int>("homeScience"));
	}

	private void OnClickFurnitureShop()
	{
		int shopId = 701;
		StoreManager.GetStore<ShopStore>().ReqGetPurchaseShopGoodsList(shopId, () =>
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.Set("shopID", shopId);
			luaOptions.Set("topBarCloseOnly", val: true);
			UIManager.Open<PageHomeFurnitureShop>(luaOptions);
		});
	}

	private void OnClickHomeDormManage()
	{
		UIManager.Open("pageHomeDormitoryManage");
	}
}
