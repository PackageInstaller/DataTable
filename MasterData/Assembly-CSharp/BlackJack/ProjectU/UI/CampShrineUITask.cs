using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class CampShrineUITask(string _1) : UITask(typeof(CampShrineUITask).Name)
{
	private CampShrineUIController m_mainCtrl;

	private CampShrineChangeUICtrl m_shrineChangeCtrl;

	private Action m_onClose;

	private int m_selectShrineItemId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CampShrineUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CampPrefab_ABS/CampShrineSelectPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CampShrineUILayer",
			m_attachPath = "./CampShrineSelect",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CampShrineUIController"),
			m_ctrlName = "CampShrineUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CampShrineUILayer",
			m_attachPath = "./ShenKanRoot",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CampShrineChangeUICtrl"),
			m_ctrlName = "CampShrineChangeUICtrl"
		}
	};

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CampShrineUITask StartUITask(UIIntent _1, Action _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CampShrineUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is CampShrineUITask campShrineUITask))
		{
			Debug.LogError("start DreamSealUITask error! ");
			return null;
		}
		campShrineUITask.m_onClose = _1;
		return campShrineUITask;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as CampShrineUIController;
		m_mainCtrl.OnClose = OnClose;
		m_mainCtrl.SetButtonClickListener("m_changeShrineBtn", OnOpenChangeUIClick);
		m_mainCtrl.SetButtonClickListener("m_changeCampBtn", OnOpenChangeCampUIClick);
		if (m_uiCtrlArray.Length > 1)
		{
			m_shrineChangeCtrl = m_uiCtrlArray[1] as CampShrineChangeUICtrl;
			m_shrineChangeCtrl.SetButtonClickListener("m_closeBtn", OnCloseChangeUIClick);
			m_shrineChangeCtrl.SetButtonClickListener("m_replaceBtn", OnChangeShrineClick);
			m_shrineChangeCtrl.EventOnItemClick += OnShrineItemClick;
			m_shrineChangeCtrl.SetActiveSafely(_1: false);
			m_selectShrineItemId = GameStaticVar.gamePlayer._0024qYD();
		}
		PlayerContext.EventOnTributeAck += OnRecvTributeAck;
		PlayerContext.EventOnDailyReward += OnRecvReward;
		PlayerContext.EventOnLastReward += OnRecvReward;
		PlayerContext.EventOnAccumulateReward += OnRecvAccReward;
		Singleton<EventManager>.Instance._0024qNb(EventID.Common_Change_Camp, OnCampChange);
	}

	private void OnClose()
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Pause();
			ReturnPrevUITask();
			if (m_onClose != null)
			{
				m_onClose();
			}
		});
	}

	protected override void OnStop()
	{
		base.OnStop();
		if (PlayerContext != null)
		{
			PlayerContext.EventOnTributeAck -= OnRecvTributeAck;
			PlayerContext.EventOnDailyReward -= OnRecvReward;
			PlayerContext.EventOnLastReward -= OnRecvReward;
			PlayerContext.EventOnAccumulateReward -= OnRecvAccReward;
		}
		m_shrineChangeCtrl.EventOnItemClick -= OnShrineItemClick;
		Singleton<EventManager>.Instance._0024SNb(EventID.Common_Change_Camp, OnCampChange);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
		}
		m_mainCtrl.Show();
	}

	private void OnRecvTributeAck(int _1)
	{
		if (_1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(_1);
			if (State == TaskState.Running)
			{
				OnClose();
			}
		}
		else if (m_mainCtrl != null)
		{
			m_mainCtrl.OnRecReqAck();
		}
	}

	private void OnRecvReward(int _1, List<BagItem> _1, List<BagItem> _1)
	{
		if (_1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(_1);
			if (State == TaskState.Running)
			{
				OnClose();
			}
		}
		else if (m_mainCtrl != null)
		{
			m_mainCtrl.OnPickRwdAck(_1, _1);
		}
	}

	private void OnRecvAccReward(int _1, List<BagItem> _1)
	{
		if (_1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(_1);
			if (State == TaskState.Running)
			{
				OnClose();
			}
		}
		else if (m_mainCtrl != null)
		{
			m_mainCtrl.OnPickAccRwdAck(_1);
		}
	}

	private void OnCampChange()
	{
		Stop();
		m_onClose?.Invoke();
	}

	private void OnOpenChangeUIClick(UIControllerBase _1)
	{
		m_mainCtrl.HideUI();
		PlayUIProcess(m_shrineChangeCtrl.CreateUIProcess(_1: true));
		m_shrineChangeCtrl.UpdateView();
	}

	private void OnOpenChangeCampUIClick(UIControllerBase _1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_DiyMap))
		{
			ChangeCampUITask.StartTask(null);
		}
	}

	private void OnCloseChangeUIClick(UIControllerBase _1)
	{
		PlayUIProcess(m_shrineChangeCtrl.CreateUIProcess(_1: false), _1: true, CloseShrineChangeUIEnd);
	}

	private void CloseShrineChangeUIEnd(UIProcess _1, bool _1)
	{
		m_shrineChangeCtrl.SetActiveSafely(_1: false);
		m_mainCtrl.ShowUI();
		int num = GameStaticVar.gamePlayer._0024qYD();
		Singleton<EventManager>.Instance._0024VNb(EventID.CampShrine_Preview, num);
	}

	private void OnChangeShrineClick(UIControllerBase _1)
	{
		int num = GameStaticVar.gamePlayer._0024qYD();
		if (m_selectShrineItemId != num)
		{
			new CampShrineChangeNetTask(m_selectShrineItemId).Send(ChangeShrineNetEnd);
		}
	}

	private void ChangeShrineNetEnd(CampShrineChangeNetTask _1)
	{
		if (_1.Result == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SuccessfulReplacement);
			m_shrineChangeCtrl.UpdateView();
		}
	}

	private void OnShrineItemClick(int _1)
	{
		if (m_selectShrineItemId != _1)
		{
			Singleton<EventManager>.Instance._0024VNb(EventID.CampShrine_Preview, _1);
		}
		m_selectShrineItemId = _1;
	}
}
