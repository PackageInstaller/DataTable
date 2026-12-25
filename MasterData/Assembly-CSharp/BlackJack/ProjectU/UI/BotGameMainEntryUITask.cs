using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using IngameDebugConsole;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class BotGameMainEntryUITask(string p1) : UITask(typeof(BotGameMainEntryUITask).Name)
{
	public const string m_sceneCtrlRootName = "Environment";

	private List<string> m_sceneMatchPaths = new List<string> { "Assets/GameProject/RuntimeAssets/Scenes/DianCang01Series/Maps/XiaZhu01_ABS/XiaZhu01.unity" };

	private string m_sceneMatchTaskName = "BotGameMainEntryMatchSceneTask";

	public static List<string> m_sceneBattlePaths = new List<string> { "Assets/GameProject/RuntimeAssets/Scenes/DianCang01Series/Maps/XiaZhu02_ABS/XiaZhu02.unity" };

	public const string m_sceneBattleTaskName = "BotGameMainEntryBattleSceneTask";

	private BotGameGSEntryInfo m_curEntryInfo;

	private BotGameSeasonStage m_stage;

	private BotGameSeasonRedisInfo m_seasonInfo;

	private Action<BotGameSeasonRedisInfo> m_actionOnSeasonInfoUpdate;

	private int m_showMissionId;

	private bool m_openDamageRewardUITask;

	private float m_timeTicker;

	private BotGameMainEntry4PrepareStageUIController m_mainEntry4ReadyStageCtrl;

	private BotGameMainEntry4BattleStageUIController m_mainEntry4BattleStageCtrl;

	private BotGameMainEntry4ReviewStageUIController m_mainEntry4ReviewStageCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[3]
	{
		new LayerDesc
		{
			m_layerName = "BotGameMainEntry4ReadyStageUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuPrepareUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "BotGameMainEntry4BattleStageUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuBattleUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "BotGameMainEntry4ReviewStageUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuReviewUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameMainEntry4ReadyStageUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameMainEntry4PrepareStageUIController"),
			m_ctrlName = "BotGameMainEntry4PrepareStageUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameMainEntry4BattleStageUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameMainEntry4BattleStageUIController"),
			m_ctrlName = "BotGameMainEntry4BattleStageUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameMainEntry4ReviewStageUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameMainEntry4ReviewStageUIController"),
			m_ctrlName = "BotGameMainEntry4ReviewStageUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	[ConsoleMethod("botgame4ready", "下注玩法主界面", new string[] { })]
	public static void StartUITask(BotGameSeasonStage p1 = BotGameSeasonStage.MatchStage, UIIntent p2 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, "BotGameMainEntryUITask");
		uIIntentReturnable.SetParam("BotGameSeasonStage", p1);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, null, p3: true);
	}

	private void ExtractIntentParam(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_stage = p1.GetStructParam<BotGameSeasonStage>("BotGameSeasonStage");
			m_showMissionId = p1.GetStructParam<int>("ShowMissionId");
			m_openDamageRewardUITask = p1.GetStructParam<bool>("OpenDamageRewardUITask");
			p1.RemoveParam("OpenDamageRewardUITask");
			p1.RemoveParam("ShowMissionId");
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		ExtractIntentParam(p1 as UIIntentCustom);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		ManualSimpleSceneTask.StopTask(GetSceneTaskName());
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		ExtractIntentParam(p1 as UIIntentCustom);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		ExtractIntentParam(p1 as UIIntentCustom);
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		base.PrepareForStartOrResume(p1, p2);
		new BotGameGetMyBotNetTask().Send((BotGameGetMyBotNetTask botGameGetMyBotNetTask) =>
		{
			p2(obj: true);
		});
	}

	protected override void UpdateDataCache()
	{
		EquipSeparatorWrapper.SendEnterEquipSeparator(BotGameUtility.GetCurEquipSeparatorType());
		m_curEntryInfo = GameStaticVar.gamePlayer._0024WlD();
		new BotGameSeasonInfoNetTask().Send((BotGameSeasonInfoNetTask p1) =>
		{
			if (p1.Result == 0)
			{
				m_seasonInfo = p1.SeasonInfo;
				m_actionOnSeasonInfoUpdate?.Invoke(m_seasonInfo);
			}
		});
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainEntry4ReadyStageCtrl = m_uiCtrlArray[0] as BotGameMainEntry4PrepareStageUIController;
		if (m_mainEntry4ReadyStageCtrl != null)
		{
			m_mainEntry4ReadyStageCtrl.ActionOnBackBtnClick = OnBackBtnClick;
			m_mainEntry4ReadyStageCtrl.ActionOnJoinMatchBtnClick = OnJoinMatch;
			m_mainEntry4ReadyStageCtrl.ActionOnJoinBettingBtnClick = OnJoinBetting;
			m_mainEntry4ReadyStageCtrl.ActionOnBossPreviewBtnClick = OnBossPreview;
			m_mainEntry4ReadyStageCtrl.ActionOnRewardPreviewBtnClick = OnRewardPreview;
			m_mainEntry4ReadyStageCtrl.ActionOnStageEnd = OnStageEnd;
			m_mainEntry4ReadyStageCtrl.SetButtonClickListener("m_specialRewardBtn", OnResidentRwdClick);
			m_mainEntry4ReadyStageCtrl.SetButtonClickListener("m_oldWorldInfoBtn", OnOldWorldTipClick);
		}
		m_mainEntry4BattleStageCtrl = m_uiCtrlArray[1] as BotGameMainEntry4BattleStageUIController;
		if (m_mainEntry4BattleStageCtrl != null)
		{
			m_mainEntry4BattleStageCtrl.ActionOnBackBtnClick = OnBackBtnClick;
			m_mainEntry4BattleStageCtrl.ActionOnJoinBattleBtnClick = OnJoinBattle;
			m_mainEntry4BattleStageCtrl.ActionOnPrizeDetailBtnClick = OnPrizeDetail;
			m_mainEntry4BattleStageCtrl.ActionOnBattleRecordBtnClick = OnBattleRecord;
			m_mainEntry4BattleStageCtrl.ActionOnStageEnd = OnStageEnd;
		}
		m_mainEntry4ReviewStageCtrl = m_uiCtrlArray[2] as BotGameMainEntry4ReviewStageUIController;
		if (m_mainEntry4ReviewStageCtrl != null)
		{
			m_mainEntry4ReviewStageCtrl.ActionOnBackBtnClick = OnBackBtnClick;
			m_mainEntry4ReviewStageCtrl.ActionOnSummaryBtnClick = OnSummary;
			m_mainEntry4ReviewStageCtrl.ActionOnBattleRecordBtnClick = OnBattleRecord;
			m_mainEntry4ReviewStageCtrl.ActionOnPrizeDetailBtnClick = OnPrizeDetail;
		}
	}

	protected override void UpdateView()
	{
		bool p = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		UpdateSceneTask(p);
		if (m_stage <= BotGameSeasonStage.MatchStage)
		{
			ShowOrHideLayer(p1: true, m_layerArray[0]);
			ShowOrHideLayer(p1: false, m_layerArray[1]);
			ShowOrHideLayer(p1: false, m_layerArray[2]);
			m_mainEntry4ReadyStageCtrl.ShowUI(m_curEntryInfo?.EntryId ?? 1);
		}
		else if (m_stage == BotGameSeasonStage.BattleStage)
		{
			ShowOrHideLayer(p1: false, m_layerArray[0]);
			ShowOrHideLayer(p1: true, m_layerArray[1]);
			ShowOrHideLayer(p1: false, m_layerArray[2]);
			m_mainEntry4BattleStageCtrl.ShowUI(m_curEntryInfo?.EntryId ?? 1);
		}
		else
		{
			ShowOrHideLayer(p1: false, m_layerArray[0]);
			ShowOrHideLayer(p1: false, m_layerArray[1]);
			ShowOrHideLayer(p1: true, m_layerArray[2]);
			m_mainEntry4ReviewStageCtrl.ShowUI(m_curEntryInfo?.EntryId ?? 1);
		}
	}

	private void UpdateSceneTask(bool p1)
	{
		List<string> scenePaths = GetScenePaths();
		if (scenePaths == null || scenePaths.Count <= 0)
		{
			return;
		}
		Action<bool> p2 = (bool flag) =>
		{
			if (flag)
			{
				ManualSimpleSceneTask task = ManualSimpleSceneTask.GetTask(GetSceneTaskName());
				if (m_stage == BotGameSeasonStage.MatchStage)
				{
					BotGameMainSceneMatchUIController orAddCtrl = task.GetOrAddCtrl<BotGameMainSceneMatchUIController>("Environment");
					if (p1)
					{
						task.SetCameraToSameHorizontal(27f, 27f);
						orAddCtrl.EventOnMissionClick = OnMissionPreview;
					}
					orAddCtrl.UpdateView((m_curEntryInfo == null) ? 1 : m_curEntryInfo.EntryId, m_stage);
				}
				else if (m_stage == BotGameSeasonStage.BattleStage || m_stage == BotGameSeasonStage.RewardStage)
				{
					BotGameMainSceneBattleUIController orAddCtrl2 = task.GetOrAddCtrl<BotGameMainSceneBattleUIController>("Environment");
					if (p1)
					{
						orAddCtrl2.EventOnMissionClick = OnMissionPreview;
						task.SetCameraToSameHorizontal(27f, 27f);
					}
					orAddCtrl2.UpdateMainView((m_curEntryInfo == null) ? 1 : m_curEntryInfo.EntryId, p1, m_stage);
				}
			}
		};
		ManualSimpleSceneTask.UpdateTask(GetSceneTaskName(), scenePaths.get_Item(0), p2);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		BotGamePrizePoolUITask.UpdateRedPoint();
		if (m_showMissionId > 0)
		{
			if (m_seasonInfo != null)
			{
				EnterMissionDetail(m_showMissionId);
				return;
			}
			m_actionOnSeasonInfoUpdate = (BotGameSeasonRedisInfo p1) =>
			{
				EnterMissionDetail(m_showMissionId);
				m_actionOnSeasonInfoUpdate = null;
			};
		}
		else if (m_openDamageRewardUITask)
		{
			OnRewardPreview();
		}
	}

	private void OnBackBtnClick()
	{
		if (m_mainEntry4ReadyStageCtrl.gameObject.activeSelf)
		{
			m_mainEntry4ReadyStageCtrl.CloseUI(() =>
			{
				WorldMapUtil.ShowScene();
				ReturnPrevUITask();
				Stop();
			});
		}
		if (m_mainEntry4BattleStageCtrl.gameObject.activeSelf)
		{
			m_mainEntry4BattleStageCtrl.CloseUI(() =>
			{
				WorldMapUtil.ShowScene();
				ReturnPrevUITask();
				Stop();
			});
		}
		if (m_mainEntry4ReviewStageCtrl.gameObject.activeSelf)
		{
			m_mainEntry4ReviewStageCtrl.CloseUI(() =>
			{
				WorldMapUtil.ShowScene();
				ReturnPrevUITask();
				Stop();
			});
		}
	}

	private void OnJoinMatch()
	{
		if (GameStaticVar.gamePlayer._0024wjD() < GameStaticVar.gamePlayer._0024WjD())
		{
			MessageBox.Show(StringTableId.StringTableId_BotGameJoinMatchConditionTip.GetString(), () =>
			{
			});
			return;
		}
		BotGameFormationUITask.StartUITask(CurrentIntent, p2: true);
		Pause();
	}

	private void OnJoinBetting()
	{
		BotGameBetListUITask.StartUITask(CurrentIntent, (bool p1) =>
		{
			if (p1)
			{
				Pause();
			}
		});
	}

	private void OnBossPreview()
	{
		MessageBox.Show(StringTableId.StringTableId_BotGameDemoLevelTip.GetString(), () =>
		{
			BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024WlD();
			BattleStaticVar.SetReviewBattle();
			m_playerContext.GamePlayer._0024LKd(BattleType.BattleType_BotGamePreview);
			Singleton<BattleManager>.Instance.StartBattleLocal(BattleType.BattleType_BotGamePreview, botGameGSEntryInfo.Conf.DemoLevelID);
			BattleStaticVar.PreIntent = CurrentIntent;
		}, null);
	}

	private void OnRewardPreview()
	{
		BotGameBattleDamageRewardUITask.StartUITask(p1: true, null, CurrentIntent);
	}

	private void OnPrizeDetail()
	{
		BotGamePrizePoolUITask.StartTask(CurrentIntent);
		Pause();
	}

	private void OnBattleRecord()
	{
		BotGameRankingListUITask.StartUITask(CurrentIntent, m_curEntryInfo.EntryId, null, (bool p1) =>
		{
			if (p1)
			{
				Pause();
			}
		});
	}

	private void OnMissionPreview(int p1)
	{
		int p2;
		if (m_seasonInfo == null)
		{
			Debug.LogError("m_seasonInfo == null");
		}
		else if (m_stage < BotGameSeasonStage.BattleStage && GameStaticVar.gamePlayer._0024zlD(p1, out p2))
		{
			new BotGameGetMissionRewardNetTask(p1).Send((BotGameGetMissionRewardNetTask botGameGetMissionRewardNetTask) =>
			{
				if (botGameGetMissionRewardNetTask.Result == 0)
				{
					ShowRewardUITask.StartUITask(botGameGetMissionRewardNetTask.RewardItems, p2: false, () =>
					{
						EnterMissionDetail(p1);
						UpdateView();
					});
				}
				else
				{
					EnterMissionDetail(p1);
				}
			});
		}
		else if (m_stage > BotGameSeasonStage.MatchStage && GameStaticVar.gamePlayer._0024ALD(p1, out p2))
		{
			new BotGameGetBattleMissionRewardNetTask(p1).Send((BotGameGetBattleMissionRewardNetTask botGameGetBattleMissionRewardNetTask) =>
			{
				if (botGameGetBattleMissionRewardNetTask.Result == 0)
				{
					ShowRewardUITask.StartUITask(botGameGetBattleMissionRewardNetTask.RewardItems, p2: false, () =>
					{
						EnterMissionDetail(p1);
						UpdateView();
					});
				}
				else
				{
					EnterMissionDetail(p1);
				}
			});
		}
		else
		{
			EnterMissionDetail(p1);
		}
	}

	private void EnterMissionDetail(int p1)
	{
		int p2 = 0;
		List<string> list = new List<string>();
		BotGameBattleMissionRedisInfo value2;
		if (m_stage <= BotGameSeasonStage.MatchStage)
		{
			if (m_seasonInfo.GlobalMissionInfs.TryGetValue(p1, out var value))
			{
				list.AddRange(value.UserIds);
				p2 = value.TotalUsers;
			}
		}
		else if (m_seasonInfo.BattleMissionInfos.TryGetValue(p1, out value2))
		{
			list.AddRange(value2.UserIds);
			p2 = value2.UserIds.Count;
		}
		BotGameMissionDetailUITask.StartUITask(p1, list, p2, m_stage < BotGameSeasonStage.BattleStage, CurrentIntent);
	}

	private void OnJoinBattle()
	{
		if (m_stage < BotGameSeasonStage.BattleStage || !m_curEntryInfo.IsJoin)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_BotGameNotJoinMatchTip);
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			BotGameChallengeLevelUITask.StartUITask(CurrentIntent, () =>
			{
				Stop();
				UIUtility.UITaskLoadAllResCompleted(typeof(BotGameChallengeLevelUITask));
			});
		});
	}

	private void OnSummary()
	{
		if (m_stage < BotGameSeasonStage.RewardStage)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_BotGameNotPassChallenge);
			return;
		}
		if (m_curEntryInfo.HisReportId == 0 || !m_curEntryInfo.IsJoin)
		{
			MessageBox.Show(StringTableId.StringTableId_BotGameReBattleTip2, () =>
			{
				new BotGameReBattleStartNetTask().Send((BotGameReBattleStartNetTask p1) =>
				{
					if (p1.Result == 0)
					{
						int p2 = GameStaticVar.gamePlayer._0024TlD();
						ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(p2);
						Singleton<BattleManager>.Instance.StartBattle(configDataBotGameEntryInfo.RewardBattleSceneId);
						BattleStaticVar.PreIntent = CurrentIntent;
					}
				});
			}, null);
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			BotGameChallengeSummaryUITask.StartUITask(CurrentIntent, () =>
			{
				Stop();
				UIUtility.UITaskLoadAllResCompleted(typeof(BotGameChallengeSummaryUITask));
			});
		});
	}

	private void OnStageEnd()
	{
		MessageBox.Show(StringTableId.StringTableId_CurrentStageOver.GetString(), () =>
		{
			StopAllSubTasks();
			Stop();
			ReturnPrevUITask();
		});
	}

	private void StopAllSubTasks()
	{
		UIUtility.StopUITask("BotGameBetListUITask");
		UIUtility.StopUITask("BotGameChampionsListUITask");
		UIUtility.StopUITask("BotGamePopularityWinnersUITask");
		UIUtility.StopUITask("BotGameFormationSortUITask");
		UIUtility.StopUITask("BotGameRankingListUITask");
		UIUtility.StopUITask("BotGamePrizePoolUITask");
		UIUtility.StopUITask("BotGameMissionDetailUITask");
		UIUtility.StopUITask("BotGameBattleDamageRewardUITask");
		UIUtility.StopUITask("BotGameFormationUITask");
	}

	private void OnResidentRwdClick(UIControllerBase p1)
	{
		GDTribulationResidentRewardUITask.StartUITask(m_curEntryInfo?.EntryId ?? 1, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		}, GDTribulationResidentRewardUITask.UIType.BotGame);
	}

	private void OnOldWorldTipClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BotGameOldWorld);
	}

	protected override void OnTick()
	{
		base.OnTick();
		m_timeTicker -= Time.unscaledDeltaTime;
		if (m_mainEntry4ReviewStageCtrl != null && m_mainEntry4ReadyStageCtrl.gameObject.activeInHierarchy && m_timeTicker < 0.0001f)
		{
			m_mainEntry4ReadyStageCtrl.UpdateTime();
			m_timeTicker = 1f;
		}
		else if (m_mainEntry4BattleStageCtrl != null && m_mainEntry4BattleStageCtrl.gameObject.activeInHierarchy && m_timeTicker < 0.0001f)
		{
			m_mainEntry4BattleStageCtrl.UpdateTime();
			m_timeTicker = 1f;
		}
		else if (m_mainEntry4ReviewStageCtrl != null && m_mainEntry4ReviewStageCtrl.gameObject.activeInHierarchy && m_timeTicker < 0.0001f)
		{
			m_mainEntry4ReviewStageCtrl.UpdateTime();
			m_timeTicker = 1f;
		}
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_DianCang");
	}

	public List<string> GetScenePaths()
	{
		if (m_stage != BotGameSeasonStage.MatchStage)
		{
			if (m_stage != BotGameSeasonStage.BattleStage)
			{
				if (m_stage != BotGameSeasonStage.RewardStage)
				{
					return null;
				}
				return m_sceneBattlePaths;
			}
			return m_sceneBattlePaths;
		}
		return m_sceneMatchPaths;
	}

	public string GetSceneTaskName()
	{
		if (m_stage != BotGameSeasonStage.MatchStage)
		{
			if (m_stage != BotGameSeasonStage.BattleStage)
			{
				if (m_stage != BotGameSeasonStage.RewardStage)
				{
					return "";
				}
				return "BotGameMainEntryBattleSceneTask";
			}
			return "BotGameMainEntryBattleSceneTask";
		}
		return m_sceneMatchTaskName;
	}
}
