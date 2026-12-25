using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class MiniFishMainUITask(string p1) : UITask(typeof(MiniFishMainUITask).Name)
{
	private MiniFishMainUIController m_mainCtrl;

	private ConfigDataFishLevelInfo m_fishLevelConf;

	private ConfigDataFishMapInfo m_fishMapConf;

	private int m_addFishScore;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MiniFishMain",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFishPrefab_ABS/SpringFishPoolUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MiniFishMain",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MiniFishMainUIController"),
			m_ctrlName = "MiniFishMainUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static MiniFishMainUITask StartUITask(int p1, UIIntent p2, Action<bool> p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(MiniFishMainUITask).Name);
		uIIntentReturnable.SetParam("LevelId", p1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p3) as MiniFishMainUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		AudioPlayUtility.PlayBackGroundMusic("BGM_Emotion_Pleasure_1");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		AudioPlayUtility.PlayBackGroundMusic("BGM_Emotion_Pleasure_1");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		if (Singleton<FishGameContext>.Instance.m_finishGameState != E_FishGameState.End)
		{
			Singleton<FishGameContext>.Instance.EndGame(p1: false);
		}
		base.OnStop();
	}

	public void RefreshView()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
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
		if ((Singleton<FishGameContext>.Instance.GetCurrentState() == E_FishGameState.Ready || Singleton<FishGameContext>.Instance.GetCurrentState() == E_FishGameState.Running) && m_mainCtrl != null)
		{
			m_mainCtrl.Tick(unscaledDeltaTime);
			if (Singleton<FishGameContext>.Instance.GetFishStatus == FishStatus.FishPower)
			{
				m_mainCtrl.ShowScore();
			}
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as MiniFishMainUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnCoveredButtonClick);
		}
		Singleton<EventManager>.Instance._0024Xob<ConfigDataFishInfo, ConfigDataFishPointInfo, Transform>(EventID.Fish_FishPoint_Click, OnFishPointCb);
		Singleton<EventManager>.Instance._0024Xob<ConfigDataFishInfo, ConfigDataFishPointInfo, Transform>(EventID.Fish_FishPoint_Start_Click, OnFishPointStartClick);
		Singleton<EventManager>.Instance._0024Wob<FishStatus>(EventID.Fish_GetState_Chg, OnFishGetChg);
		Singleton<EventManager>.Instance._0024Wob<E_FishGameState>(EventID.Fish_State_Change, OnStateChg);
		Singleton<EventManager>.Instance._0024Wob<ConfigDataFishInfo>(EventID.Fish_GetA_Fish, OnGetFish);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		Singleton<EventManager>.Instance._0024aOb<ConfigDataFishInfo, ConfigDataFishPointInfo, Transform>(EventID.Fish_FishPoint_Click, OnFishPointCb);
		Singleton<EventManager>.Instance._0024aOb<ConfigDataFishInfo, ConfigDataFishPointInfo, Transform>(EventID.Fish_FishPoint_Start_Click, OnFishPointStartClick);
		Singleton<EventManager>.Instance._0024zob<FishStatus>(EventID.Fish_GetState_Chg, OnFishGetChg);
		Singleton<EventManager>.Instance._0024zob<E_FishGameState>(EventID.Fish_State_Change, OnStateChg);
		Singleton<EventManager>.Instance._0024zob<ConfigDataFishInfo>(EventID.Fish_GetA_Fish, OnGetFish);
	}

	private void OnFishPointStartClick(ConfigDataFishInfo p1, ConfigDataFishPointInfo p2, Transform p3)
	{
		if (Singleton<FishGameContext>.Instance.GetFishStatus == FishStatus.Normal)
		{
			RectTransform rectTransform = p3.parent as RectTransform;
			if (rectTransform != null)
			{
				m_mainCtrl.ShowFishRod(rectTransform.anchoredPosition);
			}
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
			Singleton<FishGameContext>.Instance.StartGame(m_fishLevelConf.ID);
			m_mainCtrl.ShowReady();
			m_mainCtrl.ShowState();
		}
		m_mainCtrl.ShowView(m_fishLevelConf, m_fishMapConf);
		LocalUserConfig.Instance.AddFishId(m_fishLevelConf.ID);
		FishGameUtils.UpdateRedPoint();
	}

	private void OnCoveredButtonClick(UIControllerBase p1)
	{
		MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_FishGameQuit), () =>
		{
			Singleton<FishGameContext>.Instance.EndGame(p1: true);
		}, null);
	}

	private void OnFishPointCb(ConfigDataFishInfo p1, ConfigDataFishPointInfo p2, Transform p3)
	{
		if (Singleton<FishGameContext>.Instance.GetFishStatus == FishStatus.FishPower)
		{
			Debug.LogWarning(" FishStatus.FishPower, get fhis ");
			Singleton<FishGameContext>.Instance.AddFish(p1);
			m_mainCtrl.ShowFishFly(p3, p1, () =>
			{
				UpdateView();
				OnGetFish(p1);
			});
			m_mainCtrl.m_item2Ctrl.SetToUIStateExtra("Show");
		}
		else
		{
			MiniFishGameUITask.StartITask(p1, p2, m_currIntent);
		}
	}

	private void OnFishGetChg(FishStatus p1)
	{
		Debug.LogWarning("FishState change");
		m_mainCtrl.ShowState();
		m_mainCtrl.UpdateGridInfo();
	}

	private void OnStateChg(E_FishGameState p1)
	{
		if (p1 == E_FishGameState.Running)
		{
			m_mainCtrl.RunGame();
		}
	}

	private void OnGetFish(ConfigDataFishInfo p1)
	{
		if (State == TaskState.Running)
		{
			m_mainCtrl.ShowGetFishAni(p1);
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			int structParam = uIIntentCustom.GetStructParam<int>("LevelId");
			m_fishLevelConf = ConfigDataLoader.Instance.GetConfigDataFishLevelInfo(structParam);
			m_fishMapConf = ConfigDataLoader.Instance.GetConfigDataFishMapInfo(m_fishLevelConf.MapId);
		}
	}
}
