using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueWayPointTipUITask(string p1) : UITask(typeof(XiYouRogueWayPointTipUITask).Name)
{
	private static string ParamKey_WayPointGroupId = "WayPointGroupId";

	private static string ParamKey_PosObj = "PosObj";

	private static string ParamKey_Index = "Index";

	private static string ParamKey_ActionOnGoButtonClick = "ActionOnGoButtonClick";

	private XiYouRogueWayPointTipUIController m_mainCtrl;

	private int m_wayPointGroupId;

	private GameObject m_posObj;

	private int m_index;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "XiYouRogueWayPointTIpUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouEventePanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouRogueWayPointTIpUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouRogueWayPointTipUIController"),
			m_ctrlName = "XiYouRogueWayPointTipUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private event Action<int, int> EventOnGoButtonClick;

	public static XiYouRogueWayPointTipUITask StartUITask(UIIntent p1, int p2, int p3, GameObject p4, Action<int, int> p5)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(XiYouRogueWayPointTipUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_WayPointGroupId, p3);
		uIIntentReturnable.SetParam(ParamKey_PosObj, p4);
		uIIntentReturnable.SetParam(ParamKey_Index, p2);
		uIIntentReturnable.SetParam(ParamKey_ActionOnGoButtonClick, p5);
		XiYouRogueWayPointTipUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as XiYouRogueWayPointTipUITask;
		if (obj == null)
		{
			Debug.LogError("start XiYouRogueWayPointTipUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_backBgButton", null);
			m_mainCtrl.SetButtonClickListener("m_goButton", null);
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as XiYouRogueWayPointTipUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_backBgButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_goButton", OnGoButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = m_currPipeLineCtx.m_isTaskResume;
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_wayPointGroupId);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.UpdatePos(m_posObj);
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("XiYouRogueWayPointTipUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnGoButtonClick(UIControllerBase p1)
	{
		Debug.Log("XiYouRogueWayPointTipUITask.OnBackButtonClick");
		if (EventOnGoButtonClick != null)
		{
			Action<int, int> action = EventOnGoButtonClick;
			EventOnGoButtonClick = null;
			action(m_index, m_wayPointGroupId);
		}
		OnBackButtonClick(null);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_index = uIIntentCustom.GetStructParam<int>(ParamKey_Index);
			m_wayPointGroupId = uIIntentCustom.GetStructParam<int>(ParamKey_WayPointGroupId);
			m_posObj = uIIntentCustom.GetClassParam<GameObject>(ParamKey_PosObj);
			EventOnGoButtonClick = uIIntentCustom.GetClassParam<Action<int, int>>(ParamKey_ActionOnGoButtonClick);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
