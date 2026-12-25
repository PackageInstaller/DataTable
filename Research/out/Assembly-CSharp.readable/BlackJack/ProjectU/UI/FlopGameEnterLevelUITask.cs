using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FlopGameEnterLevelUITask(string p1) : UITask(typeof(FlopGameEnterLevelUITask).Name)
{
	private FlopGameEnterLevelUIController m_mainCtrl;

	private TearlessGateBattleGridInfo m_gridInfo;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FlopGameEnterLevelUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTearPrefab_ABS/DoorWithoutTearsBoxPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FlopGameEnterLevelUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FlopGameEnterLevelUIController"),
			m_ctrlName = "FlopGameEnterLevelUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FlopGameEnterLevelUITask StartUITask(UIIntent p1, TearlessGateBattleGridInfo p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(FlopGameEnterLevelUITask).Name);
		uIIntentReturnable.SetParam("TearlessGateBattleGridInfo", p2);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as FlopGameEnterLevelUITask;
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
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
		m_mainCtrl.CleanCache();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FlopGameEnterLevelUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", OnCoveredButtonClick);
			m_mainCtrl.SetButtonClickListener("m_attackButton", OnEnterCb);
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
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.UpdateView(m_gridInfo);
	}

	private void OnEnterCb(UIControllerBase p1)
	{
		int p2 = 0;
		if (!GameStaticVar.gamePlayer._0024ede(m_gridInfo.Pos, m_mainCtrl.GetSelectIds(), 0, out p2))
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
		}
		else
		{
			UIUtility.FindUITaskWithType<FlopGameUITask>()?.ProcessHandle.StartBattleAction(m_gridInfo, null, m_mainCtrl.GetSelectIds());
		}
	}

	private void OnCoveredButtonClick(UIControllerBase p1)
	{
		m_mainCtrl.m_descCtrl.SetActiveSafely(p2: false);
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_gridInfo = uIIntentCustom.GetClassParam<TearlessGateBattleGridInfo>("TearlessGateBattleGridInfo");
		}
	}
}
