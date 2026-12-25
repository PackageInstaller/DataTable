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

public sealed class EnchantmentTipUITask(string p1) : UITask(typeof(EnchantmentTipUITask).Name)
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

	public static EnchantmentTipUITask StartUITask(CharacterEquipInfo p1, EnchantmentTipMode p2 = EnchantmentTipMode.EnchantmentMode, GameObject p3 = null, Action<CharacterEquipInfo> p4 = null, Action<CharacterEquipInfo, UITask> p5 = null, StaticActor p6 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(EnchantmentTipUITask).Name);
		uIIntentCustom.SetParam("CharacterEquipInfo", p1);
		uIIntentCustom.SetParam("EnchantmentTipMode", p2);
		uIIntentCustom.SetParam("GameObjectPos", p3);
		uIIntentCustom.SetParam("GameObjectAction", p4);
		uIIntentCustom.SetParam("GameObjectUnLoadAction", p5);
		uIIntentCustom.SetParam("StaticActor", p6);
		return UIManager.Instance.StartUITask(uIIntentCustom, p2: true) as EnchantmentTipUITask;
	}

	public static EnchantmentTipUITask StartUITask(BagItem p1, StaticActor p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(EnchantmentTipUITask).Name);
		uIIntentCustom.SetParam("GameObjectUnLoadAction", p1);
		uIIntentCustom.SetParam("EnchantmentTipMode", EnchantmentTipMode.SuitInfo);
		uIIntentCustom.SetParam("StaticActor", p2);
		return UIManager.Instance.StartUITask(uIIntentCustom, p2: true) as EnchantmentTipUITask;
	}

	public static EnchantmentTipUITask StartUITask(int p1, List<int> p2 = null, GameObject p3 = null, int p4 = 0)
	{
		ConfigDataJewelrySuitInfo configDataJewelrySuitInfo = ConfigDataLoader.Instance.GetConfigDataJewelrySuitInfo(p1);
		if (configDataJewelrySuitInfo == null || configDataJewelrySuitInfo.Jewelries.Count == 0)
		{
			return null;
		}
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(EnchantmentTipUITask).Name);
		uIIntentCustom.SetParam("SuitId", p1);
		uIIntentCustom.SetParam("SuitPreviewItemIds", p2);
		uIIntentCustom.SetParam("EnchantmentTipMode", EnchantmentTipMode.SuitPreviewInfo);
		uIIntentCustom.SetParam("GameObjectPos", p3);
		uIIntentCustom.SetParam("LocationType", p4);
		return UIManager.Instance.StartUITask(uIIntentCustom, p2: true) as EnchantmentTipUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1);
		return base.OnResume(p1, p2);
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
		PlayUIProcess(m_mainCtrl.CreateClosePanelState(), p2: true, (UIProcess p1, bool p2) =>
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

	private void InitDataFromUIIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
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
