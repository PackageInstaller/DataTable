using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FlopGameChooseUITask(string p1) : UITask(typeof(FlopGameChooseUITask).Name)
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

	public static FlopGameChooseUITask StartUITask(UIIntent p1, TearlessGateGridInfo p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(FlopGameChooseUITask).Name);
		uIIntentReturnable.SetParam("TearlessGateGridInfo", p2);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as FlopGameChooseUITask;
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
			m_mainCtrl.SetButtonClickListener("m_button1", (UIControllerBase p1) =>
			{
				OnChooseClick(0);
			});
			m_mainCtrl.SetButtonClickListener("m_button2", (UIControllerBase p1) =>
			{
				OnChooseClick(1);
			});
			m_mainCtrl.SetButtonClickListener("m_button3", (UIControllerBase p1) =>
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

	private void OnChooseClick(int p1)
	{
		Pause();
		ConfigDataTearlessGateEventInfo chooseEventConf = FlopGameUtils.GetChooseEventConf(m_gridInfo.EventId, p1);
		if (chooseEventConf == null || chooseEventConf.EventType == TearlessGateEventType.TearlessGateEventType_Battle || FlopGameUtils.CanStartEvent(m_gridInfo, p1, p3: true))
		{
			UIUtility.FindUITaskWithType<FlopGameUITask>()?.ProcessHandle.StartEvent(m_gridInfo, ChooseEndAction, p1, p4: true);
		}
	}

	private void ChooseEndAction(TearlessGateGridInfo p1)
	{
		Singleton<EventManager>.Instance._0024BOb(EventID.FlopGame_ChooseEventEnd, p1);
	}

	private void OnCoveredButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_gridInfo = uIIntentCustom.GetClassParam<TearlessGateGridInfo>("TearlessGateGridInfo");
		}
	}
}
