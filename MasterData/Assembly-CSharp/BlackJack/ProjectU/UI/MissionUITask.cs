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

public class MissionUITask(string _1) : UITask(_1)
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

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AddUpdateMask(PipeLineUpdateMode.Init);
		AnalyzeIntent(_1 as UIIntentCustom);
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		Singleton<EventManager>.Instance._0024qNb(EventID.Common_Change_Camp, OnMapChange);
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AddUpdateMask(PipeLineUpdateMode.Init);
		AnalyzeIntent(_1 as UIIntentCustom);
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		Singleton<EventManager>.Instance._0024qNb(EventID.Common_Change_Camp, OnMapChange);
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnResume(_1, _1);
	}

	protected override void OnPause()
	{
		base.OnPause();
		Singleton<EventManager>.Instance._0024SNb(EventID.Common_Change_Camp, OnMapChange);
	}

	protected override void OnStop()
	{
		base.OnStop();
		Singleton<EventManager>.Instance._0024SNb(EventID.Common_Change_Camp, OnMapChange);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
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
		return base.OnNewIntent(_1, _1);
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		m_missionType = _1.GetStructParam<MissionType>("MissionType");
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<ItemInfo> list = new List<ItemInfo>();
		foreach (ILBGamePlayerProcessingMissionBase item in m_playerContext.GamePlayer._0024KxD())
		{
			ConfigDataMissionInfo configDataMissionInfo = item._0024RHe();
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
				Debug.LogErrorFormat("[Mission] Processing Mission Error, Cannot Find Config Info, MissionId: {0}", item._0024SHe());
			}
		}
		foreach (int item2 in m_playerContext.GamePlayer._0024LxD())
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
		List<ILBGamePlayerProcessingMissionBase> list = m_playerContext.GamePlayer._0024KxD().ToList();
		List<int> list2 = m_playerContext.GamePlayer._0024LxD().ToList();
		m_mainCtrl.UpdateView(list, list2, IsNeedUpdatePipeLine(PipeLineUpdateMode.Init));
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
		m_playerContext.GamePlayer._0024xod(EventOnMissionCompleteWait);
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
		m_playerContext.GamePlayer._0024Xod(EventOnMissionCompleteWait);
		m_playerContext.EventOnDailyRefreshNtf -= EventOnDailyRefreshNtf;
		m_playerContext.EventOnPlayerInfoInitEnd -= EventOnDailyRefreshNtf;
	}

	private bool IsNeedUpdatePipeLine(PipeLineUpdateMode _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	private void AddUpdateMask(PipeLineUpdateMode _1)
	{
		m_currPipeLineCtx = GetPipeLineCtx();
		m_currPipeLineCtx.AddUpdateMask((int)_1);
	}

	public static void StartUITask(UIIntent _1, MissionType _1 = MissionType.MissionType_DailyMission, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(MissionUITask).Name);
		uIIntentReturnable.SetParam("MissionType", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1);
	}

	public static void UpdateRedPoint()
	{
		int num = 0;
		if (GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_DailyMission, out var ))
		{
			num += GetDailyMissionCanGetRewardCount();
			foreach (ILBGamePlayerProcessingMissionBase item in GameStaticVar.gamePlayer._0024KxD())
			{
				if (item._0024tHe() && (item._0024RHe().MissionType == MissionType.MissionType_Achievements || item._0024RHe().MissionType == MissionType.MissionType_Challenge) && item._0024RHe().DropReward != 0)
				{
					num++;
				}
			}
			ConfigDataDailyMissionScoreRewardInfo dailyMissionScoreCnf = MissionUIController.GetDailyMissionScoreCnf();
			if (dailyMissionScoreCnf != null)
			{
				foreach (int score in dailyMissionScoreCnf.ScoreList)
				{
					if (GameStaticVar.gamePlayer._0024PxD(score, out ))
					{
						num++;
					}
				}
			}
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_MISSION, num);
	}

	public static int GetDailyMissionCanGetRewardCount()
	{
		int num = 0;
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_DailyMission, out var _))
		{
			return 0;
		}
		ConfigDataDailyMissionScoreRewardInfo dailyMissionScoreCnf = MissionUIController.GetDailyMissionScoreCnf();
		int num2 = dailyMissionScoreCnf?.ScoreList.get_Item(dailyMissionScoreCnf.ScoreList.Count - 1) ?? 0;
		int num3 = GameStaticVar.gamePlayer._0024gyd();
		foreach (ILBGamePlayerProcessingMissionBase item in GameStaticVar.gamePlayer._0024KxD())
		{
			if (item._0024tHe() && item._0024RHe().MissionType == MissionType.MissionType_DailyMission && (item._0024RHe().DropReward != 0 || num2 > num3))
			{
				num++;
			}
		}
		return num;
	}

	private void OnCloseButtonClick(UIControllerBase _1)
	{
		Stop();
		ReturnPrevUITask();
		CommonUtility.FireWorldMapEnterEnd(m_currIntent);
	}

	private void OnGetAllRewardButtonClick(UIControllerBase _1)
	{
		if (m_missionType == MissionType.MissionType_DailyMission)
		{
			DailyMissionCompletedAllConfirmReq(m_missionType);
		}
	}

	private void EventOnToggleClick(MissionType _1)
	{
		m_missionType = _1;
	}

	private void EventOnMissionItemGoToButtonClickCallBack(int _1)
	{
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1);
		if (configDataMissionInfo != null && configDataMissionInfo.GoToFunction != GameFunctionType.GameFunctionType_DailyMission && configDataMissionInfo.GoToFunction != GameFunctionType.GameFunctionType_None && WindowJump.CanOpenJumpFunction(configDataMissionInfo.GoToFunction, 0, 0, _1: true))
		{
			UIIntentReturnable prevIntent = m_currIntent as UIIntentReturnable;
			WindowJumpIntent windowJumpIntent = new WindowJumpIntent
			{
				m_prevIntent = prevIntent
			};
			WindowJump.JumpTo(configDataMissionInfo.GoToFunction, windowJumpIntent, _1: true, Pause);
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

	private void MissionCompletedConfirmReq(int _1)
	{
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_MissionLock, _1, false))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GMTMissionLockTip);
			return;
		}
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = m_playerContext.GamePlayer._0024mxD(_1);
		if (GameStaticVar.gamePlayer._0024nXD(iLBGamePlayerProcessingMissionBase))
		{
			MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_DailyMissionGetReward_ArrestWarrantTicketFullTip), () =>
			{
				MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask2 = new MissionCompletedConfirmReqNetTask(_1);
				missionCompletedConfirmReqNetTask2.EventOnStop += OnMissionCompletedConfirmAck;
				missionCompletedConfirmReqNetTask2.Start();
			}, null);
		}
		else
		{
			MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(_1);
			missionCompletedConfirmReqNetTask.EventOnStop += OnMissionCompletedConfirmAck;
			missionCompletedConfirmReqNetTask.Start();
		}
	}

	public static void SendMissionCompleteMsg(int _1, Action<bool> _1)
	{
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_MissionLock, _1, false))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GMTMissionLockTip);
			return;
		}
		Action action = () =>
		{
			MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(_1);
			missionCompletedConfirmReqNetTask.EventOnStop += (Task task) =>
			{
				MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask2 = task as MissionCompletedConfirmReqNetTask;
				if (missionCompletedConfirmReqNetTask2.Result == 0)
				{
					if (!missionCompletedConfirmReqNetTask2.Rewards.IsNullOrEmpty())
					{
						ShowRewardUITask.StartUITask(missionCompletedConfirmReqNetTask2.Rewards);
					}
					else if (GameStaticVar.gamePlayer._0024nXD(missionCompletedConfirmReqNetTask2.MissionInfo))
					{
						CommonLogicUtil.ConvertDropIdToBagItemBase(GameStaticVar.gamePlayer._0024SXD(missionCompletedConfirmReqNetTask2.MissionInfo._0024SHe()), out var _2);
						ShowRewardUITask.StartUITask(_2);
					}
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(missionCompletedConfirmReqNetTask2.Result);
				}
				if (_1 != null)
				{
					_1(missionCompletedConfirmReqNetTask2.Result == 0);
				}
			};
			missionCompletedConfirmReqNetTask.Start();
		};
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024mxD(_1);
		if (GameStaticVar.gamePlayer._0024nXD(iLBGamePlayerProcessingMissionBase))
		{
			MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_DailyMissionGetReward_ArrestWarrantTicketFullTip), action, null);
		}
		else
		{
			action();
		}
	}

	private void DailyScoreMissionCompletedConfirmReq(int _1)
	{
		SendDailyScoreMissionCompletedConfirmReq(_1);
	}

	private void SendDailyScoreMissionCompletedConfirmReq(int _1, Action<bool, List<BagItem>> _1 = null)
	{
		if (GameStaticVar.gamePlayer._0024RhD())
		{
			TipWindowUITask.ShowTipWindow(3001, TipWindowUITask.TipType.Normal);
			if (_1 != null)
			{
				_1(arg1: false, null);
			}
			return;
		}
		ConfigDataDailyMissionScoreRewardInfo dailyMissionScoreCnf = MissionUIController.GetDailyMissionScoreCnf();
		List<int> list = new List<int>();
		int _2 = 0;
		if (_1 < 0)
		{
			int num = dailyMissionScoreCnf?.ScoreList.Count ?? 0;
			for (int i = 0; i < num; i++)
			{
				list.Add(dailyMissionScoreCnf.ScoreList.get_Item(i));
			}
		}
		else
		{
			list.Add(_1);
		}
		for (int num2 = list.Count - 1; num2 >= 0; num2--)
		{
			GameStaticVar.gamePlayer._0024PxD(list.get_Item(num2), out _2);
			if (_2 == 4618 || _2 == 4619)
			{
				list.RemoveAt(num2);
			}
		}
		if (list.Count < 1)
		{
			if (_1 != null)
			{
				_1(arg1: false, null);
			}
			return;
		}
		DailyMissionGetScoreRewardReqNetTask dailyMissionGetScoreRewardReqNetTask = new DailyMissionGetScoreRewardReqNetTask(list);
		dailyMissionGetScoreRewardReqNetTask.EventOnStop += (Task task) =>
		{
			DailyMissionGetScoreRewardReqNetTask dailyMissionGetScoreRewardReqNetTask2 = task as DailyMissionGetScoreRewardReqNetTask;
			if (_1 != null)
			{
				_1(dailyMissionGetScoreRewardReqNetTask2.Result == 0, dailyMissionGetScoreRewardReqNetTask2.Rewards);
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

	private void DailyScoreMissionCompleteAllReq(Action<bool, List<BagItem>> _1)
	{
		SendDailyScoreMissionCompletedConfirmReq(-1, _1);
	}

	private void DailyMissionCompletedAllConfirmReq(MissionType _1)
	{
		MissionCompletedAllConfirmReqNetTask missionCompletedAllConfirmReqNetTask = new MissionCompletedAllConfirmReqNetTask(_1);
		missionCompletedAllConfirmReqNetTask.EventOnStop += OnMissionCompletedAllConfirmAck;
		missionCompletedAllConfirmReqNetTask.Start();
	}

	private void OnMissionCompletedConfirmAck(Task _1)
	{
		if (!(_1 is MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask))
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
			else if (GameStaticVar.gamePlayer._0024nXD(missionCompletedConfirmReqNetTask.MissionInfo))
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(m_playerContext.GamePlayer._0024SXD(missionCompletedConfirmReqNetTask.MissionInfo._0024SHe()), out var _2);
				foreach (BagItem item in _2)
				{
					list.Add(UIUtility.ConvertBagItemToRewardItem(item, RewardItemWithTagUIController.ERewardState.None));
				}
			}
			if (GameStaticVar.gamePlayer._0024jjD())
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

	private void OnMissionCompletedAllConfirmAck(Task _1)
	{
		if (!(_1 is MissionCompletedAllConfirmReqNetTask missionCompletedAllConfirmReqNetTask))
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
			if (GameStaticVar.gamePlayer._0024jjD())
			{
				foreach (BagItem noviceSpeedReward in missionCompletedAllConfirmReqNetTask.NoviceSpeedRewards)
				{
					rewardItems.Add(UIUtility.ConvertBagItemToRewardItem(noviceSpeedReward, RewardItemWithTagUIController.ERewardState.ExtraReward));
				}
			}
		}
		Action<bool, List<BagItem>> action = (bool flag, List<BagItem> list) =>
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
			List<BagItem> list2 = ((num != 0) ? BagItemHelper._0024MLB(rewardItems) : rewardItems);
			if (list2.Count > 0)
			{
				ShowRewardUITask.StartUITask(list2);
			}
		};
		DailyScoreMissionCompleteAllReq(action);
	}

	private void EventOnMissionCompleteWait(ILBGamePlayerProcessingMissionBase _1)
	{
		AddUpdateMask(PipeLineUpdateMode.Update);
		StartUpdatePipeLine();
	}
}
