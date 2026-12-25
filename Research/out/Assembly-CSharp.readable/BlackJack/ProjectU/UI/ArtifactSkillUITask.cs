using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class ArtifactSkillUITask(string p1) : UITask(typeof(ArtifactSkillUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "ArtifactSkillUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/GodWeaponPrefab_ABS/GodWeaponHeroListTipUIPrefabNew.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ArtifactSkillUI",
			m_attachPath = "/",
			m_ctrlName = "ArtifactSkillUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArtifactSkillUIController")
		}
	};

	private ArtifactSkillUIController m_mainCtrl;

	private int m_charId;

	private ConfigDataDivineWeaponEnhanceUnitInfo m_unitInfo;

	private StaticActor m_actor;

	private CharSimpleInfo m_charSimpleInfo;

	private ArtifactShowType m_artifactShowType;

	private CharDivineWeaponSimpleInfo m_divineWeaponSimpleInfo;

	private CharInstanceStarCrystalInfo m_charInstanceStarCrystalInfo;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ArtifactSkillUITask StartUITask(UIIntent p1, int p2, ConfigDataDivineWeaponEnhanceUnitInfo p3, CharSimpleInfo p4 = null, ArtifactShowType p5 = ArtifactShowType.My)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(ArtifactSkillUITask).Name);
		uIIntentReturnable.SetParam("CharId", p2);
		uIIntentReturnable.SetParam("ConfigDataDivineWeaponEnhanceUnitInfo", p3);
		uIIntentReturnable.SetParam("CharSimpleInfo", p4);
		uIIntentReturnable.SetParam("ArtifactShowType", p5);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is ArtifactSkillUITask result))
		{
			Debug.LogError("start ArtifactSkillUITask error! ");
			return null;
		}
		return result;
	}

	public static ArtifactSkillUITask StartUITask(UIIntent p1, int p2, ConfigDataDivineWeaponEnhanceUnitInfo p3, CharDivineWeaponSimpleInfo p4, CharInstanceStarCrystalInfo p5)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(ArtifactSkillUITask).Name);
		uIIntentReturnable.SetParam("CharId", p2);
		uIIntentReturnable.SetParam("ConfigDataDivineWeaponEnhanceUnitInfo", p3);
		uIIntentReturnable.SetParam("CharDivineWeaponSimpleInfo", p4);
		uIIntentReturnable.SetParam("CharInstanceStarCrystalInfo", p5);
		uIIntentReturnable.SetParam("ArtifactShowType", ArtifactShowType.Other);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is ArtifactSkillUITask result))
		{
			Debug.LogError("start ArtifactSkillUITask error! ");
			return null;
		}
		return result;
	}

	public static ArtifactSkillUITask StartShowOtherUITask(UIIntent p1, StaticActor p2, ConfigDataDivineWeaponEnhanceUnitInfo p3)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(ArtifactSkillUITask).Name);
		uIIntentReturnable.SetParam("StaticActor", p2);
		uIIntentReturnable.SetParam("ConfigDataDivineWeaponEnhanceUnitInfo", p3);
		uIIntentReturnable.SetParam("ArtifactShowType", ArtifactShowType.ShowOther);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is ArtifactSkillUITask result))
		{
			Debug.LogError("start ArtifactSkillUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_currPipeLineCtx = GetPipeLineCtx();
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
			m_mainCtrl = m_uiCtrlArray[0] as ArtifactSkillUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_closeButton", OnBackCb);
			}
			UIUtility.SetLayerProperty(MainLayer, 150);
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		if (m_artifactShowType == ArtifactShowType.Other && m_charSimpleInfo != null)
		{
			m_mainCtrl.UpdateOtherView(m_charId, m_unitInfo, m_charSimpleInfo);
		}
		else if (m_artifactShowType == ArtifactShowType.Other && m_divineWeaponSimpleInfo != null)
		{
			m_mainCtrl.UpdateOtherView(m_charId, m_unitInfo, m_divineWeaponSimpleInfo, m_charInstanceStarCrystalInfo);
		}
		else if (m_artifactShowType == ArtifactShowType.Fake)
		{
			m_mainCtrl.UpdateFakeActorView(m_charId, m_unitInfo);
		}
		else if (m_artifactShowType == ArtifactShowType.ShowOther)
		{
			m_mainCtrl.UpdateOtherView(m_actor, m_unitInfo);
		}
		else
		{
			m_mainCtrl.UpdateView(m_charId, m_unitInfo);
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void OnBackCb(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
		});
	}

	private void InitIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_charId = p1.GetStructParam<int>("CharId");
			m_unitInfo = p1.GetClassParam<ConfigDataDivineWeaponEnhanceUnitInfo>("ConfigDataDivineWeaponEnhanceUnitInfo");
			m_charSimpleInfo = p1.GetClassParam<CharSimpleInfo>("CharSimpleInfo");
			m_artifactShowType = p1.GetStructParam<ArtifactShowType>("ArtifactShowType");
			m_divineWeaponSimpleInfo = p1.GetClassParam<CharDivineWeaponSimpleInfo>("CharDivineWeaponSimpleInfo");
			m_charInstanceStarCrystalInfo = p1.GetClassParam<CharInstanceStarCrystalInfo>("CharInstanceStarCrystalInfo");
			m_actor = p1.GetClassParam<StaticActor>("StaticActor");
		}
	}
}
