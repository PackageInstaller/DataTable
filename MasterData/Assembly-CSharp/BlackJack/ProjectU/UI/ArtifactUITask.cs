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

public sealed class ArtifactUITask(string _1) : UITask(typeof(ArtifactUITask).Name)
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
				return GameStaticVar.gamePlayer._0024qmD(m_charId) as StaticActor;
			}
			return m_actor;
		}
	}

	public static ArtifactUITask StartUITask(UIIntent _1, StaticActor _1, CharacterMode _1 = CharacterMode.MyCharacter, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(ArtifactUITask).Name);
		uIIntentReturnable.SetParam("StaticActor", _1);
		uIIntentReturnable.SetParam("CharacterMode", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is ArtifactUITask result))
		{
			Debug.LogError("start ArtifactUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		m_currPipeLineCtx = GetPipeLineCtx();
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

	protected override void OnReconnectInitEnd()
	{
		if (m_characterMode == CharacterMode.MyCharacter)
		{
			m_actor = m_playerContext.GamePlayer._0024qmD(m_actor._0024MIC()) as StaticActor;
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
			if (!(m_playerContext.GamePlayer._0024qmD(m_charId) is StaticActor staticActor))
			{
				return m_assets;
			}
			foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> item in staticActor._0024tNd()._0024uld().EnhanceGroupInfoDic)
			{
				CollectRes(item.Value);
			}
		}
		return m_assets;
	}

	private void CollectRes(List<ConfigDataDivineWeaponEnhanceUnitInfo> _1)
	{
		foreach (ConfigDataDivineWeaponEnhanceUnitInfo item in _1)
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
			Singleton<EventManager>.Instance._0024qNb(EventID.Bag_ItemChange, OnItemChangeCb);
			Singleton<EventManager>.Instance._0024QNb<ConfigDataDivineWeaponEnhanceUnitInfo>(EventID.DivineWeapon_Enhance, OnWeaponEnhance);
			Singleton<EventManager>.Instance._0024QNb<int>(EventID.QuickChgChar, OnCharChange);
		}
	}

	private void OnCharChange(int _1)
	{
		if (State == TaskState.Running && m_characterMode == CharacterMode.MyCharacter)
		{
			m_charId = _1;
			m_actor = m_playerContext.GamePlayer._0024qmD(_1) as StaticActor;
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
		Singleton<EventManager>.Instance._0024SNb(EventID.Bag_ItemChange, OnItemChangeCb);
		Singleton<EventManager>.Instance._0024tNb<ConfigDataDivineWeaponEnhanceUnitInfo>(EventID.DivineWeapon_Enhance, OnWeaponEnhance);
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.QuickChgChar, OnCharChange);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			m_mainCtrl.SetBgScrollNormationEnable(_1: false);
			bool flag = LocalUserConfig.Instance.Data.HasShowDivineWeapon;
			if (m_characterMode == CharacterMode.ShowOther)
			{
				flag = true;
			}
			PlayUIProcess(m_mainCtrl.CreateUIProcess(flag), _1: true, delegate
			{
				m_mainCtrl.SetBgScrollNormationEnable(_1: true);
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

	private void OnBackCb(UIControllerBase _1)
	{
		Stop();
		CharacterUIUtility.SetCharIdToPrevIntent(m_currIntent, m_charId);
		ReturnPrevUITask();
	}

	private void OnExplainCb(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_DivineWeapon);
	}

	private void OnEventOnItemClick(ArtifactItemBaseUIController _1)
	{
		IStaticActorCompDivineWeapon staticActorCompDivineWeapon = StaticActor._0024tNd();
		if (_1.UnitInfoConf == null || _1.UnitInfoConf.UnitLevelInfos.Count == 0 || staticActorCompDivineWeapon == null)
		{
			Debug.LogError("in OnEventOnItemClick, UnitInfoConf is null !");
		}
		else if (StaticActor._0024Wld(staticActorCompDivineWeapon._0024Tld(_1.UnitInfoConf.ID)) || m_characterMode != CharacterMode.MyCharacter)
		{
			ArtifactInnerTipUITask.StartUITask(m_currIntent, StaticActor, _1.UnitInfoConf, _1.gameObject, m_characterMode);
		}
		else
		{
			ArtifactOneUpgradeUITask.StartUITask(m_currIntent, StaticActor, _1.UnitInfoConf, m_characterMode);
		}
	}

	private void OnWeaponEnhance(ConfigDataDivineWeaponEnhanceUnitInfo _1)
	{
		m_mainCtrl.m_showEndButton.SetActiveSafely(_1: true);
		m_mainCtrl.m_tmpCtrl = null;
		m_mainCtrl.m_tmpUnitConf = null;
		m_mainCtrl.ShowOpeningState(_1, (ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo) =>
		{
			StartUpdatePipeLine();
			if (configDataDivineWeaponEnhanceUnitInfo.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_SkillUnit)
			{
				ArtifactGetSkillTipUITask.StartUITask(m_charId, configDataDivineWeaponEnhanceUnitInfo.ID);
			}
			m_mainCtrl.m_showEndButton.SetActiveSafely(_1: false);
		});
	}

	private void OnShowEndUpCb(UIControllerBase _1)
	{
		StartUpdatePipeLine();
		if (m_mainCtrl.m_tmpCtrl != null && (bool)m_mainCtrl.m_tmpCtrl.m_panelState)
		{
			m_mainCtrl.m_tmpCtrl.m_panelState.StopStateChanging(true, true);
		}
		m_mainCtrl.m_showEndButton.SetActiveSafely(_1: false);
	}

	private void OnItemChangeCb()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void EventOnClickChooseChar(UIControllerBase _1)
	{
		if (m_charChooseLayer != null && m_charChooseLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_charChooseLayer);
		}
		PlayUIProcess(m_charChooseUICtrl.CreateUIProcess(_1: true));
		m_charChooseUICtrl.InitStatus(CharacterChooseUIFilterType.Artifact);
		m_charChooseUICtrl.UpdateView(m_charId);
	}

	private void EventOnClickCloseChooseChar(UIControllerBase _1)
	{
		PlayUIProcess(m_charChooseUICtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			SceneManager.Instance.PopLayer(m_charChooseLayer);
		});
	}

	private void InitIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_actor = _1.GetClassParam<StaticActor>("StaticActor");
			m_charId = m_actor._0024MIC();
			m_currPipeLineCtx.AddUpdateMask(0);
			m_characterMode = _1.GetStructParam<CharacterMode>("CharacterMode");
		}
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)_1);
	}
}
