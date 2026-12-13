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

public class YiJianLuMainUITask(string _1) : UITask(typeof(YiJianLuMainUITask).Name)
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

	public static YiJianLuMainUITask StartTask(UIIntent _1, YiJianLuPage _1 = YiJianLuPage.Entry, int _1 = -1, Action _1 = null)
	{
		string name = typeof(YiJianLuMainUITask).Name;
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, name);
		uIIntentReturnable.SetParam("page", _1);
		uIIntentReturnable.SetParam("intentLevelId", _1);
		YiJianLuMainUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as YiJianLuMainUITask;
		if (obj == null)
		{
			Debug.LogError($"start {name} error!");
		}
		return obj;
	}

	public static YiJianLuMainUITask OpenYiJianLuUIThroughCampBook(YiJianLuPage _1 = YiJianLuPage.Entry, int _1 = -1)
	{
		CampBookUITask campBookUITask = CampBookUITask.StartUITask(WorldMapUITask.Instance.CurrentIntent, GameFunctionType.GameFunctionType_YiJianLu);
		WorldMapUITask.Instance.Pause();
		return StartTask(campBookUITask.CurrentIntent, _1, _1);
	}

	public void EnsureOutsideLayers()
	{
		try
		{
			if (WorldMapUITask.Instance != null)
			{
				WorldMapUITask.Instance.ShowOrHideLayer(false);
				WorldMapUITask.Instance.Pause();
			}
			if (CampMapTask.Instance != null)
			{
				CampMapTask.Instance.m_mapHudTask.ShowOrHideLayer(false);
				CampMapTask.PauseHudUITask();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
		}
	}

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[YiJianLuMainUITask] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[YiJianLuMainUITask] {_1}");
		}
	}

	public static void LogError(string _1)
	{
		Debug.LogError($"[YiJianLuMainUITask] {_1}");
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitData(_1, _1: true);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitData(_1, _1: false);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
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
		m_playerContext.GamePlayer._0024lod(OnEnergyChanged);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_levelGraphUICtrl != null)
		{
			m_levelGraphUICtrl.EventOnNodeViewClicked -= OnLevelNodeViewClicked;
		}
		m_playerContext.GamePlayer._0024Lod(OnEnergyChanged);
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
				PlayUIProcess(m_uiCtrl.CreateUIProcess(_1: true), _1: true, delegate
				{
					m_uiCtrl.SwitchPage(YiJianLuPage.Entry, false);
				});
			}
			else if (m_page == YiJianLuPage.LevelGraph)
			{
				m_uiCtrl.SwitchPage(YiJianLuPage.LevelGraph, _1: false, delegate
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
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_SwordCompetitionNewChapter);
			if (iLBOperationalActivityBase != null)
			{
				m_activityInfo = iLBOperationalActivityBase;
			}
			m_uiCtrl.UpdateActivityInfo(m_activityInfo);
		}
	}

	private void OnStoreButtonClick(UIControllerBase _1)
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

	public void OnCloseBtnClick(UIControllerBase _1)
	{
		Quit();
	}

	public void OnEntryBtnClick(UIControllerBase _1)
	{
		if (YiJianLuHelper.CheckOpen(_1: true))
		{
			if (m_chapterId == -1)
			{
				Log("No available chapter!", _1: true);
				TipWindowUITask.ShowTipWindow("No available chapter!");
			}
			else
			{
				m_page = YiJianLuPage.LevelGraph;
				m_uiCtrl.SwitchPage(m_page, true);
				RefreshViews(_1: true);
			}
		}
	}

	public void OnBookBtnClick(UIControllerBase _1)
	{
		YiJianLuBookUITask.StartTask(new YiJianLuBookUIParam
		{
			OnGetReward = OnBookAchievementGetReward
		});
	}

	public void OnBookAchievementGetReward(int _1)
	{
		RefreshBookAchievementRedPoint();
	}

	public void OnSelectChapterBtnClick(UIControllerBase _1)
	{
		YiJianLuChapterSelectUITask.StartTask(new YiJianLuChapterSelectUIParam
		{
			OnChapterSelect = OnChapterSelect
		});
		YiJianLuHelper.CheckActivity((m_activityInfo != null) ? m_activityInfo._0024pIe() : 0);
		RefreshWeekGuide(_1: false);
	}

	public void OnChapterSelect(int _1)
	{
		SaveChapterId(_1, (int num) =>
		{
			ConfigDataSwordCompetitionChapterInfo configDataSwordCompetitionChapterInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionChapterInfo(num);
			FillLevelNodeManager(configDataSwordCompetitionChapterInfo, _1: true);
			RefreshViews(_1: true);
		});
	}

	public void OnLevelNodeViewClicked(YiJianLuLevelNodeView _1)
	{
		YiJianLuLevelNodeVO nodeVO = _1.NodeVO;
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
				m_levelGraphUICtrl.SelectOneNodeView(m_selectLevelInfo.ID, _1: false);
			}
		}
	}

	public void OnEnergyChanged(int _1, int _1)
	{
		m_energyCtrl.ShowEnergy();
	}

	public void OnStartLevelBtnClick(UIControllerBase _1)
	{
		if (m_selectLevelInfo == null || !YiJianLuHelper.CheckOpen(_1: true))
		{
			return;
		}
		int iD = m_selectLevelInfo.ID;
		bool flag = m_playerContext.GamePlayer._0024pBe(iD, out var _2);
		Log($"Start level {iD} {m_selectLevelInfo.Name}, code {_2}");
		if (!flag)
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(_2);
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

	public void OnDialogLevelStartResp(Task _1)
	{
		if (_1 is YiJianLuLevelStartNetTask { IsNetworkError: false, Result: var result } yiJianLuLevelStartNetTask)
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
				RefreshViews(_1: true);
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

	public void InitData(UIIntent _1, bool _1)
	{
		Log("InitData isInit " + _1);
		if (_1)
		{
			m_page = (_1 as UIIntentCustom).GetStructParam<YiJianLuPage>("page");
		}
		LoadChapterId(_1);
	}

	public void SaveChapterId(int _1, Action<int> _1)
	{
		YiJianLuSelectChapterNetTask yiJianLuSelectChapterNetTask = new YiJianLuSelectChapterNetTask(_1);
		yiJianLuSelectChapterNetTask.EventOnStop += (Task task) =>
		{
			if (task is YiJianLuSelectChapterNetTask { IsNetworkError: false, Result: var result } yiJianLuSelectChapterNetTask2)
			{
				if (result == 0)
				{
					m_chapterId = yiJianLuSelectChapterNetTask2.ChapterId;
					if (_1 != null)
					{
						_1(yiJianLuSelectChapterNetTask2.ChapterId);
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

	public void LoadChapterId(bool _1)
	{
		List<ConfigDataSwordCompetitionChapterInfo> displayChapterInfos = YiJianLuHelper.GetDisplayChapterInfos();
		if (displayChapterInfos.IsNullOrEmpty())
		{
			Log("Load chapter but empty chapterDataList", _1: true);
			m_chapterId = -1;
			FillLevelNodeManager(null, _1);
			return;
		}
		m_chapterId = m_playerContext.GamePlayer._0024RBe();
		Log($"Load chapter {m_chapterId}");
		ConfigDataSwordCompetitionChapterInfo configDataSwordCompetitionChapterInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionChapterInfo(m_chapterId);
		if (configDataSwordCompetitionChapterInfo == null || !configDataSwordCompetitionChapterInfo.IsOpened || !YiJianLuHelper.IsChapterUnlock(configDataSwordCompetitionChapterInfo))
		{
			Log($"Load chapter {m_chapterId} invalid, auto redirect...", _1: true);
			ConfigDataSwordCompetitionChapterInfo configDataSwordCompetitionChapterInfo2 = displayChapterInfos.FirstOrDefault((ConfigDataSwordCompetitionChapterInfo configDataSwordCompetitionChapterInfo3) => YiJianLuHelper.IsChapterUnlock(configDataSwordCompetitionChapterInfo3));
			if (configDataSwordCompetitionChapterInfo2 != null)
			{
				SaveChapterId(configDataSwordCompetitionChapterInfo2.ID, (int num) =>
				{
					FillLevelNodeManager(ConfigDataLoader.Instance.GetConfigDataSwordCompetitionChapterInfo(num), _1);
				});
			}
			else
			{
				m_chapterId = -1;
			}
		}
		FillLevelNodeManager(configDataSwordCompetitionChapterInfo, _1);
	}

	private void FillLevelNodeManager(ConfigDataSwordCompetitionChapterInfo _1, bool _1)
	{
		List<ConfigDataSwordCompetitionPointInfo> levelInfos = _1.GetLevelInfos();
		m_levelNodeManager.Fill(levelInfos);
		if (_1)
		{
			m_selectLevelInfo = m_levelNodeManager.FindDefaultDisplayLevelNodeInfo();
		}
	}

	public void StartLevelByDialog(ConfigDataSwordCompetitionPointInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		int levelId = _1.ID;
		if (ConfigDataLoader.Instance.GetConfigDataDialogueInfo(_1.DialogPointId) == null)
		{
			string text = $"Not exist DialogueInfo config '{_1.DialogPointId}'!";
			Log(text, _1: true);
			TipWindowUITask.ShowTipWindow(text);
			return;
		}
		ConfigDataCutInVideo beforeBattleVideoInfo = _1.GetBeforeBattleVideoInfo();
		if (beforeBattleVideoInfo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(beforeBattleVideoInfo, () =>
			{
				Log($"Finish beforeVideo, level {levelId} {_1.Name}");
				PlayDialog(_1);
			});
		}
		else
		{
			PlayDialog(_1);
		}
	}

	private void PlayDialog(ConfigDataSwordCompetitionPointInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		int levelId = _1.ID;
		int dialogPointId = _1.DialogPointId;
		Action<int> sendRequest = (int num) =>
		{
			YiJianLuLevelStartNetTask yiJianLuLevelStartNetTask = new YiJianLuLevelStartNetTask(num);
			yiJianLuLevelStartNetTask.EventOnStop += OnDialogLevelStartResp;
			yiJianLuLevelStartNetTask.Start();
		};
		DialogUITask.StartDialogUITask(dialogPointId, DialogCallType.Normal, (int num) =>
		{
			Log($"Finish dialogue, level {levelId} {_1.Name}, optionIndex {num}");
			ConfigDataCutInVideo afterBattleVideoInfo = _1.GetAfterBattleVideoInfo();
			if (afterBattleVideoInfo != null)
			{
				CommonUITask.Instance.m_videoCtrl.StartPlayVideo(afterBattleVideoInfo, () =>
				{
					Log($"Finish afterVideo, level {levelId} {_1.Name}");
					sendRequest(levelId);
				});
			}
			else
			{
				sendRequest(levelId);
			}
		});
	}

	public void StartLevelByBattle(ConfigDataSwordCompetitionPointInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		ConfigDataSwordCompetitionBattleInfo battleInfo = _1.BattleInfo;
		if (battleInfo == null)
		{
			string text = $"Not exist SwordCompetitionBattleInfo config '{_1.SwordCompetitionBattleId}'!";
			Log(text, _1: true);
			TipWindowUITask.ShowTipWindow(text);
			return;
		}
		int battleSceneId = battleInfo.BattleSceneId;
		int iD = _1.ID;
		if (!UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, battleSceneId))
		{
			int num = ((!YiJianLuHelper.IsLevelCompleted(_1)) ? battleInfo.FirstEnergySuccess : battleInfo.EnergySuccess);
			if (!m_playerContext.GamePlayer._0024ZiD(num))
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

	public void RefreshViews(bool _1)
	{
		m_energyCtrl.ShowEnergy();
		ConfigDataSwordCompetitionChapterInfo configDataSwordCompetitionChapterInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionChapterInfo(m_chapterId);
		m_uiCtrl.ShowChapterInfo(configDataSwordCompetitionChapterInfo, m_page);
		if (m_levelNodeManager.IsEmpty())
		{
			Log("m_levelNodeManager IsEmpty!", _1: true);
			m_uiCtrl.HideLevelInfo();
			m_levelGraphUICtrl.HideAllGroups();
		}
		else
		{
			m_uiCtrl.ShowLevelInfo(m_selectLevelInfo);
			int num = ((m_selectLevelInfo == null) ? (-1) : m_selectLevelInfo.ID);
			m_levelGraphUICtrl.ShowGroups(num, _1);
		}
		RefreshAllRedPoints();
		RefreshWeekGuide(m_page != YiJianLuPage.Entry);
	}

	public void RefreshAllRedPoints()
	{
		RefreshBookAchievementRedPoint();
		m_uiCtrl.m_storeRedMark.SetActiveSafely(m_activityInfo != null && StrangeMazeUtil.HasExchangeNewGood(m_activityInfo._0024pIe()));
	}

	public void RefreshBookAchievementRedPoint()
	{
		bool flag = YiJianLuHelper.HasYiJianLuBookAchievementRedPoint();
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_YIJIANLU_BOOK, flag ? 1 : 0);
		m_uiCtrl.m_redPointBook.SetActiveSafely(flag);
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_YiJianLu");
	}

	private void RefreshWeekGuide(bool _1)
	{
		m_uiCtrl.m_weekGuideRoot.SetActiveSafely(_1 && !YiJianLuHelper.IsActivityCheck((m_activityInfo != null) ? m_activityInfo._0024pIe() : 0));
	}
}
