using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FlopGameEnterLevelUITask(string _1) : UITask(typeof(FlopGameEnterLevelUITask).Name)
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

	public static FlopGameEnterLevelUITask StartUITask(UIIntent _1, TearlessGateBattleGridInfo _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FlopGameEnterLevelUITask).Name);
		uIIntentReturnable.SetParam("TearlessGateBattleGridInfo", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as FlopGameEnterLevelUITask;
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

	private void OnEnterCb(UIControllerBase _1)
	{
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024KWD(m_gridInfo.Pos, m_mainCtrl.GetSelectIds(), 0, out _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
		else
		{
			UIUtility.FindUITaskWithType<FlopGameUITask>()?.ProcessHandle.StartBattleAction(m_gridInfo, null, m_mainCtrl.GetSelectIds());
		}
	}

	private void OnCoveredButtonClick(UIControllerBase _1)
	{
		m_mainCtrl.m_descCtrl.SetActiveSafely(_1: false);
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_gridInfo = uIIntentCustom.GetClassParam<TearlessGateBattleGridInfo>("TearlessGateBattleGridInfo");
		}
	}
}
