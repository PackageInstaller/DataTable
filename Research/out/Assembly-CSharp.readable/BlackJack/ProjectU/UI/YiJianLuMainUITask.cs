using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class YiJianLuMainUITask(string p1) : UITask(typeof(YiJianLuMainUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "YiJianLuMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/YiJianLu_ABS/YiJianLuMainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "YiJianLuMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.YiJianLuMainUICtrl"),
			m_ctrlName = "YiJianLuMainUICtrl"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "YiJianLuMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.YiJianLuLevelGraphUICtrl"),
			m_ctrlName = "YiJianLuLevelGraphUICtrl"
		}
	};

	public YiJianLuMainUICtrl m_uiCtrl;

	public YiJianLuLevelGraphUICtrl m_levelGraphUICtrl;

	public YiJianLuLevelNodeManager m_levelNodeManager = new YiJianLuLevelNodeManager();

	private YiJianLuPage m_page;

	private int m_chapterId = -1;

	private ConfigDataSwordCompetitionPointInfo m_selectLevelInfo;

	private float m_timeTicker;

	private ILBOperationalActivityBase m_activityInfo;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public CurrencyItemUIController m_energyCtrl => m_uiCtrl.m_energyCtrl;

	public static YiJianLuMainUITask StartTask(UIIntent p1, YiJianLuPage p2 = YiJianLuPage.Entry, int p3 = -1, Action p4 = null)
	{
		string name = typeof(YiJianLuMainUITask).Name;
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, name);
		uIIntentReturnable.SetParam("page", p2);
		uIIntentReturnable.SetParam("intentLevelId", p3);
		YiJianLuMainUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p4) as YiJianLuMainUITask;
		if (obj == null)
		{
			Debug.LogError($"start {name} error!");
		}
		return obj;
	}

	public static YiJianLuMainUITask OpenYiJianLuUIThroughCampBook(YiJianLuPage p1 = YiJianLuPage.Entry, int p2 = -1)
	{
		CampBookUITask campBookUITask = CampBookUITask.StartUITask(WorldMapUITask.Instance.CurrentIntent, GameFunctionType.GameFunctionType_YiJianLu);
		WorldMapUITask.Instance.Pause();
		return StartTask(campBookUITask.CurrentIntent, p1, p2);
	}

	public void EnsureOutsideLayers()
	{
		try
		{
			if (WorldMapUITask.Instance != null)
			{
				WorldMapUITask.Instance.ShowOrHideLayer(p1: false);
				WorldMapUITask.Instance.Pause();
			}
			if (CampMapTask.Instance != null)
			{
				CampMapTask.Instance.m_mapHudTask.ShowOrHideLayer(p1: false);
				CampMapTask.PauseHudUITask();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
		}
	}

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[YiJianLuMainUITask] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[YiJianLuMainUITask] {p1}");
		}
	}

	public static void LogError(string p1)
	{
		Debug.LogError($"[YiJianLuMainUITask] {p1}");
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitData(p1, p2: true);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitData(p1, p2: false);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		CollectSprite(m_assets, "Assets/GameProject/RuntimeAssets/UI/UIImage/YiJianLu_ABS/Border_Ditu_08.png@Border_Ditu_08");
		CollectSprite(m_assets, "Assets/GameProject/RuntimeAssets/UI/UIImage/YiJianLu_ABS/Border_Ditu_07.png@Border_Ditu_07");
		CollectSprite(m_assets, "Assets/GameProject/RuntimeAssets/UI/UIImage/YiJianLu_ABS/Border_Ditu_06.png@Border_Ditu_06");
		ConfigDataSwordCompetitionChapterInfo configDataSwordCompetitionChapterInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionChapterInfo(m_chapterId);
		if (configDataSwordCompetitionChapterInfo != null)
		{
			foreach (int swordCompetitionPointId in configDataSwordCompetitionChapterInfo.SwordCompetitionPointIds)
			{
				ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(swordCompetitionPointId);
				if (configDataSwordCompetitionPointInfo != null)
				{
					CollectSprite(m_assets, configDataSwordCompetitionPointInfo.HeadImage);
				}
			}
		}
		return m_assets;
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
		m_uiCtrl = m_uiCtrlArray[0] as YiJianLuMainUICtrl;
		m_uiCtrl.SetButtonClickListener("m_btnClose", OnCloseBtnClick);
		m_uiCtrl.SetButtonClickListener("m_btnEntry", OnEntryBtnClick);
		m_uiCtrl.SetButtonClickListener("m_btnBook", OnBookBtnClick);
		m_uiCtrl.SetButtonClickListener("m_btnStartLevel", OnStartLevelBtnClick);
		m_uiCtrl.SetButtonClickListener("m_btnSelectChapter", OnSelectChapterBtnClick);
		m_uiCtrl.SetButtonClickListener("m_storeButton", OnStoreButtonClick);
		m_energyCtrl.InitEnergy();
		m_levelGraphUICtrl = m_uiCtrlArray[1] as YiJianLuLevelGraphUICtrl;
		m_levelGraphUICtrl.EventOnNodeViewClicked += OnLevelNodeViewClicked;
		m_levelGraphUICtrl.Init(m_levelNodeManager);
		m_playerContext.GamePlayer._0024npd(OnEnergyChanged);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_levelGraphUICtrl != null)
		{
			m_levelGraphUICtrl.EventOnNodeViewClicked -= OnLevelNodeViewClicked;
		}
		m_playerContext.GamePlayer._0024Npd(OnEnergyChanged);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_timeTicker = 0f;
		m_activityInfo = null;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			if (m_page == YiJianLuPage.Entry)
			{
				PlayUIProcess(m_uiCtrl.CreateUIProcess(p1: true), p2: true, (UIProcess p1, bool p2) =>
				{
					m_uiCtrl.SwitchPage(YiJianLuPage.Entry, p2: false);
				});
			}
			else if (m_page == YiJianLuPage.LevelGraph)
			{
				m_uiCtrl.SwitchPage(YiJianLuPage.LevelGraph, p2: false, (bool p1) =>
				{
					m_levelGraphUICtrl.ScrollToNodeViewGroupByLevelId((m_selectLevelInfo == null) ? (-1) : m_selectLevelInfo.ID);
				});
			}
		}
		RefreshViews(m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (!(m_uiCtrl != null))
		{
			return;
		}
		m_timeTicker -= Time.unscaledDeltaTime;
		if (m_timeTicker < 0.0001f)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_SwordCompetitionNewChapter);
			if (iLBOperationalActivityBase != null)
			{
				m_activityInfo = iLBOperationalActivityBase;
			}
			m_uiCtrl.UpdateActivityInfo(m_activityInfo);
		}
	}

	private void OnStoreButtonClick(UIControllerBase p1)
	{
		int storeId = YiJianLuHelper.GetStoreId(m_chapterId);
		if (storeId != 0)
		{
			ActivityStoreExchangeUITask.StartTask(storeId, m_currIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(ActivityStoreExchangeUITask));
				Pause();
			});
		}
	}

	public void OnCloseBtnClick(UIControllerBase p1)
	{
		Quit();
	}

	public void OnEntryBtnClick(UIControllerBase p1)
	{
		if (YiJianLuHelper.CheckOpen(p1: true))
		{
			if (m_chapterId == -1)
			{
				Log("No available chapter!", p2: true);
				TipWindowUITask.ShowTipWindow("No available chapter!");
			}
			else
			{
				m_page = YiJianLuPage.LevelGraph;
				m_uiCtrl.SwitchPage(m_page, p2: true);
				RefreshViews(p1: true);
			}
		}
	}

	public void OnBookBtnClick(UIControllerBase p1)
	{
		YiJianLuBookUITask.StartTask(new YiJianLuBookUIParam
		{
			OnGetReward = OnBookAchievementGetReward
		});
	}

	public void OnBookAchievementGetReward(int p1)
	{
		RefreshBookAchievementRedPoint();
	}

	public void OnSelectChapterBtnClick(UIControllerBase p1)
	{
		YiJianLuChapterSelectUITask.StartTask(new YiJianLuChapterSelectUIParam
		{
			OnChapterSelect = OnChapterSelect
		});
		YiJianLuHelper.CheckActivity((m_activityInfo != null) ? m_activityInfo._0024eke() : 0);
		RefreshWeekGuide(p1: false);
	}

	public void OnChapterSelect(int p1)
	{
		SaveChapterId(p1, (int p2) =>
		{
			ConfigDataSwordCompetitionChapterInfo configDataSwordCompetitionChapterInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionChapterInfo(p2);
			FillLevelNodeManager(configDataSwordCompetitionChapterInfo, p2: true);
			RefreshViews(p1: true);
		});
	}

	public void OnLevelNodeViewClicked(YiJianLuLevelNodeView p1)
	{
		YiJianLuLevelNodeVO nodeVO = p1.NodeVO;
		if (nodeVO == null)
		{
			return;
		}
		ConfigDataSwordCompetitionPointInfo levelInfo = nodeVO.LevelInfo;
		if (m_selectLevelInfo != levelInfo)
		{
			bool flag = YiJianLuHelper.IsLevelUnlock(levelInfo);
			Log(string.Format("Click level {0} {1}, {2}", levelInfo.ID, levelInfo.Name, flag ? "unlocked" : "locked"));
			if (flag)
			{
				m_selectLevelInfo = levelInfo;
				m_uiCtrl.ShowLevelInfo(m_selectLevelInfo);
				m_levelGraphUICtrl.SelectOneNodeView(m_selectLevelInfo.ID, p2: false);
			}
		}
	}

	public void OnEnergyChanged(int p1, int p2)
	{
		m_energyCtrl.ShowEnergy();
	}

	public void OnStartLevelBtnClick(UIControllerBase p1)
	{
		if (m_selectLevelInfo == null || !YiJianLuHelper.CheckOpen(p1: true))
		{
			return;
		}
		int iD = m_selectLevelInfo.ID;
		bool flag = m_playerContext.GamePlayer._0024rCe(iD, out var p2);
		Log($"Start level {iD} {m_selectLevelInfo.Name}, code {p2}");
		if (!flag)
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p2);
			return;
		}
		switch (m_selectLevelInfo.SwordCompetitionType)
		{
		case SwordCompetitionType.SwordCompetitionType_Dialog:
			StartLevelByDialog(m_selectLevelInfo);
			break;
		case SwordCompetitionType.SwordCompetitionType_Battle:
			StartLevelByBattle(m_selectLevelInfo);
			break;
		}
	}

	public void OnDialogLevelStartResp(Task p1)
	{
		if (p1 is YiJianLuLevelStartNetTask { IsNetworkError: false, Result: var result } yiJianLuLevelStartNetTask)
		{
			if (result == 0)
			{
				int levelId = yiJianLuLevelStartNetTask.LevelId;
				ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(levelId);
				Log($"Response finish Dialog type level {levelId} {((configDataSwordCompetitionPointInfo != null) ? configDataSwordCompetitionPointInfo.Name : string.Empty)}");
				if (!yiJianLuLevelStartNetTask.Rewards.IsNullOrEmpty())
				{
					ShowRewardUITask.StartUITask(yiJianLuLevelStartNetTask.Rewards);
				}
				m_selectLevelInfo = m_levelNodeManager.FindDefaultDisplayLevelNodeInfo();
				RefreshViews(p1: true);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(result);
			}
		}
		else
		{
			Log("OnDialogLevelStartResp NetworkError!");
		}
	}

	public void InitData(UIIntent p1, bool p2)
	{
		Log("InitData isInit " + p2);
		if (p2)
		{
			m_page = (p1 as UIIntentCustom).GetStructParam<YiJianLuPage>("page");
		}
		LoadChapterId(p2);
	}

	public void SaveChapterId(int p1, Action<int> p2)
	{
		YiJianLuSelectChapterNetTask yiJianLuSelectChapterNetTask = new YiJianLuSelectChapterNetTask(p1);
		yiJianLuSelectChapterNetTask.EventOnStop += (Task task) =>
		{
			if (task is YiJianLuSelectChapterNetTask { IsNetworkError: false, Result: var result } yiJianLuSelectChapterNetTask2)
			{
				if (result == 0)
				{
					m_chapterId = yiJianLuSelectChapterNetTask2.ChapterId;
					if (p2 != null)
					{
						p2(yiJianLuSelectChapterNetTask2.ChapterId);
					}
					Log($"Save chapter {m_chapterId} OK");
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(result);
				}
			}
			else
			{
				Log("YiJianLuSelectChapterNetTask IsNetworkError!");
			}
		};
		yiJianLuSelectChapterNetTask.Start();
	}

	public void LoadChapterId(bool p1)
	{
		List<ConfigDataSwordCompetitionChapterInfo> displayChapterInfos = YiJianLuHelper.GetDisplayChapterInfos();
		if (displayChapterInfos.IsNullOrEmpty())
		{
			Log("Load chapter but empty chapterDataList", p2: true);
			m_chapterId = -1;
			FillLevelNodeManager(null, p1);
			return;
		}
		m_chapterId = m_playerContext.GamePlayer._0024TCe();
		Log($"Load chapter {m_chapterId}");
		ConfigDataSwordCompetitionChapterInfo configDataSwordCompetitionChapterInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionChapterInfo(m_chapterId);
		if (configDataSwordCompetitionChapterInfo == null || !configDataSwordCompetitionChapterInfo.IsOpened || !YiJianLuHelper.IsChapterUnlock(configDataSwordCompetitionChapterInfo))
		{
			Log($"Load chapter {m_chapterId} invalid, auto redirect...", p2: true);
			ConfigDataSwordCompetitionChapterInfo configDataSwordCompetitionChapterInfo2 = displayChapterInfos.FirstOrDefault((ConfigDataSwordCompetitionChapterInfo p2) => YiJianLuHelper.IsChapterUnlock(p2));
			if (configDataSwordCompetitionChapterInfo2 != null)
			{
				SaveChapterId(configDataSwordCompetitionChapterInfo2.ID, (int p2) =>
				{
					FillLevelNodeManager(ConfigDataLoader.Instance.GetConfigDataSwordCompetitionChapterInfo(p2), p1);
				});
			}
			else
			{
				m_chapterId = -1;
			}
		}
		FillLevelNodeManager(configDataSwordCompetitionChapterInfo, p1);
	}

	private void FillLevelNodeManager(ConfigDataSwordCompetitionChapterInfo p1, bool p2)
	{
		List<ConfigDataSwordCompetitionPointInfo> levelInfos = p1.GetLevelInfos();
		m_levelNodeManager.Fill(levelInfos);
		if (p2)
		{
			m_selectLevelInfo = m_levelNodeManager.FindDefaultDisplayLevelNodeInfo();
		}
	}

	public void StartLevelByDialog(ConfigDataSwordCompetitionPointInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		int levelId = p1.ID;
		if (ConfigDataLoader.Instance.GetConfigDataDialogueInfo(p1.DialogPointId) == null)
		{
			string p2 = $"Not exist DialogueInfo config '{p1.DialogPointId}'!";
			Log(p2, p2: true);
			TipWindowUITask.ShowTipWindow(p2);
			return;
		}
		ConfigDataCutInVideo beforeBattleVideoInfo = p1.GetBeforeBattleVideoInfo();
		if (beforeBattleVideoInfo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(beforeBattleVideoInfo, () =>
			{
				Log($"Finish beforeVideo, level {levelId} {p1.Name}");
				PlayDialog(p1);
			});
		}
		else
		{
			PlayDialog(p1);
		}
	}

	private void PlayDialog(ConfigDataSwordCompetitionPointInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		int levelId = p1.ID;
		int dialogPointId = p1.DialogPointId;
		Action<int> sendRequest = (int p2) =>
		{
			YiJianLuLevelStartNetTask yiJianLuLevelStartNetTask = new YiJianLuLevelStartNetTask(p2);
			yiJianLuLevelStartNetTask.EventOnStop += OnDialogLevelStartResp;
			yiJianLuLevelStartNetTask.Start();
		};
		DialogUITask.StartDialogUITask(dialogPointId, DialogCallType.Normal, (int num) =>
		{
			Log($"Finish dialogue, level {levelId} {p1.Name}, optionIndex {num}");
			ConfigDataCutInVideo afterBattleVideoInfo = p1.GetAfterBattleVideoInfo();
			if (afterBattleVideoInfo != null)
			{
				CommonUITask.Instance.m_videoCtrl.StartPlayVideo(afterBattleVideoInfo, () =>
				{
					Log($"Finish afterVideo, level {levelId} {p1.Name}");
					sendRequest(levelId);
				});
			}
			else
			{
				sendRequest(levelId);
			}
		});
	}

	public void StartLevelByBattle(ConfigDataSwordCompetitionPointInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		ConfigDataSwordCompetitionBattleInfo battleInfo = p1.BattleInfo;
		if (battleInfo == null)
		{
			string p2 = $"Not exist SwordCompetitionBattleInfo config '{p1.SwordCompetitionBattleId}'!";
			Log(p2, p2: true);
			TipWindowUITask.ShowTipWindow(p2);
			return;
		}
		int battleSceneId = battleInfo.BattleSceneId;
		int iD = p1.ID;
		if (!UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, battleSceneId))
		{
			int p3 = ((!YiJianLuHelper.IsLevelCompleted(p1)) ? battleInfo.FirstEnergySuccess : battleInfo.EnergySuccess);
			if (!m_playerContext.GamePlayer._0024BJD(p3))
			{
				TipWindowUITask.ShowTipWindow(2005, TipWindowUITask.TipType.Normal);
				BuyEnergyUITask.StartUITask();
			}
			else
			{
				Singleton<HappeningManager>.Instance.StartBattleHappening(BattleType.BattleType_YiJianLu, iD);
				BattleResultYiJianLu.PrevIntent = (m_currIntent as UIIntentReturnable).PrevTaskIntent;
			}
		}
	}

	public void Quit()
	{
		Stop();
		if (CampBookUITask.Instance != null)
		{
			CampBookUITask.Instance.Pause();
		}
		ReturnPrevUITask();
	}

	public void RefreshViews(bool p1)
	{
		m_energyCtrl.ShowEnergy();
		ConfigDataSwordCompetitionChapterInfo configDataSwordCompetitionChapterInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionChapterInfo(m_chapterId);
		m_uiCtrl.ShowChapterInfo(configDataSwordCompetitionChapterInfo, m_page);
		if (m_levelNodeManager.IsEmpty())
		{
			Log("m_levelNodeManager IsEmpty!", p2: true);
			m_uiCtrl.HideLevelInfo();
			m_levelGraphUICtrl.HideAllGroups();
		}
		else
		{
			m_uiCtrl.ShowLevelInfo(m_selectLevelInfo);
			int p2 = ((m_selectLevelInfo == null) ? (-1) : m_selectLevelInfo.ID);
			m_levelGraphUICtrl.ShowGroups(p2, p1);
		}
		RefreshAllRedPoints();
		RefreshWeekGuide(m_page != YiJianLuPage.Entry);
	}

	public void RefreshAllRedPoints()
	{
		RefreshBookAchievementRedPoint();
		m_uiCtrl.m_storeRedMark.SetActiveSafely(m_activityInfo != null && StrangeMazeUtil.HasExchangeNewGood(m_activityInfo._0024eke()));
	}

	public void RefreshBookAchievementRedPoint()
	{
		bool flag = YiJianLuHelper.HasYiJianLuBookAchievementRedPoint();
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_YIJIANLU_BOOK, flag ? 1 : 0);
		m_uiCtrl.m_redPointBook.SetActiveSafely(flag);
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_YiJianLu");
	}

	private void RefreshWeekGuide(bool p1)
	{
		m_uiCtrl.m_weekGuideRoot.SetActiveSafely(p1 && !YiJianLuHelper.IsActivityCheck((m_activityInfo != null) ? m_activityInfo._0024eke() : 0));
	}
}
