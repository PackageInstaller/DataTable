using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class MiniFishGameUITask(string p1) : UITask(typeof(MiniFishGameUITask).Name)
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

	public static MiniFishGameUITask StartITask(ConfigDataFishInfo p1, ConfigDataFishPointInfo p2, UIIntent p3)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p3, typeof(MiniFishGameUITask).Name);
		uIIntentReturnable.SetParam("ConfigDataFishInfo", p1);
		uIIntentReturnable.SetParam("ConfigDataFishPointInfo", p2);
		MiniFishGameUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable) as MiniFishGameUITask;
		if (obj == null)
		{
			Debug.LogError("in MiniFishGameUITask, uitask is null !!!");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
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
			Singleton<EventManager>.Instance._0024BOb(EventID.Fish_GetA_Fish, m_fishConf);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		m_mainCtrl.ShowView(m_fishConf);
	}

	private void OnCoveredButtonClick(UIControllerBase p1)
	{
		Pause();
		ReturnPrevUITask();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_fishConf = uIIntentCustom.GetClassParam<ConfigDataFishInfo>("ConfigDataFishInfo");
			m_fishPointInfo = uIIntentCustom.GetClassParam<ConfigDataFishPointInfo>("ConfigDataFishPointInfo");
		}
		Singleton<FishGameContext>.Instance.SetState(E_FishGameState.Fishing);
	}
}
