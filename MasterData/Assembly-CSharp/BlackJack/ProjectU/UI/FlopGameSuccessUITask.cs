using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FlopGameSuccessUITask(string p1) : UITask(typeof(FlopGameSuccessUITask).Name)
{
	private FlopGameSuccessUIController m_mainCtrl;

	private TearlessGateFinishStatInfo m_statInfo;

	protected int m_entryId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FlopGameSuccessUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTearPrefab_ABS/DoorWithoutTearsExplorSuccessfulPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FlopGameSuccessUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FlopGameSuccessUIController"),
			m_ctrlName = "FlopGameSuccessUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FlopGameSuccessUITask StartUITask(UIIntent p1, TearlessGateFinishStatInfo p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(FlopGameSuccessUITask).Name);
		uIIntentReturnable.SetParam("TearlessGateFinishStatInfo", p2);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as FlopGameSuccessUITask;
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
			m_mainCtrl.SetButtonClickListener("m_clickButton", null);
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		UIUtility.SetLayerProperty(MainLayer, 49);
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FlopGameSuccessUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_clickButton", OnConfirmButtonClick);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		m_mainCtrl.UpdatePanel(m_statInfo);
	}

	private void OnConfirmButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_statInfo = uIIntentCustom.GetClassParam<TearlessGateFinishStatInfo>("TearlessGateFinishStatInfo");
			m_entryId = uIIntentCustom.GetStructParam<int>("EntryId");
		}
	}
}
