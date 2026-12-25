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

public class MiniFishGameEntranceUITask(string p1) : UITask(typeof(MiniFishGameEntranceUITask).Name)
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

	public static void StartUITask(UIIntent p1, int p2 = 0, Action<bool> p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(MiniFishGameEntranceUITask).Name);
		uIIntentReturnable.SetParam("pagetype", p2);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p3);
	}

	private void UpdatePopMsgQueue(Action<bool> p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && !projectUPlayerContext.GamePlayer._0024zxd())
		{
			FishGetScoreInfoNetwork fishGetScoreInfoNetwork = new FishGetScoreInfoNetwork();
			fishGetScoreInfoNetwork.Start();
			fishGetScoreInfoNetwork.EventOnStop += (Task task) =>
			{
				if (p1 != null)
				{
					p1((task as FishGetScoreInfoNetwork).Result == 0);
				}
			};
		}
		if (p1 != null)
		{
			p1(obj: true);
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeline(p1);
		AudioPlayUtility.PlayBackGroundMusic("BGM_Emotion_Pleasure_1");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeline(p1);
		AudioPlayUtility.PlayBackGroundMusic("BGM_Emotion_Pleasure_1");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		return base.OnResume(p1, p2);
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

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		Pause();
		ReturnPrevUITask();
		AudioPlayUtility.PlayBackGroundMusic("BGM_NewYearMap");
		AudioPlayUtility.ExitCurrentUIAndUnmuteEnvSound();
	}

	private void OnExplainBtnClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Fish);
	}

	private void OnStartBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_controller.CreateListProcess());
		m_controller.UpdateView();
		m_pageType = 1;
		(m_currIntent as UIIntentCustom).SetParam("pagetype", m_pageType);
	}

	private void OnAchieveBtnClick(UIControllerBase p1)
	{
		List<int> p2 = ConfigDataLoader.Instance.GetConfigDataFishGameInfo(FishGameUtils.GetCurrentGameId())?.TaskList;
		MiniFishGameAchivementUITask.StartUITask(m_currIntent, p2, () =>
		{
			m_controller.UpdateRedPoint();
		});
	}

	private void OnAtlasBtnClick(UIControllerBase p1)
	{
		MiniFishGameAtlasUITask.StartUITask(m_currIntent);
	}

	private void OnUpdatePopMsg()
	{
		UpdatePopMsgQueue((bool p1) =>
		{
			m_controller.StartPopMsg();
		});
	}

	private void OnLevelBtnClick(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		int p2 = 0;
		bool flag = projectUPlayerContext.GamePlayer._0024cvD(p1, 0, EnumerableEmptyRefs.EmptyListInts, out p2);
		Debug.Log("FishGameEntranceUITask OnLevelBtnClick id=" + p1 + " errcode=" + p2);
		if (!flag)
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
			return;
		}
		MiniFishMainUITask.StartUITask(p1, m_currIntent, (bool flag2) =>
		{
			if (flag2)
			{
				Pause();
			}
		});
	}

	private void InitPipeline(UIIntent p1)
	{
		UIIntentReturnable uIIntentReturnable = p1 as UIIntentReturnable;
		if (uIIntentReturnable != null && uIIntentReturnable.PrevTaskIntent != null)
		{
			PrevIntentUITask = uIIntentReturnable.PrevTaskIntent.TargetTaskName;
		}
		m_pageType = uIIntentReturnable.GetStructParam<int>("pagetype");
	}
}
