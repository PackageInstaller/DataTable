using System;
using System.Collections;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageAccessorySoulEssenceEquipment")]
public class PageAccessorySoulEssenceEquipment : Page, IBlockJump, IEscSystem, IUISystem, ITopBarRefreshable
{
	private enum ERefreshLevel
	{
		None,
		Refresh,
		RefreshFullWithSel,
		RefreshFull
	}

	protected const string MODULE_TIPS = "module_tips";

	protected const string MODULE_SORT_FILTER = "module_sort_filter";

	protected const string BTN_RECOMMEND_CLICK = "btn_recommendClick";

	protected const string ON_CLICK_COMPARE = "on_click_compare";

	protected const string ON_CLICK_SKILL = "on_click_skill";

	protected const string GO_COMPARE_OFF = "go_compareOff";

	protected const string GO_COMPARE_ON = "go_compareOn";

	protected const string COLOR_COMPARE_TXT = "color_compare_txt";

	protected const string GO_SKILL_OFF = "go_skillOff";

	protected const string GO_SKILL_ON = "go_skillOn";

	protected const string COLOR_SKILL_TXT = "color_skill_txt";

	protected const string TXT_RECOMMEND = "txt_recommend";

	protected const string MODULE_QUALITY_NODE = "module_qualityNode";

	protected const string GO_EQUIP_RECOMMEND_ICON_SELECT = "go_equipRecommendIconSelect";

	protected const string GO_EQUIP_RECOMMEND_ICON = "go_equipRecommendIcon";

	protected const string COLOR_BTN_CONTENT = "color_btnContent";

	protected const string GO_ACCESSORY_SOUL_ESSENCE_TIPS_NEW = "go_accessorySoulEssenceTipsNew";

	protected const string TXT_SKILL = "txt_skill";

	protected UIBindingBinderWrap<ModuleAccessorySoulEssenceTipsNew> m_moduleTips;

	protected UIBindingBinderWrap<ModuleAccessorySoulEssenceSortFilter> m_moduleSortFilter;

	protected LButtonBinderWrap<UnityAction> m_btnRecommendClick;

	protected LButtonBinderWrap<UnityAction> m_onClickCompare;

	protected LButtonBinderWrap<UnityAction> m_onClickSkill;

	protected GameObjectBinderWrapBool m_goCompareOff;

	protected GameObjectBinderWrapBool m_goCompareOn;

	protected LTextMeshProUGUIBinderWrapColor m_colorCompareTxt;

	protected GameObjectBinderWrapBool m_goSkillOff;

	protected GameObjectBinderWrapBool m_goSkillOn;

	protected LTextMeshProUGUIBinderWrapColor m_colorSkillTxt;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRecommend;

	protected UIBindingBinderWrap<ModuleAccessorySoulEssenceQualityNode> m_moduleQualityNode;

	protected GameObjectBinderWrapBool m_goEquipRecommendIconSelect;

	protected GameObjectBinderWrapBool m_goEquipRecommendIcon;

	protected LTextMeshProUGUIBinderWrapColor m_colorBtnContent;

	protected GameObjectBinderWrapBool m_goAccessorySoulEssenceTipsNew;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSkill;

	protected const string DYNAMIC_RECOMMEND = "DynamicRecommend";

	protected const string ANIM = "anim";

	protected const string MOUDLE_TAB = "moudle_tab";

	protected const string BTN_COMPARE = "btn_Compare";

	protected const string BTN_SKILL = "btn_Skill";

	protected const string ANIM_ACCESSORY_SOUL_ESSENCE_TIPS_NEW = "anim_AccessorySoulEssenceTipsNew";

	protected const string CHAIN_PLAYER_ACCESSORY_SOUL_ESSENCE_EQUIPMENT = "chainPlayer_AccessorySoulEssenceEquipment";

	protected const string DYNAMIC = "dynamic";

	protected LDynamicModule m_dynamicRecommend;

	protected Animation m_anim;

	protected RectTransform m_moudleTab;

	protected LStatusCtrl m_btnCompare;

	protected LStatusCtrl m_btnSkill;

	protected Animation m_animAccessorySoulEssenceTipsNew;

	protected LAnimationChainPlayer m_chainPlayerAccessorySoulEssenceEquipment;

	protected LDynamicModule m_dynamic;

	private PageAccessorySoulEssenceEquipmentParams m_param;

	private bool m_isOpeningAccessoryRecommend;

	private List<int> m_tabDataList = new List<int> { 1001, 101, 102, 103, 104, 105 };

	private List<CellAccessorySoulEssenceTab> m_tabs;

	private ModuleAccessorySmeltingSortFilterOption m_filterOption;

	private HashSet<long> m_accessoryFilterGuids;

	private ModuleTabListVertical m_firstTabModule;

	private ERefreshLevel m_refreshLevel;

	private bool m_isAccessoryRecommendChange;

	private bool m_isLastAccessoryRecommendChange;

	private List<CellBasicItemParams> m_recommendFilterAccessoryList;

	private List<int> m_recommendFilterSetList;

	private bool m_isRecommendFilterActive;

	private int m_recommendSelectIndex = -1;

	private DataConst.ResType m_selectType;

	private int m_selectGuid;

	private ulong m_accessoryStrengthSelectGuid;

