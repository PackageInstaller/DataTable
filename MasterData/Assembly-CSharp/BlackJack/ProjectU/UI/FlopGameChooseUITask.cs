using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FlopGameChooseUITask(string _1) : UITask(typeof(FlopGameChooseUITask).Name)
{
	private FlopGameChooseUIController m_mainCtrl;

	private TearlessGateGridInfo m_gridInfo;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FlopGameChooseUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTearPrefab_ABS/DoorWithoutTearsTip.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FlopGameChooseUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FlopGameChooseUIController"),
			m_ctrlName = "FlopGameChooseUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FlopGameChooseUITask StartUITask(UIIntent _1, TearlessGateGridInfo _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FlopGameChooseUITask).Name);
		uIIntentReturnable.SetParam("TearlessGateGridInfo", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as FlopGameChooseUITask;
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
			m_mainCtrl = m_uiCtrlArray[0] as FlopGameChooseUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", OnCoveredButtonClick);
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCoveredButtonClick);
			m_mainCtrl.SetButtonClickListener("m_button1", delegate
			{
				OnChooseClick(0);
			});
			m_mainCtrl.SetButtonClickListener("m_button2", delegate
			{
				OnChooseClick(1);
			});
			m_mainCtrl.SetButtonClickListener("m_button3", delegate
			{
				OnChooseClick(2);
			});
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

	private void OnChooseClick(int _1)
	{
		Pause();
		ConfigDataTearlessGateEventInfo chooseEventConf = FlopGameUtils.GetChooseEventConf(m_gridInfo.EventId, _1);
		if (chooseEventConf == null || chooseEventConf.EventType == TearlessGateEventType.TearlessGateEventType_Battle || FlopGameUtils.CanStartEvent(m_gridInfo, _1, _1: true))
		{
			UIUtility.FindUITaskWithType<FlopGameUITask>()?.ProcessHandle.StartEvent(m_gridInfo, ChooseEndAction, _1, _1: true);
		}
	}

	private void ChooseEndAction(TearlessGateGridInfo _1)
	{
		Singleton<EventManager>.Instance._0024sNb(EventID.FlopGame_ChooseEventEnd, _1);
	}

	private void OnCoveredButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Stop();
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_gridInfo = uIIntentCustom.GetClassParam<TearlessGateGridInfo>("TearlessGateGridInfo");
		}
	}
}
