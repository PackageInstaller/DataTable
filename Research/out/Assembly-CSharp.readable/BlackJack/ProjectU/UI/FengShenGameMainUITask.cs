using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FengShenGameMainUITask(string p1) : UITask(p1)
{
	private FengShenGameMainUIController m_mainCtrl;

	private CommonConfirmUIController m_resetCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FengShenGameMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/FengShenPrefab_ABS/FengShenCityMainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FengShenGameMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FengShenGameMainUIController"),
			m_ctrlName = "FengShenGameMainUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, Action<bool> p2 = null)
	{
		if (!FengShenGameUtil.CanOpen())
		{
			p2?.Invoke(obj: false);
		}
		else
		{
			FengShenGameTaskSequenceUtil.StartTaskSequence(p1, p2);
		}
	}

	public static void StartUITaskAfterBattle(UIIntent p1, FengShenFinalStatisticsInfo p2, Action<bool> p3 = null)
	{
		FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
		if (roundInfo == null)
		{
			FengShenRoundResultUITask.StartUITask(p1, p2, p3);
		}
		else
		{
			StartUITask(p1, p3);
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		UnRegisterNetEvent();
		base.OnPause();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FengShenGameMainUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_explainBtn", OnExplianButtonClick);
			m_mainCtrl.SetButtonClickListener("m_achieveBtn", OnAchieveButtonClick);
			m_mainCtrl.SetButtonClickListener("m_teamBtn", OnTeamButtonClick);
			m_mainCtrl.SetButtonClickListener("m_resetBtn", OnResetButtonClick);
			m_mainCtrl.SetButtonClickListener("m_junxieBtn", OnJunXieButtonClick);
			m_mainCtrl.SetButtonClickListener("m_xiuxingBtn", OnSkillButtonClick);
			m_mainCtrl.SetButtonClickListener("m_battleBtn", OnBattleBtnClick);
			m_mainCtrl.SetButtonClickListener("m_goBtn", OnGotoBtnClick);
			m_mainCtrl.SetButtonClickListener("m_lianbingBtn", OnLianBingButtonClick);
			m_mainCtrl.EventOnMapEventBtnClick += OnEventButtonClick;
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
		FengShenGameTaskSequenceUtil.StartTaskSequenceInMain();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		m_mainCtrl.UpdatePanel(m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnExplianButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_FengShen);
	}

	private void OnAchieveButtonClick(UIControllerBase p1)
	{
		if (FengShenGameUtil.CanOpen())
		{
			FengShenMissionUITask.StartUITask(m_currIntent, () =>
			{
				m_mainCtrl.UpdateMissionRedMark();
			}, null, null, p5: true);
		}
	}

	private void OnTeamButtonClick(UIControllerBase p1)
	{
		if (!FengShenGameUtil.CanOpen())
		{
			return;
		}
		FengShenHeroDetailUITask.StartUITaskForTeam(m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnJunXieButtonClick(UIControllerBase p1)
	{
		if (FengShenGameUtil.CanOpen())
		{
			FengShenTrainUpgradeUITask.StartUITask(m_currIntent);
		}
	}

	private void OnSkillButtonClick(UIControllerBase p1)
	{
		if (!FengShenGameUtil.CanOpen())
		{
			return;
		}
		FengShenLearnSkillUITask.StartUITask(m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnResetButtonClick(UIControllerBase p1)
	{
		if (!FengShenGameUtil.CanOpen())
		{
			return;
		}
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return;
		}
		int p2 = 0;
		if (!gamePlayer._0024LuD(out p2))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p2);
			return;
		}
		if (null == m_resetCtrl)
		{
			m_resetCtrl = CommonConfirmUIController.CreateCtrl(MainLayer.LayerPrefabRoot.transform);
			m_resetCtrl.EventOnConfirm += OnResetConfirmBtnClick;
		}
		m_resetCtrl.ShowOrCloseEffect(p1: true);
	}

	private void OnBattleBtnClick(UIControllerBase p1)
	{
		if (!FengShenGameUtil.CanOpen())
		{
			return;
		}
		FengShenLoopBattleUITask.StartUITask(m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnGotoBtnClick(UIControllerBase p1)
	{
		if (!FengShenGameUtil.CanOpen())
		{
			return;
		}
		switch (m_mainCtrl.TryAndDequeueTopFunc())
		{
		case ENFengShenGameGoToFunc.Battle:
			OnBattleBtnClick(null);
			break;
		case ENFengShenGameGoToFunc.XiuXing:
			OnSkillButtonClick(null);
			break;
		case ENFengShenGameGoToFunc.LianBing:
			OnLianBingButtonClick(null);
			break;
		case ENFengShenGameGoToFunc.JunXie:
			OnJunXieButtonClick(null);
			break;
		case ENFengShenGameGoToFunc.MapEvent:
		{
			int firstUnFinishEventId = FengShenGameUtil.GetFirstUnFinishEventId();
			if (firstUnFinishEventId > 0)
			{
				m_mainCtrl.SetUIState(p1: false);
				FengShenEventUtil.ShowEvent(firstUnFinishEventId, FengShenEventUtil.GetLocation(firstUnFinishEventId), OnEventEnd);
			}
			break;
		}
		case ENFengShenGameGoToFunc.EndDay:
		{
			IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
			if (gamePlayer == null)
			{
				break;
			}
			int p2 = 0;
			if (!gamePlayer._0024ouD(out p2))
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(p2);
				break;
			}
			m_mainCtrl.ResetViewData();
			FengShenGameTaskSequenceUtil.ChangeDay((m_currIntent as UIIntentReturnable).PrevTaskIntent, (bool flag) =>
			{
				if (flag)
				{
					Pause();
				}
			});
			break;
		}
		}
	}

	private void OnEventEnd(int p1, int p2)
	{
		if (State == TaskState.Running)
		{
			m_mainCtrl.SetUIState(p1: true);
			StartUpdatePipeLine();
		}
	}

	private void OnLianBingButtonClick(UIControllerBase p1)
	{
		if (FengShenGameUtil.CanOpen())
		{
			FengShenTrainingInfo trainingInfo = FengShenEventUtil.GetTrainingInfo();
			if (trainingInfo != null && trainingInfo.ExecInstructionInfos != null && trainingInfo.ExecInstructionInfos.Count > 0)
			{
				FengShenTrainRecordUITask.StartUITask(m_currIntent, p2: true, null);
			}
			else
			{
				FengShenTrainUITask.StartUITask(m_currIntent);
			}
		}
	}

	private void OnEventButtonClick(string p1)
	{
		if (FengShenGameUtil.CanOpen())
		{
			int result = 0;
			int.TryParse(p1, out result);
			int firstUnFinishEventId = FengShenGameUtil.GetFirstUnFinishEventId(result - 1);
			if (firstUnFinishEventId > 0)
			{
				m_mainCtrl.SetUIState(p1: false);
				FengShenEventUtil.ShowEvent(firstUnFinishEventId, FengShenEventUtil.GetLocation(firstUnFinishEventId), OnEventEnd);
			}
		}
	}

	private void OnResetConfirmBtnClick()
	{
		new FengShenGiveUpRoundReqNetWork().Send((FengShenGiveUpRoundReqNetWork p1) =>
		{
			if (p1.Result == 0)
			{
				if (FengShenGameUtil.GetRoundInfo() != null)
				{
					Debug.LogError("FengShen GiveUpRound Data Error");
				}
				else
				{
					m_mainCtrl.ResetViewData();
					StartUITask((m_currIntent as UIIntentReturnable).PrevTaskIntent, (bool flag) =>
					{
						if (flag)
						{
							Pause();
						}
					});
				}
			}
			else
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(p1.Result);
				StartUpdatePipeLine();
			}
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
		}
	}

	private void UnRegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
		}
	}

	private void OnPlayerInfoInitEnd()
	{
		StartUpdatePipeLine();
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_1202Mountain");
	}
}
