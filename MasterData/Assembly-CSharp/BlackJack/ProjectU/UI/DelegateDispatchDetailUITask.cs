using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class DelegateDispatchDetailUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "DelegateDispatchDetailUILayer",
			m_layerResPath = ConstDefine.m_delegateDispatchDetailResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "DelegateDispatchDetailUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DelegateDispatchDetailUIController"),
			m_ctrlName = "DelegateDispatchDetailUIController"
		}
	};

	private DelegateDispatchDetailUIController m_mainCtrl;

	private List<ILBProcessingDelegateMissionBase> m_processingMissionList = new List<ILBProcessingDelegateMissionBase>();

	private List<WaitCooperateDelegateMissionInfo> m_waitMissionList = new List<WaitCooperateDelegateMissionInfo>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static DelegateDispatchDetailUITask StartTask()
	{
		UIIntentCustom p = new UIIntentCustom(typeof(DelegateDispatchDetailUITask).Name);
		if (!(UIManager.Instance.StartUITask(p, p2: true) is DelegateDispatchDetailUITask result))
		{
			Debug.LogError("start DelegateDispatchDetailUITask error! ");
			return null;
		}
		return result;
	}

	public DelegateDispatchDetailUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as DelegateDispatchDetailUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseBtnClicked = OnCloseBtnClicked;
			m_mainCtrl.actionOnItemCtrlBackBtnClicked = OnItemCtrlBackBtnClicked;
			m_mainCtrl.actionOnItemCtrlShareBtnClicked = OnItemCtrlShareBtnClicked;
			m_mainCtrl.actionOnItemCtrlMoveUpBtnClicked = OnItemCtrlMoveUpBtnClicked;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseBtnClicked = null;
			m_mainCtrl.actionOnItemCtrlBackBtnClicked = null;
			m_mainCtrl.actionOnItemCtrlShareBtnClicked = null;
			m_mainCtrl.actionOnItemCtrlMoveUpBtnClicked = null;
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		ProjectUPlayerContext obj = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		obj.GamePlayer._0024upd(OnDelegateMissionSlotUpdate);
		obj.EventOnProcessingDelegateMissionCompleted += OnProcessingDelegateMissionCompleted;
		obj.EventOnProcessingDelegateMissionEndTimeUpdate += OnProcessingDelegateMissionEndTimeUpdate;
		obj.EventOnCooperateDelegateMissionAssistedNtf += OnCooperateDelegateMissionAssisted;
		obj.EventOnSharedDelegateMissionAssistedNtf += OnSharedDelegateMissionAssisted;
	}

	protected override void UnregisterPlayerContextEvents()
	{
		base.UnregisterPlayerContextEvents();
		ProjectUPlayerContext obj = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		obj.GamePlayer._0024Upd(OnDelegateMissionSlotUpdate);
		obj.EventOnProcessingDelegateMissionCompleted -= OnProcessingDelegateMissionCompleted;
		obj.EventOnProcessingDelegateMissionEndTimeUpdate -= OnProcessingDelegateMissionEndTimeUpdate;
		obj.EventOnCooperateDelegateMissionAssistedNtf -= OnCooperateDelegateMissionAssisted;
		obj.EventOnSharedDelegateMissionAssistedNtf -= OnSharedDelegateMissionAssisted;
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		if (flag)
		{
			m_mainCtrl.PlayShow();
		}
		CollectMissions();
		m_mainCtrl.UpdateView(m_processingMissionList, m_waitMissionList, flag);
	}

	private void OnCloseBtnClicked()
	{
		HandleReturn();
	}

	private void OnItemCtrlBackBtnClicked(int p1)
	{
		MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_Delegate_Cancel), () =>
		{
			SendDelegateCancelMission(p1);
		}, null);
	}

	private void OnItemCtrlShareBtnClicked(int p1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1);
		if (configDataDelegateMissionInfo.Type == DelegateType.DelegateType_Assist)
		{
			DelegateMissionRefreshCooperateNetTask task = new DelegateMissionRefreshCooperateNetTask(p1);
			task.EventOnStop += (Task task3) =>
			{
				if (task.Result == 0)
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_MountainRiversDelegateMissionCooperateSuccess);
					StartUpdatePipeLine();
				}
			};
			task.Start();
		}
		else
		{
			if (configDataDelegateMissionInfo.Type != DelegateType.DelegateType_Normal)
			{
				return;
			}
			DelegateMissionRefreshSharedNetTask task2 = new DelegateMissionRefreshSharedNetTask(p1);
			task2.EventOnStop += (Task task3) =>
			{
				if (task2.Result == 0)
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_MountainRiversDelegateMissionShareSuccess);
					StartUpdatePipeLine();
				}
			};
			task2.Start();
		}
	}

	private void OnItemCtrlMoveUpBtnClicked(int p1)
	{
		int p2 = -1;
		int num = 0;
		foreach (PendingDelegateMissionInfo item in GameStaticVar.gamePlayer._0024UrD())
		{
			if (item.Id == p1)
			{
				p2 = num;
				break;
			}
			num++;
		}
		DelegateMoveUpPendingMissionNetTask delegateMoveUpPendingMissionNetTask = new DelegateMoveUpPendingMissionNetTask(p2);
		delegateMoveUpPendingMissionNetTask.EventOnStop += (Task task) =>
		{
			StartUpdatePipeLine();
		};
		delegateMoveUpPendingMissionNetTask.Start();
	}

	private void OnDelegateMissionSlotUpdate()
	{
		StartUpdatePipeLine();
	}

	private void OnProcessingDelegateMissionCompleted(int p1)
	{
		StartUpdatePipeLine();
	}

	private void OnProcessingDelegateMissionEndTimeUpdate(int p1)
	{
		StartUpdatePipeLine();
	}

	private void OnCooperateDelegateMissionAssisted(int p1)
	{
		StartUpdatePipeLine();
	}

	private void OnSharedDelegateMissionAssisted(int p1)
	{
		StartUpdatePipeLine();
	}

	private void OnDelegateCancelMissionAck(Task p1)
	{
		CollectMissions();
		if (m_processingMissionList.Count == 0 && m_waitMissionList.Count == 0)
		{
			HandleReturn();
		}
		else
		{
			StartUpdatePipeLine();
		}
		Singleton<EventManager>.Instance._0024bOb(EventID.Delegate_CancelComplete);
	}

	private void SendDelegateCancelMission(int p1)
	{
		DelegateCancelMissionNetTask delegateCancelMissionNetTask = new DelegateCancelMissionNetTask(p1);
		delegateCancelMissionNetTask.EventOnStop += OnDelegateCancelMissionAck;
		delegateCancelMissionNetTask.Start();
	}

	private void CollectMissions()
	{
		m_processingMissionList.Clear();
		List<int> list = new List<int>();
		foreach (ILBProcessingDelegateMissionBase item2 in GameStaticVar.gamePlayer._0024yQD())
		{
			int item = item2._0024wrD();
			if (!list.Contains(item))
			{
				list.Add(item);
				m_processingMissionList.Add(item2);
			}
		}
		m_waitMissionList.Clear();
		foreach (WaitCooperateDelegateMissionInfo item3 in GameStaticVar.gamePlayer._0024HrD())
		{
			int id = item3.m_id;
			if (!list.Contains(id))
			{
				list.Add(id);
				m_waitMissionList.Add(item3);
			}
		}
	}

	private void HandleReturn()
	{
		m_mainCtrl.PlayClose(Pause);
	}
}
