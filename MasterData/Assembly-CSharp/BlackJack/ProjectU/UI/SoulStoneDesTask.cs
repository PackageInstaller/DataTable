using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public sealed class SoulStoneDesTask(string p1) : UITask(typeof(SoulStoneDesTask).Name)
{
	public enum ItemForgeMode
	{
		WeaponSoulMode,
		SoulTipMode,
		SoulTipRwdMode,
		WeaponSoulInsertMode,
		WeaponSoulModeNoOp,
		SoulPlanCompare,
		SoulMergeMode,
		SoulArrangeMode
	}

	private const string ParamItemInfoLeft = "ParamItemInfoL";

	private const string ParamItemInfoRight = "ParamItemInfoR";

	private const string ParamItemInfo = "ParamItemInfo";

	private const string ParamPosObj = "ParamPosObj";

	private const string ParamShowBtn = "ParamShowBtn";

	public Action<PointerEventData> OnCloseUI;

	public Action<PointerEventData, int> OnDragStep;

	public Action OnUnLoad;

	public Action OnChange;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ItemSoulDescUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/SoulDescInfoPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ItemSoulDescUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SoulStoneDesUICtrl"),
			m_ctrlName = "SoulStoneDesUICtrl"
		}
	};

	private const string ParamWeaponInfo = "WeaponInfo";

	private const string ParamWeaponInsInfo = "WeaponInsInfo";

	private const string ParamReturnIntent = "ReturnIntent";

	private const string ParamSlotIndex = "SlotIndex";

	private const string ParamGotoAction = "ParamGotoAction";

	private const string ParamCharDataType = "ParamCharDataType";

	private const string ParamEquipType = "equipType";

	private const string ParamPlanInfo = "PlanInfo";

	private const string ParamForgeInfoMode = "ForgeInfoMode";

	private SoulStoneDesUICtrl m_mainCtrl;

	private WeaponInfo m_weaponInfo;

	private WeaponInstanceInfo m_weaponInsInfo;

	private int m_slotIndex;

	private CharacterDetailDataType m_charDetailType;

	private EquipSeparatorType m_equipType;

	private ItemForgeMode m_curMode;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SoulStoneDesTask StartTask(WeaponInfo p1, int p2, UIIntent p3, ItemForgeMode p4, Action p5 = null, CharacterDetailDataType p6 = CharacterDetailDataType.Normal, EquipSeparatorType p7 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_JingHunInfo_Open");
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SoulStoneDesTask).Name);
		uIIntentCustom.SetParam("WeaponInfo", p1);
		uIIntentCustom.SetParam("SlotIndex", p2);
		uIIntentCustom.SetParam("ReturnIntent", p3);
		uIIntentCustom.SetParam("ParamGotoAction", p5);
		uIIntentCustom.SetParam("ForgeInfoMode", p4);
		uIIntentCustom.SetParam("ParamCharDataType", p6);
		uIIntentCustom.SetParam("equipType", p7);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is SoulStoneDesTask soulStoneDesTask))
		{
			Debug.LogError("start CharacterEquipForgeUITask error! ");
			return null;
		}
		soulStoneDesTask.OnChange = null;
		soulStoneDesTask.OnUnLoad = null;
		soulStoneDesTask.OnCloseUI = null;
		return soulStoneDesTask;
	}

	public static SoulStoneDesTask StartTask(WeaponInfo p1, int p2, SoulItemInfo p3, UIIntent p4, Action p5 = null, CharacterDetailDataType p6 = CharacterDetailDataType.Normal, EquipSeparatorType p7 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_JingHunInfo_Open");
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SoulStoneDesTask).Name);
		uIIntentCustom.SetParam("WeaponInfo", p1);
		uIIntentCustom.SetParam("SlotIndex", p2);
		uIIntentCustom.SetParam("ReturnIntent", p4);
		uIIntentCustom.SetParam("ParamItemInfo", p3);
		uIIntentCustom.SetParam("ForgeInfoMode", ItemForgeMode.WeaponSoulInsertMode);
		uIIntentCustom.SetParam("ParamGotoAction", p5);
		uIIntentCustom.SetParam("ParamCharDataType", p6);
		uIIntentCustom.SetParam("equipType", p7);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is SoulStoneDesTask soulStoneDesTask))
		{
			Debug.LogError("start CharacterEquipForgeUITask error! ");
			return null;
		}
		soulStoneDesTask.OnChange = null;
		soulStoneDesTask.OnUnLoad = null;
		soulStoneDesTask.OnCloseUI = null;
		return soulStoneDesTask;
	}

	public static SoulStoneDesTask StartTask(WeaponInstanceInfo p1, int p2, UIIntent p3, GameObject p4, ItemForgeMode p5, Action p6 = null, CharacterDetailDataType p7 = CharacterDetailDataType.Normal, EquipSeparatorType p8 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_JingHunInfo_Open");
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SoulStoneDesTask).Name);
		uIIntentCustom.SetParam("WeaponInsInfo", p1);
		uIIntentCustom.SetParam("SlotIndex", p2);
		uIIntentCustom.SetParam("ReturnIntent", p3);
		uIIntentCustom.SetParam("ParamGotoAction", p6);
		uIIntentCustom.SetParam("ForgeInfoMode", p5);
		uIIntentCustom.SetParam("ParamPosObj", p4);
		uIIntentCustom.SetParam("ParamCharDataType", p7);
		uIIntentCustom.SetParam("equipType", p8);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is SoulStoneDesTask soulStoneDesTask))
		{
			Debug.LogError("start CharacterEquipForgeUITask error! ");
			return null;
		}
		soulStoneDesTask.OnChange = null;
		soulStoneDesTask.OnUnLoad = null;
		soulStoneDesTask.OnCloseUI = null;
		return soulStoneDesTask;
	}

	public static SoulStoneDesTask StartTaskPlanInsertCompare(SoulPlanInfo p1, int p2, SoulItemInfo p3, UIIntent p4, ItemForgeMode p5, Action p6 = null, CharacterDetailDataType p7 = CharacterDetailDataType.Normal, EquipSeparatorType p8 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_JingHunInfo_Open");
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SoulStoneDesTask).Name);
		uIIntentCustom.SetParam("PlanInfo", p1);
		uIIntentCustom.SetParam("SlotIndex", p2);
		uIIntentCustom.SetParam("ParamItemInfo", p3);
		uIIntentCustom.SetParam("ForgeInfoMode", p5);
		uIIntentCustom.SetParam("ParamCharDataType", p7);
		uIIntentCustom.SetParam("equipType", p8);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is SoulStoneDesTask soulStoneDesTask))
		{
			Debug.LogError("start CharacterEquipForgeUITask error! ");
			return null;
		}
		soulStoneDesTask.OnChange = null;
		soulStoneDesTask.OnUnLoad = null;
		soulStoneDesTask.OnCloseUI = null;
		return soulStoneDesTask;
	}

	public static SoulStoneDesTask StartTaskPlanWeaponCompare(SoulPlanInfo p1, int p2, WeaponInfo p3, UIIntent p4, ItemForgeMode p5, Action p6 = null, CharacterDetailDataType p7 = CharacterDetailDataType.Normal, EquipSeparatorType p8 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_JingHunInfo_Open");
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SoulStoneDesTask).Name);
		uIIntentCustom.SetParam("PlanInfo", p1);
		uIIntentCustom.SetParam("SlotIndex", p2);
		uIIntentCustom.SetParam("WeaponInfo", p3);
		uIIntentCustom.SetParam("ForgeInfoMode", p5);
		uIIntentCustom.SetParam("ParamCharDataType", p7);
		uIIntentCustom.SetParam("equipType", p8);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is SoulStoneDesTask soulStoneDesTask))
		{
			Debug.LogError("start CharacterEquipForgeUITask error! ");
			return null;
		}
		soulStoneDesTask.OnChange = null;
		soulStoneDesTask.OnUnLoad = null;
		soulStoneDesTask.OnCloseUI = null;
		return soulStoneDesTask;
	}

	public static SoulStoneDesTask StartTask(SoulItemInfo p1, SoulItemInfo p2, UIIntent p3, ItemForgeMode p4, CharacterDetailDataType p5 = CharacterDetailDataType.Normal, EquipSeparatorType p6 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_JingHunInfo_Open");
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SoulStoneDesTask).Name);
		uIIntentCustom.SetParam("ParamItemInfoL", p1);
		uIIntentCustom.SetParam("ParamItemInfoR", p2);
		uIIntentCustom.SetParam("ForgeInfoMode", p4);
		uIIntentCustom.SetParam("ParamCharDataType", p5);
		uIIntentCustom.SetParam("equipType", p6);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is SoulStoneDesTask soulStoneDesTask))
		{
			Debug.LogError("start CharacterEquipForgeUITask error! ");
			return null;
		}
		soulStoneDesTask.OnChange = null;
		soulStoneDesTask.OnUnLoad = null;
		soulStoneDesTask.OnCloseUI = null;
		return soulStoneDesTask;
	}

	public static SoulStoneDesTask StartTask(SoulItemInfo p1, GameObject p2, ItemForgeMode p3 = ItemForgeMode.SoulTipMode, UIIntent p4 = null, CharacterDetailDataType p5 = CharacterDetailDataType.Normal, EquipSeparatorType p6 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_JingHunInfo_Open");
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SoulStoneDesTask).Name);
		uIIntentCustom.SetParam("ParamItemInfo", p1);
		uIIntentCustom.SetParam("ParamPosObj", p2);
		uIIntentCustom.SetParam("ForgeInfoMode", p3);
		uIIntentCustom.SetParam("ReturnIntent", p4);
		uIIntentCustom.SetParam("ParamCharDataType", p5);
		uIIntentCustom.SetParam("equipType", p6);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is SoulStoneDesTask soulStoneDesTask))
		{
			Debug.LogError("start CharacterEquipForgeUITask error! ");
			return null;
		}
		soulStoneDesTask.OnChange = null;
		soulStoneDesTask.OnUnLoad = null;
		soulStoneDesTask.OnCloseUI = null;
		return soulStoneDesTask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitDataFromIntent(p1 as UIIntentCustom);
		GetPipeLineCtx().m_blockGlobalUIInput = false;
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitDataFromIntent(p1 as UIIntentCustom);
		GetPipeLineCtx().m_blockGlobalUIInput = false;
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		CollectSoulMat(list);
		return list;
	}

	private void CollectSoulMat(List<string> p1)
	{
		if (m_weaponInfo != null)
		{
			SoulItemInfo soulItemInfoBySlotIndex = CharacterUtil.GetSoulItemInfoBySlotIndex(m_weaponInfo, m_slotIndex);
			if (soulItemInfoBySlotIndex != null)
			{
				CollectSprite(p1, soulItemInfoBySlotIndex.Config.Icon);
			}
		}
		else if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			SoulItemInfo classParam = uIIntentCustom.GetClassParam<SoulItemInfo>("ParamItemInfo");
			if (classParam != null)
			{
				CollectSprite(p1, classParam.Config.Icon);
			}
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 150);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as SoulStoneDesUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnUnLoadCb += EquipmentDescTipsUIController_OnUnLoad;
			m_mainCtrl.EventOnChangeCb += EquipmentDescTipsUIController_OnChange;
			m_mainCtrl.EventOnEquiptForgeCb += EquipmentDescTipsUIController_OnSoul;
			m_mainCtrl.EventOnEquiptRefineCb += EquipmentDescTipsUIController_OnRefine;
			m_mainCtrl.EventOnInsertCb += EquipmentDescTipsUIController_OnChange;
			m_mainCtrl.m_ClickPenetrator.OnClick = OnBackPenetratorClick;
			m_mainCtrl.m_ClickPenetrator.OnDragStep = OnBackPenetratorDragStep;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnUnLoadCb -= EquipmentDescTipsUIController_OnUnLoad;
			m_mainCtrl.EventOnChangeCb -= EquipmentDescTipsUIController_OnChange;
			m_mainCtrl.EventOnEquiptForgeCb -= EquipmentDescTipsUIController_OnSoul;
			m_mainCtrl.EventOnEquiptRefineCb -= EquipmentDescTipsUIController_OnRefine;
			m_mainCtrl.EventOnInsertCb -= EquipmentDescTipsUIController_OnChange;
		}
	}

	public void OnBackPenetratorClick(PointerEventData p1)
	{
		OnClose(null, p1);
	}

	public void OnBackPenetratorDragStep(PointerEventData p1, int p2)
	{
		if (OnDragStep != null)
		{
			OnDragStep(p1, p2);
		}
	}

	private void OnClose(UIControllerBase p1, PointerEventData p2)
	{
		CleanCache();
		Pause();
		if (OnCloseUI != null)
		{
			OnCloseUI(p2);
		}
	}

	protected override void UpdateView()
	{
		if (m_currIntent is UIIntentCustom p)
		{
			if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
			{
				PlayUIProcess(m_mainCtrl.CreateShowUIProcess(), m_curMode != ItemForgeMode.SoulTipMode);
			}
			m_mainCtrl.CharDetailType = m_charDetailType;
			m_mainCtrl.EquipType = m_equipType;
			Show(p);
		}
	}

	public void Show(UIIntentCustom p1)
	{
		if (m_curMode == ItemForgeMode.WeaponSoulMode)
		{
			m_mainCtrl.ShowSoulViewInWeaponMode(m_weaponInfo, m_slotIndex, m_charDetailType);
		}
		else if (m_curMode == ItemForgeMode.SoulTipMode)
		{
			if (m_weaponInfo != null)
			{
				m_mainCtrl.ShowSoulViewTipInWeaponMode(m_weaponInfo, m_slotIndex);
				return;
			}
			SoulItemInfo classParam = p1.GetClassParam<SoulItemInfo>("ParamItemInfo");
			GameObject classParam2 = p1.GetClassParam<GameObject>("ParamPosObj");
			m_mainCtrl.ShowSoulTipDesc(classParam, classParam2, p3: true, classParam.InstanceId > 0);
		}
		else if (m_curMode == ItemForgeMode.WeaponSoulInsertMode)
		{
			SoulItemInfo classParam3 = p1.GetClassParam<SoulItemInfo>("ParamItemInfo");
			m_mainCtrl.ShowSoulViewInsertMode(m_weaponInfo, m_slotIndex, classParam3, m_charDetailType);
		}
		else if (m_curMode == ItemForgeMode.SoulTipRwdMode)
		{
			SoulItemInfo classParam4 = p1.GetClassParam<SoulItemInfo>("ParamItemInfo");
			GameObject classParam5 = p1.GetClassParam<GameObject>("ParamPosObj");
			m_mainCtrl.ShowSoulTipDesc(classParam4, classParam5, p3: false, classParam4.InstanceId > 0);
		}
		else if (m_curMode == ItemForgeMode.WeaponSoulModeNoOp)
		{
			if (m_weaponInsInfo != null)
			{
				GameObject classParam6 = p1.GetClassParam<GameObject>("ParamPosObj");
				m_mainCtrl.ShowSoulViewInWeaponInstanceMode(m_weaponInsInfo, m_slotIndex, classParam6);
			}
			else
			{
				m_mainCtrl.ShowSoulViewInWeaponMode(m_weaponInfo, m_slotIndex, m_charDetailType, p4: false);
			}
		}
		else if (m_curMode == ItemForgeMode.SoulPlanCompare)
		{
			SoulPlanInfo classParam7 = p1.GetClassParam<SoulPlanInfo>("PlanInfo");
			if (classParam7 != null)
			{
				if (m_weaponInfo != null)
				{
					m_mainCtrl.ShowSoulViewPlanCompareMode(classParam7, m_slotIndex, m_weaponInfo);
					return;
				}
				SoulItemInfo classParam8 = p1.GetClassParam<SoulItemInfo>("ParamItemInfo");
				m_mainCtrl.ShowSoulViewPlanInsertMode(classParam7, m_slotIndex, classParam8);
			}
		}
		else if (m_curMode == ItemForgeMode.SoulMergeMode)
		{
			SoulItemInfo classParam9 = p1.GetClassParam<SoulItemInfo>("ParamItemInfoL");
			SoulItemInfo classParam10 = p1.GetClassParam<SoulItemInfo>("ParamItemInfoR");
			m_mainCtrl.ShowSoulViewCompareMerge(classParam9, classParam10);
		}
		else if (m_curMode == ItemForgeMode.SoulArrangeMode)
		{
			SoulItemInfo classParam11 = p1.GetClassParam<SoulItemInfo>("ParamItemInfo");
			GameObject classParam12 = p1.GetClassParam<GameObject>("ParamPosObj");
			m_mainCtrl.ShowSoulViewArrangeMode(classParam11, classParam12);
		}
	}

	protected override void PostUpdateView()
	{
		_ = m_curMode;
	}

	private void EquipmentDescTipsUIController_OnUnLoad()
	{
		if (OnUnLoad != null)
		{
			OnUnLoad();
		}
		OnClose(null, null);
	}

	private void CleanCache()
	{
		m_weaponInfo = null;
		m_slotIndex = 0;
	}

	private void EquipmentDescTipsUIController_OnChange()
	{
		if (!(m_currIntent is UIIntentCustom uIIntentCustom))
		{
			return;
		}
		Pause();
		UIIntent classParam = uIIntentCustom.GetClassParam<UIIntent>("ReturnIntent");
		Action classParam2 = uIIntentCustom.GetClassParam<Action>("ParamGotoAction");
		if (m_curMode == ItemForgeMode.SoulPlanCompare || m_curMode == ItemForgeMode.SoulMergeMode)
		{
			if (OnChange != null)
			{
				OnChange();
			}
		}
		else
		{
			if (m_weaponInfo == null)
			{
				return;
			}
			if (m_curMode == ItemForgeMode.WeaponSoulMode)
			{
				SoulInsertUITask.StartTask(m_weaponInfo, m_slotIndex, classParam);
			}
			else if (m_curMode == ItemForgeMode.WeaponSoulInsertMode && OnChange != null)
			{
				OnChange();
			}
		}
		classParam2?.Invoke();
	}

	private void EquipmentDescTipsUIController_OnRefine(SoulItemInfo p1)
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			Pause();
			UIIntent classParam = uIIntentCustom.GetClassParam<UIIntent>("ReturnIntent");
			Action classParam2 = uIIntentCustom.GetClassParam<Action>("ParamGotoAction");
			SoulPropRefineUITask.StartTask(p1.InstanceId, classParam);
			classParam2?.Invoke();
		}
	}

	private void EquipmentDescTipsUIController_OnSoul(SoulItemInfo p1)
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			Pause();
			UIIntent classParam = uIIntentCustom.GetClassParam<UIIntent>("ReturnIntent");
			Action classParam2 = uIIntentCustom.GetClassParam<Action>("ParamGotoAction");
			SoulIntensifyUITask.StartTask(p1, classParam);
			classParam2?.Invoke();
		}
	}

	private void InitDataFromIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_weaponInsInfo = null;
			m_weaponInfo = null;
			if (p1.TryGetParam("WeaponInfo", out var p2))
			{
				m_weaponInfo = p2 as WeaponInfo;
			}
			if (p1.TryGetParam("WeaponInsInfo", out p2))
			{
				m_weaponInsInfo = p2 as WeaponInstanceInfo;
			}
			if (p1.TryGetParam("SlotIndex", out p2))
			{
				m_slotIndex = (int)p2;
			}
			if (p1.TryGetParam("ForgeInfoMode", out p2))
			{
				m_curMode = (ItemForgeMode)p2;
			}
			m_charDetailType = p1.GetStructParam<CharacterDetailDataType>("ParamCharDataType");
			m_equipType = p1.GetStructParam<EquipSeparatorType>("equipType");
			if (m_equipType != EquipSeparatorType.EquipSeparatorType_Unknow)
			{
				EquipSeparatorWrapper.EnterEquipSeparator(Name, m_equipType);
			}
		}
	}
}
