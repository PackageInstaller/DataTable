using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class StarCrystalTipUITask(string _1) : UITask(typeof(StarCrystalTipUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "StarCrystalTipUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/GodWeaponPrefab_ABS/GodWeaponStarTipUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "StarCrystalTipUI",
			m_attachPath = "/",
			m_ctrlName = "StarCrystalTipUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.StarCrystalTipUIController")
		}
	};

	private StarCrystalTipUIController m_mainCtrl;

	private int m_charId;

	private int m_starCryId;

	private int m_unitId;

	private ArtifactShowType m_artifactShowType;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static StarCrystalTipUITask StartUITask(UIIntent _1, int _1, int _1, int _1, ArtifactShowType _1 = ArtifactShowType.My)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(StarCrystalTipUITask).Name);
		uIIntentReturnable.SetParam("CharId", _1);
		uIIntentReturnable.SetParam("UnitInfoId", _1);
		uIIntentReturnable.SetParam("StarCryId", _1);
		uIIntentReturnable.SetParam("ArtifactShowType", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is StarCrystalTipUITask result))
		{
			Debug.LogError("start StarCrystalTipUITask error! ");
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
		return m_assets;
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
			m_mainCtrl = m_uiCtrlArray[0] as StarCrystalTipUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_bGBlackImage", OnBackCb);
				m_mainCtrl.SetButtonClickListener("m_confirmButton", OnIntensifyCb);
				m_mainCtrl.SetButtonClickListener("m_remakeButton", OnReforgeCb);
			}
			UIUtility.SetLayerProperty(MainLayer, 150);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		_ = m_mainCtrl != null;
	}

	private void OnBackCb(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Stop();
		});
	}

	private void OnReforgeCb(UIControllerBase _1)
	{
		if (m_artifactShowType == ArtifactShowType.My)
		{
			UIIntentReturnable obj = m_currIntent as UIIntentReturnable;
			IStaticActor staticActor = m_playerContext.GamePlayer._0024ahD(m_charId);
			if (obj != null && staticActor != null && staticActor._0024HkC(m_unitId) == m_starCryId && StarCrystalReforgeUITask.StartUITask(m_charId, m_unitId) != null)
			{
				Stop();
			}
		}
	}

	public void OnIntensifyCb(UIControllerBase _1)
	{
		StaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(m_charId) as StaticActor;
		if (m_currIntent is UIIntentReturnable uIIntentReturnable && staticActor != null)
		{
			StarCrystalUITask.StartUITask(uIIntentReturnable.PrevTaskIntent, m_charId, m_unitId);
			Stop();
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.UpdateView(m_charId, m_starCryId, m_artifactShowType, m_unitId);
	}

	protected override void PostUpdateView()
	{
	}

	private void InitIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_charId = _1.GetStructParam<int>("CharId");
			m_starCryId = _1.GetStructParam<int>("StarCryId");
			m_unitId = _1.GetStructParam<int>("UnitInfoId");
			m_artifactShowType = _1.GetStructParam<ArtifactShowType>("ArtifactShowType");
		}
	}
}
