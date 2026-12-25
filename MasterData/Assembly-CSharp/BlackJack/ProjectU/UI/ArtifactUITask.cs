using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class ArtifactUITask(string p1) : UITask(typeof(ArtifactUITask).Name)
{
	private enum PipeLineStateMaskType
	{
		Init
	}

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "ArtifactUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/GodWeaponPrefab_ABS/GodWeaponUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_layerName = "ArtifactUI_CharacterChooseUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Fetters_ABS/HeroOverviewUIPrefab.prefab",
			m_isUILayer = true,
			m_isReserve = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ArtifactUI",
			m_attachPath = "/",
			m_ctrlName = "ArtifactUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArtifactUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "ArtifactUI_CharacterChooseUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterChooseUIController"),
			m_ctrlName = "CharacterChooseUIController"
		}
	};

	private ArtifactUIController m_mainCtrl;

	private UISceneLayer m_charChooseLayer;

	private CharacterChooseUIController m_charChooseUICtrl;

	private int m_charId;

	private StaticActor m_actor;

	private CharacterMode m_characterMode;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public StaticActor StaticActor
	{
		get
		{
			if (m_characterMode == CharacterMode.MyCharacter)
			{
				return GameStaticVar.gamePlayer._0024snD(m_charId) as StaticActor;
			}
			return m_actor;
		}
	}

	public static ArtifactUITask StartUITask(UIIntent p1, StaticActor p2, CharacterMode p3 = CharacterMode.MyCharacter, Action p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(ArtifactUITask).Name);
		uIIntentReturnable.SetParam("StaticActor", p2);
		uIIntentReturnable.SetParam("CharacterMode", p3);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p4) is ArtifactUITask result))
		{
			Debug.LogError("start ArtifactUITask error! ");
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

	protected override void OnReconnectInitEnd()
	{
		if (m_characterMode == CharacterMode.MyCharacter)
		{
			m_actor = m_playerContext.GamePlayer._0024snD(m_actor._0024IJC()) as StaticActor;
			StartUpdatePipeLine();
		}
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
		m_assets.Clear();
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.Init))
		{
			if (!(m_playerContext.GamePlayer._0024snD(m_charId) is StaticActor staticActor))
			{
				return m_assets;
			}
			foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> item in staticActor._0024vOd()._0024wmd().EnhanceGroupInfoDic)
			{
				CollectRes(item.Value);
			}
		}
		return m_assets;
	}

	private void CollectRes(List<ConfigDataDivineWeaponEnhanceUnitInfo> p1)
	{
		foreach (ConfigDataDivineWeaponEnhanceUnitInfo item in p1)
		{
			ConfigDataDivineWeaponEnhanceUnitLevelInfo configDataDivineWeaponEnhanceUnitLevelInfo = item.UnitLevelInfos.get_Item(0);
			CollectSprite(m_assets, configDataDivineWeaponEnhanceUnitLevelInfo.Icon);
		}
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
			m_mainCtrl = m_uiCtrlArray[0] as ArtifactUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_backButton", OnBackCb);
				m_mainCtrl.SetButtonClickListener("m_explainButton", OnExplainCb);
				m_mainCtrl.SetButtonClickListener("m_showEndButton", OnShowEndUpCb);
				m_mainCtrl.SetButtonClickListener("m_charSwitchButton", EventOnClickChooseChar);
				m_mainCtrl.EventOnItemClick += OnEventOnItemClick;
			}
			m_charChooseLayer = m_layerArray[1] as UISceneLayer;
			m_charChooseUICtrl = m_uiCtrlArray[1] as CharacterChooseUIController;
			m_charChooseUICtrl.SetButtonClickListener("m_closeButton", EventOnClickCloseChooseChar);
			m_charChooseUICtrl.EventOnUpdateViewInListAndDetail += OnCharChange;
			Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, OnItemChangeCb);
			Singleton<EventManager>.Instance._0024Wob<ConfigDataDivineWeaponEnhanceUnitInfo>(EventID.DivineWeapon_Enhance, OnWeaponEnhance);
			Singleton<EventManager>.Instance._0024Wob<int>(EventID.QuickChgChar, OnCharChange);
		}
	}

	private void OnCharChange(int p1)
	{
		if (State == TaskState.Running && m_characterMode == CharacterMode.MyCharacter)
		{
			m_charId = p1;
			m_actor = m_playerContext.GamePlayer._0024snD(p1) as StaticActor;
			(m_currIntent as UIIntentCustom).SetParam("StaticActor", m_actor);
			StartUpdatePipeLine();
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnItemClick -= OnEventOnItemClick;
		}
		Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, OnItemChangeCb);
		Singleton<EventManager>.Instance._0024zob<ConfigDataDivineWeaponEnhanceUnitInfo>(EventID.DivineWeapon_Enhance, OnWeaponEnhance);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.QuickChgChar, OnCharChange);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			m_mainCtrl.SetBgScrollNormationEnable(p1: false);
			bool p = LocalUserConfig.Instance.Data.HasShowDivineWeapon;
			if (m_characterMode == CharacterMode.ShowOther)
			{
				p = true;
			}
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p), p2: true, (UIProcess uIProcess, bool flag) =>
			{
				m_mainCtrl.SetBgScrollNormationEnable(p1: true);
			});
			LocalUserConfig.Instance.Data.HasShowDivineWeapon = true;
			LocalUserConfig.Instance.Save();
		}
		if (m_characterMode == CharacterMode.MyCharacter)
		{
			ArtifactUtils.UpdateArtifactRedPoint(StaticActor);
		}
		m_mainCtrl.UpdateView(StaticActor, m_characterMode);
	}

	protected override void PostUpdateView()
	{
	}

	private void OnBackCb(UIControllerBase p1)
	{
		Stop();
		CharacterUIUtility.SetCharIdToPrevIntent(m_currIntent, m_charId);
		ReturnPrevUITask();
	}

	private void OnExplainCb(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_DivineWeapon);
	}

	private void OnEventOnItemClick(ArtifactItemBaseUIController p1)
	{
		IStaticActorCompDivineWeapon staticActorCompDivineWeapon = StaticActor._0024vOd();
		if (p1.UnitInfoConf == null || p1.UnitInfoConf.UnitLevelInfos.Count == 0 || staticActorCompDivineWeapon == null)
		{
			Debug.LogError("in OnEventOnItemClick, UnitInfoConf is null !");
		}
		else if (StaticActor._0024Ymd(staticActorCompDivineWeapon._0024Vmd(p1.UnitInfoConf.ID)) || m_characterMode != CharacterMode.MyCharacter)
		{
			ArtifactInnerTipUITask.StartUITask(m_currIntent, StaticActor, p1.UnitInfoConf, p1.gameObject, m_characterMode);
		}
		else
		{
			ArtifactOneUpgradeUITask.StartUITask(m_currIntent, StaticActor, p1.UnitInfoConf, m_characterMode);
		}
	}

	private void OnWeaponEnhance(ConfigDataDivineWeaponEnhanceUnitInfo p1)
	{
		m_mainCtrl.m_showEndButton.SetActiveSafely(p2: true);
		m_mainCtrl.m_tmpCtrl = null;
		m_mainCtrl.m_tmpUnitConf = null;
		m_mainCtrl.ShowOpeningState(p1, (ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo) =>
		{
			StartUpdatePipeLine();
			if (configDataDivineWeaponEnhanceUnitInfo.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_SkillUnit)
			{
				ArtifactGetSkillTipUITask.StartUITask(m_charId, configDataDivineWeaponEnhanceUnitInfo.ID);
			}
			m_mainCtrl.m_showEndButton.SetActiveSafely(p2: false);
		});
	}

	private void OnShowEndUpCb(UIControllerBase p1)
	{
		StartUpdatePipeLine();
		if (m_mainCtrl.m_tmpCtrl != null && (bool)m_mainCtrl.m_tmpCtrl.m_panelState)
		{
			m_mainCtrl.m_tmpCtrl.m_panelState.StopStateChanging(p1: true);
		}
		m_mainCtrl.m_showEndButton.SetActiveSafely(p2: false);
	}

	private void OnItemChangeCb()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void EventOnClickChooseChar(UIControllerBase p1)
	{
		if (m_charChooseLayer != null && m_charChooseLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_charChooseLayer);
		}
		PlayUIProcess(m_charChooseUICtrl.CreateUIProcess(p1: true));
		m_charChooseUICtrl.InitStatus(CharacterChooseUIFilterType.Artifact);
		m_charChooseUICtrl.UpdateView(m_charId);
	}

	private void EventOnClickCloseChooseChar(UIControllerBase p1)
	{
		PlayUIProcess(m_charChooseUICtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			SceneManager.Instance.PopLayer(m_charChooseLayer);
		});
	}

	private void InitIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_actor = p1.GetClassParam<StaticActor>("StaticActor");
			m_charId = m_actor._0024IJC();
			m_currPipeLineCtx.AddUpdateMask(0);
			m_characterMode = p1.GetStructParam<CharacterMode>("CharacterMode");
		}
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)p1);
	}
}
