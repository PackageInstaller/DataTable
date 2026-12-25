using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class MissionUITask(string p1) : UITask(p1)
{
	public enum PipeLineUpdateMode
	{
		Init,
		Update
	}

	private MissionType m_missionType = MissionType.MissionType_DailyMission;

	private MissionUIController m_mainCtrl;

	private PlayerCurrencyUIController m_playerCurrencyUIController;

	private readonly List<MissionType> m_validMissionTypes = new List<MissionType>
	{
		MissionType.MissionType_DailyMission,
		MissionType.MissionType_Challenge,
		MissionType.MissionType_Achievements
	};

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "MissionUI",
			m_layerResPath = ConstDefine.m_missionResPath
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MissionUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MissionUIController"),
			m_ctrlName = "MissionUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "MissionUI",
			m_attachPath = "./PlayerCurrency",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerCurrencyUIController"),
			m_ctrlName = "PlayerCurrencyUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AddUpdateMask(PipeLineUpdateMode.Init);
		AnalyzeIntent(p1 as UIIntentCustom);
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		Singleton<EventManager>.Instance._0024wob(EventID.Common_Change_Camp, OnMapChange);
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AddUpdateMask(PipeLineUpdateMode.Init);
		AnalyzeIntent(p1 as UIIntentCustom);
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		Singleton<EventManager>.Instance._0024wob(EventID.Common_Change_Camp, OnMapChange);
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnResume(p1, p2);
	}

	protected override void OnPause()
	{
		base.OnPause();
		Singleton<EventManager>.Instance._0024Yob(EventID.Common_Change_Camp, OnMapChange);
	}

	protected override void OnStop()
	{
		base.OnStop();
		Singleton<EventManager>.Instance._0024Yob(EventID.Common_Change_Camp, OnMapChange);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnNewIntent(p1, p2);
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		m_missionType = p1.GetStructParam<MissionType>("MissionType");
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<ItemInfo> list = new List<ItemInfo>();
		foreach (ILBGamePlayerProcessingMissionBase item in m_playerContext.GamePlayer._0024MyD())
		{
			ConfigDataMissionInfo configDataMissionInfo = item._0024Gje();
			if (configDataMissionInfo != null)
			{
				if (m_validMissionTypes.Contains(configDataMissionInfo.MissionType))
				{
					ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(configDataMissionInfo.DropReward);
					if (configDataDropGroupInfo != null)
					{
						list.AddRange(configDataDropGroupInfo.ShowItems);
					}
				}
			}
			else
			{
				TipWindowUITask.ShowTipWindow("Processing Mission Error");
				Debug.LogErrorFormat("[Mission] Processing Mission Error, Cannot Find Config Info, MissionId: {0}", item._0024Hje());
			}
		}
		foreach (int item2 in m_playerContext.GamePlayer._0024NyD())
		{
			ConfigDataMissionInfo configDataMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item2);
			if (configDataMissionInfo2 != null)
			{
				if (m_validMissionTypes.Contains(configDataMissionInfo2.MissionType))
				{
					ConfigDataDropGroupInfo configDataDropGroupInfo2 = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(configDataMissionInfo2.DropReward);
					if (configDataDropGroupInfo2 != null)
					{
						list.AddRange(configDataDropGroupInfo2.ShowItems);
					}
				}
			}
			else
			{
				TipWindowUITask.ShowTipWindow("Completed Mission Error");
				Debug.LogErrorFormat("[Mission] Completed Mission Error, Cannot Find Config Info, MissionId: {0}", item2);
			}
		}
		List<string> list2 = new List<string>();
		foreach (ItemInfo item3 in list)
		{
			CollectSprite(list2, UIUtility.GetItemIcon(item3.ItemId, item3.ItemType));
		}
		return list2;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseButtonClick);
			m_mainCtrl.SetButtonClickListener("m_getAllRewardButton", OnGetAllRewardButtonClick);
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_playerCurrencyUIController = m_uiCtrlArray[1] as PlayerCurrencyUIController;
			if (m_playerCurrencyUIController != null)
			{
				m_playerCurrencyUIController.m_belongTask = this;
			}
		}
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0 && m_mainCtrl == null)
		{
			m_mainCtrl = m_uiCtrlArray[0] as MissionUIController;
		}
	}

	protected override void UpdateView()
	{
		if (IsNeedUpdatePipeLine(PipeLineUpdateMode.Init))
		{
			PlayUIProcess(m_mainCtrl.CreateShowUIProcess());
			m_mainCtrl.SetToggleState(m_missionType);
			if (m_playerCurrencyUIController != null)
			{
				m_playerCurrencyUIController.InitDefaultCurrencyInfo();
			}
		}
		List<ILBGamePlayerProcessingMissionBase> p = m_playerContext.GamePlayer._0024MyD().ToList();
		List<int> p2 = m_playerContext.GamePlayer._0024NyD().ToList();
		m_mainCtrl.UpdateView(p, p2, IsNeedUpdatePipeLine(PipeLineUpdateMode.Init));
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnGetMissionReward += MissionCompletedConfirmReq;
			m_mainCtrl.EventOnGoToButtonClick += EventOnMissionItemGoToButtonClickCallBack;
			m_mainCtrl.EventOnToggleClick += EventOnToggleClick;
			m_mainCtrl.EventOnGetDailyScoreMissionReward += DailyScoreMissionCompletedConfirmReq;
		}
		m_playerContext.GamePlayer._0024zpd(EventOnMissionCompleteWait);
		m_playerContext.EventOnDailyRefreshNtf += EventOnDailyRefreshNtf;
		m_playerContext.EventOnPlayerInfoInitEnd += EventOnDailyRefreshNtf;
	}

	protected override void UnregisterPlayerContextEvents()
	{
		base.UnregisterPlayerContextEvents();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnGetMissionReward -= MissionCompletedConfirmReq;
			m_mainCtrl.EventOnGoToButtonClick -= EventOnMissionItemGoToButtonClickCallBack;
			m_mainCtrl.EventOnToggleClick -= EventOnToggleClick;
			m_mainCtrl.EventOnGetDailyScoreMissionReward -= DailyScoreMissionCompletedConfirmReq;
		}
		m_playerContext.GamePlayer._0024Zpd(EventOnMissionCompleteWait);
		m_playerContext.EventOnDailyRefreshNtf -= EventOnDailyRefreshNtf;
		m_playerContext.EventOnPlayerInfoInitEnd -= EventOnDailyRefreshNtf;
	}

	private bool IsNeedUpdatePipeLine(PipeLineUpdateMode p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	private void AddUpdateMask(PipeLineUpdateMode p1)
	{
		m_currPipeLineCtx = GetPipeLineCtx();
		m_currPipeLineCtx.AddUpdateMask((int)p1);
	}

	public static void StartUITask(UIIntent p1, MissionType p2 = MissionType.MissionType_DailyMission, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(MissionUITask).Name);
		uIIntentReturnable.SetParam("MissionType", p2);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3);
	}

	public static void UpdateRedPoint()
	{
		int num = 0;
		if (GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_DailyMission, out var p))
		{
			num += GetDailyMissionCanGetRewardCount();
			foreach (ILBGamePlayerProcessingMissionBase item in GameStaticVar.gamePlayer._0024MyD())
			{
				if (item._0024ije() && (item._0024Gje().MissionType == MissionType.MissionType_Achievements || item._0024Gje().MissionType == MissionType.MissionType_Challenge) && item._0024Gje().DropReward != 0)
				{
					num++;
				}
			}
			ConfigDataDailyMissionScoreRewardInfo dailyMissionScoreCnf = MissionUIController.GetDailyMissionScoreCnf();
			if (dailyMissionScoreCnf != null)
			{
				foreach (int score in dailyMissionScoreCnf.ScoreList)
				{
					if (GameStaticVar.gamePlayer._0024RyD(score, out p))
					{
						num++;
					}
				}
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_MISSION, num);
	}

	public static int GetDailyMissionCanGetRewardCount()
	{
		int num = 0;
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_DailyMission, out var _))
		{
			return 0;
		}
		ConfigDataDailyMissionScoreRewardInfo dailyMissionScoreCnf = MissionUIController.GetDailyMissionScoreCnf();
		int num2 = dailyMissionScoreCnf?.ScoreList.get_Item(dailyMissionScoreCnf.ScoreList.Count - 1) ?? 0;
		int num3 = GameStaticVar.gamePlayer._0024izd();
		foreach (ILBGamePlayerProcessingMissionBase item in GameStaticVar.gamePlayer._0024MyD())
		{
			if (item._0024ije() && item._0024Gje().MissionType == MissionType.MissionType_DailyMission && (item._0024Gje().DropReward != 0 || num2 > num3))
			{
				num++;
			}
		}
		return num;
	}

	private void OnCloseButtonClick(UIControllerBase p1)
	{
		Stop();
		ReturnPrevUITask();
		CommonUtility.FireWorldMapEnterEnd(m_currIntent);
	}

	private void OnGetAllRewardButtonClick(UIControllerBase p1)
	{
		if (m_missionType == MissionType.MissionType_DailyMission)
		{
			DailyMissionCompletedAllConfirmReq(m_missionType);
		}
	}

	private void EventOnToggleClick(MissionType p1)
	{
		m_missionType = p1;
	}

	private void EventOnMissionItemGoToButtonClickCallBack(int p1)
	{
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(p1);
		if (configDataMissionInfo != null && configDataMissionInfo.GoToFunction != GameFunctionType.GameFunctionType_DailyMission && configDataMissionInfo.GoToFunction != GameFunctionType.GameFunctionType_None && WindowJump.CanOpenJumpFunction(configDataMissionInfo.GoToFunction, 0, 0, p4: true))
		{
			UIIntentReturnable prevIntent = m_currIntent as UIIntentReturnable;
			WindowJumpIntent p2 = new WindowJumpIntent
			{
				m_prevIntent = prevIntent
			};
			WindowJump.JumpTo(configDataMissionInfo.GoToFunction, p2, p3: true, Pause);
		}
	}

	private void EventOnDailyRefreshNtf()
	{
		AddUpdateMask(PipeLineUpdateMode.Update);
		StartUpdatePipeLine();
	}

	private void OnMapChange()
	{
		if (State == TaskState.Running && MainLayer as UISceneLayer != null)
		{
			SceneManager.Instance.BringLayerToTop(MainLayer as UISceneLayer);
		}
	}

	private void MissionCompletedConfirmReq(int p1)
	{
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_MissionLock, p1, p3: false))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GMTMissionLockTip);
			return;
		}
		ILBGamePlayerProcessingMissionBase p2 = m_playerContext.GamePlayer._0024oyD(p1);
		if (GameStaticVar.gamePlayer._0024pYD(p2))
		{
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_DailyMissionGetReward_ArrestWarrantTicketFullTip), () =>
			{
				MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask2 = new MissionCompletedConfirmReqNetTask(p1);
				missionCompletedConfirmReqNetTask2.EventOnStop += OnMissionCompletedConfirmAck;
				missionCompletedConfirmReqNetTask2.Start();
			}, null);
		}
		else
		{
			MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(p1);
			missionCompletedConfirmReqNetTask.EventOnStop += OnMissionCompletedConfirmAck;
			missionCompletedConfirmReqNetTask.Start();
		}
	}

	public static void SendMissionCompleteMsg(int p1, Action<bool> p2)
	{
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_MissionLock, p1, p3: false))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GMTMissionLockTip);
			return;
		}
		Action action = () =>
		{
			MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(p1);
			missionCompletedConfirmReqNetTask.EventOnStop += (Task task) =>
			{
				MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask2 = task as MissionCompletedConfirmReqNetTask;
				if (missionCompletedConfirmReqNetTask2.Result == 0)
				{
					if (!missionCompletedConfirmReqNetTask2.Rewards.IsNullOrEmpty())
					{
						ShowRewardUITask.StartUITask(missionCompletedConfirmReqNetTask2.Rewards);
					}
					else if (GameStaticVar.gamePlayer._0024pYD(missionCompletedConfirmReqNetTask2.MissionInfo))
					{
						CommonLogicUtil.ConvertDropIdToBagItemBase(GameStaticVar.gamePlayer._0024UYD(missionCompletedConfirmReqNetTask2.MissionInfo._0024Hje()), out var p4);
						ShowRewardUITask.StartUITask(p4);
					}
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(missionCompletedConfirmReqNetTask2.Result);
				}
				if (p2 != null)
				{
					p2(missionCompletedConfirmReqNetTask2.Result == 0);
				}
			};
			missionCompletedConfirmReqNetTask.Start();
		};
		ILBGamePlayerProcessingMissionBase p3 = GameStaticVar.gamePlayer._0024oyD(p1);
		if (GameStaticVar.gamePlayer._0024pYD(p3))
		{
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_DailyMissionGetReward_ArrestWarrantTicketFullTip), action, null);
		}
		else
		{
			action();
		}
	}

	private void DailyScoreMissionCompletedConfirmReq(int p1)
	{
		SendDailyScoreMissionCompletedConfirmReq(p1);
	}

	private void SendDailyScoreMissionCompletedConfirmReq(int p1, Action<bool, List<BagItem>> p2 = null)
	{
		if (GameStaticVar.gamePlayer._0024TiD())
		{
			TipWindowUITask.ShowTipWindow(3001, TipWindowUITask.TipType.Normal);
			if (p2 != null)
			{
				p2(arg1: false, null);
			}
			return;
		}
		ConfigDataDailyMissionScoreRewardInfo dailyMissionScoreCnf = MissionUIController.GetDailyMissionScoreCnf();
		List<int> list = new List<int>();
		int p3 = 0;
		if (p1 < 0)
		{
			int num = dailyMissionScoreCnf?.ScoreList.Count ?? 0;
			for (int i = 0; i < num; i++)
			{
				list.Add(dailyMissionScoreCnf.ScoreList.get_Item(i));
			}
		}
		else
		{
			list.Add(p1);
		}
		for (int num2 = list.Count - 1; num2 >= 0; num2--)
		{
			GameStaticVar.gamePlayer._0024RyD(list.get_Item(num2), out p3);
			if (p3 == 4618 || p3 == 4619)
			{
				list.RemoveAt(num2);
			}
		}
		if (list.Count < 1)
		{
			if (p2 != null)
			{
				p2(arg1: false, null);
			}
			return;
		}
		DailyMissionGetScoreRewardReqNetTask dailyMissionGetScoreRewardReqNetTask = new DailyMissionGetScoreRewardReqNetTask(list);
		dailyMissionGetScoreRewardReqNetTask.EventOnStop += (Task task) =>
		{
			DailyMissionGetScoreRewardReqNetTask dailyMissionGetScoreRewardReqNetTask2 = task as DailyMissionGetScoreRewardReqNetTask;
			if (p2 != null)
			{
				p2(dailyMissionGetScoreRewardReqNetTask2.Result == 0, dailyMissionGetScoreRewardReqNetTask2.Rewards);
			}
			else
			{
				AddUpdateMask(PipeLineUpdateMode.Update);
				StartUpdatePipeLine();
				if (dailyMissionGetScoreRewardReqNetTask2.Rewards.Count > 0)
				{
					ShowRewardUITask.StartUITask(dailyMissionGetScoreRewardReqNetTask2.Rewards);
				}
			}
		};
		dailyMissionGetScoreRewardReqNetTask.Start();
	}

	private void DailyScoreMissionCompleteAllReq(Action<bool, List<BagItem>> p1)
	{
		SendDailyScoreMissionCompletedConfirmReq(-1, p1);
	}

	private void DailyMissionCompletedAllConfirmReq(MissionType p1)
	{
		MissionCompletedAllConfirmReqNetTask missionCompletedAllConfirmReqNetTask = new MissionCompletedAllConfirmReqNetTask(p1);
		missionCompletedAllConfirmReqNetTask.EventOnStop += OnMissionCompletedAllConfirmAck;
		missionCompletedAllConfirmReqNetTask.Start();
	}

	private void OnMissionCompletedConfirmAck(Task p1)
	{
		if (!(p1 is MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask))
		{
			Debug.LogError("MissionCompletedConfirmReqNetTask == null");
		}
		else if (missionCompletedConfirmReqNetTask.IsNetworkError)
		{
			Debug.LogError("MissionCompletedConfirmReqNetTask.IsNetworkError");
		}
		else
		{
			if (missionCompletedConfirmReqNetTask.Result != 0)
			{
				return;
			}
			AddUpdateMask(PipeLineUpdateMode.Update);
			StartUpdatePipeLine();
			List<BagItem> list = new List<BagItem>();
			if (missionCompletedConfirmReqNetTask.Rewards.Count > 0)
			{
				foreach (BagItem reward in missionCompletedConfirmReqNetTask.Rewards)
				{
					list.Add(UIUtility.ConvertBagItemToRewardItem(reward, RewardItemWithTagUIController.ERewardState.None));
				}
			}
			else if (GameStaticVar.gamePlayer._0024pYD(missionCompletedConfirmReqNetTask.MissionInfo))
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(m_playerContext.GamePlayer._0024UYD(missionCompletedConfirmReqNetTask.MissionInfo._0024Hje()), out var p2);
				foreach (BagItem item in p2)
				{
					list.Add(UIUtility.ConvertBagItemToRewardItem(item, RewardItemWithTagUIController.ERewardState.None));
				}
			}
			if (GameStaticVar.gamePlayer._0024lkD())
			{
				foreach (BagItem noviceSpeedReward in missionCompletedConfirmReqNetTask.NoviceSpeedRewards)
				{
					list.Add(UIUtility.ConvertBagItemToRewardItem(noviceSpeedReward, RewardItemWithTagUIController.ERewardState.ExtraReward));
				}
			}
			if (list.Count > 0)
			{
				ShowRewardUITask.StartUITask(list);
			}
		}
	}

	private void OnMissionCompletedAllConfirmAck(Task p1)
	{
		if (!(p1 is MissionCompletedAllConfirmReqNetTask missionCompletedAllConfirmReqNetTask))
		{
			Debug.LogError("MissionCompletedAllConfirmReqNetTask == null");
			return;
		}
		if (missionCompletedAllConfirmReqNetTask.IsNetworkError)
		{
			Debug.LogError("MissionCompletedAllConfirmReqNetTask.IsNetworkError");
			return;
		}
		List<BagItem> rewardItems = new List<BagItem>();
		if (missionCompletedAllConfirmReqNetTask.Result == 0)
		{
			foreach (BagItem reward in missionCompletedAllConfirmReqNetTask.Rewards)
			{
				rewardItems.Add(UIUtility.ConvertBagItemToRewardItem(reward, RewardItemWithTagUIController.ERewardState.None));
			}
			if (GameStaticVar.gamePlayer._0024lkD())
			{
				foreach (BagItem noviceSpeedReward in missionCompletedAllConfirmReqNetTask.NoviceSpeedRewards)
				{
					rewardItems.Add(UIUtility.ConvertBagItemToRewardItem(noviceSpeedReward, RewardItemWithTagUIController.ERewardState.ExtraReward));
				}
			}
		}
		Action<bool, List<BagItem>> p2 = (bool flag, List<BagItem> list) =>
		{
			int num;
			if (flag && list != null)
			{
				num = ((list.Count > 0) ? 1 : 0);
				if (num != 0)
				{
					rewardItems.AddRange(list);
				}
			}
			else
			{
				num = 0;
			}
			AddUpdateMask(PipeLineUpdateMode.Update);
			StartUpdatePipeLine();
			List<BagItem> list2 = ((num != 0) ? BagItemHelper._0024vmB(rewardItems) : rewardItems);
			if (list2.Count > 0)
			{
				ShowRewardUITask.StartUITask(list2);
			}
		};
		DailyScoreMissionCompleteAllReq(p2);
	}

	private void EventOnMissionCompleteWait(ILBGamePlayerProcessingMissionBase p1)
	{
		AddUpdateMask(PipeLineUpdateMode.Update);
		StartUpdatePipeLine();
	}
}
