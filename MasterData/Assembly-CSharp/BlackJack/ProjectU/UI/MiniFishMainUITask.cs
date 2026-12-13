using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class MiniFishMainUITask(string _1) : UITask(typeof(MiniFishMainUITask).Name)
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

	public static MiniFishMainUITask StartUITask(int _1, UIIntent _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(MiniFishMainUITask).Name);
		uIIntentReturnable.SetParam("LevelId", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as MiniFishMainUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		AudioPlayUtility.PlayBackGroundMusic("BGM_Emotion_Pleasure_1");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		AudioPlayUtility.PlayBackGroundMusic("BGM_Emotion_Pleasure_1");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		if (Singleton<FishGameContext>.Instance.m_finishGameState != E_FishGameState.End)
		{
			Singleton<FishGameContext>.Instance.EndGame(_1: false);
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
		Singleton<EventManager>.Instance._0024RNb<ConfigDataFishInfo, ConfigDataFishPointInfo, Transform>(EventID.Fish_FishPoint_Click, OnFishPointCb);
		Singleton<EventManager>.Instance._0024RNb<ConfigDataFishInfo, ConfigDataFishPointInfo, Transform>(EventID.Fish_FishPoint_Start_Click, OnFishPointStartClick);
		Singleton<EventManager>.Instance._0024QNb<FishStatus>(EventID.Fish_GetState_Chg, OnFishGetChg);
		Singleton<EventManager>.Instance._0024QNb<E_FishGameState>(EventID.Fish_State_Change, OnStateChg);
		Singleton<EventManager>.Instance._0024QNb<ConfigDataFishInfo>(EventID.Fish_GetA_Fish, OnGetFish);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		Singleton<EventManager>.Instance._0024uNb<ConfigDataFishInfo, ConfigDataFishPointInfo, Transform>(EventID.Fish_FishPoint_Click, OnFishPointCb);
		Singleton<EventManager>.Instance._0024uNb<ConfigDataFishInfo, ConfigDataFishPointInfo, Transform>(EventID.Fish_FishPoint_Start_Click, OnFishPointStartClick);
		Singleton<EventManager>.Instance._0024tNb<FishStatus>(EventID.Fish_GetState_Chg, OnFishGetChg);
		Singleton<EventManager>.Instance._0024tNb<E_FishGameState>(EventID.Fish_State_Change, OnStateChg);
		Singleton<EventManager>.Instance._0024tNb<ConfigDataFishInfo>(EventID.Fish_GetA_Fish, OnGetFish);
	}

	private void OnFishPointStartClick(ConfigDataFishInfo _1, ConfigDataFishPointInfo _1, Transform _1)
	{
		if (Singleton<FishGameContext>.Instance.GetFishStatus == FishStatus.Normal)
		{
			RectTransform rectTransform = _1.parent as RectTransform;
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
			Singleton<FishGameContext>.Instance.StartGame(m_fishLevelConf.ID);
			m_mainCtrl.ShowReady();
			m_mainCtrl.ShowState();
		}
		m_mainCtrl.ShowView(m_fishLevelConf, m_fishMapConf);
		LocalUserConfig.Instance.AddFishId(m_fishLevelConf.ID);
		FishGameUtils.UpdateRedPoint();
	}

	private void OnCoveredButtonClick(UIControllerBase _1)
	{
		MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_FishGameQuit), () =>
		{
			Singleton<FishGameContext>.Instance.EndGame(_1: true);
		}, null);
	}

	private void OnFishPointCb(ConfigDataFishInfo _1, ConfigDataFishPointInfo _1, Transform _1)
	{
		if (Singleton<FishGameContext>.Instance.GetFishStatus == FishStatus.FishPower)
		{
			Debug.LogWarning(" FishStatus.FishPower, get fhis ");
			Singleton<FishGameContext>.Instance.AddFish(_1);
			m_mainCtrl.ShowFishFly(_1, _1, () =>
			{
				UpdateView();
				OnGetFish(_1);
			});
			m_mainCtrl.m_item2Ctrl.SetToUIStateExtra("Show");
		}
		else
		{
			MiniFishGameUITask.StartITask(_1, _1, m_currIntent);
		}
	}

	private void OnFishGetChg(FishStatus _1)
	{
		Debug.LogWarning("FishState change");
		m_mainCtrl.ShowState();
		m_mainCtrl.UpdateGridInfo();
	}

	private void OnStateChg(E_FishGameState _1)
	{
		if (_1 == E_FishGameState.Running)
		{
			m_mainCtrl.RunGame();
		}
	}

	private void OnGetFish(ConfigDataFishInfo _1)
	{
		if (State == TaskState.Running)
		{
			m_mainCtrl.ShowGetFishAni(_1);
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			int structParam = uIIntentCustom.GetStructParam<int>("LevelId");
			m_fishLevelConf = ConfigDataLoader.Instance.GetConfigDataFishLevelInfo(structParam);
			m_fishMapConf = ConfigDataLoader.Instance.GetConfigDataFishMapInfo(m_fishLevelConf.MapId);
		}
	}
}
