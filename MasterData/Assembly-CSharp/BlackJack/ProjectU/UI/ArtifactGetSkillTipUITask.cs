using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public sealed class ArtifactGetSkillTipUITask(string _1) : UITask(typeof(ArtifactGetSkillTipUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "ArtifactGetSkillTipUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/GodWeaponPrefab_ABS/GodWeaponNewGetTipsUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ArtifactGetSkillTipUI",
			m_attachPath = "/",
			m_ctrlName = "ArtifactGetSkillTipUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArtifactGetSkillTipUIController")
		}
	};

	private ArtifactGetSkillTipUIController m_mainCtrl;

	private int m_charId;

	private int m_unitId;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ArtifactGetSkillTipUITask StartUITask(int _1, int _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ArtifactGetSkillTipUITask).Name);
		uIIntentCustom.SetParam("CharId", _1);
		uIIntentCustom.SetParam("UnitId", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is ArtifactGetSkillTipUITask result))
		{
			Debug.LogError("start ArtifactUpgradeTipUITask error! ");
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
		m_mainCtrl = m_uiCtrlArray[0] as ArtifactGetSkillTipUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_clickButton", MainCtrlOnEventOnClose);
		}
	}

	private void MainCtrlOnEventOnClose(UIControllerBase _1)
	{
		Stop();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(), _1: true, delegate
			{
			});
		}
		m_mainCtrl.UpdateView(m_charId, m_unitId);
	}

	protected override void PostUpdateView()
	{
	}

	private void InitIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_charId = _1.GetStructParam<int>("CharId");
			m_unitId = _1.GetStructParam<int>("UnitId");
		}
	}

	private void OnProcessEnd()
	{
		Stop();
	}
}
