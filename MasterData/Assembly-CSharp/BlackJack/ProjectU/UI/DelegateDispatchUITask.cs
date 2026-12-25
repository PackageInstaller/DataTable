using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class DelegateDispatchUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "DelegateDispatchUILayer",
			m_layerResPath = ConstDefine.m_delegateDispatchResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[4]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "DelegateDispatchUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DelegateDispatchUIController"),
			m_ctrlName = "DelegateDispatchUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "DelegateDispatchUILayer",
			m_attachPath = "./DelegationPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DelegateMissionListUIController"),
			m_ctrlName = "DelegateMissionListUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "DelegateDispatchUILayer",
			m_attachPath = "./DelegationDetailPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DelegateMissionDetailUIController"),
			m_ctrlName = "DelegateMissionDetailUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "DelegateDispatchUILayer",
			m_attachPath = "./Margin",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DelegateActorSelectUIController"),
			m_ctrlName = "DelegateActorSelectUIController"
		}
	};

	private const string m_districtInfoParamName = "districtInfo";

	private const string m_selectedMissionIdParamName = "selectedMissionId";

	private DelegateDispatchUIController m_mainCtrl;

	private DelegateMissionListUIController m_missionListCtrl;

	private DelegateMissionDetailUIController m_missionDetailCtrl;

	private DelegateActorSelectUIController m_actorSelectCtrl;

	private List<int> m_actorIdList = new List<int>();

	private List<int> m_dispatchingMissionIdList = new List<int>();

	private DelegateDistrictInfo m_districtInfo;

	private int m_selectedMissionId;

	private int m_initialSelectedMissionId;

	private List<int> m_tempIntList = new List<int>();

	private CharFiltrateInfo m_heroFiltrateInfo = new CharFiltrateInfo();

	private List<Type> m_filtrateTypeList;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static DelegateDispatchUITask StartTask(UIIntent p1, DistrictType p2, int p3 = 0)
	{
		DelegateDistrictInfo delegateDistrictInfo = new DelegateDistrictInfo();
		delegateDistrictInfo.type = p2;
		delegateDistrictInfo.configInfo = ConfigDataLoader.Instance.GetConfigDataDistrictInfo((int)p2);
		foreach (KeyValuePair<int, ConfigDataPrestigeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPrestigeInfo())
		{
			ConfigDataPrestigeInfo value = item.Value;
			if (value.District == p2 && value.PrestigeShopItemListId.Count > 0)
			{
				delegateDistrictInfo.previewMap.Add((int)value.Level, value.PrestigeShopItemListId);
			}
		}
		delegateDistrictInfo.RefreshState();
		return StartTask(p1, delegateDistrictInfo, p3);
	}

	public static DelegateDispatchUITask StartTask(UIIntent p1, DelegateDistrictInfo p2, int p3 = 0)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(DelegateDispatchUITask).Name);
		uIIntentReturnable.SetParam("districtInfo", p2);
		if (p3 > 0)
		{
			uIIntentReturnable.SetParam("selectedMissionId", p3);
		}
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is DelegateDispatchUITask result))
		{
			Debug.LogError("start DelegateDispatchUITask error! ");
			return null;
		}
		return result;
	}

	public DelegateDispatchUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeParams(p1 as UIIntentCustom);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeParams(p1 as UIIntentCustom);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	private void AnalyzeParams(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_districtInfo = p1.GetClassParam<DelegateDistrictInfo>("districtInfo");
			m_initialSelectedMissionId = p1.GetStructParam<int>("selectedMissionId");
			p1.RemoveParam("selectedMissionId");
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as DelegateDispatchUIController;
		if (m_mainCtrl != null)
		{
			DelegateDispatchUIController mainCtrl = m_mainCtrl;
			mainCtrl.actionOnHandleReturn = (Action)Delegate.Combine(mainCtrl.actionOnHandleReturn, new Action(OnHandleReturn));
			DelegateDispatchUIController mainCtrl2 = m_mainCtrl;
			mainCtrl2.actionOnExplainBtnClicked = (Action)Delegate.Combine(mainCtrl2.actionOnExplainBtnClicked, new Action(OnExplainBtnClicked));
			DelegateDispatchUIController mainCtrl3 = m_mainCtrl;
			mainCtrl3.actionOnStoreBtnClicked = (Action<DelegateDistrictInfo>)Delegate.Combine(mainCtrl3.actionOnStoreBtnClicked, new Action<DelegateDistrictInfo>(OnStoreBtnClicked));
		}
		m_missionListCtrl = m_uiCtrlArray[1] as DelegateMissionListUIController;
		if (m_missionListCtrl != null)
		{
			DelegateMissionListUIController missionListCtrl = m_missionListCtrl;
			missionListCtrl.actionOnMissionSelectionChanged = (Action<int>)Delegate.Combine(missionListCtrl.actionOnMissionSelectionChanged, new Action<int>(OnHandleMissionItemClick));
			DelegateMissionListUIController missionListCtrl2 = m_missionListCtrl;
			missionListCtrl2.actionOnHandleConfirmBtnClick = (Action)Delegate.Combine(missionListCtrl2.actionOnHandleConfirmBtnClick, new Action(OnHandleConfirmBtnClick));
		}
		m_missionDetailCtrl = m_uiCtrlArray[2] as DelegateMissionDetailUIController;
		m_actorSelectCtrl = m_uiCtrlArray[3] as DelegateActorSelectUIController;
		if (m_actorSelectCtrl != null)
		{
			DelegateActorSelectUIController actorSelectCtrl = m_actorSelectCtrl;
			actorSelectCtrl.actionOnOnHandleDispatch = (Action<int, IList<int>, bool>)Delegate.Combine(actorSelectCtrl.actionOnOnHandleDispatch, new Action<int, IList<int>, bool>(OnHandleDispatch));
			DelegateActorSelectUIController actorSelectCtrl2 = m_actorSelectCtrl;
			actorSelectCtrl2.actionOnOnSelectChange = (Action<int, List<int>>)Delegate.Combine(actorSelectCtrl2.actionOnOnSelectChange, new Action<int, List<int>>(OnHandleSelectChange));
			DelegateActorSelectUIController actorSelectCtrl3 = m_actorSelectCtrl;
			actorSelectCtrl3.funcOnCalcActorConditionFit = (Func<int, bool, int>)Delegate.Combine(actorSelectCtrl3.funcOnCalcActorConditionFit, new Func<int, bool, int>(OnOnCalcActorConditionFit));
			m_actorSelectCtrl.actionOnFilterClick = OnFilterClick;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			DelegateDispatchUIController mainCtrl = m_mainCtrl;
			mainCtrl.actionOnHandleReturn = (Action)Delegate.Remove(mainCtrl.actionOnHandleReturn, new Action(OnHandleReturn));
			DelegateDispatchUIController mainCtrl2 = m_mainCtrl;
			mainCtrl2.actionOnExplainBtnClicked = (Action)Delegate.Remove(mainCtrl2.actionOnExplainBtnClicked, new Action(OnExplainBtnClicked));
			DelegateDispatchUIController mainCtrl3 = m_mainCtrl;
			mainCtrl3.actionOnStoreBtnClicked = (Action<DelegateDistrictInfo>)Delegate.Remove(mainCtrl3.actionOnStoreBtnClicked, new Action<DelegateDistrictInfo>(OnStoreBtnClicked));
		}
		if (m_missionListCtrl != null)
		{
			DelegateMissionListUIController missionListCtrl = m_missionListCtrl;
			missionListCtrl.actionOnMissionSelectionChanged = (Action<int>)Delegate.Remove(missionListCtrl.actionOnMissionSelectionChanged, new Action<int>(OnHandleMissionItemClick));
			DelegateMissionListUIController missionListCtrl2 = m_missionListCtrl;
			missionListCtrl2.actionOnHandleConfirmBtnClick = (Action)Delegate.Remove(missionListCtrl2.actionOnHandleConfirmBtnClick, new Action(OnHandleConfirmBtnClick));
		}
		if (m_actorSelectCtrl != null)
		{
			DelegateActorSelectUIController actorSelectCtrl = m_actorSelectCtrl;
			actorSelectCtrl.actionOnOnHandleDispatch = (Action<int, IList<int>, bool>)Delegate.Remove(actorSelectCtrl.actionOnOnHandleDispatch, new Action<int, IList<int>, bool>(OnHandleDispatch));
			DelegateActorSelectUIController actorSelectCtrl2 = m_actorSelectCtrl;
			actorSelectCtrl2.actionOnOnSelectChange = (Action<int, List<int>>)Delegate.Remove(actorSelectCtrl2.actionOnOnSelectChange, new Action<int, List<int>>(OnHandleSelectChange));
			DelegateActorSelectUIController actorSelectCtrl3 = m_actorSelectCtrl;
			actorSelectCtrl3.funcOnCalcActorConditionFit = (Func<int, bool, int>)Delegate.Remove(actorSelectCtrl3.funcOnCalcActorConditionFit, new Func<int, bool, int>(OnOnCalcActorConditionFit));
			m_actorSelectCtrl.actionOnFilterClick = null;
		}
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		ProjectUPlayerContext obj = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		obj.GamePlayer._0024tpd(OnAddNewUnlockDelegateMission);
		obj.EventOnDailyRefreshNtf += OnDailyRefreshNtf;
	}

	protected override void UnregisterPlayerContextEvents()
	{
		base.UnregisterPlayerContextEvents();
		ProjectUPlayerContext obj = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		obj.GamePlayer._0024Tpd(OnAddNewUnlockDelegateMission);
		obj.EventOnDailyRefreshNtf -= OnDailyRefreshNtf;
	}

	private void OnAddNewUnlockDelegateMission(int p1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1);
		if (configDataDelegateMissionInfo.District == m_districtInfo.type && !m_districtInfo.missionList.Contains(configDataDelegateMissionInfo))
		{
			m_districtInfo.missionList.Add(configDataDelegateMissionInfo);
			m_missionListCtrl.UpdateView(m_districtInfo);
		}
	}

	private void OnDailyRefreshNtf()
	{
		m_missionListCtrl.UpdateView(m_districtInfo);
	}

	private void OnHandleReturn()
	{
		if (m_mainCtrl.state == DelegateDispatchUIController.EState.Hero)
		{
			if (m_selectedMissionId != 0)
			{
				m_missionDetailCtrl.UpdateView(m_selectedMissionId);
			}
			m_mainCtrl.SetState(DelegateDispatchUIController.EState.List);
		}
		else
		{
			Pause();
			ReturnPrevUITask();
		}
	}

	private void OnExplainBtnClicked()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_MissionStage);
	}

	private void OnStoreBtnClicked(DelegateDistrictInfo p1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			Pause();
			StoreUITask.StartUITask(StoreId.StoreId_PrestigeShop, () =>
			{
				UIManager.Instance.FindUITaskWithName(typeof(StoreUITask).Name).ReturnFromRedirectPipLineOnLoadAllResCompleted();
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			}, m_currIntent);
		});
	}

	private void OnHandleMissionItemClick(int p1)
	{
		m_selectedMissionId = p1;
		if (m_selectedMissionId != 0)
		{
			m_missionDetailCtrl.UpdateView(m_selectedMissionId);
			m_missionDetailCtrl.SetActiveSafely(p2: true);
		}
		else
		{
			m_missionDetailCtrl.SetActiveSafely(p2: false);
		}
	}

	private void OnHandleConfirmBtnClick()
	{
		if (m_selectedMissionId == 0)
		{
			return;
		}
		ProjectUPlayerContext projectUPlayerContext = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		if (DelegateUIUtility.IsMissionAssist(m_selectedMissionId))
		{
			if (projectUPlayerContext.GamePlayer._0024HrD().Count >= 1)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024Thb(4208));
				return;
			}
			foreach (ILBProcessingDelegateMissionBase item in projectUPlayerContext.GamePlayer._0024yQD())
			{
				if (DelegateUIUtility.IsMissionAssist(item._0024WrD()))
				{
					TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024Thb(4208));
					return;
				}
			}
		}
		else
		{
			int completeMissionCount = DelegateUIUtility.GetCompleteMissionCount(p1: true);
			int processingMissionCount = DelegateUIUtility.GetProcessingMissionCount(p1: true);
			int num = GameStaticVar.gamePlayer._0024urD();
			int num2 = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_MaxDelegateMissionRewardCount);
			int stashMissionSlotCount = DelegateUIUtility.GetStashMissionSlotCount();
			int num3 = GameStaticVar.gamePlayer._0024WQD();
			if (completeMissionCount + processingMissionCount + num >= num2 || processingMissionCount + num >= num3 + stashMissionSlotCount)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024Thb(4208));
				return;
			}
		}
		m_mainCtrl.SetState(DelegateDispatchUIController.EState.Hero);
		CollectDispatching();
		m_heroFiltrateInfo.ClearValue();
		UpdateActorSelectCtrl(p1: true);
	}

	private void UpdateActorSelectCtrl(bool p1)
	{
		List<int> list = GameStaticVar.gamePlayer._0024crD(m_selectedMissionId);
		List<int> list2 = GameStaticVar.gamePlayer._0024FrD(m_selectedMissionId);
		m_actorIdList.Clear();
		foreach (int item in list2)
		{
			if (m_heroFiltrateInfo.FiltrateChar(item))
			{
				m_actorIdList.Add(item);
			}
		}
		List<int> list3 = null;
		if (!p1)
		{
			list3 = new List<int>();
			if (m_actorSelectCtrl.leaderId > 0)
			{
				list3.Add(m_actorSelectCtrl.leaderId);
			}
			list3.AddRange(m_actorSelectCtrl.memberIdList);
		}
		else if (!list.IsNullOrEmpty())
		{
			list3 = new List<int>();
			foreach (int item2 in list)
			{
				IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(item2);
				if ((!DelegateUIUtility.IsMissionActorPiece(m_selectedMissionId) || !staticActor._0024Hmd()) && m_actorIdList.Contains(item2) && !list3.Contains(item2))
				{
					list3.Add(item2);
				}
			}
		}
		bool p2 = m_heroFiltrateInfo.HasValue();
		if (p1)
		{
			m_actorSelectCtrl.UpdateView(m_selectedMissionId, m_actorIdList, list3, p2);
		}
		else
		{
			m_actorSelectCtrl.UpdateActorListView(m_selectedMissionId, m_actorIdList, list3, p2);
		}
	}

	private void OnHandleDispatch(int p1, IList<int> p2, bool p3)
	{
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_MountainRiverMission, m_selectedMissionId))
		{
			return;
		}
		if (p1 <= 0)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_TeamLeaderTip1));
			return;
		}
		if (!DelegateUIUtility.IsMissionDistrictOpen(m_selectedMissionId))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_DelegateMissionTimeOut);
			return;
		}
		List<int> list = new List<int>();
		list.Add(p1);
		list.AddRange(p2);
		int missionId = m_selectedMissionId;
		new DelegateAcceptMissionNetTask(missionId, list, p3).Start(() =>
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(missionId);
			ShowDispatchStartAnim(configDataDelegateMissionInfo.District, p1, p2);
		});
	}

	private bool CanRecordMission(int p1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1);
		if (configDataDelegateMissionInfo != null && configDataDelegateMissionInfo.Type == DelegateType.DelegateType_Normal && !configDataDelegateMissionInfo.IsDisposable)
		{
			return !DelegateUIUtility.IsMissionActorPiece(configDataDelegateMissionInfo);
		}
		return false;
	}

	private void OnHandleSelectChange(int p1, List<int> p2)
	{
		if (m_selectedMissionId != 0)
		{
			List<int> list = new List<int>();
			if (p1 > 0)
			{
				list.Add(p1);
			}
			list.AddRange(p2);
			bool flag = DelegateUIUtility.CanDelegateMissionStart(m_selectedMissionId, list);
			m_actorSelectCtrl.SetConditionState(flag);
			m_missionDetailCtrl.SetCompleteObjActive(flag);
			m_missionDetailCtrl.UpdateView(m_selectedMissionId, list);
		}
	}

	private int OnOnCalcActorConditionFit(int p1, bool p2)
	{
		m_tempIntList.Clear();
		m_tempIntList.Add(p1);
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(m_selectedMissionId);
		int num = 0;
		foreach (DelegateAcceptCondInfo acceptCond in configDataDelegateMissionInfo.AcceptCondList)
		{
			num += DelegateUIUtility.GetConditionProgressCount(acceptCond, m_tempIntList);
		}
		if (p2)
		{
			foreach (DelegateAcceptCondInfo item in configDataDelegateMissionInfo.BonusCond1)
			{
				num += DelegateUIUtility.GetConditionProgressCount(item, m_tempIntList);
			}
			foreach (DelegateAcceptCondInfo item2 in configDataDelegateMissionInfo.BonusCond2)
			{
				num += DelegateUIUtility.GetConditionProgressCount(item2, m_tempIntList);
			}
			foreach (DelegateAcceptCondInfo item3 in configDataDelegateMissionInfo.BonusCond3)
			{
				num += DelegateUIUtility.GetConditionProgressCount(item3, m_tempIntList);
			}
		}
		return num;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.SetState(DelegateDispatchUIController.EState.Show);
		}
		CollectDispatching();
		m_mainCtrl.UpdateView(m_districtInfo);
		m_missionListCtrl.UpdateView(m_districtInfo);
		if (m_initialSelectedMissionId > 0)
		{
			m_missionListCtrl.SelectMission(m_initialSelectedMissionId);
			m_initialSelectedMissionId = 0;
		}
	}

	private void ShowDispatchStartAnim(DistrictType p1, int p2, IList<int> p3)
	{
		Pause();
		ReturnPrevUITask();
		DelegateDispatchStartUITask.StartTask(null, p1, p2, p3);
	}

	private void CollectDispatching()
	{
		m_dispatchingMissionIdList.Clear();
		ProjectUPlayerContext projectUPlayerContext = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		foreach (ILBProcessingDelegateMissionBase item in projectUPlayerContext.GamePlayer._0024yQD())
		{
			m_dispatchingMissionIdList.Add(item._0024wrD());
		}
		foreach (WaitCooperateDelegateMissionInfo item2 in projectUPlayerContext.GamePlayer._0024HrD())
		{
			m_dispatchingMissionIdList.Add(item2.m_id);
		}
	}

	private void HandleUIAudio()
	{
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
	}

	private void OnFilterClick()
	{
		if (m_filtrateTypeList == null)
		{
			m_filtrateTypeList = new List<Type>
			{
				typeof(Rarity),
				typeof(ActorSign),
				typeof(CareerType),
				typeof(BasicCultivateCharFiltrateType),
				typeof(DivineWeaponCharFiltrateType),
				typeof(InnerForceCharFiltrateType),
				typeof(ArcaneSkillCharFiltrateType),
				typeof(OtherCharFiltrateType)
			};
		}
		CharacterFiltrateUITask.StartUITask(null, m_heroFiltrateInfo, m_filtrateTypeList, () =>
		{
			UpdateActorSelectCtrl(p1: false);
		});
	}
}
