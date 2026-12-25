using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CareerDescUITask(string p1) : UITask(typeof(CareerDescUITask).Name)
{
	private static string ParamKey_CareerType = "CareerType";

	private static string ParamKey_Pivot = "Pivot";

	private static string ParamKey_PosObj = "PosObj";

	private static string ParamKey_ActionOnClose = "ActionOnClose";

	private CareerDescUIController m_mainCtrl;

	private CareerType m_careerType;

	private Action m_actionOnClose;

	private GameObject m_posObj;

	private Vector2 m_pivot;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CareerDescUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab01_ABS/JobTypePanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CareerDescUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CareerDescUIController"),
			m_ctrlName = "CareerDescUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CareerDescUITask StartUITask(CareerType p1, Vector2 p2, GameObject p3, Action p4)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CareerDescUITask).Name);
		uIIntentCustom.SetParam(ParamKey_CareerType, p1);
		uIIntentCustom.SetParam(ParamKey_Pivot, p2);
		uIIntentCustom.SetParam(ParamKey_PosObj, p3);
		uIIntentCustom.SetParam(ParamKey_ActionOnClose, p4);
		CareerDescUITask obj = UIManager.Instance.StartUITask(uIIntentCustom) as CareerDescUITask;
		if (obj == null)
		{
			Debug.LogError("start CareerDescUITask failed.");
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
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as CareerDescUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.UpdatePanel(m_careerType, m_pivot, m_posObj);
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("CareerDescUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			if (m_actionOnClose != null)
			{
				m_actionOnClose();
				m_actionOnClose = null;
			}
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_careerType = uIIntentCustom.GetStructParam<CareerType>(ParamKey_CareerType);
			m_actionOnClose = uIIntentCustom.GetClassParam<Action>(ParamKey_ActionOnClose);
			m_posObj = uIIntentCustom.GetClassParam<GameObject>(ParamKey_PosObj);
			m_pivot = uIIntentCustom.GetStructParam<Vector2>(ParamKey_Pivot);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
