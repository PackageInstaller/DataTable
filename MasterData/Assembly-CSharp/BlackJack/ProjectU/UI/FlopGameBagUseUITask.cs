using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FlopGameBagUseUITask(string p1) : UITask(typeof(FlopGameBagUseUITask).Name)
{
	private BagItem m_item;

	private FlopGameBagUseUIController m_mainCtrl;

	public static string s_paramKey_BagType = "BagType";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FlopGameBagUseUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTearPrefab_ABS/DoorItemUseTipPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FlopGameBagUseUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FlopGameBagUseUIController"),
			m_ctrlName = "FlopGameBagUseUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FlopGameBagUseUITask StartUITask(BagItem p1, UIIntent p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(FlopGameBagUseUITask).Name);
		uIIntentReturnable.SetParam(s_paramKey_BagType, p1);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as FlopGameBagUseUITask;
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
			m_mainCtrl = m_uiCtrlArray[0] as FlopGameBagUseUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_useButton", OnConfirmButtonClick);
			m_mainCtrl.SetButtonClickListener("m_cancelButton", OnCoveredButtonClick);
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
		m_mainCtrl.ShowView(m_item);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
	}

	private void OnConfirmButtonClick(UIControllerBase p1)
	{
		Stop();
		if (UIUtility.FindUITaskWithType(typeof(FlopGameUITask)) is FlopGameUITask flopGameUITask)
		{
			flopGameUITask.UseItem(m_item, null);
		}
	}

	private void OnCoveredButtonClick(UIControllerBase p1)
	{
		if (UIUtility.FindUITaskWithType(typeof(FlopGameUITask)) is FlopGameUITask flopGameUITask)
		{
			flopGameUITask.CancelItemUseStatus();
		}
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_item = uIIntentCustom.GetClassParam<BagItem>(s_paramKey_BagType);
		}
	}
}
