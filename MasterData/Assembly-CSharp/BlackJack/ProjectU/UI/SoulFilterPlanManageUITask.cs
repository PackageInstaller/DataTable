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

public class SoulFilterPlanManageUITask(string _1) : UITask(typeof(SoulFilterPlanManageUITask).Name)
{
	private ENSoulFilterPlanManageUITaskView m_view;

	private SoulFilterPlanManagerUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SoulFilterPlanManageUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/SoulStonePanelPlanManagementUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SoulFilterPlanManageUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SoulFilterPlanManagerUIController"),
			m_ctrlName = "SoulFilterPlanManagerUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SoulFilterPlanManageUITask StartUITask(UIIntent _1, ENSoulFilterPlanManageUITaskView _1 = ENSoulFilterPlanManageUITaskView.plans, SoulFilterPlanUIData _1 = null, int _1 = -1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SoulFilterPlanManageUITask).Name);
		uIIntentReturnable.SetParam("view", _1);
		uIIntentReturnable.SetParam("idx", _1);
		uIIntentReturnable.SetParam("data", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as SoulFilterPlanManageUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnStop()
	{
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		UnRegisterNetEvent();
		base.OnPause();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SoulFilterPlanManagerUIController;
			m_mainCtrl.SetButtonClickListener("m_hintBtn", OnHintButtonClick);
			m_mainCtrl.SetButtonClickListener("m_shareBtn", OnShareButtonClick);
			m_mainCtrl.EventOnNewPlan += OnNewPlan;
			m_mainCtrl.EventOnModifyPlan += OnModifyPlan;
			m_mainCtrl.EventOnRenamePlan += OnRenamePlan;
			m_mainCtrl.EventOnDeletePlan += OnDeletePlan;
			m_mainCtrl.EventOnClose += () =>
			{
				OnBackButtonClick(null);
			};
			m_mainCtrl.EventOnWatchSoulGetApproach += OnWatchSoulGetApproach;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			UIIntentCustom obj = m_currIntent as UIIntentCustom;
			SoulFilterPlanUIData classParam = obj.GetClassParam<SoulFilterPlanUIData>("data");
			int structParam = obj.GetStructParam<int>("idx");
			m_mainCtrl.UpdatePanelInfo(m_view, classParam, structParam);
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		else
		{
			m_mainCtrl.UpdatePanelInfo(m_view);
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnHintButtonClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SoulArrageAutoMask);
	}

	private void OnWatchSoulGetApproach(ConfigDataSoulSuitInfo _1, List<SoulItemInfo> _1)
	{
		TongHunGetApproachUITask.StartUITask(_1, CurrentIntent, _1);
	}

	private void OnShareButtonClick(UIControllerBase _1)
	{
		SoulFilterPlanExportUITask.StartUITask(m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnNewPlan(SoulFilterPlanUIData _1, string _1)
	{
		if (_1 == null || !_1.IsValid4Server())
		{
			CommonUtility.ShowErrorCodeStringInfo(9019);
			return;
		}
		SoulFilterPlanAddReqNetWork soulFilterPlanAddReqNetWork = new SoulFilterPlanAddReqNetWork(new SoulFilterPlanInfo
		{
			FilterInfos = new Dictionary<uint, byte>(_1.DicFilterValues),
			Name = (string.IsNullOrEmpty(_1) ? ((SoulFilterPlanInfo)null).GetNameEx() : _1),
			NameIds = new List<int>(_1.SoulTypeIds)
		});
		soulFilterPlanAddReqNetWork.EventOnStop += (Task task) =>
		{
			SoulFilterPlanAddReqNetWork soulFilterPlanAddReqNetWork2 = task as SoulFilterPlanAddReqNetWork;
			if (soulFilterPlanAddReqNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(soulFilterPlanAddReqNetWork2.Result);
			}
			else
			{
				m_view = ENSoulFilterPlanManageUITaskView.plans;
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulFilterPlanTip8);
			}
			StartUpdatePipeLine();
		};
		soulFilterPlanAddReqNetWork.Start();
	}

	private void OnModifyPlan(SoulFilterPlanUIData _1, int _1, string _1)
	{
		if (_1 == null || !_1.IsValid4Server())
		{
			CommonUtility.ShowErrorCodeStringInfo(9019);
			return;
		}
		SoulFilterPlanUpdateReqNetWork soulFilterPlanUpdateReqNetWork = new SoulFilterPlanUpdateReqNetWork(_1, _1.SoulTypeIds, _1.DicFilterValues, _1);
		soulFilterPlanUpdateReqNetWork.EventOnStop += (Task task) =>
		{
			SoulFilterPlanUpdateReqNetWork soulFilterPlanUpdateReqNetWork2 = task as SoulFilterPlanUpdateReqNetWork;
			if (soulFilterPlanUpdateReqNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(soulFilterPlanUpdateReqNetWork2.Result);
				StartUpdatePipeLine();
			}
			else
			{
				m_view = ENSoulFilterPlanManageUITaskView.plans;
				m_mainCtrl.UpdatePanelInfo(m_view, _1);
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulFilterPlanTip8);
			}
		};
		soulFilterPlanUpdateReqNetWork.Start();
	}

	private void OnRenamePlan(string _1, int _1)
	{
		SoulFilterPlanRenameReqNetWork soulFilterPlanRenameReqNetWork = new SoulFilterPlanRenameReqNetWork(_1, _1);
		soulFilterPlanRenameReqNetWork.EventOnStop += (Task task) =>
		{
			SoulFilterPlanRenameReqNetWork soulFilterPlanRenameReqNetWork2 = task as SoulFilterPlanRenameReqNetWork;
			if (soulFilterPlanRenameReqNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(soulFilterPlanRenameReqNetWork2.Result);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulFilterPlanTip10);
			}
			StartUpdatePipeLine();
		};
		soulFilterPlanRenameReqNetWork.Start();
	}

	private void OnDeletePlan(int _1)
	{
		SoulFilterPlanRemoveNetWork soulFilterPlanRemoveNetWork = new SoulFilterPlanRemoveNetWork(_1);
		soulFilterPlanRemoveNetWork.EventOnStop += (Task task) =>
		{
			SoulFilterPlanRemoveNetWork soulFilterPlanRemoveNetWork2 = task as SoulFilterPlanRemoveNetWork;
			if (soulFilterPlanRemoveNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(soulFilterPlanRemoveNetWork2.Result);
			}
			StartUpdatePipeLine();
		};
		soulFilterPlanRemoveNetWork.Start();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_view = uIIntentCustom.GetStructParam<ENSoulFilterPlanManageUITaskView>("view");
		}
	}

	private void RegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
		}
		Singleton<EventManager>.Instance._0024MNb(EventID.Bag_ItemChange, OnItemChangeCb);
	}

	private void UnRegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
		}
		Singleton<EventManager>.Instance._0024pNb(EventID.Bag_ItemChange, OnItemChangeCb);
	}

	private void OnPlayerInfoInitEnd()
	{
		StartUpdatePipeLine();
	}

	private void OnItemChangeCb()
	{
		if (State == TaskState.Running && m_mainCtrl != null)
		{
			m_mainCtrl.RefreshFilterContent();
		}
	}
}
