using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public sealed class HomeBuildingLevelUpUITask(string _1) : UITask(typeof(HomeBuildingLevelUpUITask).Name)
{
	private HomeBuildingLevelUpUIController m_mainCtrl;

	private HomeBuildingType m_buildingType;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HomeBuildingLevelUp",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/HomeLevelUpUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HomeBuildingLevelUp",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HomeBuildingLevelUpUIController"),
			m_ctrlName = "HomeBuildingLevelUpUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HomeBuildingLevelUpUITask StartUITask(HomeBuildingType _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(HomeBuildingLevelUpUITask).Name);
		uIIntentCustom.SetParam("HomeBuildingType", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is HomeBuildingLevelUpUITask result))
		{
			Debug.LogError("start HomeMainUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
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
		InitIntent(_1 as UIIntentCustom);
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
		m_mainCtrl = m_uiCtrlArray[0] as HomeBuildingLevelUpUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_clickButton", OnBackCb);
		}
	}

	private void OnBackCb(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Stop();
		});
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.UpdateView(m_buildingType);
	}

	protected override void PostUpdateView()
	{
	}

	private void InitIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_buildingType = _1.GetStructParam<HomeBuildingType>("HomeBuildingType");
		}
	}
}
