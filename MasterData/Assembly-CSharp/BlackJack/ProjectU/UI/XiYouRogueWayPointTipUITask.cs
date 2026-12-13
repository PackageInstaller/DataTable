using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueWayPointTipUITask(string _1) : UITask(typeof(XiYouRogueWayPointTipUITask).Name)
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

	public static XiYouRogueWayPointTipUITask StartUITask(UIIntent _1, int _1, int _1, GameObject _1, Action<int, int> _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(XiYouRogueWayPointTipUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_WayPointGroupId, _1);
		uIIntentReturnable.SetParam(ParamKey_PosObj, _1);
		uIIntentReturnable.SetParam(ParamKey_Index, _1);
		uIIntentReturnable.SetParam(ParamKey_ActionOnGoButtonClick, _1);
		XiYouRogueWayPointTipUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as XiYouRogueWayPointTipUITask;
		if (obj == null)
		{
			Debug.LogError("start XiYouRogueWayPointTipUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("XiYouRogueWayPointTipUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnGoButtonClick(UIControllerBase _1)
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

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
