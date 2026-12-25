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

public class SoulFilterPlanImportUITask(string p1) : UITask(typeof(SoulFilterPlanImportUITask).Name)
{
	private List<SoulFilterPlanInfo> m_allPlans;

	private PlayerSimpleInfo m_playerInfo;

	private SoulFilterPlanImportUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SoulFilterPlanImportUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/SoulStonePlanImportUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SoulFilterPlanImportUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SoulFilterPlanImportUIController"),
			m_ctrlName = "SoulFilterPlanImportUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SoulFilterPlanImportUITask StartUITask(UIIntent p1, PlayerSimpleInfo p2, List<SoulFilterPlanInfo> p3, Action<bool> p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SoulFilterPlanImportUITask).Name);
		uIIntentReturnable.SetParam("player", p2);
		uIIntentReturnable.SetParam("list", p3);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p4) as SoulFilterPlanImportUITask;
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
			m_mainCtrl = m_uiCtrlArray[0] as SoulFilterPlanImportUIController;
			m_mainCtrl.SetButtonClickListener("m_closeBtn", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_importBtn", OnImportButtonClick);
			m_mainCtrl.SetButtonClickListener("m_hintBtn", OnHintButtonClick);
			m_mainCtrl.SetButtonClickListener("m_headBtn", OnPlayerHeadButtonClick);
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_mainCtrl.UpdatePanelInfo(flag, m_allPlans, m_playerInfo);
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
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

	private void OnImportButtonClick(UIControllerBase p1)
	{
		List<SoulFilterPlanInfo> selectPlans = m_mainCtrl.SelectPlans;
		if (selectPlans == null || selectPlans.Count < 1)
		{
			CommonUtility.ShowErrorCodeStringInfo(9025);
		}
		else
		{
			if (SoulFilterPlanFilterUIUtil.IsSoulFilterPlanFull(selectPlans.Count))
			{
				return;
			}
			SoulFilterPlanImportNetWork soulFilterPlanImportNetWork = new SoulFilterPlanImportNetWork(m_mainCtrl.SelectPlans);
			soulFilterPlanImportNetWork.EventOnStop += (Task task) =>
			{
				SoulFilterPlanImportNetWork soulFilterPlanImportNetWork2 = task as SoulFilterPlanImportNetWork;
				if (soulFilterPlanImportNetWork2.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(soulFilterPlanImportNetWork2.Result);
					StartUpdatePipeLine();
				}
				else
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SouShenCardGroupEditTip6);
					OnBackButtonClick(null);
				}
			};
			soulFilterPlanImportNetWork.Start();
		}
	}

	private void OnHintButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SoulArrageAutoMask);
	}

	private void OnPlayerHeadButtonClick(UIControllerBase p1)
	{
		if (m_playerInfo != null)
		{
			GuildBattleMainUIUtil.ShowPlayerSimpleInfoUITask(m_playerInfo.UserId);
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_playerInfo = uIIntentCustom.GetClassParam<PlayerSimpleInfo>("player");
			m_allPlans = uIIntentCustom.GetClassParam<List<SoulFilterPlanInfo>>("list");
		}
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
