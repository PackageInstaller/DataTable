using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cinemachine;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageKiboDuelAreaLevel")]
public class PageKiboDuelAreaLevel : Page, ICheckable, IEscSystem, IUISystem
{
	protected const string CLOSE_BTN = "closeBtn";

	protected const string REWARD_BTN = "rewardBtn";

	protected const string BTN_REWARD = "btnReward";

	protected const string OBJ_NONE_STATE = "objNoneState";

	protected const string TXT_NODE = "txtNode";

	protected const string BTN_UNLOCK_LEVEL = "btnUnlockLevel";

	protected const string UNLOCK_LEVEL_BTN = "unlockLevelBtn";

	protected const string SKILL_TIPS_LOCAL_POS = "skillTipsLocalPos";

	protected const string TXT_TITLE = "txtTitle";

	protected const string IMG_ASPECT = "imgAspect";

	protected const string ACTIVE_REWARD_LIST = "activeRewardList";

	protected const string ACTIVE_UNLOCK_LIST = "activeUnlockList";

	protected const string CLOSE_BG = "CloseBg";

	protected const string GRID_REWARD = "grid_reward";

	protected const string ACTIVE_BTN_UNUSE = "active_unUse";

	protected const string TXT_UNUSE = "txt_unUse";

	protected LButtonBinderWrap<UnityAction> m_closeBtn;

	protected LButtonBinderWrap<UnityAction> m_rewardBtn;

	protected GameObjectBinderWrapBool m_btnReward;

	protected GameObjectBinderWrapBool m_objNoneState;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNode;

	protected GameObjectBinderWrapBool m_btnUnlockLevel;

	protected LButtonBinderWrap<UnityAction> m_unlockLevelBtn;

	protected RectTransformBinderWrapVector3 m_skillTipsLocalPos;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected GameObjectBinderWrapBool m_imgAspect;

	protected GameObjectBinderWrapBool m_activeRewardList;

	protected GameObjectBinderWrapBool m_activeUnlockList;

	protected LButtonBinderWrap<UnityAction> m_closeBg;

	protected LGridViewBinderModuleWrap<CellBasicItem> m_gridReward;

	protected GameObjectBinderWrapBool m_activeBtnUnUse;

	protected LTextMeshProUGUIBinderWrap<string> m_txtUnUse;

	protected const string UNLOCK_LIST = "unlockList";

	protected const string MODULE_SKILL_TIPS = "moduleSkillTips";

	protected const string REWARD_LIST = "rewardList";

	protected const string MODULE_LEVEL_LIST = "moduleLevelList";

	protected const string MODULE_EXP_INFO = "moduleExpInfo";

	protected const string REDDOT_REWARD_TRAN = "reddotRewardTran";

	protected const string LAYOUT_GROUP_TRAN = "layoutGroupTran";

	protected const string ROOT_TRAN = "rootTran";

	protected const string LAYOUT_GROUP = "layoutGroup";

	protected const string ANIM = "anim";

	protected LList m_unlockList;

	protected LList m_rewardList;

	protected RectTransform m_moduleLevelList;

	protected RectTransform m_reddotRewardTran;

	protected RectTransform m_layoutGroupTran;

	protected RectTransform m_rootTran;

	protected VerticalLayoutGroup m_layoutGroup;

	protected Animation m_anim;

	private ModuleAreaLevelExpInfo m_moduleExpInfo;

	private ModuleAreaLevelSkillTips m_moduleSkillTips;

	private ModuleAreaLeveItemlList m_moduleLeveItemlList;

	private TimerComponent m_timer;

	private List<KiBoDuelStore.AreaLevelRewardData> m_rewardItems;

	private List<CellAreaLevelUnlockOptions> m_unlockDatas;

	private TableComponent<CellAreaLevelUnlock> tableUnlockItems;

	private int m_areaType = 1;

	private int m_selectLevel = 2;

	private KiBoDuelStore m_store;

	protected EntityHandle m_EntityHandle;

	private UINPCLightModule npcLight;

	private bool m_hasVirtualCamera;

	private bool m_isClosing;

	private bool m_isHidden;

	private int m_lifecycleVersion;

