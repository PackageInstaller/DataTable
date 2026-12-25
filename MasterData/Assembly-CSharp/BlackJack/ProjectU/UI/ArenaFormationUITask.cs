using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ArenaFormationUITask(string p1) : FormationUITaskBase(p1)
{
	protected int m_arenaBattleSceneId = 1;

	protected Action m_loadArenaFormationUIEnd;

	private readonly List<int> m_sceneActorActionOrders = new List<int>();

	private readonly Dictionary<int, Grid2D> m_arenaFormationActors = new Dictionary<int, Grid2D>();

	private readonly Dictionary<Grid2D, ActorBase> m_arenaFormationSceneActors = new Dictionary<Grid2D, ActorBase>();

	private readonly List<CharAssistUint> m_tempAssistActors = new List<CharAssistUint>();

	private readonly Dictionary<int, int> m_historyFormationCharacters = new Dictionary<int, int>();

	private readonly int m_maxPoolSize = 10;

	protected ArenaDefendActorOrderUIController m_arenaDefendRuleUIController;

	protected const string ArenaBattleSceneIdString = "ArenaBattleSceneIdString";

	protected const string ArenaFormationUILoadEndString = "ArenaFormationUILoadEndString";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[6]
	{
		new LayerDesc
		{
			m_layerName = "ArenaFormationUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/ArenaFormationUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "ArenaFormationActorInfoUI",
			m_layerResPath = ConstDefine.m_formationActorInfoUIResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "ArenaCharacterSkillSelect",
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
		},
		new LayerDesc
		{
			m_layerName = "ArenaDefendRule",
			m_layerResPath = ConstDefine.m_arenaDefendResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[6]
	{
		new UIControllerDesc
		{
			m_ctrlName = "ArenaFormationUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArenaFormationUIController"),
			m_attachLayerName = "ArenaFormationUI"
		},
		new UIControllerDesc
		{
			m_ctrlName = "FormationActorInfoUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FormationActorInfoUIController"),
			m_attachLayerName = "ArenaFormationActorInfoUI"
		},
		new UIControllerDesc
		{
			m_ctrlName = "CharacterSelectSkillUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterSelectSkillUIController"),
			m_attachLayerName = "ArenaCharacterSkillSelect"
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
		},
		new UIControllerDesc
		{
			m_ctrlName = "ArenaDefendActorOrderUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArenaDefendActorOrderUIController"),
			m_attachLayerName = "ArenaDefendRule"
		}
	};

	private ArenaPlayerInfo ArenaPlayerInfo => m_playerContext.GamePlayer._0024lHD();

	private ArenaFormationUIController ArenaFormationUICtrl => m_formationUICtrlBase as ArenaFormationUIController;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ArenaFormationUITask StartUITask(int p1 = 0, UIIntent p2 = null, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(ArenaFormationUITask).Name);
		uIIntentReturnable.SetParam("ArenaBattleSceneIdString", p1);
		uIIntentReturnable.SetParam("ArenaFormationUILoadEndString", p3);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as ArenaFormationUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_arenaBattleSceneId = uIIntentCustom.GetStructParam<int>("ArenaBattleSceneIdString");
			m_loadArenaFormationUIEnd = uIIntentCustom.GetClassParam<Action>("ArenaFormationUILoadEndString");
			ConfigDataArenaBattleInfo configDataArenaBattleInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(m_arenaBattleSceneId);
			m_battleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataArenaBattleInfo.BattleSceneId);
		}
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.DefendFormation);
		}
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.DefendFormation);
		}
		return base.OnResume(p1, p2);
	}

	protected override void OnPause()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.DefendFormation);
		}
		base.OnPause();
	}

	protected override void OnStop()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.DefendFormation);
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_arenaDefendRuleUIController = m_uiCtrlArray[5] as ArenaDefendActorOrderUIController;
		ArenaFormationUICtrl.SetButtonClickListener("m_saveButton", FormationSaveButtonClick);
		ArenaFormationUICtrl.SetButtonClickListener("m_battleTypeButton", BattleTypeButtonClick);
		ArenaFormationUICtrl.SetButtonClickListener("m_backButton", ReturnButtonClick);
		m_arenaDefendRuleUIController.SetButtonClickListener("m_actionOrderConfirmButton", OnActorOrderConfirmButtonClick);
		ArenaFormationUICtrl.AssistUICtrl.SetButtonClickListener("m_targetButton", OnAssistItemButtonClick);
		ArenaFormationUICtrl.AssistUICtrl.EventOnBattleAssistSelect += EventOnBattleAssistSelect;
		ArenaFormationUICtrl.AssistDetailUICtrl.EventOnBattleAssistReplace += EventOnBattleAssistReplace;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		if (m_layerArray.Length > 5)
		{
			UIUtility.SetLayerProperty(m_layerArray[5], 100);
			SceneManager.Instance.PushLayer(m_layerArray[5]);
		}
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
		m_enablePreBattleQuickChange = false;
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override void StartLoadDynamicRes()
	{
		base.StartLoadDynamicRes();
		InitSceneActorInfo();
		foreach (KeyValuePair<int, Grid2D> arenaFormationActor in m_arenaFormationActors)
		{
			int key = arenaFormationActor.Key;
			int weaponGrade = m_playerContext.GetWeaponGrade(arenaFormationActor.Key);
			int num = m_playerContext.GetSkinId(arenaFormationActor.Key);
			if (num == 0)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(key);
				if (configDataCharacterInfo != null)
				{
					num = configDataCharacterInfo.CharacterShowId;
				}
			}
			Singleton<LoaderManager>.Instance.AddLoader(new LoaderCharacterBase(key, weaponGrade, num));
		}
		m_loadingDynamicResCorutineCount++;
		Singleton<LoaderManager>.Instance.StartLoad(() =>
		{
			m_loadingDynamicResCorutineCount--;
			OnLoadDynamicResCompleted();
		}, p2: true);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		ArenaFormationUICtrl.AssistUICtrl.EventOnBattleAssistSelect -= EventOnBattleAssistSelect;
		ArenaFormationUICtrl.AssistDetailUICtrl.EventOnBattleAssistReplace -= EventOnBattleAssistReplace;
	}

	protected override void UpdateView()
	{
		base.UpdateView();
		if (ArenaPlayerInfo != null && ArenaPlayerInfo.BattleMap2Defensive.ContainsKey(m_arenaBattleSceneId))
		{
			m_currentSelectAssist = ArenaPlayerInfo.BattleMap2Defensive.get_Item(m_arenaBattleSceneId).BattleAssistId;
		}
		InitFormationActorList(0);
		UpdateInfo();
		AudioPlayUtility.PlayBackGroundMusic(m_battleSceneInfo.FormationBGM);
		ArenaFormationUICtrl.UpdateFormationWinCondition(ConfigDataUtils._0024Shb(m_battleSceneInfo.AttackWinDescStrKey));
		ArenaFormationUICtrl.UpdateBattleAssistInfo(m_battleSceneInfo.AttackBatteAssistId);
		ShowOrHideSetupEfx(p1: true);
		foreach (KeyValuePair<int, Grid2D> arenaFormationActor in m_arenaFormationActors)
		{
			CreateAndAddActor(arenaFormationActor.Value, arenaFormationActor.Key);
		}
		PostDelayTicksExecuteAction(EventOnFireLoadUIEndEvent, 1uL);
	}

	protected override void ChangeSkillButtonClick(UIControllerBase p1)
	{
		if (IsDraging)
		{
			return;
		}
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
				CharacterShowInfo p3 = new CharacterShowInfo(staticActorFollowId, p2: true);
				m_characterSelectSkillUICtrl.UpdateCharacterView(p3, CharacterSelectChgType.ByYourSelf);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CannotChangeActorSkillTip);
			}
		}
	}

	protected override void OnChangeSoulStoneBtnClick()
	{
		if (!IsDraging)
		{
			base.OnChangeSoulStoneBtnClick();
		}
	}

	protected override void OnChangeAccessoriesBtnClick()
	{
		if (!IsDraging)
		{
			base.OnChangeAccessoriesBtnClick();
		}
	}

	private void EventOnFireLoadUIEndEvent()
	{
		if (m_loadArenaFormationUIEnd != null)
		{
			m_loadArenaFormationUIEnd();
			m_loadArenaFormationUIEnd = null;
		}
	}

	protected override void OnFilterButtonClick(UIControllerBase p1)
	{
		if (!IsDraging)
		{
			CloseAssistRelatePanel();
			base.OnFilterButtonClick(p1);
		}
	}

	protected override void EventOnCharacterSelectSkill_OnSkillSelect(int p1, int p2, bool p3, bool p4, string p5)
	{
		if (IsDraging)
		{
			return;
		}
		if (m_selectCharacterId != p1)
		{
			CharacterSelectSkill_OnReturn();
			return;
		}
		StaticActor staticActorFollowId = GetStaticActorFollowId(m_selectCharacterId);
		if (p3)
		{
			if (p4)
			{
				staticActorFollowId._0024GiC(p2);
			}
			else
			{
				staticActorFollowId._0024HiC(p2);
			}
		}
		else if (p4)
		{
			staticActorFollowId._0024kiC(p2);
		}
		else
		{
			staticActorFollowId._0024liC(p2);
		}
		ChangeSkillButtonClick(null);
		m_actorInfoCtrl.ShowAndUpdateInfo(staticActorFollowId, null, m_enablePreBattleQuickChange);
		ArenaFormationUICtrl.UpdateFormationActorTotalPower(GetCurrentTotalBattlePower());
	}

	protected override bool IsSoulStonePackInFormation(SoulPlanInfo p1)
	{
		long[] soulInstanceIds = p1.m_soulInstanceIds;
		foreach (long p2 in soulInstanceIds)
		{
			if (m_playerContext.GamePlayer._0024ZID(p2))
			{
				int key = m_playerContext.GamePlayer._0024ajD(p2);
				if (m_arenaFormationActors.ContainsKey(key))
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void OnSelectSoulStonePackConfirm(int p1, int p2)
	{
		if (!IsDraging)
		{
			if (m_selectCharacterId != p1)
			{
				OnSelectSoulStonePackPanelClose();
				return;
			}
			StaticActor staticActorFollowId = GetStaticActorFollowId(m_selectCharacterId);
			m_playerContext.GamePlayer._0024udD(p2, staticActorFollowId._0024IJC());
			OnChangeSoulStoneBtnClick();
			m_actorInfoCtrl.ShowAndUpdateInfo(staticActorFollowId, null, m_enablePreBattleQuickChange);
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_SuccessfulReplacement));
			ArenaFormationUICtrl.UpdateFormationActorTotalPower(GetCurrentTotalBattlePower());
		}
	}

	protected override List<int> GetFormationCharIdList()
	{
		return m_arenaFormationActors.Keys.ToList();
	}

	protected override void OnSelectAccessoryConfirm(int p1, CharacterEquipType p2, long p3)
	{
		if (!IsDraging)
		{
			if (m_selectCharacterId != p1)
			{
				OnSelectAccessoriesPanelClose();
				return;
			}
			InstanceBagItem p4 = m_playerContext.GamePlayer._0024LiD<InstanceBagItem>(p3);
			StaticActor staticActorFollowId = GetStaticActorFollowId(m_selectCharacterId);
			staticActorFollowId._0024fMd(p4);
			m_actorInfoCtrl.ShowAndUpdateInfo(staticActorFollowId, null, m_enablePreBattleQuickChange);
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_SuccessfulReplacement));
			OnChangeAccessoriesBtnClick();
			ArenaFormationUICtrl.UpdateFormationActorTotalPower(GetCurrentTotalBattlePower());
		}
	}

	protected override void OnApplyJewelryPlan(int p1, JewelryPlanInfo p2)
	{
		if (!IsDraging)
		{
			if (m_selectCharacterId == p1)
			{
				CloseAssistRelatePanel();
				OnChangeAccessoriesBtnClick();
				StaticActor staticActorFollowId = GetStaticActorFollowId(m_selectCharacterId);
				m_actorInfoCtrl.ShowAndUpdateInfo(staticActorFollowId, null, m_enablePreBattleQuickChange);
			}
			else
			{
				OnSelectAccessoriesPanelClose();
			}
			ArenaFormationUICtrl.UpdateFormationActorTotalPower(GetCurrentTotalBattlePower());
		}
	}

	private void EventOnBattleAssistSelect(int p1)
	{
		if (!IsDraging)
		{
			ArenaFormationUICtrl.AssistDetailUICtrl.UpdateInfo(p1, p1 != m_currentSelectAssist, m_sceneActorActionOrders);
		}
	}

	private void EventOnBattleAssistReplace(int p1)
	{
		if (IsDraging)
		{
			return;
		}
		m_currentSelectAssist = p1;
		ArenaFormationUICtrl.AssistDetailUICtrl.ShowOrHideAssistDetailPanel(p1: false);
		m_tempAssistActors.Clear();
		foreach (int sceneActorActionOrder in m_sceneActorActionOrders)
		{
			m_tempAssistActors.Add(new CharAssistUint
			{
				m_charId = sceneActorActionOrder
			});
		}
		bool p2 = BattleAssistHelper._0024dEb(p1, m_tempAssistActors, out var _);
		ArenaFormationUICtrl.AssistUICtrl.UpdateInfo(m_battleAssistList, p1, p2, m_arenaFormationActors.Keys.ToList());
	}

	private void OnAssistItemButtonClick(UIControllerBase p1)
	{
		if (!IsDraging)
		{
			HideActorInfoUI();
			ArenaFormationUICtrl.AssistUICtrl.ShowOrHideAssistsPanel();
		}
	}

	private void OnActorOrderConfirmButtonClick(UIControllerBase p1)
	{
		if (IsDraging)
		{
			return;
		}
		m_sceneActorActionOrders.Clear();
		foreach (int actorActionOrder in m_arenaDefendRuleUIController.ActorActionOrders)
		{
			if (actorActionOrder != 0)
			{
				m_sceneActorActionOrders.Add(actorActionOrder);
			}
		}
		m_arenaDefendRuleUIController.ShowOrHideMainPanel(p1: false);
	}

	private void BattleTypeButtonClick(UIControllerBase p1)
	{
		if (!IsDraging)
		{
			m_arenaDefendRuleUIController.UpdateInfo(m_arenaBattleSceneId, m_sceneActorActionOrders);
		}
	}

	private void FormationSaveButtonClick(UIControllerBase p1)
	{
		if (IsDraging || !ArenaHelper._0024Neb())
		{
			return;
		}
		if (m_sceneActorActionOrders.Count < m_enemyTeamFormationActorCountMin)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_ArenaDefendFormationActorNumLessMin));
			return;
		}
		List<ArenaPlayerCharActionInfo> list = new List<ArenaPlayerCharActionInfo>();
		for (int i = 0; i < m_sceneActorActionOrders.Count; i++)
		{
			int num = m_sceneActorActionOrders.get_Item(i);
			if (m_arenaFormationActors.ContainsKey(num))
			{
				StaticActor staticActorFollowId = GetStaticActorFollowId(num);
				list.Add(new ArenaPlayerCharActionInfo
				{
					CharId = num,
					ActionPositionIndex = GetFormationGridIndex(m_arenaFormationActors.get_Item(num)),
					ActionValue = m_sceneActorActionOrders.Count - i,
					SelectActiveSkills = staticActorFollowId._0024giC().ToList(),
					SelectPassiveSkills = staticActorFollowId._0024JiC().ToList()
				});
			}
		}
		ArenaSetDefensiveTeamReq(() =>
		{
			if (m_playerContext.GamePlayer._0024lHD().CurDefensiveBattleMapId != m_arenaBattleSceneId)
			{
				SelectDefendBattleMapReqNetTask selectDefendBattleMapReqNetTask = new SelectDefendBattleMapReqNetTask(m_arenaBattleSceneId);
				selectDefendBattleMapReqNetTask.EventOnStop += (Task task) =>
				{
					if (!(task is SelectDefendBattleMapReqNetTask selectDefendBattleMapReqNetTask2))
					{
						Debug.LogError("SelectDefendBattleMapReqNetTask == null");
					}
					else if (selectDefendBattleMapReqNetTask2.IsNetworkError)
					{
						Debug.LogError("SelectDefendBattleMapReqNetTask.IsNetworkError");
					}
					else
					{
						ReturnButtonClick(null);
					}
				};
				selectDefendBattleMapReqNetTask.Start();
			}
			else
			{
				ReturnButtonClick(null);
			}
		}, list);
	}

	private void ReturnButtonClick(UIControllerBase p1)
	{
		if (!IsDraging)
		{
			LoadingUITask.StartLoadingUITask(LoadingType.Normal, Return2World);
		}
	}

	private void Return2World()
	{
		UIManager.Instance.StopUITaskByGroup(5);
		Singleton<BattleSceneManager>.Instance.Stop();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("ArenaPanelType", ArenaPanelType.None);
		Singleton<HappeningManager>.Instance.RecordBattleEndStep(BattleType.BattleType_ArenaAttack, dictionary, p3: false);
		CommonUITask.Instance.EnterWorldMap();
	}

	protected override void OnHeroItemClick(int p1, string p2)
	{
		base.OnHeroItemClick(p1, p2);
		CloseAssistRelatePanel();
	}

	protected override void OnHeroItemDragBegin(int p1, string p2)
	{
		if (!IsDraging)
		{
			CloseAssistRelatePanel();
			base.OnHeroItemDragBegin(p1, p2);
			m_selectCharacterId = p1;
		}
	}

	protected override void OnHeroItemDragEnd(Vector2 p1)
	{
		base.OnHeroItemDragEnd(p1);
		if (m_selectCharacterId == -1)
		{
			return;
		}
		if (MonoSingleton<BattleSceneCameraManager>.Instance.GetPositionByScreenPosition(p1, out var p2) && CheckIsFormationGrid(p2, out var p3))
		{
			if (m_arenaFormationSceneActors.ContainsKey(p3))
			{
				RemoveActor(p3);
				AddActor(p3, m_selectCharacterId);
			}
			else if (IsOutOfFormationActorCount())
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_FormationActorNumEnough));
			}
			else
			{
				AddActor(p3, m_selectCharacterId);
			}
		}
		m_selectCharacterId = -1;
	}

	protected override void EventOnFingerClick(Vector2 p1)
	{
		if (!MonoSingleton<BattleSceneCameraManager>.Instance.GetGrid2DByScreenPosition(p1, out var p2))
		{
			HideActorInfoUI();
			m_selectCharacterId = -1;
			CloseAssistRelatePanel();
			Singleton<BattleSceneGridManager>.Instance.ShowOrHideClickGrid(p1: false);
			return;
		}
		if (m_arenaFormationSceneActors.TryGetValue(p2, out var value))
		{
			m_selectCharacterId = value.CharacterId;
			StaticActor staticActorFollowId = GetStaticActorFollowId(m_selectCharacterId);
			m_actorInfoCtrl.ShowAndUpdateInfo(staticActorFollowId, Input.mousePosition, m_enablePreBattleQuickChange);
		}
		else
		{
			HideActorInfoUI();
			m_selectCharacterId = -1;
		}
		CheckClickFacility(p2);
		Singleton<BattleSceneGridManager>.Instance.ShowOrHideClickGrid(p1: true, p2);
		CloseAssistRelatePanel();
		base.EventOnFingerClick(p1);
	}

	protected override void EventOnFingerDragBegin(Vector2 p1)
	{
		if (!IsDraging)
		{
			m_selectCharacterId = -1;
			if (MonoSingleton<BattleSceneCameraManager>.Instance.GetGrid2DByScreenPosition(p1, out var p2) && m_arenaFormationSceneActors.ContainsKey(p2))
			{
				m_sourceLocation = p2;
				m_selectCharacterId = m_arenaFormationSceneActors.get_Item(p2).CharacterId;
				IsDraging = true;
				ArenaFormationUICtrl.SetDragImagePos(p1);
				ArenaFormationUICtrl.UpdateDragImageInfo(GetStaticActorFollowId(m_selectCharacterId), m_playerContext.GamePlayer._0024qkD());
				ShowOrHideSceneActor(p1: false, p2);
			}
			CloseAssistRelatePanel();
			base.EventOnFingerDragBegin(p1);
		}
	}

	protected override void EventOnFingerDragEnd(Vector2 p1)
	{
		base.EventOnFingerDragEnd(p1);
		if (!IsDraging)
		{
			return;
		}
		MonoSingleton<BattleSceneCameraManager>.Instance.GetPositionByScreenPosition(p1, out var p2);
		if (CheckIsFormationGrid(p2, out var p3))
		{
			if (Grid2D._0024HFb(m_sourceLocation, p3))
			{
				if (m_arenaFormationSceneActors.ContainsKey(p3))
				{
					ChangeActorPose(m_sourceLocation, p3);
				}
				else
				{
					MoveActor(m_sourceLocation, p3);
				}
			}
			ShowOrHideSceneActor(p1: true, p3);
		}
		else
		{
			RemoveActor(m_sourceLocation);
		}
		UpdateInfo();
		IsDraging = false;
		m_selectCharacterId = -1;
	}

	protected override void InitFormationActorList(int p1)
	{
		Dictionary<int, ArenaPlayerCharActionInfo> charActionInfos = new Dictionary<int, ArenaPlayerCharActionInfo>();
		ArenaPlayerInfo.BattleMap2Defensive.get_Item(m_arenaBattleSceneId).CharActionInfos.ForEach((ArenaPlayerCharActionInfo arenaPlayerCharActionInfo2) =>
		{
			charActionInfos.set_Item(arenaPlayerCharActionInfo2.CharId, arenaPlayerCharActionInfo2);
		});
		Singleton<ClassPoolManager>.Instance.ReleaseCollection(m_canFormationActors, p2: true);
		m_canFormationActors.Clear();
		int p2 = m_playerContext.GamePlayer._0024jld(m_battleSceneInfo);
		IEnumerable<IStaticActor> enumerable = m_playerContext.GamePlayer._0024GND(p1, p2)._0024QQd();
		string userId = m_playerContext.GamePlayer._0024qkD();
		foreach (IStaticActor item in enumerable)
		{
			FormationStaticActor formationStaticActor = Singleton<ClassPoolManager>.Instance.Fetch<FormationStaticActor>();
			StaticActor staticActor = (StaticActor)item._0024rMD();
			if (charActionInfos.ContainsKey(item._0024IJC()))
			{
				ArenaPlayerCharActionInfo arenaPlayerCharActionInfo = charActionInfos.get_Item(item._0024IJC());
				staticActor._0024Rnd();
				staticActor._0024hiC(arenaPlayerCharActionInfo.SelectActiveSkills);
				staticActor._0024KiC(arenaPlayerCharActionInfo.SelectPassiveSkills);
			}
			formationStaticActor.m_staticActor = staticActor;
			formationStaticActor.m_userId = userId;
			m_canFormationActors.Add(formationStaticActor);
		}
		m_canFormationActors.Sort((FormationStaticActor formationStaticActor2, FormationStaticActor formationStaticActor3) =>
		{
			if (formationStaticActor2.BattlePower > formationStaticActor3.BattlePower)
			{
				return -1;
			}
			return (formationStaticActor2.BattlePower < formationStaticActor3.BattlePower) ? 1 : 0;
		});
	}

	protected override void ShowOrHideSetupEfx(bool p1)
	{
		GridEffectType p2 = GridEffectType.MineSetup | GridEffectType.EnemySetup;
		Singleton<BattleSceneGridManager>.Instance.RemoveAllGridSomeEfx(p2);
		if (p1)
		{
			foreach (ConfActorPose setupGrid in m_setupGrids)
			{
				Grid2D p3 = new Grid2D(setupGrid.X, setupGrid.Y);
				Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(p3, GridEffectType.MineSetup);
			}
			foreach (ConfActorPose enemySetupGrid in m_enemySetupGrids)
			{
				Grid2D p4 = new Grid2D(enemySetupGrid.X, enemySetupGrid.Y);
				Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(p4, GridEffectType.EnemySetup);
			}
		}
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
	}

	protected override void InitFormationGridInfos()
	{
		if (m_battleSceneInfo != null)
		{
			m_setupGrids = m_battleSceneInfo.DefendTeamFormationGrids;
			m_formationActorCountMax = m_battleSceneInfo.DefendTeamFormationMax;
			m_formationActorCountMin = m_battleSceneInfo.DefendTeamFormationMin;
			m_enemySetupGrids = m_battleSceneInfo.AttackTeamFormationGrids;
			m_enemyTeamFormationActorCountMax = m_battleSceneInfo.AttackTeamFormationMax;
			m_enemyTeamFormationActorCountMin = m_battleSceneInfo.AttackTeamFormationMin;
		}
	}

	protected void UpdateInfo()
	{
		ArenaFormationUICtrl.UpdateFormationActorTotalPower(GetCurrentTotalBattlePower());
		ArenaFormationUICtrl.UpdateFormationActorCount(m_arenaFormationActors.Count, m_enemyTeamFormationActorCountMax);
		m_formationStaticActors.Clear();
		foreach (FormationStaticActor canFormationActor in m_canFormationActors)
		{
			if (m_sceneActorActionOrders.Contains(canFormationActor.CharacterId))
			{
				m_formationStaticActors.Add(canFormationActor);
			}
		}
		ArenaFormationUICtrl.UpdateContentInfo(m_canFormationActors, m_formationStaticActors);
		UpdateAssistInfo();
	}

	protected void InitSceneActorInfo()
	{
		InitFormationGridInfos();
		if (ArenaPlayerInfo == null)
		{
			return;
		}
		List<ArenaPlayerCharActionInfo> charActionInfos = ArenaPlayerInfo.BattleMap2Defensive.get_Item(m_arenaBattleSceneId).CharActionInfos;
		charActionInfos.Sort((ArenaPlayerCharActionInfo p1, ArenaPlayerCharActionInfo p2) =>
		{
			if (p1.ActionValue > p2.ActionValue)
			{
				return -1;
			}
			return (p1.ActionValue < p2.ActionValue) ? 1 : 0;
		});
		m_sceneActorActionOrders.Clear();
		foreach (ArenaPlayerCharActionInfo item in charActionInfos)
		{
			m_arenaFormationActors.Add(item.CharId, GetFormationGrid(item.ActionPositionIndex));
			m_sceneActorActionOrders.Add(item.CharId);
		}
	}

	protected int GetCurrentTotalBattlePower()
	{
		int num = 0;
		foreach (CharInstanceInfo ownedCharacter in m_playerContext.GetOwnedCharacters())
		{
			if (m_sceneActorActionOrders.Contains(ownedCharacter.m_charId))
			{
				num += ownedCharacter.m_battlePower;
			}
		}
		return num;
	}

	protected Grid2D GetFormationGrid(int p1)
	{
		List<ConfActorPose> setupGrids = m_setupGrids;
		if (p1 < setupGrids.Count)
		{
			return new Grid2D(setupGrids.get_Item(p1).X, setupGrids.get_Item(p1).Y);
		}
		return default;
	}

	protected int GetFormationGridIndex(Grid2D p1)
	{
		List<ConfActorPose> setupGrids = m_setupGrids;
		for (int i = 0; i < setupGrids.Count; i++)
		{
			ConfActorPose confActorPose = setupGrids.get_Item(i);
			if (p1.m_x == confActorPose.X && p1.m_y == confActorPose.Y)
			{
				return i;
			}
		}
		return 0;
	}

	protected bool IsOutOfFormationActorCount()
	{
		return m_arenaFormationActors.Count >= m_enemyTeamFormationActorCountMax;
	}

	private void AddActor(Grid2D p1, int p2)
	{
		int weaponGrade = m_playerContext.GetWeaponGrade(p2);
		int num = m_playerContext.GetSkinId(p2);
		if (num == 0)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2);
			if (configDataCharacterInfo != null)
			{
				num = configDataCharacterInfo.CharacterShowId;
			}
		}
		LoaderCharacterBase p3 = new LoaderCharacterBase(p2, weaponGrade, num);
		Singleton<LoaderManager>.Instance.AddLoader(p3);
		Singleton<LoaderManager>.Instance.StartLoad(() =>
		{
			CreateAndAddActor(p1, p2);
			GodDemonConflictTip(p2);
			TryClearCharacterPool();
		});
	}

	private void TryClearCharacterPool()
	{
		if (m_historyFormationCharacters.Count <= m_maxPoolSize)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, int> historyFormationCharacter in m_historyFormationCharacters)
		{
			if (!m_sceneActorActionOrders.Contains(historyFormationCharacter.Key))
			{
				list.Add(historyFormationCharacter.Key);
				MonoSingleton<CharacterResourceManager>.Instance.RemoveCharacter(historyFormationCharacter.Value);
			}
		}
		foreach (int item in list)
		{
			m_historyFormationCharacters.Remove(item);
		}
		ResourceManager.Instance.UnloadAllBundle("ArenaFormationUITask.TryClearCharacterPool");
		ResourceManager.Instance.UnloadUnusedResourceAll();
	}

	private void GodDemonConflictTip(int p1)
	{
		FormationStaticActor p2 = null;
		foreach (FormationStaticActor canFormationActor in m_canFormationActors)
		{
			if (canFormationActor.CharacterId == p1)
			{
				p2 = canFormationActor;
				break;
			}
		}
		BattleHelper._0024JVb(p2, m_formationStaticActors);
	}

	private void CreateAndAddActor(Grid2D p1, int p2)
	{
		Transform battleSceneActorRootTransform = Singleton<BattleSceneManager>.Instance.GetBattleSceneActorRootTransform();
		int weaponGrade = m_playerContext.GetWeaponGrade(p2);
		int skinId = m_playerContext.GetSkinId(p2);
		ActorBase actorBase = null;
		if (CharacterUtil.IsURLCollectionChr(p2))
		{
			GameObject gameObject = SceneActorUtility.CreateBattleSceneActorObject(p2, skinId, battleSceneActorRootTransform);
			if (gameObject.GetComponent<BattleSceneActorMultiFormConfig>() != null)
			{
				BattleSceneActorMultiForm orAddComponent = gameObject.gameObject.GetOrAddComponent<BattleSceneActorMultiForm>();
				orAddComponent.InitializeSimple();
				orAddComponent.Initialize(p2, weaponGrade, skinId);
				orAddComponent.ChangeForm(0);
				actorBase = orAddComponent;
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(gameObject);
				actorBase = SceneActorUtility.CreateNormalSceneActor(p2, weaponGrade, skinId, battleSceneActorRootTransform);
			}
		}
		else
		{
			actorBase = SceneActorUtility.CreateNormalSceneActor(p2, weaponGrade, skinId, battleSceneActorRootTransform);
		}
		actorBase.SetActorPosition(SceneUtility.GetPhysicsPosition(Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(p1)));
		Grid2D grid2D = m_battleSceneInfo._0024BNA(p1);
		actorBase.SetActorDirection(new Vector3(grid2D.m_x - p1.m_x, 0f, grid2D.m_y - p1.m_y));
		m_arenaFormationSceneActors.Add(p1, actorBase);
		if (!m_sceneActorActionOrders.Contains(p2))
		{
			m_sceneActorActionOrders.Add(p2);
		}
		if (!m_arenaFormationActors.ContainsKey(p2))
		{
			m_arenaFormationActors.Add(p2, p1);
		}
		UpdateInfo();
		m_historyFormationCharacters.set_Item(actorBase.CharacterId, actorBase.CharacterShowInfo.ID);
		Singleton<BattleSceneManager>.Instance.GetBattleSceneTask().NewCharacterManager.AddActor(p2, actorBase);
	}

	private void RemoveActor(Grid2D p1)
	{
		if (m_arenaFormationSceneActors.TryGetValue(p1, out var value))
		{
			m_arenaFormationSceneActors.Remove(p1);
			if (m_sceneActorActionOrders.Contains(value.CharacterId))
			{
				m_sceneActorActionOrders.Remove(value.CharacterId);
			}
			if (m_arenaFormationActors.ContainsKey(value.CharacterId))
			{
				m_arenaFormationActors.Remove(value.CharacterId);
			}
			Singleton<BattleSceneManager>.Instance.GetBattleSceneTask().NewCharacterManager.RemoveActor(value.CharacterId);
			value.UnInitialize();
			SceneActorUtility.DespawnTransform(value.transform);
			value = null;
		}
	}

	private void ShowOrHideSceneActor(bool p1, Grid2D p2)
	{
		if (m_arenaFormationSceneActors.TryGetValue(p2, out var value))
		{
			value.gameObject.SetActive(p1);
		}
	}

	private void ChangeActorPose(Grid2D p1, Grid2D p2)
	{
		ActorBase actorBase = m_arenaFormationSceneActors.get_Item(p1);
		actorBase.SetActorPosition(SceneUtility.GetPhysicsPosition(Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(p2)));
		ActorBase actorBase2 = m_arenaFormationSceneActors.get_Item(p2);
		actorBase2.SetActorPosition(SceneUtility.GetPhysicsPosition(Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(p1)));
		m_arenaFormationSceneActors.set_Item(p1, actorBase2);
		m_arenaFormationActors.set_Item(actorBase2.CharacterId, p1);
		m_arenaFormationSceneActors.set_Item(p2, actorBase);
		m_arenaFormationActors.set_Item(actorBase.CharacterId, p2);
	}

	private void MoveActor(Grid2D p1, Grid2D p2)
	{
		ActorBase actorBase = m_arenaFormationSceneActors.get_Item(p1);
		m_arenaFormationSceneActors.Remove(p1);
		actorBase.SetActorPosition(SceneUtility.GetPhysicsPosition(Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(p2)));
		m_arenaFormationSceneActors.Add(p2, actorBase);
		m_arenaFormationActors.set_Item(actorBase.CharacterId, p2);
	}

	private void UpdateAssistInfo()
	{
		m_battleAssistList.Clear();
		foreach (FormationStaticActor canFormationActor in m_canFormationActors)
		{
			if (m_sceneActorActionOrders.Contains(canFormationActor.CharacterId) && canFormationActor.m_staticActor._0024uKC())
			{
				m_battleAssistList.Add(FormationHelper.GetBattleAssistId(canFormationActor.m_staticActor));
			}
		}
		if (m_battleAssistList.Count == 0)
		{
			ArenaFormationUICtrl.AssistUICtrl.UpdateInfo(m_battleAssistList, 0, p3: true, null);
			m_currentSelectAssist = 0;
			return;
		}
		m_tempAssistActors.Clear();
		foreach (int sceneActorActionOrder in m_sceneActorActionOrders)
		{
			m_tempAssistActors.Add(new CharAssistUint
			{
				m_charId = sceneActorActionOrder
			});
		}
		if (m_currentSelectAssist == 0 || !m_battleAssistList.Contains(m_currentSelectAssist))
		{
			m_currentSelectAssist = m_battleAssistList.get_Item(0);
			foreach (int battleAssist in m_battleAssistList)
			{
				if (BattleAssistHelper._0024dEb(battleAssist, m_tempAssistActors, out var _))
				{
					m_currentSelectAssist = battleAssist;
					break;
				}
			}
		}
		bool p2 = BattleAssistHelper._0024dEb(m_currentSelectAssist, m_tempAssistActors, out var _);
		ArenaFormationUICtrl.AssistUICtrl.UpdateInfo(m_battleAssistList, m_currentSelectAssist, p2, m_arenaFormationActors.Keys.ToList());
	}

	private void CheckClickFacility(Grid2D p1)
	{
		ConfigDataGroundBufInfo configDataGroundBufInfo = null;
		foreach (BattleSceneGridBuffSetupInfo gridBuffSetup in m_battleSceneInfo.GridBuffSetups)
		{
			ConfigDataGroundBufInfo configDataGroundBufInfo2 = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(gridBuffSetup.GridBuffId);
			if (configDataGroundBufInfo2 != null && gridBuffSetup.X == p1.m_x && gridBuffSetup.Y == p1.m_y)
			{
				configDataGroundBufInfo = configDataGroundBufInfo2;
				break;
			}
		}
		ConfigDataFacilitieStateInfo configDataFacilitieStateInfo = null;
		foreach (BattleSceneFaciliteActorSetupInfo faciliteActorSetup in m_battleSceneInfo.FaciliteActorSetups)
		{
			ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(faciliteActorSetup.FaciliteId);
			if (configDataFacilitieInfo != null && faciliteActorSetup.X == p1.m_x && faciliteActorSetup.Y == p1.m_y)
			{
				configDataFacilitieStateInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(configDataFacilitieInfo.States.get_Item(0));
				break;
			}
		}
		if (configDataGroundBufInfo == null && configDataFacilitieStateInfo == null)
		{
			ArenaFormationUICtrl.FacilityUIController.HideFacilityInfo();
		}
		else if (configDataGroundBufInfo != null)
		{
			ArenaFormationUICtrl.FacilityUIController.ShowFacilityInfo(configDataGroundBufInfo);
		}
		else
		{
			ArenaFormationUICtrl.FacilityUIController.ShowFacilityInfo(configDataFacilitieStateInfo);
		}
	}

	private void ArenaSetDefensiveTeamReq(Action p1, List<ArenaPlayerCharActionInfo> p2)
	{
		ArenaSetDefensiveTeamReqNetTask arenaSetDefensiveTeamReqNetTask = new ArenaSetDefensiveTeamReqNetTask(m_arenaBattleSceneId, p2, m_currentSelectAssist);
		arenaSetDefensiveTeamReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is ArenaSetDefensiveTeamReqNetTask arenaSetDefensiveTeamReqNetTask2))
			{
				Debug.LogError("ArenaSetDefensiveTeamReqNetTask == null");
			}
			else if (arenaSetDefensiveTeamReqNetTask2.IsNetworkError)
			{
				Debug.LogError("ArenaSetDefensiveTeamReqNetTask.IsNetworkError");
			}
			else if (arenaSetDefensiveTeamReqNetTask2.Result == 0)
			{
				Debug.LogError(" TODO SetDefensiveTeam Success");
				if (p1 != null)
				{
					p1();
				}
			}
		};
		arenaSetDefensiveTeamReqNetTask.Start();
	}
}
