using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class EnchantmentTipUITask(string _1) : UITask(typeof(EnchantmentTipUITask).Name)
{
	private const string ParamEquipInfo = "CharacterEquipInfo";

	private const string ParamTipMode = "EnchantmentTipMode";

	private const string ParamObjForPos = "GameObjectPos";

	private const string ParamLocationType = "LocationType";

	private const string ParamAction = "GameObjectAction";

	private const string ParamUnLoadAction = "GameObjectUnLoadAction";

	private const string ParamItem = "GameObjectUnLoadAction";

	private const string ParamSuitId = "SuitId";

	private const string ParamSuitPreviewItemIds = "SuitPreviewItemIds";

	private const string ParamStaticActor = "StaticActor";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "EnchantmentTipUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/TiaoZhengPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "EnchantmentTipUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.EnchantmentTipUIController"),
			m_ctrlName = "EnchantmentTipUIController"
		}
	};

	private EnchantmentTipUIController m_mainCtrl;

	private CharacterEquipInfo m_equipInfo;

	private EnchantmentTipMode m_enchantmentTipMode;

	private Action<CharacterEquipInfo> m_goToAction;

	private Action<CharacterEquipInfo, UITask> m_unLoadAction;

	private BagItem m_item;

	public StaticActor m_actor;

	private int m_suitId;

	private List<int> m_suitPreviewItemIds;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static EnchantmentTipUITask StartUITask(CharacterEquipInfo _1, EnchantmentTipMode _1 = EnchantmentTipMode.EnchantmentMode, GameObject _1 = null, Action<CharacterEquipInfo> _1 = null, Action<CharacterEquipInfo, UITask> _1 = null, StaticActor _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(EnchantmentTipUITask).Name);
		uIIntentCustom.SetParam("CharacterEquipInfo", _1);
		uIIntentCustom.SetParam("EnchantmentTipMode", _1);
		uIIntentCustom.SetParam("GameObjectPos", _1);
		uIIntentCustom.SetParam("GameObjectAction", _1);
		uIIntentCustom.SetParam("GameObjectUnLoadAction", _1);
		uIIntentCustom.SetParam("StaticActor", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom, true) as EnchantmentTipUITask;
	}

	public static EnchantmentTipUITask StartUITask(BagItem _1, StaticActor _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(EnchantmentTipUITask).Name);
		uIIntentCustom.SetParam("GameObjectUnLoadAction", _1);
		uIIntentCustom.SetParam("EnchantmentTipMode", EnchantmentTipMode.SuitInfo);
		uIIntentCustom.SetParam("StaticActor", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom, true) as EnchantmentTipUITask;
	}

	public static EnchantmentTipUITask StartUITask(int _1, List<int> _1 = null, GameObject _1 = null, int _1 = 0)
	{
		ConfigDataJewelrySuitInfo configDataJewelrySuitInfo = ConfigDataLoader.Instance.GetConfigDataJewelrySuitInfo(_1);
		if (configDataJewelrySuitInfo == null || configDataJewelrySuitInfo.Jewelries.Count == 0)
		{
			return null;
		}
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(EnchantmentTipUITask).Name);
		uIIntentCustom.SetParam("SuitId", _1);
		uIIntentCustom.SetParam("SuitPreviewItemIds", _1);
		uIIntentCustom.SetParam("EnchantmentTipMode", EnchantmentTipMode.SuitPreviewInfo);
		uIIntentCustom.SetParam("GameObjectPos", _1);
		uIIntentCustom.SetParam("LocationType", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom, true) as EnchantmentTipUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1);
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		if (m_mainCtrl == null)
		{
			if (m_uiCtrlArray.Length != 0)
			{
				m_mainCtrl = m_uiCtrlArray[0] as EnchantmentTipUIController;
			}
			if (m_mainCtrl != null)
			{
				m_mainCtrl.EventOnConfrim += MainCtrlOnEventOnConfrim;
				m_mainCtrl.EventOnClose += MainCtrlOnEventOnClose;
				m_mainCtrl.EventOnUnLoad += MainCtrlOnEventOnUnLoad;
				m_mainCtrl.EventOnRecommend += MainCtrlOnEventOnRecommend;
			}
		}
		UIUtility.SetLayerProperty(MainLayer, 150);
	}

	private void MainCtrlOnEventOnClose()
	{
		PlayUIProcess(m_mainCtrl.CreateClosePanelState(), _1: true, delegate
		{
			Pause();
		});
	}

	private void MainCtrlOnEventOnConfrim()
	{
		Pause();
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhance))
		{
			if (m_goToAction != null)
			{
				m_goToAction(m_equipInfo);
			}
			m_goToAction = null;
		}
	}

	private void MainCtrlOnEventOnUnLoad()
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhance) && m_unLoadAction != null)
		{
			m_unLoadAction(m_equipInfo, this);
		}
	}

	private void MainCtrlOnEventOnRecommend()
	{
		Pause();
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhance) && m_equipInfo != null)
		{
			EnchantmentSuitableCharactersUITask.StartTask(m_currIntent, m_equipInfo.ScrollId);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnConfrim -= MainCtrlOnEventOnConfrim;
			m_mainCtrl.EventOnClose -= MainCtrlOnEventOnClose;
			m_mainCtrl.EventOnUnLoad -= MainCtrlOnEventOnUnLoad;
			m_mainCtrl.EventOnRecommend -= MainCtrlOnEventOnRecommend;
		}
	}

	protected override void UpdateView()
	{
		if (!(m_currIntent is UIIntentCustom uIIntentCustom))
		{
			return;
		}
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(m_enchantmentTipMode != EnchantmentTipMode.SuitInfo && m_enchantmentTipMode != EnchantmentTipMode.SuitPreviewInfo, m_equipInfo, m_actor != null));
		}
		GameObject classParam = uIIntentCustom.GetClassParam<GameObject>("GameObjectPos");
		int structParam = uIIntentCustom.GetStructParam<int>("LocationType");
		if (m_enchantmentTipMode == EnchantmentTipMode.SuitInfo)
		{
			m_mainCtrl.ShowSuitView(m_item, m_actor);
			m_mainCtrl.UpdatePos(classParam);
		}
		else if (m_enchantmentTipMode == EnchantmentTipMode.SuitPreviewInfo)
		{
			m_mainCtrl.ShowSuitPreviewView(m_suitId, m_suitPreviewItemIds);
			if (structParam == 0)
			{
				m_mainCtrl.UpdatePos(classParam);
			}
			else
			{
				m_mainCtrl.UpdateLocationByType(classParam, structParam);
			}
		}
		else
		{
			m_mainCtrl.ShowView(m_equipInfo, m_enchantmentTipMode, m_actor);
			m_mainCtrl.UpdatePos(classParam);
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void InitDataFromUIIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_equipInfo = uIIntentCustom.GetClassParam<CharacterEquipInfo>("CharacterEquipInfo");
			m_enchantmentTipMode = uIIntentCustom.GetStructParam<EnchantmentTipMode>("EnchantmentTipMode");
			m_goToAction = uIIntentCustom.GetClassParam<Action<CharacterEquipInfo>>("GameObjectAction");
			m_unLoadAction = uIIntentCustom.GetClassParam<Action<CharacterEquipInfo, UITask>>("GameObjectUnLoadAction");
			m_item = uIIntentCustom.GetClassParam<BagItem>("GameObjectUnLoadAction");
			m_suitId = uIIntentCustom.GetStructParam<int>("SuitId");
			m_suitPreviewItemIds = uIIntentCustom.GetClassParam<List<int>>("SuitPreviewItemIds");
			uIIntentCustom.SetParam("SuitPreviewItemIds", null);
			m_actor = uIIntentCustom.GetClassParam<StaticActor>("StaticActor");
		}
	}
}
