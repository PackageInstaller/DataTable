using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SoulFilterPlanExportUITask(string _1) : UITask(typeof(SoulFilterPlanExportUITask).Name)
{
	private string m_key;

	private int m_groupId;

	private SoulFilterPlanExportUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SoulFilterPlanExportUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/SoulStoneOptionsPlanUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SoulFilterPlanExportUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SoulFilterPlanExportUIController"),
			m_ctrlName = "SoulFilterPlanExportUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SoulFilterPlanExportUITask StartUITask(UIIntent _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SoulFilterPlanExportUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as SoulFilterPlanExportUITask;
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
			m_mainCtrl = m_uiCtrlArray[0] as SoulFilterPlanExportUIController;
			m_mainCtrl.SetButtonClickListener("m_closeBtn", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_shareBtn", OnShareBtnClick);
			m_mainCtrl.SetButtonClickListener("m_copyBtn", OnCopyBtnClick);
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_mainCtrl.UpdatePanelInfo(flag);
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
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

	private void OnShareBtnClick(UIControllerBase _1)
	{
		SoulFilterPlanExportNetWork soulFilterPlanExportNetWork = new SoulFilterPlanExportNetWork(m_mainCtrl.SelectIdxs);
		soulFilterPlanExportNetWork.EventOnStop += (Task task) =>
		{
			SoulFilterPlanExportNetWork soulFilterPlanExportNetWork2 = task as SoulFilterPlanExportNetWork;
			if (soulFilterPlanExportNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(soulFilterPlanExportNetWork2.Result);
				StartUpdatePipeLine();
			}
			else
			{
				m_key = soulFilterPlanExportNetWork2.ExportKeys;
				m_mainCtrl.ShowExportKey(m_key);
			}
		};
		soulFilterPlanExportNetWork.Start();
	}

	private void OnCopyBtnClick(UIControllerBase _1)
	{
		UniClipboard.SetText(m_key);
		TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_CopyToClipboard));
		OnBackButtonClick(null);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
		}
	}

	private void UnRegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
		}
	}

	private void OnPlayerInfoInitEnd()
	{
		StartUpdatePipeLine();
	}
}
