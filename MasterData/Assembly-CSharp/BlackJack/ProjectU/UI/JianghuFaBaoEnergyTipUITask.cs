using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JianghuFaBaoEnergyTipUITask(string _1) : UITask(typeof(JianghuFaBaoEnergyTipUITask).Name)
{
	private static string ParamKey_EnergyId = "EnergyId";

	private static string ParamKey_PosObj = "PosObj";

	private static string ParamKey_PosType = "PosType";

	private JianghuFaBaoEnergyTipUIController m_mainCtrl;

	private int m_energyId;

	private int m_posType;

	private GameObject m_posObj;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "JianghuFaBaoEnergyTipUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/JiangHu_ABS/JianghuEffectDescriptionPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "JianghuFaBaoEnergyTipUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.JianghuFaBaoEnergyTipUIController"),
			m_ctrlName = "JianghuFaBaoEnergyTipUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static JianghuFaBaoEnergyTipUITask StartUITask(int _1, GameObject _1, int _1 = 0)
	{
		if (ConfigDataLoader.Instance.GetConfigDataFaBaoAttachEnergyInfo(_1) == null)
		{
			return null;
		}
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(JianghuFaBaoEnergyTipUITask).Name);
		uIIntentCustom.SetParam(ParamKey_EnergyId, _1);
		uIIntentCustom.SetParam(ParamKey_PosObj, _1);
		uIIntentCustom.SetParam(ParamKey_PosType, _1);
		JianghuFaBaoEnergyTipUITask obj = UIManager.Instance.StartUITask(uIIntentCustom) as JianghuFaBaoEnergyTipUITask;
		if (obj == null)
		{
			Debug.LogError("start JianghuFaBaoEnergyTipUITask failed.");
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
			m_mainCtrl = m_uiCtrlArray[0] as JianghuFaBaoEnergyTipUIController;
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
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = m_currPipeLineCtx.m_isTaskResume;
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_energyId);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.UpdatePos(m_posObj, m_posType);
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("JianghuFaBaoEnergyTipUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_energyId = uIIntentCustom.GetStructParam<int>(ParamKey_EnergyId);
			m_posType = uIIntentCustom.GetStructParam<int>(ParamKey_PosType);
			m_posObj = uIIntentCustom.GetClassParam<GameObject>(ParamKey_PosObj);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
