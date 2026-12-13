using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FlopGameBagUseUITask(string _1) : UITask(typeof(FlopGameBagUseUITask).Name)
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

	public static FlopGameBagUseUITask StartUITask(BagItem _1, UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FlopGameBagUseUITask).Name);
		uIIntentReturnable.SetParam(s_paramKey_BagType, _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as FlopGameBagUseUITask;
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

	private void OnConfirmButtonClick(UIControllerBase _1)
	{
		Stop();
		if (UIUtility.FindUITaskWithType(typeof(FlopGameUITask)) is FlopGameUITask flopGameUITask)
		{
			flopGameUITask.UseItem(m_item, null);
		}
	}

	private void OnCoveredButtonClick(UIControllerBase _1)
	{
		if (UIUtility.FindUITaskWithType(typeof(FlopGameUITask)) is FlopGameUITask flopGameUITask)
		{
			flopGameUITask.CancelItemUseStatus();
		}
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Stop();
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_item = uIIntentCustom.GetClassParam<BagItem>(s_paramKey_BagType);
		}
	}
}
