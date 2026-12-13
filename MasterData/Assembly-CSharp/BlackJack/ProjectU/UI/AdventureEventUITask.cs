using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class AdventureEventUITask(string _1) : UITask(typeof(AdventureEventUITask).Name)
{
	public static WayPointInfo m_wayPointInfo;

	public static ConfigDataWayPointEventInfo m_eventInfo;

	private AdventureEventUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "AdventureEventUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WorldPrefab_ABS/WorldEventMissionUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "AdventureEventUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.AdventureEventUIController"),
			m_ctrlName = "AdventureEventUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static AdventureEventUITask StartUITask(WayPointInfo _1, ConfigDataWayPointEventInfo _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(AdventureEventUITask).Name);
		m_wayPointInfo = _1;
		m_eventInfo = _1;
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is AdventureEventUITask result))
		{
			Debug.LogError("start AdventureEventUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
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
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		return base.OnNewIntent(_1, _1);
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
		m_mainCtrl = m_uiCtrlArray[0] as AdventureEventUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventonClose += AdventureEventLstUIControl_OnEventonClose;
		}
	}

	private void AdventureEventLstUIControl_OnEventonClose()
	{
		Pause();
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventonClose -= AdventureEventLstUIControl_OnEventonClose;
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.ShowEventInfo(m_eventInfo, m_wayPointInfo);
	}

	protected override void PostUpdateView()
	{
	}
}
