using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class MiniFishGameUITask(string _1) : UITask(typeof(MiniFishGameUITask).Name)
{
	private MiniFishGameUIController m_mainCtrl;

	private ConfigDataFishInfo m_fishConf;

	private ConfigDataFishPointInfo m_fishPointInfo;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MiniFishGameUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFishPrefab_ABS/SpringFishGamePrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MiniFishGameUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MiniFishGameUIController"),
			m_ctrlName = "MiniFishGameUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static MiniFishGameUITask StartITask(ConfigDataFishInfo _1, ConfigDataFishPointInfo _1, UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(MiniFishGameUITask).Name);
		uIIntentReturnable.SetParam("ConfigDataFishInfo", _1);
		uIIntentReturnable.SetParam("ConfigDataFishPointInfo", _1);
		MiniFishGameUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable) as MiniFishGameUITask;
		if (obj == null)
		{
			Debug.LogError("in MiniFishGameUITask, uitask is null !!!");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_checkBagButton", null);
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as MiniFishGameUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnCoveredButtonClick);
		}
		m_mainCtrl.m_progressBar.EventOnWin = OnWin;
		m_mainCtrl.m_progressBar.EventOnLose = OnLose;
	}

	private void OnLose()
	{
		m_mainCtrl.StopFish();
		m_mainCtrl.ShowFail(() =>
		{
			Stop();
			Singleton<FishGameContext>.Instance.SetState(E_FishGameState.Running);
			ReturnPrevUITask();
		});
	}

	private void OnWin()
	{
		m_mainCtrl.StopFish();
		Singleton<FishGameContext>.Instance.AddFish(m_fishConf);
		m_mainCtrl.ShowSuccess(() =>
		{
			Singleton<FishGameContext>.Instance.SetState(E_FishGameState.Running);
			ReturnPrevUITask();
			Singleton<EventManager>.Instance._0024sNb(EventID.Fish_GetA_Fish, m_fishConf);
			Stop();
		});
	}

	protected override void OnTick()
	{
		base.OnTick();
		try
		{
			TickGame();
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
		}
	}

	private void TickGame()
	{
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.Tick(unscaledDeltaTime);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		m_mainCtrl.ShowView(m_fishConf);
	}

	private void OnCoveredButtonClick(UIControllerBase _1)
	{
		Pause();
		ReturnPrevUITask();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_fishConf = uIIntentCustom.GetClassParam<ConfigDataFishInfo>("ConfigDataFishInfo");
			m_fishPointInfo = uIIntentCustom.GetClassParam<ConfigDataFishPointInfo>("ConfigDataFishPointInfo");
		}
		Singleton<FishGameContext>.Instance.SetState(E_FishGameState.Fishing);
	}
}
