using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class DelegateUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "DelegateUILayer",
			m_layerResPath = ConstDefine.m_delegateResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "DelegateUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DelegateUIController"),
			m_ctrlName = "DelegateUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "DelegateUILayer",
			m_attachPath = "./CompletePanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DelegateRewardUIController"),
			m_ctrlName = "DelegateRewardUIController"
		}
	};

	private DelegateUIController m_mainCtrl;

	private DelegateRewardUIController m_rewardCtrl;

	private DistrictType[] m_districtTypes;

	private int m_slotCount;

	private List<ILBProcessingDelegateMissionBase> m_dispatchingMissionList = new List<ILBProcessingDelegateMissionBase>();

	private Dictionary<int, DelegateDistrictInfo> m_districtInfoMap = new Dictionary<int, DelegateDistrictInfo>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static DelegateUITask StartTask(UIIntent _1, Action _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(DelegateUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is DelegateUITask result))
		{
			Debug.LogError("start DelegateUITask error! ");
			return null;
		}
		return result;
	}

	public DelegateUITask(string _1)
		: base(_1)
	{
		foreach (DistrictType value2 in Enum.GetValues(typeof(DistrictType)))
		{
			if (value2 == DistrictType.DistrictType_None)
			{
				continue;
			}
			DelegateDistrictInfo delegateDistrictInfo = new DelegateDistrictInfo
			{
				type = value2,
				configInfo = ConfigDataLoader.Instance.GetConfigDataDistrictInfo((int)value2)
			};
			foreach (KeyValuePair<int, ConfigDataPrestigeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPrestigeInfo())
			{
				ConfigDataPrestigeInfo value = item.Value;
				if (value.District == value2 && value.PrestigeShopItemListId.Count > 0)
				{
					delegateDistrictInfo.previewMap.Add((int)value.Level, value.PrestigeShopItemListId);
				}
			}
			m_districtInfoMap.Add((int)value2, delegateDistrictInfo);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as DelegateUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnHandleReturn = OnHandleReturn;
			m_mainCtrl.actionOnHandleMapItemClick = OnHandleMapItemClick;
			m_mainCtrl.actionOnHandleBackBtnClick = OnHandleBackBtnClick;
			m_mainCtrl.actionOnHandleReceiveBtnClick = OnHandleReceiveBtnClick;
			m_mainCtrl.actionOnExplainBtnClicked = OnExplainBtnClicked;
			m_mainCtrl.actionOnReputationBtnClicked = OnReputationBtnClicked;
			m_mainCtrl.SetButtonClickListener("m_mainButton", delegate
			{
				QuickEnterUITask.SetBelongUITask(this);
			});
			m_mainCtrl.SetButtonClickListener("m_quickUseBtn", OnQuickButtonClick);
			m_mainCtrl.actionOnStashBtnClicked = OnStashBtnClicked;
		}
		m_rewardCtrl = m_uiCtrlArray[1] as DelegateRewardUIController;
		_ = m_rewardCtrl != null;
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnHandleReturn = null;
			m_mainCtrl.actionOnHandleMapItemClick = null;
			m_mainCtrl.actionOnHandleBackBtnClick = null;
			m_mainCtrl.actionOnHandleReceiveBtnClick = null;
			m_mainCtrl.actionOnExplainBtnClicked = null;
			m_mainCtrl.actionOnReputationBtnClicked = null;
			m_mainCtrl.actionOnStashBtnClicked = null;
		}
		_ = m_rewardCtrl != null;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		ProjectUPlayerContext obj = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		obj.GamePlayer._0024pJd(OnDelegateMissionSlotUpdate);
		obj.GamePlayer._0024oJd(OnAddNewUnlockDelegateMission);
		obj.GamePlayer._0024kJd(OnEventDistrictOpenChange);
		obj.GamePlayer._0024lJd(OnEventDistrictOpenChange);
		obj.EventOnProcessingDelegateMissionCompleted += OnProcessingDelegateMissionCompleted;
		obj.EventOnProcessingDelegateMissionEndTimeUpdate += OnProcessingDelegateMissionEndTimeUpdate;
		obj.EventOnCooperateDelegateMissionAssistedNtf += OnCooperateDelegateMissionAssisted;
		obj.EventOnSharedDelegateMissionAssistedNtf += OnSharedDelegateMissionAssisted;
		obj.EventOnDailyRefreshNtf += OnDailyRefreshNtf;
		obj.EventOnUpPendingDelegateMissionIndexAck += OnUpPendingDelegateMissionIndex;
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.LocalRedPointUpdate, OnLocalRedPointUpdate);
		Singleton<EventManager>.Instance._0024MNb(EventID.Delegate_CancelComplete, OnCancelComplete);
	}

	protected override void UnregisterPlayerContextEvents()
	{
		base.UnregisterPlayerContextEvents();
		ProjectUPlayerContext obj = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		obj.GamePlayer._0024PJd(OnDelegateMissionSlotUpdate);
		obj.GamePlayer._0024OJd(OnAddNewUnlockDelegateMission);
		obj.GamePlayer._0024KJd(OnEventDistrictOpenChange);
		obj.GamePlayer._0024LJd(OnEventDistrictOpenChange);
		obj.EventOnProcessingDelegateMissionCompleted -= OnProcessingDelegateMissionCompleted;
		obj.EventOnProcessingDelegateMissionEndTimeUpdate -= OnProcessingDelegateMissionEndTimeUpdate;
		obj.EventOnCooperateDelegateMissionAssistedNtf -= OnCooperateDelegateMissionAssisted;
		obj.EventOnSharedDelegateMissionAssistedNtf -= OnSharedDelegateMissionAssisted;
		obj.EventOnUpPendingDelegateMissionIndexAck -= OnUpPendingDelegateMissionIndex;
		obj.EventOnDailyRefreshNtf -= OnDailyRefreshNtf;
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.LocalRedPointUpdate, OnLocalRedPointUpdate);
		Singleton<EventManager>.Instance._0024pNb(EventID.Delegate_CancelComplete, OnCancelComplete);
	}

	private void OnLocalRedPointUpdate(int _1)
	{
		if (_1 == 91)
		{
			m_mainCtrl.RefreshRedPointState();
		}
	}

	private void OnDelegateMissionSlotUpdate()
	{
		StartUpdatePipeLine();
	}

	private void OnAddNewUnlockDelegateMission(int _1)
	{
		StartUpdatePipeLine();
	}

	private void OnProcessingDelegateMissionCompleted(int _1)
	{
		StartUpdatePipeLine();
	}

	private void OnProcessingDelegateMissionEndTimeUpdate(int _1)
	{
		StartUpdatePipeLine();
	}

	private void OnCooperateDelegateMissionAssisted(int _1)
	{
		StartUpdatePipeLine();
	}

	private void OnSharedDelegateMissionAssisted(int _1)
	{
		StartUpdatePipeLine();
	}

	private void OnUpPendingDelegateMissionIndex(int _1)
	{
		StartUpdatePipeLine();
	}

	private void OnDailyRefreshNtf()
	{
		StartUpdatePipeLine();
	}

	private void OnEventDistrictOpenChange(DistrictType _1)
	{
		StartUpdatePipeLine();
	}

	private void OnHandleReturn()
	{
		CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		m_mainCtrl.ResetScrollRect();
		Pause();
		ReturnPrevUITask();
	}

	private void OnHandleMapItemClick(DelegateDistrictInfo _1)
	{
		if (_1 != null && !_1.isLocked)
		{
			Pause();
			DelegateDispatchUITask.StartTask(m_currIntent, _1);
		}
	}

	private void OnHandleBackBtnClick(ILBProcessingDelegateMissionBase _1)
	{
		DelegateDispatchDetailUITask.StartTask();
	}

	private void OnHandleReceiveBtnClick(ILBProcessingDelegateMissionBase _1)
	{
		HandleReceive(_1, null, _1: true);
	}

	private void OnStashBtnClicked()
	{
		HandleReceiveQueue(_1: true);
	}

	private void OnReputationBtnClicked()
	{
		DelegateShopPreviewUITask.StartTask(m_districtInfoMap);
	}

	private void OnExplainBtnClicked()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_DelegateMission);
	}

	private void OnCancelComplete()
	{
		StartUpdatePipeLine();
	}

	private void OnQuickButtonClick(UIControllerBase _1)
	{
		DelegateSoulScrollQuickUseUITask.StartUITask(m_currIntent);
	}

	protected override void UpdateView()
	{
		UpdateDelegateMissionList();
		ProjectUPlayerContext projectUPlayerContext = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		m_mainCtrl.UpdateSlots(projectUPlayerContext.GamePlayer._0024EKD(), m_dispatchingMissionList, m_currPipeLineCtx.m_isInitPipeLine);
		m_mainCtrl.UpdateDistricts(m_districtInfoMap, m_dispatchingMissionList.Select((ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase) => ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(iLBProcessingDelegateMissionBase._0024elD())));
		m_mainCtrl.UpdateProgress();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.PlayShow();
		}
		RedPointListener.SaveDelegateLocalSlotYearAndDay();
	}

	private void UpdateDelegateMissionList()
	{
		List<int> list = new List<int>();
		m_dispatchingMissionList.Clear();
		foreach (ILBProcessingDelegateMissionBase item in (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024gKD())
		{
			if (!list.Contains(item._0024elD()))
			{
				list.Add(item._0024elD());
				m_dispatchingMissionList.Add(item);
			}
			else
			{
				Debug.LogError("山河志任务重了");
			}
		}
		foreach (KeyValuePair<int, DelegateDistrictInfo> item2 in m_districtInfoMap)
		{
			item2.Value.RefreshState();
		}
	}

	private void HandleReceiveQueue(bool _1)
	{
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = null;
		foreach (ILBProcessingDelegateMissionBase item in GameStaticVar.gamePlayer._0024gKD())
		{
			if (ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item._0024elD()).Type != DelegateType.DelegateType_Assist && item._0024HlD())
			{
				iLBProcessingDelegateMissionBase = item;
				break;
			}
		}
		if (iLBProcessingDelegateMissionBase != null)
		{
			HandleReceive(iLBProcessingDelegateMissionBase, () =>
			{
				HandleReceiveQueue(_1: false);
			}, _1);
		}
	}

	private void HandleReceive(ILBProcessingDelegateMissionBase _1, Action _1, bool _1)
	{
		ProjectUPlayerContext playerCtx = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		List<BattleResultDataCollection.ActorResultInfo> actorList = new List<BattleResultDataCollection.ActorResultInfo>();
		foreach (int item2 in _1._0024flD())
		{
			IStaticActor staticActor = playerCtx.GamePlayer._0024ahD(item2);
			if (staticActor != null)
			{
				BattleResultDataCollection.ActorResultInfo item = new BattleResultDataCollection.ActorResultInfo
				{
					id = staticActor._0024QeC(),
					preExp = staticActor._0024bGd(),
					preLevel = staticActor._0024fbC()
				};
				actorList.Add(item);
			}
		}
		long preGold = playerCtx.GamePlayer._0024BeD(CurrencyType.CurrencyType_Gold);
		DelegateDistrictInfo districtInfo = null;
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1._0024elD());
		m_districtInfoMap.TryGetValue((int)configDataDelegateMissionInfo.District, out districtInfo);
		PrestigeLevel prePrestigeLevel = playerCtx.GamePlayer._0024rRD((DistrictType)districtInfo.configInfo.ID);
		int prePrestigeValue = playerCtx.GamePlayer._0024QRD(configDataDelegateMissionInfo.District);
		int missionConfigId = _1._0024elD();
		DelegateCompleteMissionNetTask task = new DelegateCompleteMissionNetTask(missionConfigId);
		task.Start(() =>
		{
			long num = playerCtx.GamePlayer._0024BeD(CurrencyType.CurrencyType_Gold) - preGold;
			PrestigeLevel curPrestigeLevel = playerCtx.GamePlayer._0024rRD((DistrictType)districtInfo.configInfo.ID);
			districtInfo.RefreshState();
			int num2 = Mathf.Max(0, districtInfo.prestigeValue - prePrestigeValue);
			if (curPrestigeLevel != prePrestigeLevel)
			{
				m_rewardCtrl.Show(missionConfigId, num, num2, districtInfo, task.rewardList, task.bonusRewardList, actorList, () =>
				{
					PrestigeLevelUpUITask.StartTask(districtInfo.configInfo, prePrestigeLevel, curPrestigeLevel, () =>
					{
						StartUpdatePipeLine();
						if (_1 != null)
						{
							_1();
						}
					});
				}, _1);
			}
			else
			{
				m_rewardCtrl.Show(missionConfigId, num, num2, districtInfo, task.rewardList, task.bonusRewardList, actorList, () =>
				{
					StartUpdatePipeLine();
					if (_1 != null)
					{
						_1();
					}
				}, _1);
			}
			StartUpdatePipeLine();
		});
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
}
