using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.UI.DifficultySelection;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using IngameDebugConsole;

namespace BlackJack.ProjectU.UI;

public class NankeDreamMainUITask : UITask
{
	public const string TaskName = "NankeDreamMainUITask";

	public const string ParamKey4Difficulty = "Difficulty";

	private NankeDreamMainUIController m_mainUICtrl;

	private RiftChapterDifficult m_difficult;

	private int m_firstPassedSectionID;

	private bool m_isNeedPlayAchievementUnlockUIProcess;

	private ConfigDataRiftReviewInfo m_nanKeDreamInfo;

	protected override LayerDesc[] LayerDescArray => new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "NankeDreamMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/NanKeYiMengPrefab_ABS/NanKeYiMengMainUIPrefab.prefab",
			m_index = 0,
			m_isUILayer = true
		}
	};

	protected override UIControllerDesc[] UICtrlDescArray => new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "NankeDreamMainUIController",
			m_attachPath = "./",
			m_attachLayerName = "NankeDreamMainUILayer",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.NankeDreamMainUIController")
		}
	};

	public NankeDreamMainUITask(string _1)
		: base("NankeDreamMainUITask")
	{
	}

	[ConsoleMethod("OpenNankeDreamMainUITask", "打开南柯一梦 主界面", new string[] { })]
	public static void OpenNankeDreamMainUITask()
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			StartUITask(null, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(NankeDreamMainUITask));
			});
		});
	}

	public static NankeDreamMainUITask StartUITask(UIIntent _1 = null, Action _1 = null, Action<bool> _1 = null)
	{
		if (!NankeDreamUtils.IsActivityOpen(_1: true))
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "NankeDreamMainUITask");
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1, _1) is NankeDreamMainUITask result))
		{
			Debug.LogError("start NankeDreamMainUITask failure");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override void OnPause()
	{
		UnRegisterEvent();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		if (!NankeDreamUtils.IsActivityOpen(_1: true))
		{
			ReturnPrevUITask();
			return false;
		}
		InitPipeLineCtx(_1);
		RegisterEvent();
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		UnRegisterEvent();
		base.OnStop();
	}

	protected override void OnTick()
	{
		base.OnTick();
		if ((bool)m_mainUICtrl)
		{
			m_mainUICtrl.TickSection();
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_nanKeDreamInfo = NankeDreamUtils.GetNankeDreamConfigDataInfo();
		m_difficult = NankeDreamUtils.GetCurrentDifficulty();
		if (NankeDreamUtils.GetAchievementCompletedCount() > NankeDreamUtils.s_achievementCompleteCount)
		{
			m_isNeedPlayAchievementUnlockUIProcess = true;
		}
		else
		{
			m_isNeedPlayAchievementUnlockUIProcess = false;
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainUICtrl = m_uiCtrlArray[0] as NankeDreamMainUIController;
		}
		RegisterEvent();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			EquipSeparatorWrapper.SendEnterEquipSeparator(OperationalActivityType.OperationalActivityType_NanKeYiMeng);
			if (NankeDreamUtils.IsFirstEnterActivity())
			{
				PlayPV(() =>
				{
					OpenDifficultySelectionPanel(NankeDreamUtils.GetCurrentDifficulty(), NankeDreamUtils.GetRecommendDifficulty());
				});
				NankeDreamUtils.RecordFirstEnter();
			}
			else
			{
				UIProcess uIProcess = m_mainUICtrl.CreateUIProcess();
				if (m_isNeedPlayAchievementUnlockUIProcess)
				{
					PlayUIProcess(uIProcess, _1: true, delegate
					{
						PostDelayTicksExecuteAction(() =>
						{
							PlayUIProcess(m_mainUICtrl.CreateAchievementUnlockUIProcess(), _1: true, delegate
							{
								NankeDreamUtils.s_achievementCompleteCount = NankeDreamUtils.GetAchievementCompletedCount();
							});
						}, 30uL);
					});
				}
				else
				{
					PlayUIProcess(uIProcess);
				}
			}
		}
		m_mainUICtrl.UpdateView(m_nanKeDreamInfo, m_difficult);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	private void RegisterEvent()
	{
		if ((bool)m_mainUICtrl)
		{
			m_mainUICtrl.SetButtonClickListener("m_closeButton", OnCloseBtnClicked);
			m_mainUICtrl.SetButtonClickListener("m_missionButton", OnMissionButtonClick);
			m_mainUICtrl.SetButtonClickListener("m_difficultySelectionButton", OnDifficultySelectionButtonClick);
			m_mainUICtrl.SetButtonClickListener("m_loadOutButton", OnLoadOutButtonClick);
			m_mainUICtrl.SetButtonClickListener("m_explainButton", OnExplainButtonClick);
			m_mainUICtrl.SetButtonClickListener("m_playPVButton", OnPlayPVButtonClick);
			m_mainUICtrl.SetButtonClickListener("m_yongBingButton", OnYongBingButtonClick);
			m_mainUICtrl.EventOnLimitedHeroBtnClick += OnLimitedHeroButtonClick;
			m_mainUICtrl.EventOnStartDialogue += OnStartDialogue;
			m_mainUICtrl.EventOnStartBattleScene += OnStartBattle;
			m_mainUICtrl.m_levelUIController.EventOnBattleStartButtonClick += OnBattleStartButtonClick;
		}
	}

	private void UnRegisterEvent()
	{
		if ((bool)m_mainUICtrl)
		{
			m_mainUICtrl.SetButtonClickListener("m_closeButton", null);
			m_mainUICtrl.SetButtonClickListener("m_missionButton", null);
			m_mainUICtrl.SetButtonClickListener("m_difficultySelectionButton", null);
			m_mainUICtrl.SetButtonClickListener("m_loadOutButton", null);
			m_mainUICtrl.SetButtonClickListener("m_explainButton", null);
			m_mainUICtrl.SetButtonClickListener("m_playPVButton", null);
			m_mainUICtrl.SetButtonClickListener("m_yongBingButton", null);
			m_mainUICtrl.EventOnLimitedHeroBtnClick -= OnLimitedHeroButtonClick;
			m_mainUICtrl.EventOnStartDialogue -= OnStartDialogue;
			m_mainUICtrl.EventOnStartBattleScene -= OnStartBattle;
			m_mainUICtrl.m_levelUIController.EventOnBattleStartButtonClick -= OnBattleStartButtonClick;
		}
	}

	private void PlayPV(Action _1 = null)
	{
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(300224);
		CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
		{
			PlayUIProcess(m_mainUICtrl.CreateUIProcess());
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void OpenDifficultySelectionPanel(RiftChapterDifficult _1, RiftChapterDifficult _1)
	{
		NankeDreamDifficultySelectionUITask.StartUITask(_1, _1, (RiftChapterDifficult riftChapterDifficult) =>
		{
			m_difficult = riftChapterDifficult;
			NankeDreamUtils.SaveCurrentDifficulty(riftChapterDifficult);
			StartUpdatePipeLine(null, true);
		});
	}

	private void OnCloseBtnClicked(UIControllerBase _1)
	{
		if (!(m_currIntent is UIIntentReturnable { PrevTaskIntent: var prevTaskIntent }))
		{
			return;
		}
		if (prevTaskIntent != null)
		{
			string targetTaskName = prevTaskIntent.TargetTaskName;
			if (UIManager.Instance.FindUITaskWithName(targetTaskName) == WorldMapUITask.Instance)
			{
				PlayUIProcess(m_mainUICtrl.CreateUIProcess(_1: false), _1: true, delegate
				{
					Pause();
					ReturnPrevUITask();
				});
			}
			else
			{
				PlayUIProcess(m_mainUICtrl.CreateUIProcess(_1: false), _1: true, delegate
				{
					Pause();
				});
				ReturnPrevUITask();
			}
		}
		else
		{
			PlayUIProcess(m_mainUICtrl.CreateUIProcess(_1: false), _1: true, delegate
			{
				Stop();
			});
		}
	}

	private void OnLimitedHeroButtonClick()
	{
		if (NankeDreamUtils.IsActivityOpen(_1: true))
		{
			NankeDreamLimitedHeroUITask.StartUITask();
		}
	}

	private void OnDifficultySelectionButtonClick(UIControllerBase _1)
	{
		if (NankeDreamUtils.IsActivityOpen(_1: true))
		{
			OpenDifficultySelectionPanel(m_difficult, m_difficult);
		}
	}

	private void OnMissionButtonClick(UIControllerBase _1)
	{
		if (NankeDreamUtils.IsActivityOpen(_1: true))
		{
			RiftReviewMissionUITask.StartUITask(MissionType.MissionType_RiftReview, null, null, null, () =>
			{
				NankeDreamUtils.UpdateRedPoint();
			}, _1: true);
		}
	}

	private void OnExplainButtonClick(UIControllerBase _1)
	{
	}

	private void OnLoadOutButtonClick(UIControllerBase _1)
	{
		if (!NankeDreamUtils.IsActivityOpen(_1: true))
		{
			return;
		}
		EquipSeparatorMainUITask.StartUITask(OperationalActivityType.OperationalActivityType_NanKeYiMeng, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnPlayPVButtonClick(UIControllerBase _1)
	{
		if (NankeDreamUtils.IsActivityOpen(_1: true))
		{
			PlayPV();
		}
	}

	private void OnYongBingButtonClick(UIControllerBase _1)
	{
		if (NankeDreamUtils.IsActivityOpen(_1: true))
		{
			m_mainUICtrl.m_mercenaryCtrl.UpdateView(m_nanKeDreamInfo);
		}
	}

	private void OnBattleStartButtonClick(ConfigDataRiftReviewSectionInfo _1)
	{
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024nce(_1.ID, out _2))
		{
			WorldMapUtil.HanleEnterLevelError(_2);
			return;
		}
		RifReviewSectionStartNetTask rifReviewSectionStartNetTask = new RifReviewSectionStartNetTask(_1.ID);
		rifReviewSectionStartNetTask.EventOnStop += (Task task) =>
		{
			RifReviewSectionStartNetTask rifReviewSectionStartNetTask2 = task as RifReviewSectionStartNetTask;
			if (rifReviewSectionStartNetTask2.Result == 0)
			{
				ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(_1.ID);
				ConfigDataRiftReviewLevelInfo configDataRiftReviewLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(configDataRiftReviewSectionInfo.RiftLevelId);
				ConfigDataDialogueInfo configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(configDataRiftReviewSectionInfo.DialogBeforeId);
				Singleton<HappeningManager>.Instance.StartBattleHappening(BattleType.BattleType_RiftReview, configDataRiftReviewLevelInfo.BattleSceneId, configDataDialogueInfo);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(rifReviewSectionStartNetTask2.Result);
			}
		};
		rifReviewSectionStartNetTask.Start();
	}

	private void OnStartDialogue(int _1)
	{
		DialogUITask.StartDialogUITask(ConfigDataLoader.Instance.GetConfigDataRiftReviewAchievementDialogue(_1).StartDialogId, DialogCallType.Normal, delegate
		{
			RiftReviewAchievementDialogueFinishNetTask riftReviewAchievementDialogueFinishNetTask = new RiftReviewAchievementDialogueFinishNetTask(_1);
			riftReviewAchievementDialogueFinishNetTask.EventOnStop += (Task task) =>
			{
				RiftReviewAchievementDialogueFinishNetTask riftReviewAchievementDialogueFinishNetTask2 = task as RiftReviewAchievementDialogueFinishNetTask;
				if (riftReviewAchievementDialogueFinishNetTask2.Result == 0)
				{
					GameStaticVar.gamePlayer._0024rce(_1);
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(riftReviewAchievementDialogueFinishNetTask2.Result);
				}
			};
			riftReviewAchievementDialogueFinishNetTask.Start();
		});
	}

	private void OnStartBattle(int _1, int _1)
	{
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendRiftReviewAchievementDialogueStartReq(_1);
		Singleton<HappeningManager>.Instance.StartBattleHappening(BattleType.BattleType_RiftReview, _1);
	}
}
