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

	public NankeDreamMainUITask(string p1)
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

	public static NankeDreamMainUITask StartUITask(UIIntent p1 = null, Action p2 = null, Action<bool> p3 = null)
	{
		if (!NankeDreamUtils.IsActivityOpen(p1: true))
		{
			return null;
		}
		UIIntentReturnable p4 = new UIIntentReturnable(p1, "NankeDreamMainUITask");
		if (!(UIManager.Instance.StartUITask(p4, p2: true, p3: false, p2, p3) is NankeDreamMainUITask result))
		{
			Debug.LogError("start NankeDreamMainUITask failure");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnPause()
	{
		UnRegisterEvent();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		if (!NankeDreamUtils.IsActivityOpen(p1: true))
		{
			ReturnPrevUITask();
			return false;
		}
		InitPipeLineCtx(p1);
		RegisterEvent();
		return base.OnResume(p1, p2);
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
				UIProcess p = m_mainUICtrl.CreateUIProcess();
				if (m_isNeedPlayAchievementUnlockUIProcess)
				{
					PlayUIProcess(p, p2: true, (UIProcess uIProcess, bool flag) =>
					{
						PostDelayTicksExecuteAction(() =>
						{
							PlayUIProcess(m_mainUICtrl.CreateAchievementUnlockUIProcess(), p2: true, (UIProcess uIProcess2, bool flag2) =>
							{
								NankeDreamUtils.s_achievementCompleteCount = NankeDreamUtils.GetAchievementCompletedCount();
							});
						}, 30uL);
					});
				}
				else
				{
					PlayUIProcess(p);
				}
			}
		}
		m_mainUICtrl.UpdateView(m_nanKeDreamInfo, m_difficult);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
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

	private void PlayPV(Action p1 = null)
	{
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(300224);
		CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
		{
			PlayUIProcess(m_mainUICtrl.CreateUIProcess());
			if (p1 != null)
			{
				p1();
			}
		});
	}

	private void OpenDifficultySelectionPanel(RiftChapterDifficult p1, RiftChapterDifficult p2)
	{
		NankeDreamDifficultySelectionUITask.StartUITask(p1, p2, (RiftChapterDifficult riftChapterDifficult) =>
		{
			m_difficult = riftChapterDifficult;
			NankeDreamUtils.SaveCurrentDifficulty(riftChapterDifficult);
			StartUpdatePipeLine(null, p2: true);
		});
	}

	private void OnCloseBtnClicked(UIControllerBase p1)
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
				PlayUIProcess(m_mainUICtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
				{
					Pause();
					ReturnPrevUITask();
				});
			}
			else
			{
				PlayUIProcess(m_mainUICtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
				{
					Pause();
				});
				ReturnPrevUITask();
			}
		}
		else
		{
			PlayUIProcess(m_mainUICtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
			{
				Stop();
			});
		}
	}

	private void OnLimitedHeroButtonClick()
	{
		if (NankeDreamUtils.IsActivityOpen(p1: true))
		{
			NankeDreamLimitedHeroUITask.StartUITask();
		}
	}

	private void OnDifficultySelectionButtonClick(UIControllerBase p1)
	{
		if (NankeDreamUtils.IsActivityOpen(p1: true))
		{
			OpenDifficultySelectionPanel(m_difficult, m_difficult);
		}
	}

	private void OnMissionButtonClick(UIControllerBase p1)
	{
		if (NankeDreamUtils.IsActivityOpen(p1: true))
		{
			RiftReviewMissionUITask.StartUITask(MissionType.MissionType_RiftReview, null, null, null, () =>
			{
				NankeDreamUtils.UpdateRedPoint();
			}, p6: true);
		}
	}

	private void OnExplainButtonClick(UIControllerBase p1)
	{
	}

	private void OnLoadOutButtonClick(UIControllerBase p1)
	{
		if (!NankeDreamUtils.IsActivityOpen(p1: true))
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

	private void OnPlayPVButtonClick(UIControllerBase p1)
	{
		if (NankeDreamUtils.IsActivityOpen(p1: true))
		{
			PlayPV();
		}
	}

	private void OnYongBingButtonClick(UIControllerBase p1)
	{
		if (NankeDreamUtils.IsActivityOpen(p1: true))
		{
			m_mainUICtrl.m_mercenaryCtrl.UpdateView(m_nanKeDreamInfo);
		}
	}

	private void OnBattleStartButtonClick(ConfigDataRiftReviewSectionInfo p1)
	{
		int p2 = 0;
		if (!GameStaticVar.gamePlayer._0024pde(p1.ID, out p2))
		{
			WorldMapUtil.HanleEnterLevelError(p2);
			return;
		}
		RifReviewSectionStartNetTask rifReviewSectionStartNetTask = new RifReviewSectionStartNetTask(p1.ID);
		rifReviewSectionStartNetTask.EventOnStop += (Task task) =>
		{
			RifReviewSectionStartNetTask rifReviewSectionStartNetTask2 = task as RifReviewSectionStartNetTask;
			if (rifReviewSectionStartNetTask2.Result == 0)
			{
				ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(p1.ID);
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

	private void OnStartDialogue(int p1)
	{
		DialogUITask.StartDialogUITask(ConfigDataLoader.Instance.GetConfigDataRiftReviewAchievementDialogue(p1).StartDialogId, DialogCallType.Normal, (int num) =>
		{
			RiftReviewAchievementDialogueFinishNetTask riftReviewAchievementDialogueFinishNetTask = new RiftReviewAchievementDialogueFinishNetTask(p1);
			riftReviewAchievementDialogueFinishNetTask.EventOnStop += (Task task) =>
			{
				RiftReviewAchievementDialogueFinishNetTask riftReviewAchievementDialogueFinishNetTask2 = task as RiftReviewAchievementDialogueFinishNetTask;
				if (riftReviewAchievementDialogueFinishNetTask2.Result == 0)
				{
					GameStaticVar.gamePlayer._0024tde(p1);
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(riftReviewAchievementDialogueFinishNetTask2.Result);
				}
			};
			riftReviewAchievementDialogueFinishNetTask.Start();
		});
	}

	private void OnStartBattle(int p1, int p2)
	{
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendRiftReviewAchievementDialogueStartReq(p1);
		Singleton<HappeningManager>.Instance.StartBattleHappening(BattleType.BattleType_RiftReview, p2);
	}
}
