using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class MiniFishGameEntranceUITask(string _1) : UITask(typeof(MiniFishGameEntranceUITask).Name)
{
	private int m_pageType;

	private MiniFishGameEntranceUIController m_controller;

	private readonly LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MiniFishGameEntranceUILayer",
			m_isUILayer = true,
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFishPrefab_ABS/SpringFishMainUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_contrllers = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MiniFishGameEntranceUIController"),
			m_attachLayerName = "MiniFishGameEntranceUILayer",
			m_attachPath = "./",
			m_ctrlName = "MiniFishGameEntranceUIController"
		}
	};

	public static string PrevIntentUITask { get; private set; }

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_contrllers;

	public static void StartUITask(UIIntent _1, int _1 = 0, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(MiniFishGameEntranceUITask).Name);
		uIIntentReturnable.SetParam("pagetype", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1);
	}

	private void UpdatePopMsgQueue(Action<bool> _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && !projectUPlayerContext.GamePlayer._0024xwd())
		{
			FishGetScoreInfoNetwork fishGetScoreInfoNetwork = new FishGetScoreInfoNetwork();
			fishGetScoreInfoNetwork.Start();
			fishGetScoreInfoNetwork.EventOnStop += (Task task) =>
			{
				if (_1 != null)
				{
					_1((task as FishGetScoreInfoNetwork).Result == 0);
				}
			};
		}
		if (_1 != null)
		{
			_1(obj: true);
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeline(_1);
		AudioPlayUtility.PlayBackGroundMusic("BGM_Emotion_Pleasure_1");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeline(_1);
		AudioPlayUtility.PlayBackGroundMusic("BGM_Emotion_Pleasure_1");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		return base.OnResume(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_controller = m_uiCtrlArray[0] as MiniFishGameEntranceUIController;
		m_controller.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
		m_controller.SetButtonClickListener("m_explainBtn", OnExplainBtnClick);
		m_controller.SetButtonClickListener("m_startBtn", OnStartBtnClick);
		m_controller.SetButtonClickListener("m_achieveBtn", OnAchieveBtnClick);
		m_controller.SetButtonClickListener("m_atlasBtn", OnAtlasBtnClick);
		m_controller.EventOnUpdatePopMsg += OnUpdatePopMsg;
		m_controller.EventOnLevelBtnClick += OnLevelBtnClick;
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_controller != null)
		{
			m_controller.EventOnUpdatePopMsg -= OnUpdatePopMsg;
			m_controller.EventOnLevelBtnClick -= OnLevelBtnClick;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_controller.CreateOpenProcess(m_pageType));
			OnUpdatePopMsg();
		}
		m_controller.UpdateView();
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		Pause();
		ReturnPrevUITask();
		AudioPlayUtility.PlayBackGroundMusic("BGM_NewYearMap");
		AudioPlayUtility.ExitCurrentUIAndUnmuteEnvSound();
	}

	private void OnExplainBtnClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Fish);
	}

	private void OnStartBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_controller.CreateListProcess());
		m_controller.UpdateView();
		m_pageType = 1;
		(m_currIntent as UIIntentCustom).SetParam("pagetype", m_pageType);
	}

	private void OnAchieveBtnClick(UIControllerBase _1)
	{
		List<int> list = ConfigDataLoader.Instance.GetConfigDataFishGameInfo(FishGameUtils.GetCurrentGameId())?.TaskList;
		MiniFishGameAchivementUITask.StartUITask(m_currIntent, list, () =>
		{
			m_controller.UpdateRedPoint();
		});
	}

	private void OnAtlasBtnClick(UIControllerBase _1)
	{
		MiniFishGameAtlasUITask.StartUITask(m_currIntent);
	}

	private void OnUpdatePopMsg()
	{
		UpdatePopMsgQueue(delegate
		{
			m_controller.StartPopMsg();
		});
	}

	private void OnLevelBtnClick(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		int _2 = 0;
		bool flag = projectUPlayerContext.GamePlayer._0024auD(_1, 0, EnumerableEmptyRefs.EmptyListInts, out _2);
		Debug.Log("FishGameEntranceUITask OnLevelBtnClick id=" + _1 + " errcode=" + _2);
		if (!flag)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		MiniFishMainUITask.StartUITask(_1, m_currIntent, (bool flag2) =>
		{
			if (flag2)
			{
				Pause();
			}
		});
	}

	private void InitPipeline(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = _1 as UIIntentReturnable;
		if (uIIntentReturnable != null && uIIntentReturnable.PrevTaskIntent != null)
		{
			PrevIntentUITask = uIIntentReturnable.PrevTaskIntent.TargetTaskName;
		}
		m_pageType = uIIntentReturnable.GetStructParam<int>("pagetype");
	}
}
