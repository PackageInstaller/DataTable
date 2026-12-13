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

public class SoulFilterPlanImportUITask(string _1) : UITask(typeof(SoulFilterPlanImportUITask).Name)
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

	public static SoulFilterPlanImportUITask StartUITask(UIIntent _1, PlayerSimpleInfo _1, List<SoulFilterPlanInfo> _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SoulFilterPlanImportUITask).Name);
		uIIntentReturnable.SetParam("player", _1);
		uIIntentReturnable.SetParam("list", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as SoulFilterPlanImportUITask;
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

	private void OnImportButtonClick(UIControllerBase _1)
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

	private void OnHintButtonClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SoulArrageAutoMask);
	}

	private void OnPlayerHeadButtonClick(UIControllerBase _1)
	{
		if (m_playerInfo != null)
		{
			GuildBattleMainUIUtil.ShowPlayerSimpleInfoUITask(m_playerInfo.UserId);
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
