using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupProsperityLevelUpUITask(string p1) : UITask("WuDaoCupProsperityLevelUpUITask")
{
	private const string ParamKey_OldLevel = "OldLevel";

	private const string ParamKey_NewLevel = "NewLevel";

	private int m_oldLevel;

	private int m_newLevel;

	private WuDaoCupProsperityLevelUpUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "WuDaoCupProsperityLevelUpUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WuDaoHuiPrefab_ABS/WuDaoHuiShengShiUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "WuDaoCupProsperityLevelUpUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WuDaoCupProsperityLevelUpUIController"),
			m_ctrlName = "WuDaoCupProsperityLevelUpUIController"
		}
	};

	private const string LayerName = "WuDaoCupProsperityLevelUpUILayer";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static WuDaoCupProsperityLevelUpUITask StartUITask(int p1, int p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("WuDaoCupProsperityLevelUpUITask");
		uIIntentCustom.SetParam("OldLevel", p1);
		uIIntentCustom.SetParam("NewLevel", p2);
		return UIManager.Instance.StartUITask(uIIntentCustom) as WuDaoCupProsperityLevelUpUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backBGButton", null);
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as WuDaoCupProsperityLevelUpUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backBGButton", OnBackButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateView()
	{
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.UpdatePanel(m_oldLevel, m_newLevel);
			PlayShowProcessIfNeeded();
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_oldLevel = uIIntentCustom.GetStructParam<int>("OldLevel");
			m_newLevel = uIIntentCustom.GetStructParam<int>("NewLevel");
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		PlayCloseProcess();
	}

	private void PlayShowProcessIfNeeded()
	{
		if (!(m_mainCtrl == null) && (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume))
		{
			UIProcess uIProcess = m_mainCtrl.CreateUIProcess(p1: true);
			if (uIProcess != null)
			{
				PlayUIProcess(uIProcess);
			}
		}
	}

	private void PlayCloseProcess()
	{
		if (m_mainCtrl == null)
		{
			Pause();
			return;
		}
		UIProcess uIProcess = m_mainCtrl.CreateUIProcess(p1: false);
		if (uIProcess == null)
		{
			Pause();
			return;
		}
		PlayUIProcess(uIProcess, p2: true, (UIProcess p1, bool p2) =>
		{
			if (p2)
			{
				Pause();
				Singleton<EventManager>.Instance._0024bOb(EventID.WuDaoCupLevelUpEnd);
			}
		});
	}
}
