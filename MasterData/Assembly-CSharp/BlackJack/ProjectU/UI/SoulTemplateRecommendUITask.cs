using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SoulTemplateRecommendUITask(string _1) : UITask(typeof(SoulTemplateRecommendUITask).Name)
{
	private SoulTemplateRecommendMainUIController m_recMainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SoulTemplateRecommendUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/SoulStonePlanRecommendUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SoulTemplateRecommendUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SoulTemplateRecommendMainUIController"),
			m_ctrlName = "SoulTemplateRecommendMainUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SoulTemplateRecommendUITask StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SoulTemplateRecommendUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as SoulTemplateRecommendUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_recMainCtrl = m_uiCtrlArray[0] as SoulTemplateRecommendMainUIController;
		if (m_recMainCtrl != null)
		{
			m_recMainCtrl.ActionOnCloseBtnClick = OnCloseBtnClick;
			m_recMainCtrl.ActionOnImportBtnClick = OnImportBtnClick;
		}
	}

	protected override void UpdateView()
	{
		m_recMainCtrl.ShowUI();
	}

	protected override void PostUpdateView()
	{
	}

	private void OnImportBtnClick(IEnumerable<int> _1)
	{
	}

	private void OnCloseBtnClick()
	{
		m_recMainCtrl.CloseUI(Pause);
	}
}
