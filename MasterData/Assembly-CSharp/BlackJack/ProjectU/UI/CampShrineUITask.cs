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

public sealed class CampShrineUITask(string p1) : UITask(typeof(CampShrineUITask).Name)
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

	public static CampShrineUITask StartUITask(UIIntent p1, Action p2, Action p3 = null)
	{
		UIIntentReturnable p4 = new UIIntentReturnable(p1, typeof(CampShrineUITask).Name);
		if (!(UIManager.Instance.StartUITask(p4, p2: true, p3: false, p3) is CampShrineUITask campShrineUITask))
		{
			Debug.LogError("start DreamSealUITask error! ");
			return null;
		}
		campShrineUITask.m_onClose = p2;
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
			m_shrineChangeCtrl.SetActiveSafely(p2: false);
			m_selectShrineItemId = GameStaticVar.gamePlayer._0024sZD();
		}
		PlayerContext.EventOnTributeAck += OnRecvTributeAck;
		PlayerContext.EventOnDailyReward += OnRecvReward;
		PlayerContext.EventOnLastReward += OnRecvReward;
		PlayerContext.EventOnAccumulateReward += OnRecvAccReward;
		Singleton<EventManager>.Instance._0024wob(EventID.Common_Change_Camp, OnCampChange);
	}

	private void OnClose()
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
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
		Singleton<EventManager>.Instance._0024Yob(EventID.Common_Change_Camp, OnCampChange);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		}
		m_mainCtrl.Show();
	}

	private void OnRecvTributeAck(int p1)
	{
		if (p1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(p1);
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

	private void OnRecvReward(int p1, List<BagItem> p2, List<BagItem> p3)
	{
		if (p1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(p1);
			if (State == TaskState.Running)
			{
				OnClose();
			}
		}
		else if (m_mainCtrl != null)
		{
			m_mainCtrl.OnPickRwdAck(p2, p3);
		}
	}

	private void OnRecvAccReward(int p1, List<BagItem> p2)
	{
		if (p1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(p1);
			if (State == TaskState.Running)
			{
				OnClose();
			}
		}
		else if (m_mainCtrl != null)
		{
			m_mainCtrl.OnPickAccRwdAck(p2);
		}
	}

	private void OnCampChange()
	{
		Stop();
		m_onClose?.Invoke();
	}

	private void OnOpenChangeUIClick(UIControllerBase p1)
	{
		m_mainCtrl.HideUI();
		PlayUIProcess(m_shrineChangeCtrl.CreateUIProcess(p1: true));
		m_shrineChangeCtrl.UpdateView();
	}

	private void OnOpenChangeCampUIClick(UIControllerBase p1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_DiyMap))
		{
			ChangeCampUITask.StartTask(null);
		}
	}

	private void OnCloseChangeUIClick(UIControllerBase p1)
	{
		PlayUIProcess(m_shrineChangeCtrl.CreateUIProcess(p1: false), p2: true, CloseShrineChangeUIEnd);
	}

	private void CloseShrineChangeUIEnd(UIProcess p1, bool p2)
	{
		m_shrineChangeCtrl.SetActiveSafely(p2: false);
		m_mainCtrl.ShowUI();
		int p3 = GameStaticVar.gamePlayer._0024sZD();
		Singleton<EventManager>.Instance._0024BOb(EventID.CampShrine_Preview, p3);
	}

	private void OnChangeShrineClick(UIControllerBase p1)
	{
		int num = GameStaticVar.gamePlayer._0024sZD();
		if (m_selectShrineItemId != num)
		{
			new CampShrineChangeNetTask(m_selectShrineItemId).Send(ChangeShrineNetEnd);
		}
	}

	private void ChangeShrineNetEnd(CampShrineChangeNetTask p1)
	{
		if (p1.Result == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SuccessfulReplacement);
			m_shrineChangeCtrl.UpdateView();
		}
	}

	private void OnShrineItemClick(int p1)
	{
		if (m_selectShrineItemId != p1)
		{
			Singleton<EventManager>.Instance._0024BOb(EventID.CampShrine_Preview, p1);
		}
		m_selectShrineItemId = p1;
	}
}