	public override void BindComponent()
	{
		base.BindComponent();
		m_unlockList = bind.GetComponent<LList>("unlockList");
		m_rewardList = bind.GetComponent<LList>("rewardList");
		m_moduleLevelList = bind.GetComponent<RectTransform>("moduleLevelList");
		m_reddotRewardTran = bind.GetComponent<RectTransform>("reddotRewardTran");
		m_layoutGroupTran = bind.GetComponent<RectTransform>("layoutGroupTran");
		m_rootTran = bind.GetComponent<RectTransform>("rootTran");
		m_layoutGroup = bind.GetComponent<VerticalLayoutGroup>("layoutGroup");
		m_anim = bind.GetComponent<Animation>("anim");
		m_closeBtn = new LButtonBinderWrap<UnityAction>("closeBtn", bind);
		m_rewardBtn = new LButtonBinderWrap<UnityAction>("rewardBtn", bind);
		m_btnReward = new GameObjectBinderWrapBool("btnReward", bind);
		m_objNoneState = new GameObjectBinderWrapBool("objNoneState", bind);
		m_txtNode = new LTextMeshProUGUIBinderWrap<string>("txtNode", bind);
		m_btnUnlockLevel = new GameObjectBinderWrapBool("btnUnlockLevel", bind);
		m_unlockLevelBtn = new LButtonBinderWrap<UnityAction>("unlockLevelBtn", bind);
		m_skillTipsLocalPos = new RectTransformBinderWrapVector3("skillTipsLocalPos", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txtTitle", bind);
		m_imgAspect = new GameObjectBinderWrapBool("imgAspect", bind);
		m_activeRewardList = new GameObjectBinderWrapBool("activeRewardList", bind);
		m_activeUnlockList = new GameObjectBinderWrapBool("activeUnlockList", bind);
		m_closeBg = new LButtonBinderWrap<UnityAction>("CloseBg", bind);
		m_gridReward = new LGridViewBinderModuleWrap<CellBasicItem>("grid_reward", bind, this);
		m_activeBtnUnUse = new GameObjectBinderWrapBool("active_unUse", bind);
		m_txtUnUse = new LTextMeshProUGUIBinderWrap<string>("txt_unUse", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_gridReward.Dispose();
	}

	public bool Check(UIOptions options)
	{
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(1110))
		{
			return false;
		}
		return true;
	}

	public override void Created()
	{
		m_gridReward.SetOnAddAction(OnAddRewardItem);
		tableUnlockItems = AddComponent<TableComponent<CellAreaLevelUnlock>>();
		m_unlockList.onAddHandler = OnAddUnlockItem;
		m_timer = AddComponent<TimerComponent>();
		m_moduleExpInfo = AddModule<ModuleAreaLevelExpInfo, GameObject>(this, bind.GetComponent<RectTransform>("moduleExpInfo").gameObject);
		m_moduleSkillTips = AddModule<ModuleAreaLevelSkillTips, GameObject>(this, bind.GetComponent<RectTransform>("moduleSkillTips").gameObject);
		m_moduleLeveItemlList = AddModule<ModuleAreaLeveItemlList, GameObject>(this, bind.GetComponent<RectTransform>("moduleLevelList").gameObject);
		m_closeBtn.Add = OnClickClosePage;
		m_closeBg.Add = OnClickClosePage;
		m_rewardBtn.Add = OnClickRewardBtn;
		m_unlockLevelBtn.Add = OnClickUnlockLevelBtn;
		m_moduleLeveItemlList.OnClickSelectCallBack = OnBtnSelectLevelClick;
	}

	protected void OnRegisterEvents()
	{
		EventAdapter<EKiboDuelStoreEvent>.instance.RegisterEvent(EKiboDuelStoreEvent.refreshAreaInfo, OnAreaInfoRefresh);
		UIManager.RegisterEvent(EUIStatus.Closed, OnUIClosed);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.EGamepadUI_L1, OnNavLeft);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.EGamepadUI_R1, OnNavRight);
	}

	protected void OnUnregisterEvents()
	{
		EventAdapter<EKiboDuelStoreEvent>.instance.UnregisterEvent(EKiboDuelStoreEvent.refreshAreaInfo, OnAreaInfoRefresh);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnUIClosed);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.EGamepadUI_L1, OnNavLeft);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.EGamepadUI_R1, OnNavRight);
	}

	private void OnAreaInfoRefresh(EKiboDuelStoreEvent id, VarList args)
	{
		RefreshUI();
	}

	private void OnUIClosed(EUIStatus id, VarList args)
	{
		if (!m_isClosing && !(args.GetString(0) != "pageReward"))
		{
			int jumpNextLevel = GetJumpNextLevel();
			if (jumpNextLevel > 0)
			{
				m_moduleLeveItemlList.SetSelect(jumpNextLevel);
			}
		}
	}

	private int GetJumpNextLevel()
	{
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		List<int> areaCompleteLevel = store.GetAreaCompleteLevel(m_areaType);
		if (areaCompleteLevel == null || areaCompleteLevel.Count == 0)
		{
			int num = store.GetAreaLevel(m_areaType) + 1;
			if (store.GetKiboDuelArealLevelConfigByAreaTypeAndLevel(m_areaType, num).rowOffset != 0)
			{
				return num;
			}
			return 0;
		}
		areaCompleteLevel.Sort((int a, int b) => a.CompareTo(b));
		return areaCompleteLevel.get_Item(0);
	}

	private void SwitchSelectLevel(int level)
	{
		m_selectLevel = level;
		RefreshModuleExpInfo();
		RefreshModuleRewardList();
		RefreshModuleUnlockContentList();
		RefreshInteractStatus();
	}

	private void OnClickClosePage()
	{
		if (m_isClosing)
		{
			return;
		}
		m_isClosing = true;
		m_lifecycleVersion++;
		m_moduleLeveItemlList.BeginClose();
		m_moduleSkillTips.ShowModule(isShow: false);
		m_anim.Stop("anim_mapkibo_tip_in");
		m_anim.Play("anim_mapkibo_tip_out", PlayMode.StopSameLayer);
		int version = m_lifecycleVersion;
		m_timer.RemoveTimer("onTimerClosePageAnim");
		m_timer.AddTimerOnce("onTimerClosePageAnim", (float deltaTime) =>
		{
			if (version == m_lifecycleVersion && m_isClosing)
			{
				UIManager.Close(name);
			}
		}, m_anim.GetClip("anim_mapkibo_tip_out").length);
	}

	private void OnClickRewardBtn()
	{
		if (!m_isClosing && !m_isHidden && m_moduleLeveItemlList.IsSelectionStable && m_store.GetAreaLevelStatus(m_areaType, m_selectLevel) == 1)
		{
			m_store.Req_CSProtoKiboDuelGetAreaRearwd(m_areaType, m_selectLevel, null);
		}
	}

	private void OnClickUnlockLevelBtn()
	{
		if (!m_isClosing && !m_isHidden && m_moduleLeveItemlList.IsSelectionStable)
		{
			int taskId = m_store.GetKiboDuelArealLevelConfigByAreaTypeAndLevel(m_areaType, Mathf.Max(1, m_selectLevel - 1)).taskId;
			if (taskId > 0)
			{
				LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions.Set("taskId", taskId);
				LuaTable luaTable = LuaShitManager.SystemConst.Get<LuaTable>("enum");
				LuaShitManager.SystemBreakManager.DoAction("jumpTo", luaTable.Get<int>("task"), luaOptions.table);
				ClassManager.Free(luaOptions);
				UIManager.Close(name);
			}
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_lifecycleVersion++;
		m_isClosing = false;
		m_isHidden = false;
		m_rewardItems = new List<KiBoDuelStore.AreaLevelRewardData>();
		m_unlockDatas = new List<CellAreaLevelUnlockOptions>();
		m_store = StoreManager.GetStore<KiBoDuelStore>();
		if (options is LuaUIOptions luaUIOptions)
		{
			if (luaUIOptions.table != null && luaUIOptions.table.ContainsKey("areaType"))
			{
				m_areaType = luaUIOptions.Get<int>("areaType");
			}
			m_EntityHandle = luaUIOptions.Get<EntityHandle>("entity");
			if (m_EntityHandle == null)
			{
			}
		}
		else if (options is KiboDuelAreaLevelOptions kiboDuelAreaLevelOptions)
		{
			m_areaType = kiboDuelAreaLevelOptions.areaType;
		}
		int jumpNextLevel = GetJumpNextLevel();
		m_selectLevel = ((jumpNextLevel > 0) ? jumpNextLevel : 2);
		OnRegisterEvents();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RefreshUI();
		m_moduleSkillTips.ShowModule(isShow: false);
		m_anim.get_Item("anim_mapkibo_tip_in").layer = 0;
		m_anim.get_Item("anim_mapkibo_tip_out").layer = 0;
		m_anim.Play("anim_mapkibo_tip_in", PlayMode.StopSameLayer);
	}

	private void LoadVirtualCamera(EntityHandle entityHandle)
	{
		if (entityHandle?.GetEntity<WorldEntity>() != null)
		{
			entityHandle.GetEntity<WorldEntity>().data.characterControlProperty.SetLookAtControllerEnable(isEnable: false);
			CameraManager.ActivateTactics(ECameraType.NpcAreaLevel, CinemachineBlendDefinition.Style.EaseIn, 1000);
			List<float> kiboCenterCameraParam = TDBaseTable<TDKiboDuelAreaTypeTable, TDKiboDuelAreaType, int>.GetData(m_areaType).kiboCenterCameraParam;
			Vector3 cameraParam = new Vector3(kiboCenterCameraParam.get_Item(0), kiboCenterCameraParam.get_Item(1), kiboCenterCameraParam.get_Item(2));
			(CameraManager.GetTactics(ECameraType.NpcAreaLevel) as NpcAreaLevelCameraTacticsManager)?.SetNpcAreaLevelData(entityHandle.GetEntity<WorldEntity>().GetTransform(), 0, cameraParam, kiboCenterCameraParam.get_Item(3), kiboCenterCameraParam.get_Item(4));
			AzurWorld.Instance.SetNodeVisible("[Node-Player]", visible: false, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
			AzurWorld.Instance.SetNodeVisible("[World-PlayerPetNode]", visible: false, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
			AzurWorld.HUDMgr.SetAllVisible(visible: false, "PageKiboDuelAreaLevel");
			m_hasVirtualCamera = true;
		}
	}

	private void UnLoadVirtualCamera(EntityHandle entityHandle)
	{
		if (entityHandle?.GetEntity<WorldEntity>() != null)
		{
			entityHandle.GetEntity<WorldEntity>().data.characterControlProperty.SetLookAtControllerEnable(isEnable: true);
		}
		if (m_hasVirtualCamera)
		{
			CameraManager.PlaySetBlend(CinemachineBlendDefinition.Style.EaseInOut, 1000);
			CameraManager.DeactivateTactics(ECameraType.NpcAreaLevel);
			AzurWorld.Instance.SetNodeVisible("[Node-Player]", visible: true, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
			AzurWorld.Instance.SetNodeVisible("[World-PlayerPetNode]", visible: true, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
			AzurWorld.HUDMgr.SetAllVisible(visible: true, "PageKiboDuelAreaLevel");
		}
	}

	private void UnloadVirtualCameraOnHide()
	{
		if (m_EntityHandle?.GetEntity<WorldEntity>() != null)
		{
			m_EntityHandle.GetEntity<WorldEntity>().data.characterControlProperty.SetLookAtControllerEnable(isEnable: true);
		}
		if (m_hasVirtualCamera)
		{
			CameraManager.DeactivateTactics(ECameraType.NpcAreaLevel);
			AzurWorld.Instance.SetNodeVisible("[Node-Player]", visible: true, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
			AzurWorld.Instance.SetNodeVisible("[World-PlayerPetNode]", visible: true, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
			AzurWorld.HUDMgr.SetAllVisible(visible: true, "PageKiboDuelAreaLevel");
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_isHidden && !m_isClosing)
		{
			m_isHidden = false;
			m_anim.Stop("anim_mapkibo_tip_in");
			AnimationClip clip = m_anim.GetClip("anim_mapkibo_tip_in");
			clip.SampleAnimation(m_anim.gameObject, clip.length);
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		m_isHidden = true;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_lifecycleVersion++;
		m_isClosing = true;
		OnUnregisterEvents();
		m_timer?.ClearTimer();
		m_timer = null;
		m_store = null;
	}

	public void OnEsc()
	{
		OnClickClosePage();
	}

	public void RefreshUI()
	{
		if (!m_isClosing)
		{
			RefreshModuleExpInfo();
			RefreshModuleRewardList();
			RefreshModuleUnlockContentList();
			RefreshModuleLevelItemList();
			RefreshInteractStatus();
		}
	}

	private void RefreshModuleExpInfo()
	{
		bool flag = CheckShowExpModule(m_areaType, m_selectLevel);
		if (flag)
		{
			AreaLevelExpInfoOptions areaLevelExpInfoOptions = ClassManager.Get<AreaLevelExpInfoOptions>();
			areaLevelExpInfoOptions.areaType = m_areaType;
			areaLevelExpInfoOptions.level = m_selectLevel;
			m_moduleExpInfo.SetOptions(areaLevelExpInfoOptions);
		}
		m_moduleExpInfo.SetActive(flag);
		m_layoutGroup.padding = (flag ? new RectOffset(0, 0, 0, 0) : new RectOffset(0, 0, 35, 0));
		m_imgAspect.Value = !flag;
		m_layoutGroup.spacing = (flag ? 25 : 22);
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_layoutGroupTran);
	}

	private bool CheckShowExpModule(int areaType, int level)
	{
		PetDuelAreaInfoData areaInfo = m_store.GetAreaInfo(areaType);
		if (areaInfo == null)
		{
			return false;
		}
		return areaInfo.GetLvl() + 1 == level;
	}

	private void RefreshModuleRewardList()
	{
		Tuple<bool, List<KiBoDuelStore.AreaLevelRewardData>> areaLevelRewards = m_store.GetAreaLevelRewards(m_areaType, m_selectLevel);
		if (!areaLevelRewards.Item1)
		{
			m_rewardItems = new List<KiBoDuelStore.AreaLevelRewardData>();
			m_gridReward.Count = 0;
			m_activeRewardList.Value = false;
		}
		else
		{
			m_rewardItems = areaLevelRewards.Item2;
			m_gridReward.Count = m_rewardItems.Count;
			m_activeRewardList.Value = true;
		}
	}

	private void RefreshInteractStatus()
	{
		int areaLevelStatus = m_store.GetAreaLevelStatus(m_areaType, m_selectLevel);
		m_btnReward.Value = areaLevelStatus == 1;
		m_btnUnlockLevel.Value = false;
		m_objNoneState.Value = false;
		m_activeBtnUnUse.Value = false;
		switch (areaLevelStatus)
		{
		case 3:
		{
			m_objNoneState.Value = true;
			TDKiboDuelAreaLevel kiboDuelArealLevelConfigByAreaTypeAndLevel2 = m_store.GetKiboDuelArealLevelConfigByAreaTypeAndLevel(m_areaType, m_selectLevel + 1);
			m_txtNode.Value = ((kiboDuelArealLevelConfigByAreaTypeAndLevel2.rowOffset == 0) ? TDWordsTable.GetValue("ui_home_manage_13") : TDWordsTable.GetValue("ui_kiboduel_level_achieved"));
			break;
		}
		case 2:
		{
			int areaLevel = m_store.GetAreaLevel(m_areaType);
			int areaExp = m_store.GetAreaExp(m_areaType);
			int num = areaLevel + 1;
			TDKiboDuelAreaLevel kiboDuelArealLevelConfigByAreaTypeAndLevel = m_store.GetKiboDuelArealLevelConfigByAreaTypeAndLevel(m_areaType, areaLevel);
			int taskId = kiboDuelArealLevelConfigByAreaTypeAndLevel.taskId;
			bool flag = false;
			if (taskId > 0 && areaExp >= kiboDuelArealLevelConfigByAreaTypeAndLevel.exp)
			{
				flag = !AzurWorld.TaskMgr.IsFinishTask(taskId);
			}
			if (m_selectLevel == num)
			{
				if (flag)
				{
					m_btnUnlockLevel.Value = true;
					break;
				}
				m_activeBtnUnUse.Value = true;
				m_txtUnUse.Value = TDWordsTable.GetValue("ui_kiboduel_level_not_achieved");
			}
			else
			{
				m_activeBtnUnUse.Value = true;
				m_txtUnUse.Value = TDWordsTable.GetValue("ui_kiboduel_level_not_achieved_exlevel");
			}
			break;
		}
		}
	}

	private void RefreshModuleLevelItemList()
	{
		m_moduleLeveItemlList.SetAreaLevelData(m_areaType, m_selectLevel, immediate: true);
	}

	private void RefreshModuleUnlockContentList()
	{
		List<int> levelUnLockSkill = m_store.GetLevelUnLockSkill(m_areaType, m_selectLevel);
		bool isUnLock = m_store.GetAreaLevelStatus(m_areaType, m_selectLevel) != 2;
		m_unlockDatas.Clear();
		string text = m_store.GetKiboDuelArealLevelConfigByAreaTypeAndLevel(m_areaType, m_selectLevel).kiboDuelDecs.ToString();
		bool value = false;
		if (!string.IsNullOrEmpty(text))
		{
			CellAreaLevelUnlockOptions cellAreaLevelUnlockOptions = ClassManager.Get<CellAreaLevelUnlockOptions>();
			cellAreaLevelUnlockOptions.desc = text;
			cellAreaLevelUnlockOptions.isUnLock = isUnLock;
			m_unlockDatas.Add(cellAreaLevelUnlockOptions);
			value = true;
		}
		foreach (int item in levelUnLockSkill)
		{
			CellAreaLevelUnlockOptions cellAreaLevelUnlockOptions2 = ClassManager.Get<CellAreaLevelUnlockOptions>();
			cellAreaLevelUnlockOptions2.skillId = item;
			cellAreaLevelUnlockOptions2.isUnLock = isUnLock;
			m_unlockDatas.Add(cellAreaLevelUnlockOptions2);
			value = true;
		}
		m_unlockList.totalCount = m_unlockDatas.Count;
		m_unlockList.ReloadData();
		m_activeUnlockList.Value = value;
	}

	private void OnBtnSelectLevelClick(int level)
	{
		SwitchSelectLevel(level);
	}

	private void OnAddRewardItem(GameObject go, int index, bool _, CellBasicItem cellBasicItem)
	{
		if (index >= 0 && index < m_rewardItems.Count && !(go == null))
		{
			KiBoDuelStore.AreaLevelRewardData areaLevelRewardData = m_rewardItems.get_Item(index);
			CellBasicItemParams data = new CellBasicItemParams
			{
				itemType = areaLevelRewardData.itemType,
				itemId = areaLevelRewardData.itemId,
				itemNum = areaLevelRewardData.itemNum,
				hasGet = areaLevelRewardData.isReceived,
				noReddot = true,
				qualityLineActive = true
			};
			cellBasicItem.SetDataContent(data, index);
		}
	}

	private void OnAddUnlockItem(GameObject go, int index, bool _)
	{
		if (index >= 0 && index < m_unlockDatas.Count)
		{
			CellAreaLevelUnlockOptions cellAreaLevelUnlockOptions = m_unlockDatas.get_Item(index);
			CellAreaLevelUnlock cellAreaLevelUnlock = tableUnlockItems.Spawn(go, index);
			cellAreaLevelUnlock.SetOptions(cellAreaLevelUnlockOptions);
			cellAreaLevelUnlock.OnClickItem = OnClickUnLockItem;
		}
	}

	private void OnClickUnLockItem(int skillId, RectTransform rect)
	{
		if (skillId > 0)
		{
			m_moduleSkillTips.InitModuleData(skillId);
			SetSkillTipsPos(rect);
		}
	}

	private void SetSkillTipsPos(RectTransform rect)
	{
		if (!(rect == null))
		{
			Vector2 vector = m_rootTran.InverseTransformPoint(rect.position);
			if (AppConfigManager.IsPcPlatformForUI)
			{
				m_skillTipsLocalPos.Value = new Vector2(vector.x - 420f, vector.y);
			}
			else
			{
				m_skillTipsLocalPos.Value = new Vector2(vector.x - 410f, vector.y);
			}
		}
	}

	private void OnNavLeft(bool isPressed)
	{
		if (isPressed && !m_isClosing && !m_isHidden)
		{
			m_moduleLeveItemlList.SetPrevLevel();
		}
	}

	private void OnNavRight(bool isPressed)
	{
		if (isPressed && !m_isClosing && !m_isHidden)
		{
			m_moduleLeveItemlList.SetNextLevel();
		}
	}
}
