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

public sealed class SoulStoneDesTask(string _1) : UITask(typeof(SoulStoneDesTask).Name)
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

	public static SoulStoneDesTask StartTask(WeaponInfo _1, int _1, UIIntent _1, ItemForgeMode _1, Action _1 = null, CharacterDetailDataType _1 = CharacterDetailDataType.Normal, EquipSeparatorType _1 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_JingHunInfo_Open");
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SoulStoneDesTask).Name);
		uIIntentCustom.SetParam("WeaponInfo", _1);
		uIIntentCustom.SetParam("SlotIndex", _1);
		uIIntentCustom.SetParam("ReturnIntent", _1);
		uIIntentCustom.SetParam("ParamGotoAction", _1);
		uIIntentCustom.SetParam("ForgeInfoMode", _1);
		uIIntentCustom.SetParam("ParamCharDataType", _1);
		uIIntentCustom.SetParam("equipType", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is SoulStoneDesTask soulStoneDesTask))
		{
			Debug.LogError("start CharacterEquipForgeUITask error! ");
			return null;
		}
		soulStoneDesTask.OnChange = null;
		soulStoneDesTask.OnUnLoad = null;
		soulStoneDesTask.OnCloseUI = null;
		return soulStoneDesTask;
	}

	public static SoulStoneDesTask StartTask(WeaponInfo _1, int _1, SoulItemInfo _1, UIIntent _1, Action _1 = null, CharacterDetailDataType _1 = CharacterDetailDataType.Normal, EquipSeparatorType _1 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_JingHunInfo_Open");
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SoulStoneDesTask).Name);
		uIIntentCustom.SetParam("WeaponInfo", _1);
		uIIntentCustom.SetParam("SlotIndex", _1);
		uIIntentCustom.SetParam("ReturnIntent", _1);
		uIIntentCustom.SetParam("ParamItemInfo", _1);
		uIIntentCustom.SetParam("ForgeInfoMode", ItemForgeMode.WeaponSoulInsertMode);
		uIIntentCustom.SetParam("ParamGotoAction", _1);
		uIIntentCustom.SetParam("ParamCharDataType", _1);
		uIIntentCustom.SetParam("equipType", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is SoulStoneDesTask soulStoneDesTask))
		{
			Debug.LogError("start CharacterEquipForgeUITask error! ");
			return null;
		}
		soulStoneDesTask.OnChange = null;
		soulStoneDesTask.OnUnLoad = null;
		soulStoneDesTask.OnCloseUI = null;
		return soulStoneDesTask;
	}

	public static SoulStoneDesTask StartTask(WeaponInstanceInfo _1, int _1, UIIntent _1, GameObject _1, ItemForgeMode _1, Action _1 = null, CharacterDetailDataType _1 = CharacterDetailDataType.Normal, EquipSeparatorType _1 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_JingHunInfo_Open");
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SoulStoneDesTask).Name);
		uIIntentCustom.SetParam("WeaponInsInfo", _1);
		uIIntentCustom.SetParam("SlotIndex", _1);
		uIIntentCustom.SetParam("ReturnIntent", _1);
		uIIntentCustom.SetParam("ParamGotoAction", _1);
		uIIntentCustom.SetParam("ForgeInfoMode", _1);
		uIIntentCustom.SetParam("ParamPosObj", _1);
		uIIntentCustom.SetParam("ParamCharDataType", _1);
		uIIntentCustom.SetParam("equipType", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is SoulStoneDesTask soulStoneDesTask))
		{
			Debug.LogError("start CharacterEquipForgeUITask error! ");
			return null;
		}
		soulStoneDesTask.OnChange = null;
		soulStoneDesTask.OnUnLoad = null;
		soulStoneDesTask.OnCloseUI = null;
		return soulStoneDesTask;
	}

	public static SoulStoneDesTask StartTaskPlanInsertCompare(SoulPlanInfo _1, int _1, SoulItemInfo _1, UIIntent _1, ItemForgeMode _1, Action _1 = null, CharacterDetailDataType _1 = CharacterDetailDataType.Normal, EquipSeparatorType _1 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_JingHunInfo_Open");
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SoulStoneDesTask).Name);
		uIIntentCustom.SetParam("PlanInfo", _1);
		uIIntentCustom.SetParam("SlotIndex", _1);
		uIIntentCustom.SetParam("ParamItemInfo", _1);
		uIIntentCustom.SetParam("ForgeInfoMode", _1);
		uIIntentCustom.SetParam("ParamCharDataType", _1);
		uIIntentCustom.SetParam("equipType", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is SoulStoneDesTask soulStoneDesTask))
		{
			Debug.LogError("start CharacterEquipForgeUITask error! ");
			return null;
		}
		soulStoneDesTask.OnChange = null;
		soulStoneDesTask.OnUnLoad = null;
		soulStoneDesTask.OnCloseUI = null;
		return soulStoneDesTask;
	}

	public static SoulStoneDesTask StartTaskPlanWeaponCompare(SoulPlanInfo _1, int _1, WeaponInfo _1, UIIntent _1, ItemForgeMode _1, Action _1 = null, CharacterDetailDataType _1 = CharacterDetailDataType.Normal, EquipSeparatorType _1 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_JingHunInfo_Open");
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SoulStoneDesTask).Name);
		uIIntentCustom.SetParam("PlanInfo", _1);
		uIIntentCustom.SetParam("SlotIndex", _1);
		uIIntentCustom.SetParam("WeaponInfo", _1);
		uIIntentCustom.SetParam("ForgeInfoMode", _1);
		uIIntentCustom.SetParam("ParamCharDataType", _1);
		uIIntentCustom.SetParam("equipType", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is SoulStoneDesTask soulStoneDesTask))
		{
			Debug.LogError("start CharacterEquipForgeUITask error! ");
			return null;
		}
		soulStoneDesTask.OnChange = null;
		soulStoneDesTask.OnUnLoad = null;
		soulStoneDesTask.OnCloseUI = null;
		return soulStoneDesTask;
	}

	public static SoulStoneDesTask StartTask(SoulItemInfo _1, SoulItemInfo _1, UIIntent _1, ItemForgeMode _1, CharacterDetailDataType _1 = CharacterDetailDataType.Normal, EquipSeparatorType _1 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_JingHunInfo_Open");
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SoulStoneDesTask).Name);
		uIIntentCustom.SetParam("ParamItemInfoL", _1);
		uIIntentCustom.SetParam("ParamItemInfoR", _1);
		uIIntentCustom.SetParam("ForgeInfoMode", _1);
		uIIntentCustom.SetParam("ParamCharDataType", _1);
		uIIntentCustom.SetParam("equipType", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is SoulStoneDesTask soulStoneDesTask))
		{
			Debug.LogError("start CharacterEquipForgeUITask error! ");
			return null;
		}
		soulStoneDesTask.OnChange = null;
		soulStoneDesTask.OnUnLoad = null;
		soulStoneDesTask.OnCloseUI = null;
		return soulStoneDesTask;
	}

	public static SoulStoneDesTask StartTask(SoulItemInfo _1, GameObject _1, ItemForgeMode _1 = ItemForgeMode.SoulTipMode, UIIntent _1 = null, CharacterDetailDataType _1 = CharacterDetailDataType.Normal, EquipSeparatorType _1 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_JingHunInfo_Open");
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SoulStoneDesTask).Name);
		uIIntentCustom.SetParam("ParamItemInfo", _1);
		uIIntentCustom.SetParam("ParamPosObj", _1);
		uIIntentCustom.SetParam("ForgeInfoMode", _1);
		uIIntentCustom.SetParam("ReturnIntent", _1);
		uIIntentCustom.SetParam("ParamCharDataType", _1);
		uIIntentCustom.SetParam("equipType", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is SoulStoneDesTask soulStoneDesTask))
		{
			Debug.LogError("start CharacterEquipForgeUITask error! ");
			return null;
		}
		soulStoneDesTask.OnChange = null;
		soulStoneDesTask.OnUnLoad = null;
		soulStoneDesTask.OnCloseUI = null;
		return soulStoneDesTask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromIntent(_1 as UIIntentCustom);
		GetPipeLineCtx().m_blockGlobalUIInput = false;
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitDataFromIntent(_1 as UIIntentCustom);
		GetPipeLineCtx().m_blockGlobalUIInput = false;
		return base.OnResume(_1, _1);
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

	private void CollectSoulMat(List<string> _1)
	{
		if (m_weaponInfo != null)
		{
			SoulItemInfo soulItemInfoBySlotIndex = CharacterUtil.GetSoulItemInfoBySlotIndex(m_weaponInfo, m_slotIndex);
			if (soulItemInfoBySlotIndex != null)
			{
				CollectSprite(_1, soulItemInfoBySlotIndex.Config.Icon);
			}
		}
		else if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			SoulItemInfo classParam = uIIntentCustom.GetClassParam<SoulItemInfo>("ParamItemInfo");
			if (classParam != null)
			{
				CollectSprite(_1, classParam.Config.Icon);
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

	public void OnBackPenetratorClick(PointerEventData _1)
	{
		OnClose(null, _1);
	}

	public void OnBackPenetratorDragStep(PointerEventData _1, int _1)
	{
		if (OnDragStep != null)
		{
			OnDragStep(_1, _1);
		}
	}

	private void OnClose(UIControllerBase _1, PointerEventData _1)
	{
		CleanCache();
		Pause();
		if (OnCloseUI != null)
		{
			OnCloseUI(_1);
		}
	}

	protected override void UpdateView()
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
			{
				PlayUIProcess(m_mainCtrl.CreateShowUIProcess(), m_curMode != ItemForgeMode.SoulTipMode);
			}
			m_mainCtrl.CharDetailType = m_charDetailType;
			m_mainCtrl.EquipType = m_equipType;
			Show(uIIntentCustom);
		}
	}

	public void Show(UIIntentCustom _1)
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
			SoulItemInfo classParam = _1.GetClassParam<SoulItemInfo>("ParamItemInfo");
			GameObject classParam2 = _1.GetClassParam<GameObject>("ParamPosObj");
			m_mainCtrl.ShowSoulTipDesc(classParam, classParam2, _1: true, classParam.InstanceId > 0);
		}
		else if (m_curMode == ItemForgeMode.WeaponSoulInsertMode)
		{
			SoulItemInfo classParam3 = _1.GetClassParam<SoulItemInfo>("ParamItemInfo");
			m_mainCtrl.ShowSoulViewInsertMode(m_weaponInfo, m_slotIndex, classParam3, m_charDetailType);
		}
		else if (m_curMode == ItemForgeMode.SoulTipRwdMode)
		{
			SoulItemInfo classParam4 = _1.GetClassParam<SoulItemInfo>("ParamItemInfo");
			GameObject classParam5 = _1.GetClassParam<GameObject>("ParamPosObj");
			m_mainCtrl.ShowSoulTipDesc(classParam4, classParam5, _1: false, classParam4.InstanceId > 0);
		}
		else if (m_curMode == ItemForgeMode.WeaponSoulModeNoOp)
		{
			if (m_weaponInsInfo != null)
			{
				GameObject classParam6 = _1.GetClassParam<GameObject>("ParamPosObj");
				m_mainCtrl.ShowSoulViewInWeaponInstanceMode(m_weaponInsInfo, m_slotIndex, classParam6);
			}
			else
			{
				m_mainCtrl.ShowSoulViewInWeaponMode(m_weaponInfo, m_slotIndex, m_charDetailType, _1: false);
			}
		}
		else if (m_curMode == ItemForgeMode.SoulPlanCompare)
		{
			SoulPlanInfo classParam7 = _1.GetClassParam<SoulPlanInfo>("PlanInfo");
			if (classParam7 != null)
			{
				if (m_weaponInfo != null)
				{
					m_mainCtrl.ShowSoulViewPlanCompareMode(classParam7, m_slotIndex, m_weaponInfo);
					return;
				}
				SoulItemInfo classParam8 = _1.GetClassParam<SoulItemInfo>("ParamItemInfo");
				m_mainCtrl.ShowSoulViewPlanInsertMode(classParam7, m_slotIndex, classParam8);
			}
		}
		else if (m_curMode == ItemForgeMode.SoulMergeMode)
		{
			SoulItemInfo classParam9 = _1.GetClassParam<SoulItemInfo>("ParamItemInfoL");
			SoulItemInfo classParam10 = _1.GetClassParam<SoulItemInfo>("ParamItemInfoR");
			m_mainCtrl.ShowSoulViewCompareMerge(classParam9, classParam10);
		}
		else if (m_curMode == ItemForgeMode.SoulArrangeMode)
		{
			SoulItemInfo classParam11 = _1.GetClassParam<SoulItemInfo>("ParamItemInfo");
			GameObject classParam12 = _1.GetClassParam<GameObject>("ParamPosObj");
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

	private void EquipmentDescTipsUIController_OnRefine(SoulItemInfo _1)
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			Pause();
			UIIntent classParam = uIIntentCustom.GetClassParam<UIIntent>("ReturnIntent");
			Action classParam2 = uIIntentCustom.GetClassParam<Action>("ParamGotoAction");
			SoulPropRefineUITask.StartTask(_1.InstanceId, classParam);
			classParam2?.Invoke();
		}
	}

	private void EquipmentDescTipsUIController_OnSoul(SoulItemInfo _1)
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			Pause();
			UIIntent classParam = uIIntentCustom.GetClassParam<UIIntent>("ReturnIntent");
			Action classParam2 = uIIntentCustom.GetClassParam<Action>("ParamGotoAction");
			SoulIntensifyUITask.StartTask(_1, classParam);
			classParam2?.Invoke();
		}
	}

	private void InitDataFromIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_weaponInsInfo = null;
			m_weaponInfo = null;
			if (_1.TryGetParam("WeaponInfo", out var _2))
			{
				m_weaponInfo = _2 as WeaponInfo;
			}
			if (_1.TryGetParam("WeaponInsInfo", out _2))
			{
				m_weaponInsInfo = _2 as WeaponInstanceInfo;
			}
			if (_1.TryGetParam("SlotIndex", out _2))
			{
				m_slotIndex = (int)_2;
			}
			if (_1.TryGetParam("ForgeInfoMode", out _2))
			{
				m_curMode = (ItemForgeMode)_2;
			}
			m_charDetailType = _1.GetStructParam<CharacterDetailDataType>("ParamCharDataType");
			m_equipType = _1.GetStructParam<EquipSeparatorType>("equipType");
			if (m_equipType != EquipSeparatorType.EquipSeparatorType_Unknow)
			{
				EquipSeparatorWrapper.EnterEquipSeparator(Name, m_equipType);
			}
		}
	}
}
