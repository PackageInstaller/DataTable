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

public class SoulFilterPlanManageUITask(string p1) : UITask(typeof(SoulFilterPlanManageUITask).Name)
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

	public static SoulFilterPlanManageUITask StartUITask(UIIntent p1, ENSoulFilterPlanManageUITaskView p2 = ENSoulFilterPlanManageUITaskView.plans, SoulFilterPlanUIData p3 = null, int p4 = -1, Action<bool> p5 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SoulFilterPlanManageUITask).Name);
		uIIntentReturnable.SetParam("view", p2);
		uIIntentReturnable.SetParam("idx", p4);
		uIIntentReturnable.SetParam("data", p3);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p5) as SoulFilterPlanManageUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		else
		{
			m_mainCtrl.UpdatePanelInfo(m_view);
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnHintButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SoulArrageAutoMask);
	}

	private void OnWatchSoulGetApproach(ConfigDataSoulSuitInfo p1, List<SoulItemInfo> p2)
	{
		TongHunGetApproachUITask.StartUITask(p1, CurrentIntent, p2);
	}

	private void OnShareButtonClick(UIControllerBase p1)
	{
		SoulFilterPlanExportUITask.StartUITask(m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnNewPlan(SoulFilterPlanUIData p1, string p2)
	{
		if (p1 == null || !p1.IsValid4Server())
		{
			CommonUtility.ShowErrorCodeStringInfo(9019);
			return;
		}
		SoulFilterPlanAddReqNetWork soulFilterPlanAddReqNetWork = new SoulFilterPlanAddReqNetWork(new SoulFilterPlanInfo
		{
			FilterInfos = new Dictionary<uint, byte>(p1.DicFilterValues),
			Name = (string.IsNullOrEmpty(p2) ? ((SoulFilterPlanInfo)null).GetNameEx() : p2),
			NameIds = new List<int>(p1.SoulTypeIds)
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

	private void OnModifyPlan(SoulFilterPlanUIData p1, int p2, string p3)
	{
		if (p1 == null || !p1.IsValid4Server())
		{
			CommonUtility.ShowErrorCodeStringInfo(9019);
			return;
		}
		SoulFilterPlanUpdateReqNetWork soulFilterPlanUpdateReqNetWork = new SoulFilterPlanUpdateReqNetWork(p2, p1.SoulTypeIds, p1.DicFilterValues, p3);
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
				m_mainCtrl.UpdatePanelInfo(m_view, p2);
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulFilterPlanTip8);
			}
		};
		soulFilterPlanUpdateReqNetWork.Start();
	}

	private void OnRenamePlan(string p1, int p2)
	{
		SoulFilterPlanRenameReqNetWork soulFilterPlanRenameReqNetWork = new SoulFilterPlanRenameReqNetWork(p2, p1);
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

	private void OnDeletePlan(int p1)
	{
		SoulFilterPlanRemoveNetWork soulFilterPlanRemoveNetWork = new SoulFilterPlanRemoveNetWork(p1);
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

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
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
		Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, OnItemChangeCb);
	}

	private void UnRegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
		}
		Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, OnItemChangeCb);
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
