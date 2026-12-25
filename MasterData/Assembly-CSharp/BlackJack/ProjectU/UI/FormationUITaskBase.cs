using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public abstract class FormationUITaskBase : UITask
{
	protected ConfigDataBattleSceneInfo m_battleSceneInfo;

	protected Grid2D m_sourceLocation;

	protected int m_selectCharacterId = -1;

	protected int m_currentSelectAssist;

	protected bool m_isDraging;

	protected List<ConfActorPose> m_setupGrids = new List<ConfActorPose>();

	protected int m_formationActorCountMax;

	protected int m_formationActorCountMin;

	protected List<ConfActorPose> m_enemySetupGrids = new List<ConfActorPose>();

	protected int m_enemyTeamFormationActorCountMax;

	protected int m_enemyTeamFormationActorCountMin;

	protected List<FormationStaticActor> m_canFormationActors = new List<FormationStaticActor>();

	protected readonly List<FormationStaticActor> m_formationStaticActors = new List<FormationStaticActor>(32);

	protected List<int> m_battleAssistList = new List<int>();

	protected StaticActorSourceFromType m_characterSourceFromType;

	protected bool m_isSupportYongBing;

	protected bool m_isReinforceFormation;

	protected FormationUIControllerBase m_formationUICtrlBase;

	protected FormationActorInfoUIController m_actorInfoCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[5]
	{
		new LayerDesc
		{
			m_layerName = "FormationUI",
			m_layerResPath = ConstDefine.m_formationUIResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "BaseFormationActorInfoUI",
			m_layerResPath = ConstDefine.m_formationActorInfoUIResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "BaseCharacterSkillSelect",
			m_layerResPath = ConstDefine.m_selectSkillResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "CharacterSelectSoulStonePack",
			m_layerResPath = ConstDefine.s_selectSoulStonePackResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "CharacterSelectAccessories",
			m_layerResPath = ConstDefine.s_selectAccessoriesResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[5]
	{
		new UIControllerDesc
		{
			m_ctrlName = "BattleFormationUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleFormationUIController"),
			m_attachLayerName = "FormationUI"
		},
		new UIControllerDesc
		{
			m_ctrlName = "FormationActorInfoUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FormationActorInfoUIController"),
			m_attachLayerName = "BaseFormationActorInfoUI"
		},
		new UIControllerDesc
		{
			m_ctrlName = "CharacterSelectSkillUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterSelectSkillUIController"),
			m_attachLayerName = "BaseCharacterSkillSelect"
		},
		new UIControllerDesc
		{
			m_ctrlName = "SelectSoulStonePackUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SelectSoulStonePackUIController"),
			m_attachLayerName = "CharacterSelectSoulStonePack"
		},
		new UIControllerDesc
		{
			m_ctrlName = "SelectAccessoriesUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SelectAccessoriesUIController"),
			m_attachLayerName = "CharacterSelectAccessories"
		}
	};

	protected IGamePlayerCompBagBase m_compBag;

	protected bool m_enablePreBattleQuickChange;

	protected UISceneLayer m_characterSelectSkillUILayer;

	protected UISceneLayer m_charSelectSoulStoneUILayer;

	protected UISceneLayer m_charSelectAccessoriesUILayer;

	protected CharacterSelectSkillUIController m_characterSelectSkillUICtrl;

	protected SelectSoulStonePackUIController m_selectSoulStonePackUICtrl;

	protected SelectAccessoriesUIController m_selectAccessoriesUICtrl;

	protected bool IsDraging
	{
		get
		{
			return m_isDraging;
		}
		set
		{
			if (m_isDraging != value && m_formationUICtrlBase != null)
			{
				m_formationUICtrlBase.EnableOrDisableButton(!value);
				m_formationUICtrlBase.SetDragFlagState(value);
			}
			m_isDraging = value;
		}
	}

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public FormationUITaskBase(string p1)
		: base(p1)
	{
	}

	protected override void OnStop()
	{
		base.OnStop();
		ShowOrHideSetupEfx(p1: false);
		Singleton<EventManager>.Instance._0024cOb(EventID.TouchMoveLockEvent, TouchLockType.Formation, p3: false);
		Singleton<EventManager>.Instance._0024cOb(EventID.TouchClickLockEvent, TouchLockType.Formation, p3: false);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
		if (m_layerArray.Length > 1)
		{
			UIUtility.SetLayerProperty(m_layerArray[1], 100);
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
		if (m_layerArray.Length > 2)
		{
			InitAssembleLayers();
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_formationUICtrlBase = m_uiCtrlArray[0] as FormationUIControllerBase;
		m_actorInfoCtrl = m_uiCtrlArray[1] as FormationActorInfoUIController;
		m_characterSelectSkillUICtrl = m_uiCtrlArray[2] as CharacterSelectSkillUIController;
		m_selectSoulStonePackUICtrl = m_uiCtrlArray[3] as SelectSoulStonePackUIController;
		m_selectAccessoriesUICtrl = m_uiCtrlArray[4] as SelectAccessoriesUIController;
		if (m_formationUICtrlBase != null)
		{
			m_formationUICtrlBase.SetButtonClickListener("m_sortButton", OnFilterButtonClick);
		}
		if (m_actorInfoCtrl != null)
		{
			m_actorInfoCtrl.SetButtonClickListener("m_changeSkillButton", ChangeSkillButtonClick);
			m_actorInfoCtrl.EventOnChangeSoulStoneBtnClick += OnChangeSoulStoneBtnClick;
			m_actorInfoCtrl.EventOnGodDemonChangeSlotChar = OnChangeGodDemonSlotChar;
			m_actorInfoCtrl.EventOnGodDemonSlotCharChangeClose = OnChangeGodDemonSlotCharClose;
			m_actorInfoCtrl.GetFormationListFunc = () => m_formationStaticActors;
			m_actorInfoCtrl.EventOnChangeAccessoriesBtnClick += OnChangeAccessoriesBtnClick;
		}
		InitAssembleControllers();
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		Singleton<ClassPoolManager>.Instance.ReleaseCollection(m_canFormationActors, p2: true);
		m_canFormationActors.Clear();
		ClearAssemblePanelsEvents();
		Singleton<EquipSeparatorDataManager>.DestroyInstance();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			EquipSeparatorType equipSeparatorType = BattleHelper._0024EVb();
			if (equipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
			{
				EquipSeparatorWrapper.EnterEquipSeparator(Name, equipSeparatorType);
			}
		}
	}

	protected override void RegisterPlayerContextEvents()
	{
		if (Singleton<BattleSceneManager>.Instance != null)
		{
			Singleton<EventManager>.Instance._0024Wob<Vector2>(EventID.SceneCameraFingerOnClick, EventOnFingerClick);
			Singleton<EventManager>.Instance._0024Wob<Vector2>(EventID.SceneCameraFingerOnDragBegin, EventOnFingerDragBegin);
			Singleton<EventManager>.Instance._0024Wob<Vector2>(EventID.SceneCameraFingerOnDrag, EventOnFingerDrag);
			Singleton<EventManager>.Instance._0024Wob<Vector2>(EventID.SceneCameraFingerOnDragEnd, EventOnFingerDragEnd);
		}
		if (m_formationUICtrlBase != null)
		{
			m_formationUICtrlBase.EventOnClick += OnHeroItemClick;
			m_formationUICtrlBase.EventOnDragBeginInFormation += OnHeroItemDragBegin;
			m_formationUICtrlBase.EventOnDragingInFormation += OnHeroItemDraging;
			m_formationUICtrlBase.EventOnDragEndInFormation += OnHeroItemDragEnd;
		}
	}

	protected override void UnregisterPlayerContextEvents()
	{
		if (Singleton<BattleSceneManager>.Instance != null)
		{
			Singleton<EventManager>.Instance._0024zob<Vector2>(EventID.SceneCameraFingerOnClick, EventOnFingerClick);
			Singleton<EventManager>.Instance._0024zob<Vector2>(EventID.SceneCameraFingerOnDragBegin, EventOnFingerDragBegin);
			Singleton<EventManager>.Instance._0024zob<Vector2>(EventID.SceneCameraFingerOnDrag, EventOnFingerDrag);
			Singleton<EventManager>.Instance._0024zob<Vector2>(EventID.SceneCameraFingerOnDragEnd, EventOnFingerDragEnd);
		}
		if (m_formationUICtrlBase != null)
		{
			m_formationUICtrlBase.EventOnClick -= OnHeroItemClick;
			m_formationUICtrlBase.EventOnDragBeginInFormation -= OnHeroItemDragBegin;
			m_formationUICtrlBase.EventOnDragingInFormation -= OnHeroItemDraging;
			m_formationUICtrlBase.EventOnDragEndInFormation -= OnHeroItemDragEnd;
		}
	}

	protected virtual void OnFilterButtonClick(UIControllerBase p1)
	{
		if (!IsDraging)
		{
			HideActorInfoUI();
			m_formationUICtrlBase.FilterButtonClick();
		}
	}

	protected virtual CharacterDetailDataType GetCharacterDetailDataType()
	{
		return BattleHelper._0024CVb();
	}

	protected virtual void OnHeroItemClick(int p1, string p2)
	{
		if (!IsDraging)
		{
			m_selectCharacterId = p1;
			FormationStaticActor formationStaticActorFollowId = GetFormationStaticActorFollowId(m_selectCharacterId, p2);
			m_actorInfoCtrl.ShowAndUpdateInfo(formationStaticActorFollowId.m_staticActor, Input.mousePosition, m_enablePreBattleQuickChange, p4: false, GetCharacterDetailDataType());
			CharacterSelectSkill_OnReturn();
			OnSelectSoulStonePackPanelClose();
			OnSelectAccessoriesPanelClose();
		}
	}

	protected virtual void OnHeroItemDragBegin(int p1, string p2)
	{
		IsDraging = true;
		Singleton<EventManager>.Instance._0024cOb(EventID.TouchMoveLockEvent, TouchLockType.Formation, p3: true);
		Singleton<EventManager>.Instance._0024cOb(EventID.TouchClickLockEvent, TouchLockType.Formation, p3: true);
		HideActorInfoUI();
	}

	protected virtual void OnHeroItemDraging(Vector2 p1)
	{
		if (IsDraging)
		{
			m_formationUICtrlBase.SetDragImagePos(p1);
		}
	}

	protected virtual void OnHeroItemDragEnd(Vector2 p1)
	{
		IsDraging = false;
		Singleton<EventManager>.Instance._0024cOb(EventID.TouchMoveLockEvent, TouchLockType.Formation, p3: false);
		Singleton<EventManager>.Instance._0024cOb(EventID.TouchClickLockEvent, TouchLockType.Formation, p3: false);
	}

	protected virtual void EventOnFingerClick(Vector2 p1)
	{
		CharacterSelectSkill_OnReturn();
		OnSelectSoulStonePackPanelClose();
		OnSelectAccessoriesPanelClose();
	}

	protected virtual void EventOnFingerDragBegin(Vector2 p1)
	{
		if (IsDraging)
		{
			Singleton<EventManager>.Instance._0024cOb(EventID.TouchMoveLockEvent, TouchLockType.Formation, p3: true);
			Singleton<EventManager>.Instance._0024cOb(EventID.TouchClickLockEvent, TouchLockType.Formation, p3: true);
		}
		HideActorInfoUI();
	}

	protected virtual void EventOnFingerDrag(Vector2 p1)
	{
		if (IsDraging)
		{
			m_formationUICtrlBase.SetDragImagePos(p1);
		}
	}

	protected virtual void EventOnFingerDragEnd(Vector2 p1)
	{
		if (IsDraging)
		{
			Singleton<EventManager>.Instance._0024cOb(EventID.TouchMoveLockEvent, TouchLockType.Formation, p3: false);
			Singleton<EventManager>.Instance._0024cOb(EventID.TouchClickLockEvent, TouchLockType.Formation, p3: false);
		}
		m_formationUICtrlBase.ReleaseDragImage();
	}

	protected virtual void InitFormationActorList(int p1)
	{
		Singleton<ClassPoolManager>.Instance.ReleaseCollection(m_canFormationActors, p2: true);
		m_canFormationActors.Clear();
		int p2 = m_playerContext.GamePlayer._0024jld(BattleStaticVar.battleSceneConfig);
		foreach (IStaticActor item in m_playerContext.GamePlayer._0024GND(p1, p2)._0024QQd())
		{
			FormationStaticActor formationStaticActor = Singleton<ClassPoolManager>.Instance.Fetch<FormationStaticActor>();
			formationStaticActor.m_staticActor = item as StaticActor;
			UpdateCurCharForCTriditionalStyle(formationStaticActor);
			UpdateChampionCharForWuDaoCup(formationStaticActor);
			m_canFormationActors.Add(formationStaticActor);
		}
		SortCanFormationActors();
	}

	protected void SortCanFormationActors()
	{
		switch (BattleStaticVar.battleType)
		{
		case BattleType.BattleType_EightDiagram:
			FormationHelper.SortFormationActors(m_canFormationActors, m_isReinforceFormation, FormationActorSortType.Guide, FormationActorSortType.IsEightDiagramAssistEye, FormationActorSortType.ActorFormationNotLocked, FormationActorSortType.ActorSource, FormationActorSortType.BattlePower);
			break;
		case BattleType.BattleType_RelicBattle:
			FormationHelper.SortFormationActors(m_canFormationActors, m_isReinforceFormation, FormationActorSortType.Guide, FormationActorSortType.ActorRelic, FormationActorSortType.ActorSource, FormationActorSortType.BattlePower);
			break;
		case BattleType.BattleType_FengShen:
			FormationHelper.SortFormationActors(m_canFormationActors, m_isReinforceFormation, FormationActorSortType.Guide, FormationActorSortType.ActorRarity, FormationActorSortType.ActorSortOrder);
			break;
		case BattleType.BattleType_GDTribulation:
			FormationHelper.SortFormationActors(m_canFormationActors, m_isReinforceFormation, FormationActorSortType.IsGDLeader, FormationActorSortType.ActorFormationNotLocked, FormationActorSortType.IsSpActor, FormationActorSortType.Guide, FormationActorSortType.ActorSource, FormationActorSortType.BattlePower);
			break;
		case BattleType.BattleType_WuDaoCup:
		case BattleType.BattleType_SixXuanXu:
			FormationHelper.SortFormationActors(m_canFormationActors, m_isReinforceFormation, FormationActorSortType.ActorFormationNotLocked, FormationActorSortType.Guide, FormationActorSortType.ActorSource, FormationActorSortType.BattlePower);
			break;
		case BattleType.BattleType_BossChallenge:
		case BattleType.BattleType_BossChallengeEx:
			FormationHelper.SortFormationActors(m_canFormationActors, m_isReinforceFormation, FormationActorSortType.ActorFormationNotLocked, FormationActorSortType.ActorSource, FormationActorSortType.BattlePower);
			break;
		default:
			FormationHelper.SortFormationActors(m_canFormationActors, m_isReinforceFormation, FormationActorSortType.Guide, FormationActorSortType.ActorSource, FormationActorSortType.BattlePower);
			break;
		}
	}

	protected void UpdateCurCharForCTriditionalStyle(FormationStaticActor p1)
	{
		p1.SetState(FormationStaticActor.State.IsCurChar, p2: false);
		if (BattleStaticVar.battleType != BattleType.BattleType_CTriditionalStyle)
		{
			return;
		}
		ConfigDataCTriditionalStyleEntryInfo configDataCTriditionalStyleEntryInfo = GameStaticVar.gamePlayer._0024emD();
		if (configDataCTriditionalStyleEntryInfo != null && configDataCTriditionalStyleEntryInfo.IsExtMode())
		{
			int relationalBasicCharacterId = CharacterHelper.GetRelationalBasicCharacterId(p1.CharacterId);
			if (configDataCTriditionalStyleEntryInfo.CurCharData.Contains(relationalBasicCharacterId))
			{
				p1.SetState(FormationStaticActor.State.IsCurChar, p2: true);
			}
		}
	}

	private void UpdateChampionCharForWuDaoCup(FormationStaticActor p1)
	{
		p1.SetState(FormationStaticActor.State.IsLeiZhu, p2: false);
		if (BattleStaticVar.battleType == BattleType.BattleType_WuDaoCup)
		{
			GamePlayer obj = GameStaticVar.gamePlayer as GamePlayer;
			int p2 = obj._0024KKd(2);
			if (obj._0024VyB(p2).Contains(p1.CharacterId))
			{
				p1.SetState(FormationStaticActor.State.IsLeiZhu, p2: true);
			}
		}
	}

	protected virtual void InitFormationGridInfos()
	{
	}

	protected virtual void ShowOrHideSetupEfx(bool p1)
	{
	}

	protected virtual void HideActorInfoUI()
	{
		m_actorInfoCtrl.HideActorInfoUI();
	}

	protected virtual bool CheckIsFormationGrid(Vector3 p1, out Grid2D p2)
	{
		float num = float.MaxValue;
		p2 = default;
		BattleGridInfo gridFollowPos = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetGridFollowPos(p1);
		foreach (ConfActorPose setupGrid in m_setupGrids)
		{
			if (gridFollowPos != null && setupGrid.X == gridFollowPos.X && setupGrid.Y == gridFollowPos.Y)
			{
				p2 = new Grid2D(setupGrid.X, setupGrid.Y);
				return true;
			}
			Vector3 posFollowGrid = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid(setupGrid.X, setupGrid.Y);
			float num2 = Vector3.Distance(p1, posFollowGrid);
			if (num2 < 1f && num > num2)
			{
				num = num2;
				p2 = new Grid2D(setupGrid.X, setupGrid.Y);
			}
		}
		return num <= 1.25f;
	}

	protected virtual bool CheckIsFormationGrid(Grid2D p1)
	{
		foreach (ConfActorPose setupGrid in m_setupGrids)
		{
			if (setupGrid.X == p1.m_x && setupGrid.Y == p1.m_y)
			{
				return true;
			}
		}
		return false;
	}

	protected virtual void CloseAssistRelatePanel()
	{
		m_formationUICtrlBase.AssistUICtrl.ShowOrHideAssistsPanel(p1: false);
		m_formationUICtrlBase.AssistDetailUICtrl.ShowOrHideAssistDetailPanel(p1: false);
	}

	protected StaticActor GetStaticActorFollowId(int p1, string p2 = null)
	{
		if (string.IsNullOrEmpty(p2))
		{
			p2 = m_playerContext.GamePlayer._0024qkD();
		}
		foreach (FormationStaticActor canFormationActor in m_canFormationActors)
		{
			if (canFormationActor.CharacterId == p1 && canFormationActor.m_userId == p2)
			{
				if (!m_isSupportYongBing || m_characterSourceFromType == StaticActorSourceFromType.Character)
				{
					return canFormationActor.m_staticActor;
				}
				if (canFormationActor.m_staticActor != null && canFormationActor.m_staticActor._0024qMD() == m_characterSourceFromType)
				{
					return canFormationActor.m_staticActor;
				}
			}
		}
		return null;
	}

	protected FormationStaticActor GetFormationStaticActorFollowId(int p1, string p2, bool p3 = true)
	{
		foreach (FormationStaticActor canFormationActor in m_canFormationActors)
		{
			if (canFormationActor.CharacterId != p1 || !(canFormationActor.m_userId == p2))
			{
				continue;
			}
			if (!m_isSupportYongBing || m_characterSourceFromType == StaticActorSourceFromType.Character || !p3)
			{
				if (BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview || (canFormationActor.m_staticActor._0024qMD() != StaticActorSourceFromType.PeakArenaPublicBox && canFormationActor.m_staticActor._0024qMD() != StaticActorSourceFromType.Mercenary))
				{
					return canFormationActor;
				}
			}
			else if (canFormationActor.m_staticActor._0024qMD() == m_characterSourceFromType)
			{
				return canFormationActor;
			}
		}
		return null;
	}

	protected FormationStaticActor GetYongBingFormationStaticActorFollowId(int p1, string p2)
	{
		foreach (FormationStaticActor canFormationActor in m_canFormationActors)
		{
			if (canFormationActor.CharacterId == p1 && canFormationActor.m_userId == p2 && (canFormationActor.m_staticActor._0024qMD() == StaticActorSourceFromType.PeakArenaPublicBox || canFormationActor.m_staticActor._0024qMD() == StaticActorSourceFromType.Mercenary))
			{
				return canFormationActor;
			}
		}
		return null;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		bool flag = FuncOpenCheck(p1: true);
		m_enablePreBattleQuickChange = flag && PreBattleQuickChangeCheck();
	}

	private void InitAssembleLayers()
	{
		m_characterSelectSkillUILayer = m_layerArray[2] as UISceneLayer;
		UIUtility.SetLayerProperty(m_characterSelectSkillUILayer, 100);
		m_charSelectSoulStoneUILayer = m_layerArray[3] as UISceneLayer;
		UIUtility.SetLayerProperty(m_charSelectSoulStoneUILayer, 100);
		m_charSelectAccessoriesUILayer = m_layerArray[4] as UISceneLayer;
		UIUtility.SetLayerProperty(m_charSelectAccessoriesUILayer, 100);
	}

	private void InitAssembleControllers()
	{
		if (m_characterSelectSkillUICtrl != null)
		{
			m_characterSelectSkillUICtrl.EventOnClose += CharacterSelectSkill_OnReturn;
			m_characterSelectSkillUICtrl.EventOnHeroSkillsSelect += EventOnCharacterSelectSkill_OnSkillSelect;
		}
		if (m_selectSoulStonePackUICtrl != null)
		{
			m_selectSoulStonePackUICtrl.EventOnPanelClose += OnSelectSoulStonePackPanelClose;
			m_selectSoulStonePackUICtrl.EventOnSelectSoulStonePackConfirm += OnSelectSoulStonePackConfirm;
		}
		if (m_selectAccessoriesUICtrl != null)
		{
			m_selectAccessoriesUICtrl.EventOnPanelClose += OnSelectAccessoriesPanelClose;
			m_selectAccessoriesUICtrl.EventOnSelectAccessoryConfirm += OnSelectAccessoryConfirm;
			m_selectAccessoriesUICtrl.EventOnApplyPlan += OnApplyJewelryPlan;
		}
	}

	private void ClearAssemblePanelsEvents()
	{
		if (m_characterSelectSkillUICtrl != null)
		{
			m_characterSelectSkillUICtrl.EventOnClose -= CharacterSelectSkill_OnReturn;
			m_characterSelectSkillUICtrl.EventOnHeroSkillsSelect -= EventOnCharacterSelectSkill_OnSkillSelect;
		}
		if (m_selectSoulStonePackUICtrl != null)
		{
			m_selectSoulStonePackUICtrl.EventOnPanelClose -= OnSelectSoulStonePackPanelClose;
			m_selectSoulStonePackUICtrl.EventOnSelectSoulStonePackConfirm -= OnSelectSoulStonePackConfirm;
		}
		if (m_selectAccessoriesUICtrl != null)
		{
			m_selectAccessoriesUICtrl.EventOnPanelClose -= OnSelectAccessoriesPanelClose;
			m_selectAccessoriesUICtrl.EventOnSelectAccessoryConfirm -= OnSelectAccessoryConfirm;
			m_selectAccessoriesUICtrl.EventOnApplyPlan -= OnApplyJewelryPlan;
		}
	}

	private bool FuncOpenCheck(bool p1)
	{
		if (!UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_PreBattleQuickChange, p1))
		{
			return true;
		}
		Debug.Log("CheckFunctionGMTClose 'ClientFuncEntry_PreBattleQuickChange' is close");
		return false;
	}

	private bool PreBattleQuickChangeCheck()
	{
		Debug.Log($"PreBattleQuickChangeCheck BattleStaticVar.battleType={BattleStaticVar.battleType}");
		if (BattleStaticVar.isOnlineBattle)
		{
			return false;
		}
		if (BattleStaticVar.battleType == BattleType.BattleType_ArenaAttack || BattleStaticVar.battleType == BattleType.BattleType_ArenaBattle || BattleStaticVar.battleType == BattleType.BattleType_FastMatchingArena || BattleStaticVar.battleType == BattleType.BattleType_PeakArena || BattleStaticVar.battleType == BattleType.BattleType_PeakArenaPlus || BattleStaticVar.battleType == BattleType.BattleType_PeakArenaOldWorld)
		{
			return false;
		}
		if (BattleStaticVar.battleType == BattleType.BattleType_GuildBattlePveHero || BattleStaticVar.battleType == BattleType.BattleType_GuildBattleAttack || BattleStaticVar.battleType == BattleType.BattleType_GuildBattlePveMonster)
		{
			return false;
		}
		if (BattleStaticVar.battleType == BattleType.BattleType_SelfBuildSect || BattleStaticVar.battleType == BattleType.BattleType_SelfBuildSect_DefenceTest)
		{
			return false;
		}
		return true;
	}

	protected virtual void ChangeSkillButtonClick(UIControllerBase p1)
	{
		if (!m_playerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_ChangeSkillInUI, out var _))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ChangeSkillInUI);
		}
		else
		{
			if (m_selectCharacterId == -1)
			{
				return;
			}
			StaticActor staticActorFollowId = GetStaticActorFollowId(m_selectCharacterId);
			if (staticActorFollowId != null)
			{
				if (m_characterSelectSkillUILayer.State != SceneLayerBase.LayerState.InStack)
				{
					SceneManager.Instance.PushLayer(m_characterSelectSkillUILayer);
				}
				CharacterShowInfo p3 = new CharacterShowInfo(staticActorFollowId);
				m_characterSelectSkillUICtrl.UpdateCharacterView(p3);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CannotChangeActorSkillTip);
			}
		}
	}

	protected virtual void OnChangeSoulStoneBtnClick()
	{
		if (!m_playerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_WeaponInlaySoul, out var _))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_WeaponInlaySoul);
		}
		else
		{
			if (m_selectCharacterId == -1)
			{
				return;
			}
			StaticActor staticActorFollowId = GetStaticActorFollowId(m_selectCharacterId);
			if (staticActorFollowId != null)
			{
				if (m_charSelectSoulStoneUILayer.State != SceneLayerBase.LayerState.InStack)
				{
					SceneManager.Instance.PushLayer(m_charSelectSoulStoneUILayer);
				}
				SoulItemInfo[] array = staticActorFollowId._0024njC();
				List<SoulPlanInfo> p2 = m_playerContext.GamePlayer._0024tbe();
				p2 = RemoveEmptyPacks(p2);
				SoulStonePackViewInfo[] array2 = new SoulStonePackViewInfo[p2.Count];
				for (int i = 0; i < p2.Count; i++)
				{
					SoulPlanInfo soulPlanInfo = p2.get_Item(i);
					SoulItemInfo[] soulStoneInfos = GetSoulStoneInfos(soulPlanInfo.m_soulInstanceIds);
					int[] soulStonePackHostCharIds = GetSoulStonePackHostCharIds(soulPlanInfo.m_soulInstanceIds);
					bool p3 = IsSoulStonePackInFormation(soulPlanInfo);
					bool p4 = IsSoulStonePackInUse(array, soulPlanInfo);
					array2[i] = new SoulStonePackViewInfo(soulPlanInfo.m_name, soulPlanInfo.m_instanceId, soulStoneInfos, soulStonePackHostCharIds, p3, p4);
				}
				m_selectSoulStonePackUICtrl.UpdateSelectSoulStonePackPanel(m_selectCharacterId, array, array2);
			}
		}
	}

	protected virtual void OnChangeGodDemonSlotChar(int p1, int p2, int p3, int p4)
	{
	}

	protected virtual void OnChangeGodDemonSlotCharClose()
	{
	}

	private List<SoulPlanInfo> RemoveEmptyPacks(List<SoulPlanInfo> p1)
	{
		List<SoulPlanInfo> list = new List<SoulPlanInfo>();
		for (int i = 0; i < p1.Count; i++)
		{
			SoulPlanInfo soulPlanInfo = p1.get_Item(i);
			bool flag = true;
			for (int j = 0; j < soulPlanInfo.m_soulInstanceIds.Length; j++)
			{
				if (soulPlanInfo.m_soulInstanceIds[j] != 0L)
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				list.Add(soulPlanInfo);
			}
		}
		return list;
	}

	protected SoulItemInfo[] GetSoulStoneInfos(long[] p1)
	{
		SoulItemInfo[] array = new SoulItemInfo[3];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = m_playerContext.GamePlayer._0024LiD<SoulItemInfo>(p1[i]);
		}
		return array;
	}

	protected int[] GetSoulStonePackHostCharIds(long[] p1)
	{
		int[] array = new int[3];
		EquipSeparatorType equipSeparatorType = BattleHelper._0024EVb();
		for (int i = 0; i < p1.Length; i++)
		{
			long num = p1[i];
			if (equipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
			{
				if (!m_playerContext.GamePlayer._0024ZID(num))
				{
					array[i] = 0;
					continue;
				}
				int num2 = m_playerContext.GamePlayer._0024ajD(num);
				array[i] = num2;
			}
			else
			{
				array[i] = m_playerContext.GamePlayer._0024OWd(equipSeparatorType, num);
			}
		}
		return array;
	}

	protected abstract bool IsSoulStonePackInFormation(SoulPlanInfo p1);

	protected bool IsSoulStonePackInUse(SoulItemInfo[] p1, SoulPlanInfo p2)
	{
		int num = p1.Count((SoulItemInfo soulItemInfo) => soulItemInfo != null && soulItemInfo.InstanceId != 0);
		int num2 = Array.FindAll(p2.m_soulInstanceIds, (long num4) => num4 != 0).Length;
		if (num != num2)
		{
			return false;
		}
		for (int num3 = 0; num3 < 3; num3++)
		{
			if (p1[num3] != null && p1[num3].InstanceId != 0L && !p2.m_soulInstanceIds.Contains(p1[num3].InstanceId))
			{
				return false;
			}
		}
		return true;
	}

	protected virtual void OnChangeAccessoriesBtnClick()
	{
		if (!m_playerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_EquipEnhantment, out var _))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_EquipEnhantment);
		}
		else
		{
			if (m_selectCharacterId == -1)
			{
				return;
			}
			StaticActor staticActorFollowId = GetStaticActorFollowId(m_selectCharacterId);
			if (staticActorFollowId != null)
			{
				if (m_charSelectAccessoriesUILayer.State != SceneLayerBase.LayerState.InStack)
				{
					SceneManager.Instance.PushLayer(m_charSelectAccessoriesUILayer);
				}
				int length = Enum.GetValues(typeof(CharacterEquipType)).Length;
				InstanceBagItem[] array = new InstanceBagItem[length];
				for (int i = 0; i < length; i++)
				{
					array[i] = staticActorFollowId._0024GMd((CharacterEquipType)i);
				}
				List<int> formationCharIdList = GetFormationCharIdList();
				List<BagItem> p2 = m_playerContext.GamePlayer._0024miD<BagItem>(ItemType.ItemType_EnchantmentScroll).ToList();
				CareerType p3 = staticActorFollowId._0024ZgC();
				m_selectAccessoriesUICtrl.ShowSelectAccessoriesPanel(m_selectCharacterId, p3, array, p2, formationCharIdList);
			}
		}
	}

	protected abstract List<int> GetFormationCharIdList();

	protected void CharacterSelectSkill_OnReturn()
	{
		if (m_characterSelectSkillUILayer.State == SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PopLayer(m_characterSelectSkillUILayer);
		}
	}

	protected void OnSelectSoulStonePackPanelClose()
	{
		if (m_charSelectSoulStoneUILayer.State == SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PopLayer(m_charSelectSoulStoneUILayer);
		}
	}

	protected void OnSelectAccessoriesPanelClose()
	{
		m_selectAccessoriesUICtrl.HidePanel();
		if (m_charSelectAccessoriesUILayer.State == SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PopLayer(m_charSelectAccessoriesUILayer);
		}
	}

	protected abstract void EventOnCharacterSelectSkill_OnSkillSelect(int p1, int p2, bool p3, bool p4, string p5);

	protected abstract void OnSelectSoulStonePackConfirm(int p1, int p2);

	protected abstract void OnSelectAccessoryConfirm(int p1, CharacterEquipType p2, long p3);

	protected abstract void OnApplyJewelryPlan(int p1, JewelryPlanInfo p2);
}
