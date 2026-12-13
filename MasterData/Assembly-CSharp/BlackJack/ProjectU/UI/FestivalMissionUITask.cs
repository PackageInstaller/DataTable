using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class FestivalMissionUITask(string _1) : UITask(typeof(FestivalMissionUITask).Name)
{
	private List<int> m_acceptMissionId = new List<int>();

	public FestivalMissionUIController m_mainCtrl;

	private int m_recordMissionId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "FestivalMissionUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFestivalPrefab_ABS/SpringWishUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FestivalMissionUILayer",
			m_attachPath = "/",
			m_ctrlName = "FestivalMissionUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FestivalMissionUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FestivalMissionUITask StartUITask()
	{
		if (!FestivalSpUtils.CheckFestivalFunOpen(GameFunctionType.GameFunctionType_SpringFestivalMission, _1: true))
		{
			return null;
		}
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(FestivalMissionUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is FestivalMissionUITask result))
		{
			Debug.LogError("start FestivalMissionUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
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
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FestivalMissionUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_backButton", OnCloseCb);
				m_mainCtrl.SetButtonClickListener("m_wishPacketGroup", OnBoxBtnCb);
				m_mainCtrl.EventOnGetReward += CtrlOnEventOnGetReward;
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		m_mainCtrl.EventOnGetReward -= CtrlOnEventOnGetReward;
	}

	private void CtrlOnEventOnGetReward(int _1)
	{
		m_recordMissionId = 0;
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_MissionLock, _1, false))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GMTMissionLockTip);
			return;
		}
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = m_playerContext.GamePlayer._0024URD(_1);
		if (GameStaticVar.gamePlayer._0024VsD(iLBGamePlayerProcessingMissionBase))
		{
			MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_DailyMissionGetReward_ArrestWarrantTicketFullTip), () =>
			{
				MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask2 = new MissionCompletedConfirmReqNetTask(_1);
				missionCompletedConfirmReqNetTask2.EventOnStop += OnMissionCompletedConfirmAck;
				missionCompletedConfirmReqNetTask2.Start();
				m_recordMissionId = _1;
			}, null);
		}
		else
		{
			MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(_1);
			missionCompletedConfirmReqNetTask.EventOnStop += OnMissionCompletedConfirmAck;
			missionCompletedConfirmReqNetTask.Start();
			m_recordMissionId = _1;
		}
	}

	private void OnCloseCb(UIControllerBase _1)
	{
		Singleton<EventManager>.Instance._0024RNb(EventID.SpringFestival_RedPointUpdate);
		m_recordMissionId = 0;
		Stop();
	}

	private void OnBoxBtnCb(UIControllerBase _1)
	{
		if (!(GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_SpringFestival) is ILBSpringFestivalOperationalBase iLBSpringFestivalOperationalBase))
		{
			return;
		}
		iLBSpringFestivalOperationalBase._0024Gde();
		ConfigDataSpringFestivalInfo configDataSpringFestivalInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(iLBSpringFestivalOperationalBase._0024fde());
		if (!FestivalUtility.CanReceiveBoxReward() && configDataSpringFestivalInfo != null)
		{
			List<BagItem> _2 = new List<BagItem>();
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataSpringFestivalInfo.PrayerRewards, out _2);
			PreviewRewardUITask.StartUITask(m_currIntent, _2);
			return;
		}
		SpringFestivalPrayerNetTask springFestivalPrayerNetTask = new SpringFestivalPrayerNetTask();
		springFestivalPrayerNetTask.EventOnStop += (Task task) =>
		{
			if (task is SpringFestivalPrayerNetTask { IsNetworkError: false } springFestivalPrayerNetTask2)
			{
				if (springFestivalPrayerNetTask2.Result == 0)
				{
					if (springFestivalPrayerNetTask2.m_rewardItems.Count > 0)
					{
						ShowRewardUITask.StartUITask(springFestivalPrayerNetTask2.m_rewardItems);
					}
					StartUpdatePipeLine();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(springFestivalPrayerNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("ComposeItemNetTask is null or error !");
			}
		};
		springFestivalPrayerNetTask.Start();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		ILBSpringFestivalOperationalBase festivalInfo = FestivalUtility.GetFestivalInfo();
		if (festivalInfo == null)
		{
			Debug.LogError("in UpdateView, get info error !!!");
			return;
		}
		List<int> list = (m_playerContext.GamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_SpringFestival) as ILBSpringFestivalOperationalBase)._0024Hde();
		List<ILBGamePlayerProcessingMissionBase> list2 = m_playerContext.GamePlayer._0024TRD(MissionType.MissionType_SpringFestivalPrayer).ToList();
		m_acceptMissionId = ((festivalInfo._0024jde() != null) ? festivalInfo._0024jde().ToList() : new List<int>());
		if (list.Count > 0)
		{
			list.Sort(SortItems);
		}
		if (list2.Count > 0)
		{
			list2.Sort(SortGonMission);
		}
		m_mainCtrl.UpdateView(list, list2, m_recordMissionId);
		m_recordMissionId = 0;
		FestivalUtility.SpringFestivalMissionCount2Local();
	}

	private int SortItems(int _1, int _1)
	{
		if (_1 == m_recordMissionId)
		{
			return 1;
		}
		if (_1 == m_recordMissionId)
		{
			return -1;
		}
		int num = m_acceptMissionId.FindIndex((int num3) => num3 == _1);
		int num2 = m_acceptMissionId.FindIndex((int num3) => num3 == _1);
		return num - num2;
	}

	private int SortGonMission(ILBGamePlayerProcessingMissionBase _1, ILBGamePlayerProcessingMissionBase _1)
	{
		int num = (_1._0024hBe() ? 1 : 0);
		int num2 = (_1._0024hBe() ? 1 : 0);
		int num3 = m_acceptMissionId.FindIndex((int num5) => num5 == _1._0024GBe());
		int num4 = m_acceptMissionId.FindIndex((int num5) => num5 == _1._0024GBe());
		if (num2 - num != 0)
		{
			return num2 - num;
		}
		if (num3 - num4 != 0)
		{
			return num3 - num4;
		}
		return _1._0024GBe() - _1._0024GBe();
	}

	protected override void PostUpdateView()
	{
	}

	private void InitIntent(UIIntentCustom _1)
	{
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
			StartUpdatePipeLine();
			List<BagItem> list = new List<BagItem>();
			if (missionCompletedConfirmReqNetTask.Rewards.Count > 0)
			{
				foreach (BagItem reward in missionCompletedConfirmReqNetTask.Rewards)
				{
					list.Add(UIUtility.ConvertBagItemToRewardItem(reward, RewardItemWithTagUIController.ERewardState.None));
				}
			}
			else if (GameStaticVar.gamePlayer._0024VsD(missionCompletedConfirmReqNetTask.MissionInfo))
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(m_playerContext.GamePlayer._0024bSD(missionCompletedConfirmReqNetTask.MissionInfo._0024GBe()), out var _2);
				foreach (BagItem item in _2)
				{
					list.Add(UIUtility.ConvertBagItemToRewardItem(item, RewardItemWithTagUIController.ERewardState.None));
				}
			}
			if (GameStaticVar.gamePlayer._0024KeD())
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
}
