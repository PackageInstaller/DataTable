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

	public static DelegateDispatchUITask StartTask(UIIntent _1, DistrictType _1, int _1 = 0)
	{
		DelegateDistrictInfo delegateDistrictInfo = new DelegateDistrictInfo();
		delegateDistrictInfo.type = _1;
		delegateDistrictInfo.configInfo = ConfigDataLoader.Instance.GetConfigDataDistrictInfo((int)_1);
		foreach (KeyValuePair<int, ConfigDataPrestigeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPrestigeInfo())
		{
			ConfigDataPrestigeInfo value = item.Value;
			if (value.District == _1 && value.PrestigeShopItemListId.Count > 0)
			{
				delegateDistrictInfo.previewMap.Add((int)value.Level, value.PrestigeShopItemListId);
			}
		}
		delegateDistrictInfo.RefreshState();
		return StartTask(_1, delegateDistrictInfo, _1);
	}

	public static DelegateDispatchUITask StartTask(UIIntent _1, DelegateDistrictInfo _1, int _1 = 0)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(DelegateDispatchUITask).Name);
		uIIntentReturnable.SetParam("districtInfo", _1);
		if (_1 > 0)
		{
			uIIntentReturnable.SetParam("selectedMissionId", _1);
		}
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is DelegateDispatchUITask result))
		{
			Debug.LogError("start DelegateDispatchUITask error! ");
			return null;
		}
		return result;
	}

	public DelegateDispatchUITask(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyzeParams(_1 as UIIntentCustom);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeParams(_1 as UIIntentCustom);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
	}

	private void AnalyzeParams(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_districtInfo = _1.GetClassParam<DelegateDistrictInfo>("districtInfo");
			m_initialSelectedMissionId = _1.GetStructParam<int>("selectedMissionId");
			_1.RemoveParam("selectedMissionId");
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
		obj.GamePlayer._0024rod(OnAddNewUnlockDelegateMission);
		obj.EventOnDailyRefreshNtf += OnDailyRefreshNtf;
	}

	protected override void UnregisterPlayerContextEvents()
	{
		base.UnregisterPlayerContextEvents();
		ProjectUPlayerContext obj = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		obj.GamePlayer._0024Rod(OnAddNewUnlockDelegateMission);
		obj.EventOnDailyRefreshNtf -= OnDailyRefreshNtf;
	}

	private void OnAddNewUnlockDelegateMission(int _1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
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

	private void OnStoreBtnClicked(DelegateDistrictInfo _1)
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

	private void OnHandleMissionItemClick(int _1)
	{
		m_selectedMissionId = _1;
		if (m_selectedMissionId != 0)
		{
			m_missionDetailCtrl.UpdateView(m_selectedMissionId);
			m_missionDetailCtrl.SetActiveSafely(_1: true);
		}
		else
		{
			m_missionDetailCtrl.SetActiveSafely(_1: false);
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
			if (projectUPlayerContext.GamePlayer._0024FqD().Count >= 1)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024NGb(4208));
				return;
			}
			foreach (ILBProcessingDelegateMissionBase item in projectUPlayerContext.GamePlayer._0024wPD())
			{
				if (DelegateUIUtility.IsMissionAssist(item._0024UqD()))
				{
					TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024NGb(4208));
					return;
				}
			}
		}
		else
		{
			int completeMissionCount = DelegateUIUtility.GetCompleteMissionCount(_1: true);
			int processingMissionCount = DelegateUIUtility.GetProcessingMissionCount(_1: true);
			int num = GameStaticVar.gamePlayer._0024sqD();
			int num2 = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_MaxDelegateMissionRewardCount);
			int stashMissionSlotCount = DelegateUIUtility.GetStashMissionSlotCount();
			int num3 = GameStaticVar.gamePlayer._0024UPD();
			if (completeMissionCount + processingMissionCount + num >= num2 || processingMissionCount + num >= num3 + stashMissionSlotCount)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024NGb(4208));
				return;
			}
		}
		m_mainCtrl.SetState(DelegateDispatchUIController.EState.Hero);
		CollectDispatching();
		m_heroFiltrateInfo.ClearValue();
		UpdateActorSelectCtrl(_1: true);
	}

	private void UpdateActorSelectCtrl(bool _1)
	{
		List<int> list = GameStaticVar.gamePlayer._0024aqD(m_selectedMissionId);
		List<int> list2 = GameStaticVar.gamePlayer._0024DqD(m_selectedMissionId);
		m_actorIdList.Clear();
		foreach (int item in list2)
		{
			if (m_heroFiltrateInfo.FiltrateChar(item))
			{
				m_actorIdList.Add(item);
			}
		}
		List<int> list3 = null;
		if (!_1)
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
				IStaticActor staticActor = GameStaticVar.gamePlayer._0024qmD(item2);
				if ((!DelegateUIUtility.IsMissionActorPiece(m_selectedMissionId) || !staticActor._0024Fld()) && m_actorIdList.Contains(item2) && !list3.Contains(item2))
				{
					list3.Add(item2);
				}
			}
		}
		bool flag = m_heroFiltrateInfo.HasValue();
		if (_1)
		{
			m_actorSelectCtrl.UpdateView(m_selectedMissionId, m_actorIdList, list3, flag);
		}
		else
		{
			m_actorSelectCtrl.UpdateActorListView(m_selectedMissionId, m_actorIdList, list3, flag);
		}
	}

	private void OnHandleDispatch(int _1, IList<int> _1, bool _1)
	{
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_MountainRiverMission, m_selectedMissionId))
		{
			return;
		}
		if (_1 <= 0)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_TeamLeaderTip1));
			return;
		}
		if (!DelegateUIUtility.IsMissionDistrictOpen(m_selectedMissionId))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_DelegateMissionTimeOut);
			return;
		}
		List<int> list = new List<int>();
		list.Add(_1);
		list.AddRange(_1);
		int missionId = m_selectedMissionId;
		new DelegateAcceptMissionNetTask(missionId, list, _1).Start(() =>
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(missionId);
			ShowDispatchStartAnim(configDataDelegateMissionInfo.District, _1, _1);
		});
	}

	private bool CanRecordMission(int _1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		if (configDataDelegateMissionInfo != null && configDataDelegateMissionInfo.Type == DelegateType.DelegateType_Normal && !configDataDelegateMissionInfo.IsDisposable)
		{
			return !DelegateUIUtility.IsMissionActorPiece(configDataDelegateMissionInfo);
		}
		return false;
	}

	private void OnHandleSelectChange(int _1, List<int> _1)
	{
		if (m_selectedMissionId != 0)
		{
			List<int> list = new List<int>();
			if (_1 > 0)
			{
				list.Add(_1);
			}
			list.AddRange(_1);
			bool flag = DelegateUIUtility.CanDelegateMissionStart(m_selectedMissionId, list);
			m_actorSelectCtrl.SetConditionState(flag);
			m_missionDetailCtrl.SetCompleteObjActive(flag);
			m_missionDetailCtrl.UpdateView(m_selectedMissionId, list);
		}
	}

	private int OnOnCalcActorConditionFit(int _1, bool _1)
	{
		m_tempIntList.Clear();
		m_tempIntList.Add(_1);
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(m_selectedMissionId);
		int num = 0;
		foreach (DelegateAcceptCondInfo acceptCond in configDataDelegateMissionInfo.AcceptCondList)
		{
			num += DelegateUIUtility.GetConditionProgressCount(acceptCond, m_tempIntList);
		}
		if (_1)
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

	private void ShowDispatchStartAnim(DistrictType _1, int _1, IList<int> _1)
	{
		Pause();
		ReturnPrevUITask();
		DelegateDispatchStartUITask.StartTask(null, _1, _1, _1);
	}

	private void CollectDispatching()
	{
		m_dispatchingMissionIdList.Clear();
		ProjectUPlayerContext projectUPlayerContext = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		foreach (ILBProcessingDelegateMissionBase item in projectUPlayerContext.GamePlayer._0024wPD())
		{
			m_dispatchingMissionIdList.Add(item._0024uqD());
		}
		foreach (WaitCooperateDelegateMissionInfo item2 in projectUPlayerContext.GamePlayer._0024FqD())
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
			UpdateActorSelectCtrl(_1: false);
		});
	}
}