	private ulong m_accessoryStrengthSyncGuid;

	private bool m_initFliter;

	private bool isBlockJump;

	private Coroutine m_resetNavCoroutine;

	private ModuleSoulEssenceEquipment m_moduleSoulessenceEquipment;

	private ModuleAccessoryEquipment m_moduleAccessoryEquipment;

	private ModuleAccessoryRecommend m_moduleAccessoryRecommend;

	private const string ModuleAccessoryEquipment = "UI/Pages/SoulEssence/moduleAccessoryEquipment";

	private const string ModuleSoulEssenceEquipment = "UI/Pages/SoulEssence/moduleSoulEssenceEquipment";

	private const string ModuleSoulEssenceRecommendKey = "moduleSoulEssenceRecommend";

	private const string ModuleSoulEssenceRecommendPath = "UI/Pages/SoulEssence/ModuleSoulEssenceRecommend";

	private const string ModuleAccessoryRecommendKey = "moduleAccessoryRecommend";

	private const string ModuleAccessoryRecommendPath = "UI/Pages/SoulEssence/moduleAccessoryRecommend";

	private bool IsAccessoryRecommendShowed => m_dynamicRecommend.IsModuleActive("moduleAccessoryRecommend");

	public bool IsBlockJump => isBlockJump;

	public override void BindComponent()
	{
		base.BindComponent();
		m_dynamicRecommend = bind.GetComponent<LDynamicModule>("DynamicRecommend");
		m_anim = bind.GetComponent<Animation>("anim");
		m_moudleTab = bind.GetComponent<RectTransform>("moudle_tab");
		m_btnCompare = bind.GetComponent<LStatusCtrl>("btn_Compare");
		m_btnSkill = bind.GetComponent<LStatusCtrl>("btn_Skill");
		m_animAccessorySoulEssenceTipsNew = bind.GetComponent<Animation>("anim_AccessorySoulEssenceTipsNew");
		m_chainPlayerAccessorySoulEssenceEquipment = bind.GetComponent<LAnimationChainPlayer>("chainPlayer_AccessorySoulEssenceEquipment");
		m_dynamic = bind.GetComponent<LDynamicModule>("dynamic");
		m_moduleTips = new UIBindingBinderWrap<ModuleAccessorySoulEssenceTipsNew>("module_tips", bind, this);
		m_moduleSortFilter = new UIBindingBinderWrap<ModuleAccessorySoulEssenceSortFilter>("module_sort_filter", bind, this);
		m_btnRecommendClick = new LButtonBinderWrap<UnityAction>("btn_recommendClick", bind);
		m_onClickCompare = new LButtonBinderWrap<UnityAction>("on_click_compare", bind);
		m_onClickSkill = new LButtonBinderWrap<UnityAction>("on_click_skill", bind);
		m_goCompareOff = new GameObjectBinderWrapBool("go_compareOff", bind);
		m_goCompareOn = new GameObjectBinderWrapBool("go_compareOn", bind);
		m_colorCompareTxt = new LTextMeshProUGUIBinderWrapColor("color_compare_txt", bind);
		m_goSkillOff = new GameObjectBinderWrapBool("go_skillOff", bind);
		m_goSkillOn = new GameObjectBinderWrapBool("go_skillOn", bind);
		m_colorSkillTxt = new LTextMeshProUGUIBinderWrapColor("color_skill_txt", bind);
		m_txtRecommend = new LTextMeshProUGUIBinderWrap<string>("txt_recommend", bind);
		m_moduleQualityNode = new UIBindingBinderWrap<ModuleAccessorySoulEssenceQualityNode>("module_qualityNode", bind, this);
		m_goEquipRecommendIconSelect = new GameObjectBinderWrapBool("go_equipRecommendIconSelect", bind);
		m_goEquipRecommendIcon = new GameObjectBinderWrapBool("go_equipRecommendIcon", bind);
		m_colorBtnContent = new LTextMeshProUGUIBinderWrapColor("color_btnContent", bind);
		m_goAccessorySoulEssenceTipsNew = new GameObjectBinderWrapBool("go_accessorySoulEssenceTipsNew", bind);
		m_txtSkill = new LTextMeshProUGUIBinderWrap<string>("txt_skill", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleTips.Dispose();
		m_moduleSortFilter.Dispose();
		m_moduleQualityNode.Dispose();
	}

	public override void Created()
	{
		m_moduleTips.Value.RegisterOnRecommendSoulEssenceClick(_OnRecommendSoulEssenceClicked);
		m_moduleSortFilter.Value.SetOnSortRuleChanged(_OnSortRuleChanged, _OnReverseChanged, _OnFilterChanged, _OnSetFilterOption, _OnClickRecommendCloseTips, _OnRecommendToggleOff);
		m_btnRecommendClick.Add = OpenRecommendTips;
		m_onClickCompare.Add = _OnClickCompare;
		m_onClickSkill.Add = _OnClickSkill;
		m_btnCompare.Bind(bind);
		m_btnSkill.Bind(bind);
		m_firstTabModule = AddModule<ModuleTabListVertical, GameObject>(this, m_moudleTab.gameObject);
		if (options is PageAccessorySoulEssenceEquipmentParams param)
		{
			m_param = param;
		}
		else if (options is LuaUIOptions luaUIOptions)
		{
			if (m_param == null)
			{
				m_param = new PageAccessorySoulEssenceEquipmentParams();
			}
			m_param.isSoulEssence = luaUIOptions.Get<bool>("isSoulEssence");
			m_param.accessoryType = luaUIOptions.Get<int>("accessoryType");
			m_param.heroGuid = luaUIOptions.Get<ulong>("heroGuid");
			isBlockJump = luaUIOptions.Get<bool>("isBlockJump");
		}
		if (m_tabs == null)
		{
			m_tabs = new List<CellAccessorySoulEssenceTab>();
		}
		m_tabs.Clear();
		RegisterModule();
		AzurWorld.AccessoryMgr.ResetAccessoryStarUpSession();
		_RefreshTab();
		UIManager.pushPopUIRTStack(bcubism: false);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.AccessoryLockChange, OnEvent_Refresh);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.EquipAccessoryChange, OnEvent_RefreshFull);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.RemoveEquipAccessory, OnEvent_RefreshFull);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.SoulEssenceSwitch, OnEvent_RefreshFull);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.SoulEssenceLockStatusChange, OnEvent_Refresh);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.UpgradeAccessorySuccess, OnEvent_Refresh);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.AccessoryPartChange, OnEvent_RefreshAccessoryStrengthCell);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.SoulEssencelvUp, OnEvent_RefreshFullWithoutResetSel);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.AccessoryOrnamentInherit, OnEvent_RefreshFullWithoutResetSel);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.AccessoryHaveAdd, OnEvent_RefreshFullWithoutResetSel);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.AccessoryOrnamentGradeUp, OnEvent_RefreshFullWithoutResetSel);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.SoulEssenceRisingStar, OnEvent_RefreshFullWithoutResetSel);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageClosed);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_txtSkill.Value = TDWordsTable.Get("ui_text_btn_skill_compare");
	}

	public override void OnOpen()
	{
		base.OnOpen();
		AudioManager.Play("Play_SFX_System_UI_General_Halfscreen_Open");
	}

	public void OnRefreshTopBar()
	{
		if (!string.IsNullOrEmpty(m_dynamicRecommend.currentModuleName))
		{
			SetRecommendTopBarVisible(visible: false);
		}
	}

	public override void OnTopChange()
	{
		base.OnTopChange();
		if (isOnTop && m_refreshLevel != ERefreshLevel.None)
		{
			RefreshLevelPage();
		}
	}

	public override void OnClose()
	{
		CloseRecommend(playAudio: false);
		m_moduleTips.Value.RegisterOnRecommendSoulEssenceClick(null);
		m_moduleSortFilter.Value.SetOnSortRuleChanged(null, null, null, null, null);
		m_btnRecommendClick.Remove = OpenRecommendTips;
		m_onClickCompare.Remove = _OnClickCompare;
		m_onClickSkill.Remove = _OnClickSkill;
		StopResetNavCoroutine();
		UIManager.popUIRTStack();
		m_refreshLevel = ERefreshLevel.None;
		m_accessoryStrengthSyncGuid = 0uL;
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.AccessoryLockChange, OnEvent_Refresh);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.EquipAccessoryChange, OnEvent_RefreshFull);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.RemoveEquipAccessory, OnEvent_RefreshFull);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.SoulEssenceSwitch, OnEvent_RefreshFull);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.SoulEssenceLockStatusChange, OnEvent_Refresh);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.UpgradeAccessorySuccess, OnEvent_Refresh);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.AccessoryPartChange, OnEvent_RefreshAccessoryStrengthCell);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.SoulEssencelvUp, OnEvent_RefreshFullWithoutResetSel);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.AccessoryOrnamentInherit, OnEvent_RefreshFullWithoutResetSel);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.AccessoryHaveAdd, OnEvent_RefreshFullWithoutResetSel);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.AccessoryOrnamentGradeUp, OnEvent_RefreshFullWithoutResetSel);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.SoulEssenceRisingStar, OnEvent_RefreshFullWithoutResetSel);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
		ClearAccessoryRecommendFilterState();
		m_accessoryFilterGuids = null;
		m_moduleSortFilter.Value.OnPublicClearFilter();
		ClearLeftTabEquipmentRedDots(m_param.isSoulEssence, m_param.accessoryType);
	}

	private void RefreshLevelPage()
	{
		if (m_accessoryStrengthSelectGuid != 0L)
		{
			m_moduleAccessoryEquipment?.SetRefreshSelectedGuid(m_accessoryStrengthSelectGuid);
		}
		switch (m_refreshLevel)
		{
		case ERefreshLevel.Refresh:
			_RefreshPage(initSelect: false, resetAccessoryFilter: false, resetSel: false);
			m_moduleTips.Value.RefreshData();
			break;
		case ERefreshLevel.RefreshFullWithSel:
			_RefreshPage(initSelect: true, resetAccessoryFilter: false, resetSel: false);
			m_moduleTips.Value.RefreshData();
			_RefreshTab(preserveSelectedItem: true);
			break;
		case ERefreshLevel.RefreshFull:
			_RefreshPage(initSelect: true);
			m_moduleTips.Value.RefreshData();
			_RefreshTab();
			break;
		}
		m_refreshLevel = ERefreshLevel.None;
		m_accessoryStrengthSelectGuid = 0uL;
	}

	public void RecordAccessoryStrengthSelectGuid(ulong guid)
	{
		m_accessoryStrengthSelectGuid = guid;
		m_accessoryStrengthSyncGuid = guid;
	}

	private void OnPageClosed(EUIStatus status, VarList args)
	{
		if (!(args.GetString(0) != "pageAccessoryStrength"))
		{
			if (m_refreshLevel != ERefreshLevel.None)
			{
				RefreshLevelPage();
			}
			else
			{
				m_accessoryStrengthSelectGuid = 0uL;
			}
		}
	}

	private void _RefreshPage(bool initSelect, bool resetAccessoryFilter = false, bool resetSel = true)
	{
		if (m_param.isSoulEssence)
		{
			if (m_moduleSoulessenceEquipment == null || !m_dynamic.HasModule("moduleSoulEssenceEquipment"))
			{
				RegisterModuleInternal<ModuleSoulEssenceEquipment>("moduleSoulEssenceEquipment", "UI/Pages/SoulEssence/moduleSoulEssenceEquipment");
			}
			m_dynamic.SetModuleActive("moduleSoulEssenceEquipment", active: true);
		}
		else
		{
			if (m_moduleAccessoryEquipment == null || !m_dynamic.HasModule("moduleAccessoryEquipment"))
			{
				RegisterModuleInternal<ModuleAccessoryEquipment>("moduleAccessoryEquipment", "UI/Pages/SoulEssence/moduleAccessoryEquipment");
			}
			m_dynamic.SetModuleActive("moduleAccessoryEquipment", active: true);
		}
		m_moduleSortFilter.Value.SetIsSoulEssenceType(m_param.isSoulEssence);
		OnRefreshFilterTipsNodeSate();
		if (m_param.isSoulEssence)
		{
			m_isAccessoryRecommendChange = false;
			m_moduleSoulessenceEquipment?.RefreshSoulEssenceMoudle(m_param.heroGuid, initSelect);
		}
		else
		{
			m_moduleAccessoryEquipment?.RestoreFilterState(m_accessoryFilterGuids);
			m_moduleAccessoryEquipment?.RefreshAccessoryMoudle(m_param.heroGuid, m_param.accessoryType, initSelect, resetAccessoryFilter, resetSel);
			if (!resetAccessoryFilter)
			{
				ApplySavedAccessoryRecommendFilter();
			}
		}
		m_isAccessoryRecommendChange = !m_param.isSoulEssence && m_isLastAccessoryRecommendChange;
		OnRefreshFilterTipsNodeSate();
	}

	private void _RefreshTab(bool preserveSelectedItem = false)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
		for (int i = 0; i < m_tabDataList.Count; i++)
		{
			luaTable.Set(i + 1, m_tabDataList.get_Item(i));
			LuaTable luaTable3 = LuaManager.GetLuaEnv().NewTable();
			luaTable3.Set("HasEquip", _GetHasEquip(i == 0, i));
			luaTable2.Set(i + 1, luaTable3);
		}
		int num = ((!m_param.isSoulEssence) ? m_param.accessoryType : 0);
		int selectedTabId = m_tabDataList.get_Item(num);
		bool keepSelectedItemForCurrentTab = preserveSelectedItem;
		m_firstTabModule.scriptObject.DoAction<LuaTable, Action<int>, int, object, LuaTable, LuaTable>("setData", luaTable, (int tab) =>
		{
			bool resetSel = !keepSelectedItemForCurrentTab || tab != selectedTabId;
			keepSelectedItemForCurrentTab = false;
			_OnTabClicked(tab == m_tabDataList.get_Item(0), m_tabDataList.IndexOf(tab), resetSel);
			AudioManager.Play("Play_SFX_System_UI_Bag_Tab_Click");
		}, num + 1, null, null, luaTable2);
	}

	private void _OnSoulessenceSelected(int guid, int itemId = 0)
	{
		if (CheckSelectItem(DataConst.ResType.soulessence, guid))
		{
			m_moduleTips.Value.SetData(new ModuleAccessorySoulEssenceTipsNewParams
			{
				selectHero = m_param.heroGuid,
				itemType = 9,
				guid = guid,
				itemId = ((guid != 0) ? AzurWorld.SoulEssenceMgr.getsoulessenceItem(guid).soulEssenceId : 0)
			});
			if (itemId <= 0)
			{
				m_moduleQualityNode.Value?.SetActive(isActive: false);
				return;
			}
			m_moduleQualityNode.Value?.SetActive(isActive: true);
			m_moduleQualityNode.Value?.ShowSoulEssence(itemId);
			_PlaySelectItem();
		}
	}

	private void _OnAccessorySelected(ulong guid)
	{
		if (CheckSelectItem(DataConst.ResType.accessory, (int)guid))
		{
			m_moduleTips.Value.SetData(new ModuleAccessorySoulEssenceTipsNewParams
			{
				selectHero = m_param.heroGuid,
				itemType = 15,
				guid = (int)guid,
				itemId = ((guid != 0L) ? AzurWorld.AccessoryMgr.getAccessory((int)guid).accessoryId : 0)
			});
			if (guid == 0)
			{
				m_moduleQualityNode.Value?.SetActive(isActive: false);
				return;
			}
			m_moduleQualityNode.Value?.SetActive(isActive: true);
			m_moduleQualityNode.Value?.ShowAccessory((int)guid);
			_PlaySelectItem();
		}
	}

	private void _OnRecommendSoulEssenceClicked(int itemId)
	{
		m_moduleSoulessenceEquipment?.SelectFirstSoulEssenceByItemId(itemId);
	}

	private void _OnTabClicked(bool isSoulEssence, int accessoryTabId, bool resetSel = true)
	{
		bool isSoulEssence2 = m_param.isSoulEssence;
		int accessoryType = m_param.accessoryType;
		if (isSoulEssence2 != isSoulEssence || (!isSoulEssence && !isSoulEssence2 && accessoryType != accessoryTabId))
		{
			ClearLeftTabEquipmentRedDots(isSoulEssence2, accessoryType);
		}
		m_param.isSoulEssence = isSoulEssence;
		m_param.accessoryType = accessoryTabId;
		_RefreshPage(initSelect: true, resetAccessoryFilter: false, resetSel);
		if (isSoulEssence2 != isSoulEssence)
		{
			CloseRecommend();
		}
		else if (!isSoulEssence && accessoryTabId != accessoryType && IsAccessoryRecommendShowed)
		{
			m_moduleAccessoryRecommend?.RefreshData(accessoryTabId);
			if (m_recommendSelectIndex >= 0)
			{
				m_moduleAccessoryRecommend?.RestoreRecommendSelection(m_recommendSelectIndex);
			}
		}
	}

	private void ClearLeftTabEquipmentRedDots(bool leftIsSoulEssence, int leftAccessoryType)
	{
		if (leftIsSoulEssence)
		{
			AzurWorld.SoulEssenceMgr.ClearAllSoulEssenceItemRedDots();
			return;
		}
		AzurWorld.AccessoryMgr.ClearAccessoryItemRedDotsByType(leftAccessoryType);
		AzurWorld.AccessoryMgr.MarkAccessoryStarUpSessionClearedByType(leftAccessoryType);
	}

	private void OpenRecommendTips()
	{
		if (m_isOpeningAccessoryRecommend || !string.IsNullOrEmpty(m_dynamicRecommend.currentModuleName))
		{
			CloseRecommend();
			return;
		}
		if (m_param.isSoulEssence)
		{
			OpenSoulEssenceRecommend();
			AzurWorld.AccessoryMgr.AddWeaponRecommendPoint(m_param.heroGuid, 0, 2, AzurWorld.SoulEssenceMgr.getsoulessenceRecommend(m_param.heroGuid), null);
			return;
		}
		m_animAccessorySoulEssenceTipsNew.Stop();
		m_chainPlayerAccessorySoulEssenceEquipment.StopPlay();
		m_isOpeningAccessoryRecommend = true;
		AnimPlay root = new AnimPlay(m_animAccessorySoulEssenceTipsNew, "anim_moduleAccessorySoulEssenceTipsNew_out_Fast", 0f, OnAccessoryRecommendOutFinished);
		m_chainPlayerAccessorySoulEssenceEquipment.PlayAnimChain(root);
		AzurWorld.AccessoryMgr.AddWeaponRecommendPoint(m_param.heroGuid, 0, 1, AzurWorld.AccessoryMgr.getAccessoryRecommend(m_param.heroGuid, m_param.accessoryType), null);
	}

	private void OnAccessoryRecommendOutFinished()
	{
		if (m_isOpeningAccessoryRecommend)
		{
			m_isOpeningAccessoryRecommend = false;
			m_goAccessorySoulEssenceTipsNew.Value = false;
			OpenAccessoryRecommend();
		}
	}

	private void OnAccessoryRecommendFilterChanged(List<CellBasicItemParams> accessoryList, bool isActive, List<int> setList, int recommendIndex)
	{
		m_isRecommendFilterActive = isActive;
		m_recommendFilterAccessoryList = accessoryList;
		m_recommendFilterSetList = ((setList != null) ? new List<int>(setList) : null);
		m_recommendSelectIndex = (isActive ? recommendIndex : (-1));
		m_isAccessoryRecommendChange = isActive;
		m_isLastAccessoryRecommendChange = isActive;
		OnRefreshFilterTipsNodeSate();
		if (!isActive && !m_initFliter)
		{
			m_moduleAccessoryEquipment?.ClearRecommendFilterState();
			_RefreshPage(initSelect: true);
		}
		else
		{
			m_moduleAccessoryEquipment?.OnRecommendFilterChanged(accessoryList, isActive, setList);
		}
	}

	private void ApplySavedAccessoryRecommendFilter()
	{
		if (m_isRecommendFilterActive)
		{
			m_moduleAccessoryEquipment?.OnRecommendFilterChanged(m_recommendFilterAccessoryList, isRecommend: true, m_recommendFilterSetList);
			OnRefreshFilterTipsNodeSate();
		}
	}

	private void ClearAccessoryRecommendFilterState()
	{
		m_recommendFilterAccessoryList = null;
		m_recommendFilterSetList = null;
		m_isRecommendFilterActive = false;
		m_recommendSelectIndex = -1;
		m_isAccessoryRecommendChange = false;
		m_isLastAccessoryRecommendChange = false;
		m_filterOption = null;
	}

	private static Dictionary<ModuleAccessorySmeltingSortFilter.EFilterType, List<int>> CloneAccessoryRecommendFilterMap(Dictionary<ModuleAccessorySmeltingSortFilter.EFilterType, List<int>> source)
	{
		Dictionary<ModuleAccessorySmeltingSortFilter.EFilterType, List<int>> dictionary = new Dictionary<ModuleAccessorySmeltingSortFilter.EFilterType, List<int>>(source.Count);
		foreach (KeyValuePair<ModuleAccessorySmeltingSortFilter.EFilterType, List<int>> item in source)
		{
			dictionary.set_Item(item.Key, (item.Value != null) ? new List<int>(item.Value) : null);
		}
		return dictionary;
	}

	private void OnRefreshFilterTipsNodeSate()
	{
		bool flag = m_isAccessoryRecommendChange && !m_param.isSoulEssence;
		m_goEquipRecommendIconSelect.Value = flag;
		m_goEquipRecommendIcon.Value = !flag;
		m_colorBtnContent.Value = (flag ? UColor.HEXtoColor("#e78a12") : UColor.HEXtoColor("#565756"));
		if (flag)
		{
			TDAccessoryRecommend tDAccessoryRecommend = TDAccessoryRecommendTable.GetDataByHeroConfigId(AzurWorld.heroMgr.GetHero(m_param.heroGuid).configId).get_Item(m_recommendSelectIndex);
			m_moduleSortFilter.Value.OnCloseFilterTips();
			m_moduleSortFilter.Value.OnSetTipsNodeState(flag, TDWordsTable.GetData("ui_accessory_recommend_btn").words.value + "<color=#E38914>【" + tDAccessoryRecommend.caseName.value + "】</color>");
		}
		else
		{
			m_moduleSortFilter.Value.OnSetTipsNodeState(state: false, string.Empty);
		}
	}

	private void RegisterModule()
	{
		m_dynamic.AddToggleModuleDef("moduleAccessoryEquipment", "UI/Pages/SoulEssence/moduleAccessoryEquipment");
		m_dynamic.AddToggleModuleDef("moduleSoulEssenceEquipment", "UI/Pages/SoulEssence/moduleSoulEssenceEquipment");
		m_dynamicRecommend.AddToggleModuleDef("moduleSoulEssenceRecommend", "UI/Pages/SoulEssence/ModuleSoulEssenceRecommend");
		m_dynamicRecommend.AddToggleModuleDef("moduleAccessoryRecommend", "UI/Pages/SoulEssence/moduleAccessoryRecommend");
	}

	private void OpenAccessoryRecommend()
	{
		m_dynamicRecommend.SetCurrentModuleByKey(this, "moduleAccessoryRecommend", ELPrefabLoadType.ForceSync, (ModuleAccessoryRecommend module) =>
		{
			m_moduleAccessoryRecommend = module;
			if (module == null)
			{
				PlayRecommendCloseAnimation();
			}
			else
			{
				ModuleAccessoryRecommendParams moduleAccessoryRecommendParams = ClassManager.Get<ModuleAccessoryRecommendParams>();
				moduleAccessoryRecommendParams.OnReset();
				moduleAccessoryRecommendParams.heroGuid = m_param.heroGuid;
				moduleAccessoryRecommendParams.accessoryType = m_param.accessoryType;
				moduleAccessoryRecommendParams.initialRecommendIndex = m_recommendSelectIndex;
				moduleAccessoryRecommendParams.onRecommendFilterChanged = OnAccessoryRecommendFilterChanged;
				moduleAccessoryRecommendParams.onPageClose = PlayRecommendCloseAnimation;
				moduleAccessoryRecommendParams.onClearRecommendFilter = () =>
				{
					m_moduleSortFilter.Value.OnPublicClearFilter();
				};
				moduleAccessoryRecommendParams.onClickClose = () =>
				{
					CloseRecommend();
				};
				module.SetOptions(moduleAccessoryRecommendParams);
				module.Open();
				SetRecommendTopBarVisible(visible: false);
			}
		}, autoHideOthers: true, (ModuleAccessoryRecommend module) =>
		{
			if (IsAccessoryRecommendShowed)
			{
				UIPageAreaStateMachine.instance.RequireSwitchAreaByModule("moduleAccessoryRecommend", "Recommand_Default", isReplace: false, 0, 0);
			}
		});
		AudioManager.Play("Play_SFX_System_UI_General_RightPanel_Open");
	}

	private void CloseRecommend(bool playAudio = true)
	{
		if (m_isOpeningAccessoryRecommend)
		{
			m_isOpeningAccessoryRecommend = false;
			PlayRecommendCloseAnimation();
		}
		if (!string.IsNullOrEmpty(m_dynamicRecommend.currentModuleName))
		{
			string currentModuleName = m_dynamicRecommend.currentModuleName;
			string moduleAreaName = ((currentModuleName == "moduleAccessoryRecommend") ? "Recommand_Default" : "SoulEssenceRecommend_Default");
			UIPageAreaStateMachine.instance.RequireSwitchAreaByModule(currentModuleName, moduleAreaName, isReplace: false, -1, -1, isPop: true);
			if (IsAccessoryRecommendShowed)
			{
				m_moduleAccessoryRecommend?.Close();
			}
			m_dynamicRecommend.SetCurrentModule(null);
			SetRecommendTopBarVisible(visible: true);
			if (playAudio)
			{
				AudioManager.Play("Play_SFX_System_UI_General_RightPanel_Close");
			}
		}
	}

	private void PlayRecommendCloseAnimation()
	{
		m_animAccessorySoulEssenceTipsNew.Stop();
		m_chainPlayerAccessorySoulEssenceEquipment.StopPlay();
		m_goAccessorySoulEssenceTipsNew.Value = true;
		m_animAccessorySoulEssenceTipsNew.Play("anim_moduleAccessorySoulEssenceTipsNew_in_Fast");
	}

	private static void SetRecommendTopBarVisible(bool visible)
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(visible);
	}

	public void OnEsc()
	{
		UIManager.Close(name);
	}

	private void OpenSoulEssenceRecommend()
	{
		m_dynamicRecommend.SetCurrentModuleByKey(this, "moduleSoulEssenceRecommend", ELPrefabLoadType.ForceSync, (ModuleSoulEssenceRecommend module) =>
		{
			if (module != null)
			{
				ModuleSoulEssenceRecommendParams moduleSoulEssenceRecommendParams = ClassManager.Get<ModuleSoulEssenceRecommendParams>();
				moduleSoulEssenceRecommendParams.OnReset();
				moduleSoulEssenceRecommendParams.heroGuid = m_param.heroGuid;
				moduleSoulEssenceRecommendParams.onClickRecommendItem = _OnRecommendSoulEssenceClicked;
				moduleSoulEssenceRecommendParams.onClickClose = () =>
				{
					CloseRecommend();
				};
				module.SetOptions(moduleSoulEssenceRecommendParams);
				module.RefreshData();
				SetRecommendTopBarVisible(visible: false);
			}
		}, autoHideOthers: true, (ModuleSoulEssenceRecommend module) =>
		{
			if (m_dynamicRecommend.IsModuleActive("moduleSoulEssenceRecommend"))
			{
				UIPageAreaStateMachine.instance.RequireSwitchAreaByModule("moduleSoulEssenceRecommend", "SoulEssenceRecommend_Default", isReplace: false, 0, 0);
			}
		});
		AudioManager.Play("Play_SFX_System_UI_General_RightPanel_Open");
	}

	private void RegisterModuleInternal<T>(string moduleName, string prefabPath) where T : UIModule, new()
	{
		m_dynamic.RegisterModule(this, moduleName, prefabPath, ELPrefabLoadType.ForceSync, (T module) =>
		{
			if (module is ModuleAccessoryEquipment)
			{
				m_moduleAccessoryEquipment = module as ModuleAccessoryEquipment;
				m_moduleAccessoryEquipment.RegiserOnSelect(_OnAccessorySelected);
			}
			else if (module is ModuleSoulEssenceEquipment)
			{
				m_moduleSoulessenceEquipment = module as ModuleSoulEssenceEquipment;
				m_moduleSoulessenceEquipment.RegiserOnSelect(_OnSoulessenceSelected);
			}
		});
	}

	public void ResetListNavAreas()
	{
		UINavigationBinding uINavigationBinding = navigationBinding;
		if (!(uINavigationBinding == null))
		{
			uINavigationBinding.navigationEnabled = true;
			uINavigationBinding.ResetCurrentArea(0, 0);
		}
	}

	public void OnEvent_Refresh(EBagEvent events, VarList varList)
	{
		if (events == EBagEvent.SoulEssenceLockStatusChange)
		{
			bool flag = isOnTop || name == UIManager.GetTopPage(EUIGroup.Stack)?.name;
			if (m_param.isSoulEssence & flag)
			{
				m_moduleSoulessenceEquipment?.RefreshSoulEssenceLockState(varList.GetInt(0), varList.GetBool(1));
				m_moduleTips.Value.RefreshData();
			}
		}
		else if (isOnTop || (events == EBagEvent.AccessoryLockChange && name == UIManager.GetTopPage(EUIGroup.Stack)?.name))
		{
			_RefreshPage(initSelect: false, resetAccessoryFilter: false, events != EBagEvent.UpgradeAccessorySuccess && events != EBagEvent.AccessoryLockChange);
			m_moduleTips.Value.RefreshData();
			if (!m_param.isSoulEssence)
			{
				AzurWorld.AccessoryMgr.RefreshAccessoryStarUpRedDots();
			}
		}
		else if (m_refreshLevel < ERefreshLevel.Refresh)
		{
			m_refreshLevel = ERefreshLevel.Refresh;
		}
	}

	private void OnEvent_RefreshAccessoryStrengthCell(EBagEvent events, VarList varList)
	{
		if (m_accessoryStrengthSyncGuid != 0L && varList.GetObject(1) is List<int> list && list.Contains((int)m_accessoryStrengthSyncGuid))
		{
			m_moduleAccessoryEquipment?.RefreshAccessoryCell(m_accessoryStrengthSyncGuid);
		}
	}

	public void OnEvent_RefreshFull(EBagEvent events, VarList varList)
	{
		if (m_refreshLevel < ERefreshLevel.RefreshFull)
		{
			m_refreshLevel = ERefreshLevel.RefreshFull;
		}
		if (isShowed && events != EBagEvent.AccessoryHaveAdd)
		{
			RefreshLevelPage();
		}
		if (events == EBagEvent.EquipAccessoryChange && !m_param.isSoulEssence)
		{
			(m_moduleAccessoryEquipment?.navigationBinding)?.SetSelectedIndex(0, 0);
		}
	}

	public void OnEvent_RefreshFullWithoutResetSel(EBagEvent events, VarList varList)
	{
		if (m_refreshLevel < ERefreshLevel.RefreshFullWithSel)
		{
			m_refreshLevel = ERefreshLevel.RefreshFullWithSel;
		}
		m_initFliter = false;
	}

	private void _OnSortRuleChanged(EAccessorySoulEssenceSortOrder sortOrder)
	{
		if (m_param.isSoulEssence)
		{
			m_moduleSoulessenceEquipment?.SetSortOrder(sortOrder);
		}
		else
		{
			m_moduleAccessoryEquipment?.SetSortOrder(sortOrder);
		}
	}

	private void _OnRecommendToggleOff()
	{
		StopResetNavCoroutine();
		m_resetNavCoroutine = bind.uiBinding.StartCoroutine(_DelayResetNavArea());
	}

	private IEnumerator _DelayResetNavArea()
	{
		yield return null;
		UINavigationBinding uINavigationBinding = navigationBinding;
		if (!(uINavigationBinding == null))
		{
			uINavigationBinding.navigationEnabled = true;
			uINavigationBinding.ResetCurrentArea(0, 0);
		}
	}

	private void StopResetNavCoroutine()
	{
		if (m_resetNavCoroutine != null && bind != null && bind.uiBinding != null)
		{
			bind.uiBinding.StopCoroutine(m_resetNavCoroutine);
		}
		m_resetNavCoroutine = null;
	}

	private void _OnReverseChanged()
	{
		if (m_param.isSoulEssence)
		{
			m_moduleSoulessenceEquipment?.SetSortReverse();
		}
		else
		{
			m_moduleAccessoryEquipment?.SetSortReverse();
		}
	}

	private void _OnFilterChanged(HashSet<long> filterGuids)
	{
		m_accessoryFilterGuids = filterGuids;
		if (!m_param.isSoulEssence)
		{
			m_moduleAccessoryEquipment?.SetFilter(filterGuids);
		}
	}

	private void _OnSetFilterOption()
	{
		if (!m_initFliter)
		{
			m_moduleSortFilter.Value.OnSetFilterOption(null);
		}
		m_initFliter = true;
	}

	public void OnSetFilterOption(ModuleAccessorySmeltingSortFilterOption _option)
	{
		m_filterOption = _option;
	}

	private void _OnClickCompare()
	{
		m_btnCompare.ChangeNextStatus();
		m_btnSkill.ChangeStatus(0);
		m_moduleTips.Value.SetCompareInfo(m_btnCompare.CurSelected != 0, m_btnSkill.CurSelected != 0);
	}

	private void _OnClickSkill()
	{
		m_btnSkill.ChangeNextStatus();
		m_btnCompare.ChangeStatus(0);
		m_moduleTips.Value.SetCompareInfo(m_btnCompare.CurSelected != 0, m_btnSkill.CurSelected != 0);
	}

	private void _OnClickRecommendCloseTips()
	{
		ModuleAccessoryRecommend moduleAccessoryRecommend = (IsAccessoryRecommendShowed ? m_moduleAccessoryRecommend : null);
		if (m_recommendSelectIndex >= 0)
		{
			moduleAccessoryRecommend?.OnRefreshAccessoryState(m_recommendSelectIndex);
		}
		m_moduleAccessoryRecommend?.ClearRecommendSelection();
		m_recommendFilterAccessoryList = null;
		m_recommendFilterSetList = null;
		m_recommendSelectIndex = -1;
		m_isRecommendFilterActive = false;
		m_isAccessoryRecommendChange = false;
		m_isLastAccessoryRecommendChange = false;
		OnRefreshFilterTipsNodeSate();
		if (moduleAccessoryRecommend == null)
		{
			_RefreshPage(initSelect: true, resetAccessoryFilter: true);
			ApplySavedAccessoryRecommendFilter();
		}
	}

	private bool _GetHasEquip(bool isSoulEssence, int accessoryTabId = 0)
	{
		if (isSoulEssence)
		{
			return AzurWorld.playerMgr.myPlayerData.heroData.GetHero(m_param.heroGuid).soulEssenceGuid != 0;
		}
		List<int> accessoryGuidList = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(m_param.heroGuid).accessoryGuidList;
		if (accessoryTabId <= accessoryGuidList.Count)
		{
			return accessoryGuidList.get_Item(accessoryTabId - 1) != 0;
		}
		return false;
	}

	private bool CheckSelectItem(DataConst.ResType type, int guid)
	{
		if (m_selectGuid == guid && m_selectType == type)
		{
			return false;
		}
		m_selectGuid = guid;
		m_selectType = type;
		return true;
	}

	private void _PlaySelectItem()
	{
		if (!m_anim.IsPlaying("anim_accessorybaseinfo_open"))
		{
			string animation = "anim_accessoryTipsNew_switch";
			AnimationState animationState = m_anim.get_Item(animation);
			if (animationState != null)
			{
				m_anim.Stop(animation);
				animationState.time = 0f;
			}
			m_anim.Play(animation);
		}
	}
}
