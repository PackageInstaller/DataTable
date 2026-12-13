using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaSanGuoXHCMUITask(string _1) : UITask(_1)
{
	private UnRealSeaSanGuoXHCMUIController m_mainCtrl;

	private List<UnRealSeaSanGuoXHCMChapterInfo> m_chapterInfoList = new List<UnRealSeaSanGuoXHCMChapterInfo>();

	private int m_settingId;

	private int m_currentSeaInfoId;

	private bool m_isBattleSuccAndUnlockNext;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "UnRealSeaSanGuoXHCMMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SanGuoOB68Prefab_ABS/SanGuoMainOB68UIPrefab.prefab",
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

	public static bool HaveRedMark(int _1)
	{
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(_1);
		if (!UnRealSeaUtil.IsUnrealSeaSettingOpen(_1))
		{
			return false;
		}
		if (UnRealSeaUtil.HaveAchieveStarRedPoint(unrealSeaSettingIdByActivityId))
		{
			return true;
		}
		return false;
	}

	public static UITaskBase StartUITask(UIIntent _1, int _1 = 0, Action _1 = null, int _1 = 0)
	{
		if (!UnRealSeaUtil.IsUnrealSeaSettingOpen(_1, _1: true))
		{
			return null;
		}
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(_1);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(UnRealSeaSanGuoXHCMUITask).Name);
		uIIntentReturnable.SetParam("id", unrealSeaSettingIdByActivityId);
		uIIntentReturnable.SetParam("battleId", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		}) as UnRealSeaSanGuoXHCMUITask;
	}

	public static UITaskBase StartUITaskFromBattle(UIIntent _1, int _1, int _1)
	{
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(_1);
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(_1);
		if (unrealSeaSettingIdByActivityId <= 0 || configDataUnrealSeaLevelInfo == null)
		{
			Debug.LogError("UnRealSeaSanGuoXHCMUITask StartUITask settingId is invalid, activityId:" + _1);
			return null;
		}
		return StartUITask(_1, _1, null, configDataUnrealSeaLevelInfo.Belong.Belong.ID);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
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
		m_chapterInfoList.Clear();
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		m_settingId = uIIntentCustom.GetStructParam<int>("id");
		int structParam = (m_currIntent as UIIntentCustom).GetStructParam<int>("battleId");
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (configDataUnrealSeaSetting == null)
		{
			return;
		}
		int currentSeaInfoId = configDataUnrealSeaSetting.StartID;
		int  = 0;
		bool flag = false;
		for (int i = configDataUnrealSeaSetting.StartID; i <= configDataUnrealSeaSetting.EndID; i++)
		{
			if (ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i) != null)
			{
				bool flag2 = GameStaticVar.gamePlayer._0024PzD(configDataUnrealSeaSetting.ActivityID, i, out );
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
		bool flag3 = GameStaticVar.gamePlayer._0024OzD(m_currentSeaInfoId);
		m_isBattleSuccAndUnlockNext = structParam > 0 && !flag3 && m_currentSeaInfoId != structParam;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			SimulationGameUtility.RefreshAllRedPoint();
			m_mainCtrl.UpdateInfo(m_settingId, m_currentSeaInfoId, m_chapterInfoList);
			PlayUIProcess(m_mainCtrl.GetShowUIProcess(_1: true));
		}
		else
		{
			m_mainCtrl.UpdateInfo(m_settingId, m_currentSeaInfoId, m_chapterInfoList);
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Stop();
		ReturnPrevUITask();
	}

	private void OnExplainButtonClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_UnrealSeaSanGuo);
	}

	private void OnBossButtonClick(UIControllerBase _1)
	{
		if (XianJianChallengeUtils.CheckXianJianChallenge(_1: true))
		{
			XianJianChallengeUITask.StartUITask(m_currIntent);
			Pause();
		}
	}

	private void OnStoreButtonClick(UIControllerBase _1)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (configDataUnrealSeaSetting != null && UnRealSeaUtil.IsActivityOpen(configDataUnrealSeaSetting.ActivityID, _1: true))
		{
			ActivityStoreExchangeUITask.StartTask(configDataUnrealSeaSetting.StoreID, m_currIntent, null, delegate
			{
				Pause();
			});
		}
	}

	private void OnGameButtonClick(UIControllerBase _1)
	{
		SimulationGameEntryUITask.StartUITask(m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnBattleButtonClick(int _1, int _1)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (!UnRealSeaUtil.IsActivityOpen(configDataUnrealSeaSetting?.ActivityID ?? 0, _1: true))
		{
			return;
		}
		ConfigDataUnrealSeaInfo unrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_1);
		if (unrealSeaInfo.DialogSectionId != 0)
		{
			DialogUITask.StartDialogUITask(ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(unrealSeaInfo.DialogSectionId).DialogId, DialogCallType.Normal, delegate
			{
				OnDlgEnd(unrealSeaInfo.DialogSectionId);
			});
			return;
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(_1);
		UnRealSeaBattleReqNetTask unRealSeaBattleReqNetTask = new UnRealSeaBattleReqNetTask(configDataUnrealSeaSetting.ActivityID, configDataUnrealSeaLevelInfo);
		unRealSeaBattleReqNetTask.EventOnStop += (Task task) =>
		{
			if (task is UnRealSeaBattleReqNetTask { IsNetworkError: false, Result: 0 })
			{
				BattleStaticVar.PreIntent = ((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null);
				Stop();
			}
			else
			{
				PlayUIProcess(m_mainCtrl.GetShowUIProcess(_1: true));
			}
		};
		unRealSeaBattleReqNetTask.Start();
	}

	private void OnDlgEnd(int _1)
	{
		UnRealSeaDialogueFinishNetTask unRealSeaDialogueFinishNetTask = new UnRealSeaDialogueFinishNetTask(ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId).ActivityID, _1);
		unRealSeaDialogueFinishNetTask.EventOnUnrealSeaDlgRecRewardAck = OnGetRwdAck;
		unRealSeaDialogueFinishNetTask.Start();
	}

	private void OnGetRwdAck(int _1, int _1, List<BagItem> _1)
	{
		if (_1 != 0)
		{
			TipWindowUITask.ShowTipWindow(_1, TipWindowUITask.TipType.Normal);
			return;
		}
		if (_1.Count > 0)
		{
			ShowRewardUITask.StartUITask(_1);
		}
		OnDlgActionFinish(_1);
	}

	private void OnDlgActionFinish(int _1)
	{
		ConfigDataUnrealSeaDialogSectionInfo configDataUnrealSeaDialogSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(_1);
		if (configDataUnrealSeaDialogSectionInfo != null && configDataUnrealSeaDialogSectionInfo.CutInVideoId != 0)
		{
			ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataUnrealSeaDialogSectionInfo.CutInVideoId);
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, null);
		}
		StartUpdateView();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_QianQiuYiNuo_BanZou");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}
}
