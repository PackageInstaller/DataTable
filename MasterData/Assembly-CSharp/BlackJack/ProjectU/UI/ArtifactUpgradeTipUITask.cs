using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class ArtifactUpgradeTipUITask(string _1) : UITask(typeof(ArtifactUpgradeTipUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "ArtifactUpgradeTipUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/GodWeaponPrefab_ABS/GodWeaponTipsWindow.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ArtifactUpgradeTipUI",
			m_attachPath = "/",
			m_ctrlName = "ArtifactUpgradeTipUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArtifactUpgradeTipUIController")
		}
	};

	private ArtifactUpgradeTipUIController m_mainCtrl;

	private ConfigDataDivineWeaponEnhanceUnitLevelInfo m_oldUnitLevelInfo;

	private ConfigDataDivineWeaponEnhanceUnitLevelInfo m_newUnitLevelInfo;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ArtifactUpgradeTipUITask StartUITask(ConfigDataDivineWeaponEnhanceUnitLevelInfo _1, ConfigDataDivineWeaponEnhanceUnitLevelInfo _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ArtifactUpgradeTipUITask).Name);
		uIIntentCustom.SetParam("OldUnitLevelInfo", _1);
		uIIntentCustom.SetParam("NewUnitLevelInfo", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is ArtifactUpgradeTipUITask result))
		{
			Debug.LogError("start ArtifactUITask error! ");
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
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as ArtifactUpgradeTipUIController;
			_ = m_mainCtrl != null;
			UIUtility.SetLayerProperty(MainLayer, 1);
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(), _1: true, delegate
			{
				ProcessEnd();
			});
		}
		m_mainCtrl.UpdateView(m_oldUnitLevelInfo, m_newUnitLevelInfo);
	}

	protected override void PostUpdateView()
	{
	}

	private void InitIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_oldUnitLevelInfo = _1.GetClassParam<ConfigDataDivineWeaponEnhanceUnitLevelInfo>("OldUnitLevelInfo");
			m_newUnitLevelInfo = _1.GetClassParam<ConfigDataDivineWeaponEnhanceUnitLevelInfo>("NewUnitLevelInfo");
		}
	}

	private void ProcessEnd()
	{
		Stop();
	}
}
