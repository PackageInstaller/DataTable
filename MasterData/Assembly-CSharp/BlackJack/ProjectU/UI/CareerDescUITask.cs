using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CareerDescUITask(string _1) : UITask(typeof(CareerDescUITask).Name)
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

	public static CareerDescUITask StartUITask(CareerType _1, Vector2 _1, GameObject _1, Action _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CareerDescUITask).Name);
		uIIntentCustom.SetParam(ParamKey_CareerType, _1);
		uIIntentCustom.SetParam(ParamKey_Pivot, _1);
		uIIntentCustom.SetParam(ParamKey_PosObj, _1);
		uIIntentCustom.SetParam(ParamKey_ActionOnClose, _1);
		CareerDescUITask obj = UIManager.Instance.StartUITask(uIIntentCustom) as CareerDescUITask;
		if (obj == null)
		{
			Debug.LogError("start CareerDescUITask failed.");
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("CareerDescUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
			if (m_actionOnClose != null)
			{
				m_actionOnClose();
				m_actionOnClose = null;
			}
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
