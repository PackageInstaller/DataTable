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

public class FengShenGameMainUITask(string _1) : UITask(_1)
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

	public static void StartUITask(UIIntent _1, Action<bool> _1 = null)
	{
		if (!FengShenGameUtil.CanOpen())
		{
			_1?.Invoke(obj: false);
		}
		else
		{
			FengShenGameTaskSequenceUtil.StartTaskSequence(_1, _1);
		}
	}

	public static void StartUITaskAfterBattle(UIIntent _1, FengShenFinalStatisticsInfo _1, Action<bool> _1 = null)
	{
		FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
		if (roundInfo == null)
		{
			FengShenRoundResultUITask.StartUITask(_1, _1, _1);
		}
		else
		{
			StartUITask(_1, _1);
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		m_mainCtrl.UpdatePanel(m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnExplianButtonClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_FengShen);
	}

	private void OnAchieveButtonClick(UIControllerBase _1)
	{
		if (FengShenGameUtil.CanOpen())
		{
			FengShenMissionUITask.StartUITask(m_currIntent, () =>
			{
				m_mainCtrl.UpdateMissionRedMark();
			}, null, null, _1: true);
		}
	}

	private void OnTeamButtonClick(UIControllerBase _1)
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

	private void OnJunXieButtonClick(UIControllerBase _1)
	{
		if (FengShenGameUtil.CanOpen())
		{
			FengShenTrainUpgradeUITask.StartUITask(m_currIntent);
		}
	}

	private void OnSkillButtonClick(UIControllerBase _1)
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

	private void OnResetButtonClick(UIControllerBase _1)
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
		int _2 = 0;
		if (!gamePlayer._0024JtD(out _2))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(_2);
			return;
		}
		if (null == m_resetCtrl)
		{
			m_resetCtrl = CommonConfirmUIController.CreateCtrl(MainLayer.LayerPrefabRoot.transform);
			m_resetCtrl.EventOnConfirm += OnResetConfirmBtnClick;
		}
		m_resetCtrl.ShowOrCloseEffect(_1: true);
	}

	private void OnBattleBtnClick(UIControllerBase _1)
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

	private void OnGotoBtnClick(UIControllerBase _1)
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
				m_mainCtrl.SetUIState(_1: false);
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
			int _2 = 0;
			if (!gamePlayer._0024mtD(out _2))
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(_2);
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

	private void OnEventEnd(int _1, int _1)
	{
		if (State == TaskState.Running)
		{
			m_mainCtrl.SetUIState(_1: true);
			StartUpdatePipeLine();
		}
	}

	private void OnLianBingButtonClick(UIControllerBase _1)
	{
		if (FengShenGameUtil.CanOpen())
		{
			FengShenTrainingInfo trainingInfo = FengShenEventUtil.GetTrainingInfo();
			if (trainingInfo != null && trainingInfo.ExecInstructionInfos != null && trainingInfo.ExecInstructionInfos.Count > 0)
			{
				FengShenTrainRecordUITask.StartUITask(m_currIntent, _1: true, null);
			}
			else
			{
				FengShenTrainUITask.StartUITask(m_currIntent);
			}
		}
	}

	private void OnEventButtonClick(string _1)
	{
		if (FengShenGameUtil.CanOpen())
		{
			int result = 0;
			int.TryParse(_1, out result);
			int firstUnFinishEventId = FengShenGameUtil.GetFirstUnFinishEventId(result - 1);
			if (firstUnFinishEventId > 0)
			{
				m_mainCtrl.SetUIState(_1: false);
				FengShenEventUtil.ShowEvent(firstUnFinishEventId, FengShenEventUtil.GetLocation(firstUnFinishEventId), OnEventEnd);
			}
		}
	}

	private void OnResetConfirmBtnClick()
	{
		new FengShenGiveUpRoundReqNetWork().Send((FengShenGiveUpRoundReqNetWork fengShenGiveUpRoundReqNetWork) =>
		{
			if (fengShenGiveUpRoundReqNetWork.Result == 0)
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
				CommonUtility.ShowErroCodesStringInfoAndSpecial(fengShenGiveUpRoundReqNetWork.Result);
				StartUpdatePipeLine();
			}
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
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
