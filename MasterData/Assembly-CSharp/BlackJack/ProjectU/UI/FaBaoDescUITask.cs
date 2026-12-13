using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FaBaoDescUITask(string _1) : UITask(typeof(FaBaoDescUITask).Name)
{
	private FaBaoDescUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FaBaoDescUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MagicWeaponPrefab_ABS/MagicHorizontalGroupUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FaBaoDescUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FaBaoDescUIController"),
			m_ctrlName = "FaBaoDescUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FaBaoDescUITask).Name);
		_ = UIManager.Instance.StartUITask(uIIntentReturnable) is FaBaoDescUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FaBaoDescUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_blackBG", OnCoveredButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		m_mainCtrl.UpdatePanel();
		FaBaoUtility.RecordCarryId(GameStaticVar.gamePlayer._0024cRd());
	}

	private void OnCoveredButtonClick(UIControllerBase _1)
	{
		Stop();
		ReturnPrevUITask();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}
}
