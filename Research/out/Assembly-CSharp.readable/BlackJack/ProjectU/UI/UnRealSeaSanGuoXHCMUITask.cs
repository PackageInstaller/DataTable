using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaSanGuoXHCMUITask(string p1) : UITask(p1)
{
	private UnRealSeaSanGuoXHCMUIController m_mainCtrl;

	private List<UnRealSeaSanGuoXHCMChapterInfo> m_chapterInfoList = new List<UnRealSeaSanGuoXHCMChapterInfo>();

	private int m_settingId;

	private int m_currentSeaInfoId;

	private int m_miniGameActivityId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "UnRealSeaSanGuoXHCMMainUILayer",
			m_layerResPath = "",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "UnRealSeaSanGuoXHCMMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.UnRealSeaSanGuoXHCMUIController"),
			m_ctrlName = "UnRealSeaSanGuoXHCMUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool HaveRedMark(int p1)
	{
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(p1);
		if (!UnRealSeaUtil.IsUnrealSeaSettingOpen(p1))
		{
			return false;
		}
		if (UnRealSeaUtil.HaveAchieveStarRedPoint(unrealSeaSettingIdByActivityId))
		{
			return true;
		}
		return false;
	}

	public static UITaskBase StartUITask(UIIntent p1, int p2 = 0, Action p3 = null, int p4 = 0, int p5 = 0, bool p6 = false)
	{
		Debug.Log("UnRealSeaSanGuoXHCMUITask.StartUITask activityId=" + p2 + ", seaInfoCnfId=" + p4);
		if (!UnRealSeaUtil.IsUnrealSeaSettingOpen(p2, p2: true))
		{
			return null;
		}
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(p2);
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(unrealSeaSettingIdByActivityId);
		if (configDataUnrealSeaSetting == null || string.IsNullOrEmpty(configDataUnrealSeaSetting.PrefabResPath))
		{
			Debug.LogError("UnRealSeaSanGuoXHCMUITask invalid setting or PrefabResPath, activityId=" + p2 + ", settingId=" + unrealSeaSettingIdByActivityId);
			return null;
		}
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(UnRealSeaSanGuoXHCMUITask).Name, p2: false);
		UIIntentCustom uIIntentCustom = ((uITaskBase != null) ? (uITaskBase.CurrentIntent as UIIntentCustom) : null);
		if (uIIntentCustom != null && uIIntentCustom.GetStructParam<int>("id") != unrealSeaSettingIdByActivityId)
		{
			uITaskBase.Stop();
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(UnRealSeaSanGuoXHCMUITask).Name);
		uIIntentReturnable.SetParam("id", unrealSeaSettingIdByActivityId);
		uIIntentReturnable.SetParam("battleId", p4);
		uIIntentReturnable.SetParam("battleLevelId", p5);
		uIIntentReturnable.SetParam("isBattleWin", p6);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, (bool flag) =>
		{
			if (flag && p3 != null)
			{
				p3();
			}
		}) as UnRealSeaSanGuoXHCMUITask;
	}

	public static UITaskBase StartUITaskFromBattle(UIIntent p1, int p2, int p3, bool p4)
	{
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(p2);
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p3);
		if (unrealSeaSettingIdByActivityId <= 0 || configDataUnrealSeaLevelInfo == null)
		{
			Debug.LogError("UnRealSeaSanGuoXHCMUITask StartUITask settingId is invalid, activityId:" + p2);
			return null;
		}
		return StartUITask(p1, p2, null, configDataUnrealSeaLevelInfo.Belong.Belong.ID, p3, p4);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio(p1);
		return base.OnNewIntent(p1, p2);
	}

	private void HandleUIAudio(UIIntent p1)
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_AoRanGe");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as UnRealSeaSanGuoXHCMUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_storeBtn", OnStoreButtonClick);
			m_mainCtrl.SetButtonClickListener("m_bossBtn", OnBossButtonClick);
			m_mainCtrl.SetButtonClickListener("m_gameBtn", OnGameButtonClick);
			m_mainCtrl.SetButtonClickListener("m_explainBtn", OnExplainButtonClick);
			m_mainCtrl.EventOnBattleButtonClick = OnBattleButtonClick;
		}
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
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		m_settingId = uIIntentCustom.GetStructParam<int>("id");
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (configDataUnrealSeaSetting == null)
		{
			Debug.LogError("UnRealSeaSanGuoXHCMUITask.UpdateDataCache setting config not found, settingId=" + m_settingId);
			return;
		}
		m_layerDescArray[0].m_layerResPath = configDataUnrealSeaSetting.PrefabResPath;
		m_miniGameActivityId = 0;
		if (!int.TryParse(configDataUnrealSeaSetting.Scene, out m_miniGameActivityId) || m_miniGameActivityId <= 0)
		{
			m_miniGameActivityId = 0;
			Debug.LogError("UnRealSeaSanGuoXHCMUITask invalid mini game activity, settingId=" + m_settingId + ", Scene=" + configDataUnrealSeaSetting.Scene);
		}
		UpdateLogicData();
		ApplyBattleReturnSelection(uIIntentCustom);
	}

	private void UpdateLogicData()
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (configDataUnrealSeaSetting == null)
		{
			Debug.LogError("UnRealSeaSanGuoXHCMUITask.UpdateLogicData setting config not found, settingId=" + m_settingId);
			return;
		}
		m_chapterInfoList.Clear();
		int currentSeaInfoId = configDataUnrealSeaSetting.StartID;
		int p = 0;
		bool flag = false;
		for (int i = configDataUnrealSeaSetting.StartID; i <= configDataUnrealSeaSetting.EndID; i++)
		{
			if (ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i) != null)
			{
				bool flag2 = GameStaticVar.gamePlayer._0024Rae(configDataUnrealSeaSetting.ActivityID, i, out p);
				flag = UnRealSeaUtil.IsUnrealSeaSectionCompleteEx(i);
				UnRealSeaSanGuoXHCMChapterInfo item = new UnRealSeaSanGuoXHCMChapterInfo
				{
					SettingId = m_settingId,
					ChapterId = i,
					IsCompletedEx = flag
				};
				m_chapterInfoList.Add(item);
				if ((flag2 && !flag) | flag)
				{
					currentSeaInfoId = i;
				}
			}
		}
		m_currentSeaInfoId = currentSeaInfoId;
	}

	private void ApplyBattleReturnSelection(UIIntentCustom p1)
	{
		int battleSeaInfoId = p1.GetStructParam<int>("battleId");
		int num = m_chapterInfoList.FindIndex((UnRealSeaSanGuoXHCMChapterInfo unRealSeaSanGuoXHCMChapterInfo2) => unRealSeaSanGuoXHCMChapterInfo2.ChapterId == battleSeaInfoId);
		if (num < 0)
		{
			return;
		}
		m_currentSeaInfoId = battleSeaInfoId;
		if (!p1.GetStructParam<bool>("isBattleWin"))
		{
			m_chapterInfoList.get_Item(num).PreferredLevelId = p1.GetStructParam<int>("battleLevelId");
		}
		else if (num + 1 < m_chapterInfoList.Count)
		{
			UnRealSeaSanGuoXHCMChapterInfo unRealSeaSanGuoXHCMChapterInfo = m_chapterInfoList.get_Item(num + 1);
			if (unRealSeaSanGuoXHCMChapterInfo.IsUnlocked(out var _))
			{
				m_currentSeaInfoId = unRealSeaSanGuoXHCMChapterInfo.ChapterId;
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			RefreshMiniGameRedPoint();
			m_mainCtrl.UpdateInfo(m_settingId, m_currentSeaInfoId, m_chapterInfoList);
			PlayUIProcess(m_mainCtrl.GetShowUIProcess(p1: true));
		}
		else
		{
			m_mainCtrl.UpdateInfo(m_settingId, m_currentSeaInfoId, m_chapterInfoList);
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		ReturnPrevUITask((bool flag) =>
		{
			if (flag)
			{
				Stop();
			}
		});
	}

	private void OnExplainButtonClick(UIControllerBase p1)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		FunctionDescUITask.StartTask((configDataUnrealSeaSetting == null) ? null : ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(configDataUnrealSeaSetting.ActivityID));
	}

	private void OnBossButtonClick(UIControllerBase p1)
	{
		if (XianJianChallengeUtils.CheckXianJianChallenge(p1: true))
		{
			XianJianChallengeUITask.StartUITask(m_currIntent);
			Pause();
		}
	}

	private void OnStoreButtonClick(UIControllerBase p1)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (configDataUnrealSeaSetting != null && UnRealSeaUtil.IsActivityOpen(configDataUnrealSeaSetting.ActivityID, p2: true))
		{
			ActivityStoreExchangeUITask.StartTask(configDataUnrealSeaSetting.StoreID, m_currIntent, null, (bool flag) =>
			{
				Pause();
			});
		}
	}

	private void OnGameButtonClick(UIControllerBase p1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(m_miniGameActivityId);
		if (iLBOperationalActivityBase == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
		}
		else if (!OperateActivityUIUtil.OperateActivityJump(iLBOperationalActivityBase, null, m_currIntent, Pause))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_TempBlockFunctionTip);
		}
	}

	private void OnBattleButtonClick(int p1, int p2)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (!UnRealSeaUtil.IsActivityOpen(configDataUnrealSeaSetting?.ActivityID ?? 0, p2: true))
		{
			return;
		}
		ConfigDataUnrealSeaInfo unrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p1);
		if (unrealSeaInfo.DialogSectionId != 0)
		{
			DialogUITask.StartDialogUITask(ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(unrealSeaInfo.DialogSectionId).DialogId, DialogCallType.Normal, (int num) =>
			{
				OnDlgEnd(unrealSeaInfo.DialogSectionId);
			});
			return;
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p2);
		UnRealSeaBattleReqNetTask unRealSeaBattleReqNetTask = new UnRealSeaBattleReqNetTask(configDataUnrealSeaSetting.ActivityID, configDataUnrealSeaLevelInfo);
		unRealSeaBattleReqNetTask.EventOnStop += (Task task) =>
		{
			if (task is UnRealSeaBattleReqNetTask { IsNetworkError: false, Result: 0 })
			{
				BattleStaticVar.PreIntent = ((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null);
			}
			else
			{
				PlayUIProcess(m_mainCtrl.GetShowUIProcess(p1: true));
			}
		};
		unRealSeaBattleReqNetTask.Start();
	}

	private void OnDlgEnd(int p1)
	{
		UnRealSeaDialogueFinishNetTask unRealSeaDialogueFinishNetTask = new UnRealSeaDialogueFinishNetTask(ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId).ActivityID, p1);
		unRealSeaDialogueFinishNetTask.EventOnUnrealSeaDlgRecRewardAck = OnGetRwdAck;
		unRealSeaDialogueFinishNetTask.Start();
	}

	private void OnGetRwdAck(int p1, int p2, List<BagItem> p3)
	{
		if (p1 != 0)
		{
			TipWindowUITask.ShowTipWindow(p1, TipWindowUITask.TipType.Normal);
			return;
		}
		if (p3.Count > 0)
		{
			ShowRewardUITask.StartUITask(p3);
		}
		OnDlgActionFinish(p2);
	}

	private void OnDlgActionFinish(int p1)
	{
		ConfigDataUnrealSeaDialogSectionInfo configDataUnrealSeaDialogSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(p1);
		if (configDataUnrealSeaDialogSectionInfo != null && configDataUnrealSeaDialogSectionInfo.CutInVideoId != 0)
		{
			ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataUnrealSeaDialogSectionInfo.CutInVideoId);
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, null);
		}
		UpdateLogicData();
		StartUpdateView();
	}

	private void RefreshMiniGameRedPoint()
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(m_miniGameActivityId);
		if (configDataOperationalActivityInfo != null)
		{
			OperationalActivityType activityType = configDataOperationalActivityInfo.ActivityType;
			if (activityType != OperationalActivityType.OperationalActivityType_SimulationGame)
			{
				_ = 144;
			}
			else
			{
				SimulationGameUtility.RefreshAllRedPoint();
			}
		}
	}
}
