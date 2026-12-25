using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class StarCrystalTipUITask(string p1) : UITask(typeof(StarCrystalTipUITask).Name)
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

	public static StarCrystalTipUITask StartUITask(UIIntent p1, int p2, int p3, int p4, ArtifactShowType p5 = ArtifactShowType.My)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(StarCrystalTipUITask).Name);
		uIIntentReturnable.SetParam("CharId", p2);
		uIIntentReturnable.SetParam("UnitInfoId", p3);
		uIIntentReturnable.SetParam("StarCryId", p4);
		uIIntentReturnable.SetParam("ArtifactShowType", p5);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is StarCrystalTipUITask result))
		{
			Debug.LogError("start StarCrystalTipUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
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

	private void OnBackCb(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
		});
	}

	private void OnReforgeCb(UIControllerBase p1)
	{
		if (m_artifactShowType == ArtifactShowType.My)
		{
			UIIntentReturnable obj = m_currIntent as UIIntentReturnable;
			IStaticActor staticActor = m_playerContext.GamePlayer._0024snD(m_charId);
			if (obj != null && staticActor != null && staticActor._0024CPC(m_unitId) == m_starCryId && StarCrystalReforgeUITask.StartUITask(m_charId, m_unitId) != null)
			{
				Stop();
			}
		}
	}

	public void OnIntensifyCb(UIControllerBase p1)
	{
		StaticActor staticActor = GameStaticVar.gamePlayer._0024snD(m_charId) as StaticActor;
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

	private void InitIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_charId = p1.GetStructParam<int>("CharId");
			m_starCryId = p1.GetStructParam<int>("StarCryId");
			m_unitId = p1.GetStructParam<int>("UnitInfoId");
			m_artifactShowType = p1.GetStructParam<ArtifactShowType>("ArtifactShowType");
		}
	}
}
