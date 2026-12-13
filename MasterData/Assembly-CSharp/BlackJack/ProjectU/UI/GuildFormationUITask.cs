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
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.TeamCamp;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuildFormationUITask(string _1) : FormationUITaskBase(_1)
{
	protected int m_battleSceneId;

	protected int m_guildBattleGroupIndex;

	protected bool m_useHistoryFormationData;

	protected Action m_loadFormationUIEnd;

	private readonly List<int> m_sceneActorActionOrders = new List<int>();

	private readonly Dictionary<int, Grid2D> m_formationActors = new Dictionary<int, Grid2D>();

	private readonly Dictionary<Grid2D, NormalSceneActor> m_formationSceneActors = new Dictionary<Grid2D, NormalSceneActor>();

	private readonly Dictionary<int, int> m_historyFormationCharacters = new Dictionary<int, int>();

	private readonly int m_maxPoolSize = 10;

	protected GuildDefendActorOrderUIController m_guildDefendActorOrderUIController;

	protected const string BattleSceneIdString = "BattleSceneIdString";

	protected const string GuildBattleGroupIndexString = "BattleGroupIndexString";

	protected const string FormationUILoadEndString = "FormationUILoadEndString";

	protected const string UseHistoryFormationDataString = "UseHistoryFormationDataString";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[6]
	{
		new LayerDesc
		{
			m_layerName = "GuildFormationUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/GuildFormationUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "GuildFormationActorInfoUI",
			m_layerResPath = ConstDefine.m_formationActorInfoUIResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "GuildSkillSelectUI",
			m_layerResPath = ConstDefine.m_selectSkillResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "GuildCharacterSelectSoulStonePack",
			m_layerResPath = ConstDefine.s_selectSoulStonePackResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "GuildCharacterSelectAccessories",
			m_layerResPath = ConstDefine.s_selectAccessoriesResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "GuildDefendActorOrderUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/GuildDefendActorOrderUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[6]
	{
		new UIControllerDesc
		{
			m_ctrlName = "GuildFormationUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildFormationUIController"),
			m_attachLayerName = "GuildFormationUI"
		},
		new UIControllerDesc
		{
			m_ctrlName = "FormationActorInfoUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FormationActorInfoUIController"),
			m_attachLayerName = "GuildFormationActorInfoUI"
		},
		new UIControllerDesc
		{
			m_ctrlName = "CharacterSelectSkillUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterSelectSkillUIController"),
			m_attachLayerName = "GuildSkillSelectUI"
		},
		new UIControllerDesc
		{
			m_ctrlName = "SelectSoulStonePackUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SelectSoulStonePackUIController"),
			m_attachLayerName = "GuildCharacterSelectSoulStonePack"
		},
		new UIControllerDesc
		{
			m_ctrlName = "SelectAccessoriesUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SelectAccessoriesUIController"),
			m_attachLayerName = "GuildCharacterSelectAccessories"
		},
		new UIControllerDesc
		{
			m_ctrlName = "GuildDefendActorOrderUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildDefendActorOrderUIController"),
			m_attachLayerName = "GuildDefendActorOrderUI"
		}
	};

	private GuildFormationUIController FormationUICtrl => m_formationUICtrlBase as GuildFormationUIController;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartGuildDefendFormation(int _1, int _1, bool _1, UITaskBase _1)
	{
		WorldMapTask.StopTask();
		CampMapTask.StopTask();
		TeamCampSceneTask.StopTask();
		CaveRaidSceneTask.StopTask();
		XuanYuanSwordMainSceneTask.StopTask();
		Action action = () =>
		{
			if (_1 != null)
			{
				_1.Stop();
			}
			BattleActorInfoManager.CreateBattleActorInfoManager();
			Singleton<BattleSceneManager>.Instance.Start(_1, SceneType.Guild, () =>
			{
				StartUITask(_1, _1, _1, () =>
				{
					LoadingUITask.StopLoadingUITask();
				});
			});
		};
		LoadingUITask.StartLoadingUITask(LoadingType.Normal, action);
	}

	private static GuildFormationUITask StartUITask(int _1, int _1, bool _1, Action _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(GuildFormationUITask).Name);
		uIIntentCustom.SetParam("BattleSceneIdString", _1);
		uIIntentCustom.SetParam("BattleGroupIndexString", _1);
		uIIntentCustom.SetParam("UseHistoryFormationDataString", _1);
		uIIntentCustom.SetParam("FormationUILoadEndString", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as GuildFormationUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_battleSceneId = uIIntentCustom.GetStructParam<int>("BattleSceneIdString");
			m_guildBattleGroupIndex = uIIntentCustom.GetStructParam<int>("BattleGroupIndexString");
			m_useHistoryFormationData = uIIntentCustom.GetStructParam<bool>("UseHistoryFormationDataString");
			m_loadFormationUIEnd = uIIntentCustom.GetClassParam<Action>("FormationUILoadEndString");
			m_battleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(m_battleSceneId);
		}
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.DefendFormation);
		}
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.DefendFormation);
		}
		return base.OnResume(_1, _1);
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
		m_guildDefendActorOrderUIController = m_uiCtrlArray[5] as GuildDefendActorOrderUIController;
		FormationUICtrl.SetButtonClickListener("m_saveButton", FormationSaveButtonClick);
		FormationUICtrl.SetButtonClickListener("m_battleTypeButton", OnActorOrderButtonClick);
		FormationUICtrl.SetButtonClickListener("m_backButton", ReturnButtonClick);
		m_guildDefendActorOrderUIController.EventOnConfirmButtonClick += EventOnConfirmButtonClickCallBack;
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
		foreach (KeyValuePair<int, Grid2D> formationActor in m_formationActors)
		{
			int key = formationActor.Key;
			int weaponGrade = m_playerContext.GetWeaponGrade(formationActor.Key);
			int num = m_playerContext.GetSkinId(formationActor.Key);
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
		}, _1: true);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		m_guildDefendActorOrderUIController.EventOnConfirmButtonClick -= EventOnConfirmButtonClickCallBack;
	}

	protected override void UpdateView()
	{
		base.UpdateView();
		InitFormationActorList(0);
		UpdateInfo();
		AudioPlayUtility.PlayBackGroundMusic(m_battleSceneInfo.FormationBGM);
		ConfigDataGuildDefendBattleInfo configDataGuildDefendBattleInfo = ConfigDataLoader.Instance.GetConfigDataGuildDefendBattleInfo(m_battleSceneId);
		if (configDataGuildDefendBattleInfo != null)
		{
			FormationUICtrl.UpdateFormationWinCondition(configDataGuildDefendBattleInfo.DefendWinCond);
		}
		ShowOrHideSetupEfx(_1: true);
		foreach (KeyValuePair<int, Grid2D> formationActor in m_formationActors)
		{
			CreateAndAddActor(formationActor.Value, formationActor.Key);
		}
		PostDelayTicksExecuteAction(EventOnFireLoadUIEndEvent, 1uL);
	}

	protected override void ChangeSkillButtonClick(UIControllerBase _1)
	{
		if (IsDraging)
		{
			return;
		}
		if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_ChangeSkillInUI, out var _))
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
				CharacterShowInfo characterShowInfo = new CharacterShowInfo(staticActorFollowId, _1: true);
				m_characterSelectSkillUICtrl.UpdateCharacterView(characterShowInfo, CharacterSelectChgType.ByYourSelf);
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
		if (m_loadFormationUIEnd != null)
		{
			m_loadFormationUIEnd();
			m_loadFormationUIEnd = null;
		}
	}

	protected override void OnFilterButtonClick(UIControllerBase _1)
	{
		if (!IsDraging)
		{
			base.OnFilterButtonClick(_1);
		}
	}

	protected override void EventOnCharacterSelectSkill_OnSkillSelect(int _1, int _1, bool _1, bool _1, string _1)
	{
		if (IsDraging)
		{
			return;
		}
		if (m_selectCharacterId != _1)
		{
			CharacterSelectSkill_OnReturn();
			return;
		}
		StaticActor staticActorFollowId = GetStaticActorFollowId(m_selectCharacterId);
		if (_1)
		{
			if (_1)
			{
				staticActorFollowId._0024KhC(_1);
			}
			else
			{
				staticActorFollowId._0024LhC(_1);
			}
		}
		else if (_1)
		{
			staticActorFollowId._0024ohC(_1);
		}
		else
		{
			staticActorFollowId._0024phC(_1);
		}
		ChangeSkillButtonClick(null);
		m_actorInfoCtrl.ShowAndUpdateInfo(staticActorFollowId, null, m_enablePreBattleQuickChange);
		FormationUICtrl.UpdateFormationActorTotalPower(GetCurrentTotalBattlePower());
	}

	protected override bool IsSoulStonePackInFormation(SoulPlanInfo _1)
	{
		long[] soulInstanceIds = _1.m_soulInstanceIds;
		foreach (long num in soulInstanceIds)
		{
			if (m_playerContext.GamePlayer._0024XHD(num))
			{
				int key = m_playerContext.GamePlayer._0024yHD(num);
				if (m_formationActors.ContainsKey(key))
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void OnSelectSoulStonePackConfirm(int _1, int _1)
	{
		if (!IsDraging)
		{
			if (m_selectCharacterId != _1)
			{
				OnSelectSoulStonePackPanelClose();
				return;
			}
			StaticActor staticActorFollowId = GetStaticActorFollowId(m_selectCharacterId);
			m_playerContext.GamePlayer._0024scD(_1, staticActorFollowId._0024MIC());
			OnChangeSoulStoneBtnClick();
			m_actorInfoCtrl.ShowAndUpdateInfo(staticActorFollowId, null, m_enablePreBattleQuickChange);
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SuccessfulReplacement));
			FormationUICtrl.UpdateFormationActorTotalPower(GetCurrentTotalBattlePower());
		}
	}

	protected override List<int> GetFormationCharIdList()
	{
		return m_sceneActorActionOrders;
	}

	protected override void OnSelectAccessoryConfirm(int _1, CharacterEquipType _1, long _1)
	{
		if (!IsDraging)
		{
			if (m_selectCharacterId != _1)
			{
				OnSelectAccessoriesPanelClose();
				return;
			}
			StaticActor staticActorFollowId = GetStaticActorFollowId(m_selectCharacterId);
			InstanceBagItem instanceBagItem = m_playerContext.GamePlayer._0024JhD<InstanceBagItem>(_1);
			staticActorFollowId._0024dLd(instanceBagItem);
			m_actorInfoCtrl.ShowAndUpdateInfo(staticActorFollowId, null, m_enablePreBattleQuickChange);
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SuccessfulReplacement));
			OnChangeAccessoriesBtnClick();
			FormationUICtrl.UpdateFormationActorTotalPower(GetCurrentTotalBattlePower());
		}
	}

	protected override void OnApplyJewelryPlan(int _1, JewelryPlanInfo _1)
	{
		if (!IsDraging)
		{
			if (m_selectCharacterId == _1)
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
			FormationUICtrl.UpdateFormationActorTotalPower(GetCurrentTotalBattlePower());
		}
	}

	private void EventOnConfirmButtonClickCallBack(List<int> _1)
	{
		if (IsDraging)
		{
			return;
		}
		m_sceneActorActionOrders.Clear();
		foreach (int item in _1)
		{
			if (item != 0)
			{
				m_sceneActorActionOrders.Add(item);
			}
		}
		m_guildDefendActorOrderUIController.ShowOrHideMainPanel(false, false);
	}

	private void OnActorOrderButtonClick(UIControllerBase _1)
	{
		if (!IsDraging)
		{
			m_guildDefendActorOrderUIController.UpdateInfo(m_sceneActorActionOrders);
		}
	}

	private void FormationSaveButtonClick(UIControllerBase _1)
	{
		if (IsDraging)
		{
			return;
		}
		if (m_sceneActorActionOrders.Count < m_formationActorCountMin)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ArenaDefendFormationActorNumLessMin));
			return;
		}
		GuildBattleSetDefFormationInfo guildBattleSetDefFormationInfo = new GuildBattleSetDefFormationInfo();
		for (int i = 0; i < m_sceneActorActionOrders.Count; i++)
		{
			int num = m_sceneActorActionOrders.get_Item(i);
			if (m_formationActors.ContainsKey(num))
			{
				StaticActor staticActorFollowId = GetStaticActorFollowId(num);
				guildBattleSetDefFormationInfo.Actors.Add(new GuildBattleSetDefFormationActorInfo
				{
					CharacterId = num,
					ActionPositionIndex = GetFormationGridIndex(m_formationActors.get_Item(num)),
					ActionValue = m_sceneActorActionOrders.Count - i,
					SelectActiveSkills = staticActorFollowId._0024khC().ToList(),
					SelectPassiveSkills = staticActorFollowId._0024NhC().ToList()
				});
			}
		}
		SetDefensiveTeamReq(guildBattleSetDefFormationInfo);
	}

	private void ReturnButtonClick(UIControllerBase _1)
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
		dictionary.Add("IsDefendSetting", true);
		Singleton<HappeningManager>.Instance.RecordBattleEndStep(BattleType.BattleType_GuildBattleAttack, dictionary, _1: false);
		CommonUITask.Instance.EnterWorldMap();
	}

	protected override void OnHeroItemClick(int _1, string _1)
	{
		base.OnHeroItemClick(_1, _1);
	}

	protected override void OnHeroItemDragBegin(int _1, string _1)
	{
		if (!IsDraging)
		{
			base.OnHeroItemDragBegin(_1, _1);
			m_selectCharacterId = _1;
		}
	}

	protected override void OnHeroItemDragEnd(Vector2 _1)
	{
		base.OnHeroItemDragEnd(_1);
		if (m_selectCharacterId == -1)
		{
			return;
		}
		if (MonoSingleton<BattleSceneCameraManager>.Instance.GetPositionByScreenPosition(_1, out var _2) && CheckIsFormationGrid(_2, out var _3))
		{
			if (m_formationSceneActors.ContainsKey(_3))
			{
				RemoveActor(_3);
				AddActor(_3, m_selectCharacterId);
			}
			else if (IsOutOfFormationActorCount())
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_FormationActorNumEnough));
			}
			else
			{
				AddActor(_3, m_selectCharacterId);
			}
		}
		m_selectCharacterId = -1;
	}

	protected override void EventOnFingerClick(Vector2 _1)
	{
		if (!MonoSingleton<BattleSceneCameraManager>.Instance.GetGrid2DByScreenPosition(_1, out var _2))
		{
			HideActorInfoUI();
			m_selectCharacterId = -1;
			Singleton<BattleSceneGridManager>.Instance.ShowOrHideClickGrid(false);
			return;
		}
		if (m_formationSceneActors.TryGetValue(_2, out var value))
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
		CheckClickFacility(_2);
		Singleton<BattleSceneGridManager>.Instance.ShowOrHideClickGrid(_1: true, _2);
		base.EventOnFingerClick(_1);
	}

	protected override void EventOnFingerDragBegin(Vector2 _1)
	{
		if (!IsDraging)
		{
			m_selectCharacterId = -1;
			if (MonoSingleton<BattleSceneCameraManager>.Instance.GetGrid2DByScreenPosition(_1, out var _2) && m_formationSceneActors.ContainsKey(_2))
			{
				m_sourceLocation = _2;
				m_selectCharacterId = m_formationSceneActors.get_Item(_2).CharacterId;
				IsDraging = true;
				FormationUICtrl.SetDragImagePos(_1);
				FormationUICtrl.UpdateDragImageInfo(GetStaticActorFollowId(m_selectCharacterId), m_playerContext.GamePlayer._0024ojD());
				ShowOrHideSceneActor(_1: false, _2);
			}
			base.EventOnFingerDragBegin(_1);
		}
	}

	protected override void EventOnFingerDragEnd(Vector2 _1)
	{
		base.EventOnFingerDragEnd(_1);
		if (!IsDraging)
		{
			return;
		}
		MonoSingleton<BattleSceneCameraManager>.Instance.GetPositionByScreenPosition(_1, out var _2);
		if (CheckIsFormationGrid(_2, out var _3))
		{
			if (Grid2D._0024Bfb(m_sourceLocation, _3))
			{
				if (m_formationSceneActors.ContainsKey(_3))
				{
					ChangeActorPose(m_sourceLocation, _3);
				}
				else
				{
					MoveActor(m_sourceLocation, _3);
				}
			}
			ShowOrHideSceneActor(_1: true, _3);
		}
		else
		{
			RemoveActor(m_sourceLocation);
		}
		UpdateInfo();
		IsDraging = false;
		m_selectCharacterId = -1;
	}

	protected override void InitFormationActorList(int _1)
	{
		Dictionary<int, GuildBattleSetDefFormationActorInfo> charActionInfos = new Dictionary<int, GuildBattleSetDefFormationActorInfo>();
		List<GuildBattleSetDefFormationActorInfo> list = new List<GuildBattleSetDefFormationActorInfo>();
		if (m_useHistoryFormationData)
		{
			GuildBattleSetDefFormationInfo guildBattleSetDefFormationInfo = m_playerContext.GamePlayer._0024wAe();
			if (guildBattleSetDefFormationInfo != null)
			{
				foreach (GuildBattleSetDefFormationActorInfo actor in guildBattleSetDefFormationInfo.Actors)
				{
					list.Add(actor);
				}
			}
			list.ForEach((GuildBattleSetDefFormationActorInfo guildBattleSetDefFormationActorInfo2) =>
			{
				charActionInfos.set_Item(guildBattleSetDefFormationActorInfo2.CharacterId, guildBattleSetDefFormationActorInfo2);
			});
		}
		Singleton<ClassPoolManager>.Instance.ReleaseCollection(m_canFormationActors, _1: true);
		m_canFormationActors.Clear();
		string userId = m_playerContext.GamePlayer._0024ojD();
		int num = m_playerContext.GamePlayer._0024hkd(m_battleSceneInfo);
		foreach (IStaticActor item in m_playerContext.GamePlayer._0024EMD(_1, num)._0024OPd())
		{
			FormationStaticActor formationStaticActor = Singleton<ClassPoolManager>.Instance.Fetch<FormationStaticActor>();
			StaticActor staticActor = (StaticActor)item._0024pLD();
			if (charActionInfos.ContainsKey(item._0024MIC()))
			{
				GuildBattleSetDefFormationActorInfo guildBattleSetDefFormationActorInfo = charActionInfos.get_Item(item._0024MIC());
				staticActor._0024Pmd();
				staticActor._0024lhC(guildBattleSetDefFormationActorInfo.SelectActiveSkills);
				staticActor._0024OhC(guildBattleSetDefFormationActorInfo.SelectPassiveSkills);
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

	protected override void ShowOrHideSetupEfx(bool _1)
	{
		GridEffectType gridEffectType = GridEffectType.MineSetup | GridEffectType.EnemySetup;
		Singleton<BattleSceneGridManager>.Instance.RemoveAllGridSomeEfx(gridEffectType);
		if (_1)
		{
			foreach (ConfActorPose setupGrid in m_setupGrids)
			{
				Grid2D grid2D = new Grid2D(setupGrid.X, setupGrid.Y);
				Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(grid2D, GridEffectType.MineSetup);
			}
			foreach (ConfActorPose enemySetupGrid in m_enemySetupGrids)
			{
				Grid2D grid2D2 = new Grid2D(enemySetupGrid.X, enemySetupGrid.Y);
				Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(grid2D2, GridEffectType.EnemySetup);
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
		FormationUICtrl.UpdateFormationActorTotalPower(GetCurrentTotalBattlePower());
		FormationUICtrl.UpdateFormationActorCount(m_formationActors.Count, m_formationActorCountMax);
		m_formationStaticActors.Clear();
		foreach (FormationStaticActor canFormationActor in m_canFormationActors)
		{
			if (m_sceneActorActionOrders.Contains(canFormationActor.CharacterId))
			{
				m_formationStaticActors.Add(canFormationActor);
			}
		}
		FormationUICtrl.UpdateContentInfo(m_canFormationActors, m_formationStaticActors);
		FormationUICtrl.UpdateGuildFetterInfo(m_sceneActorActionOrders);
	}

	protected void InitSceneActorInfo()
	{
		InitFormationGridInfos();
		List<GuildBattleSetDefFormationActorInfo> list = new List<GuildBattleSetDefFormationActorInfo>();
		if (!m_useHistoryFormationData)
		{
			return;
		}
		GuildBattleSetDefFormationInfo guildBattleSetDefFormationInfo = m_playerContext.GamePlayer._0024wAe();
		if (guildBattleSetDefFormationInfo != null)
		{
			foreach (GuildBattleSetDefFormationActorInfo actor in guildBattleSetDefFormationInfo.Actors)
			{
				list.Add(actor);
			}
		}
		list.Sort((GuildBattleSetDefFormationActorInfo guildBattleSetDefFormationActorInfo, GuildBattleSetDefFormationActorInfo guildBattleSetDefFormationActorInfo2) =>
		{
			if (guildBattleSetDefFormationActorInfo.ActionValue > guildBattleSetDefFormationActorInfo2.ActionValue)
			{
				return -1;
			}
			return (guildBattleSetDefFormationActorInfo.ActionValue < guildBattleSetDefFormationActorInfo2.ActionValue) ? 1 : 0;
		});
		m_sceneActorActionOrders.Clear();
		foreach (GuildBattleSetDefFormationActorInfo item in list)
		{
			m_formationActors.Add(item.CharacterId, GetFormationGrid(item.ActionPositionIndex));
			m_sceneActorActionOrders.Add(item.CharacterId);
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

	protected Grid2D GetFormationGrid(int _1)
	{
		List<ConfActorPose> setupGrids = m_setupGrids;
		if (_1 < setupGrids.Count)
		{
			return new Grid2D(setupGrids.get_Item(_1).X, setupGrids.get_Item(_1).Y);
		}
		return default;
	}

	protected int GetFormationGridIndex(Grid2D _1)
	{
		List<ConfActorPose> setupGrids = m_setupGrids;
		for (int i = 0; i < setupGrids.Count; i++)
		{
			ConfActorPose confActorPose = setupGrids.get_Item(i);
			if (_1.m_x == confActorPose.X && _1.m_y == confActorPose.Y)
			{
				return i;
			}
		}
		return 0;
	}

	protected bool IsOutOfFormationActorCount()
	{
		return m_formationActors.Count >= m_formationActorCountMax;
	}

	protected override void OnChangeGodDemonSlotChar(int _1, int _1, int _1, int _1)
	{
		if (IsDraging)
		{
			return;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo != null && GodDemonUIUtil.IsGodDemon(_1))
		{
			bool flag = GodDemonUIUtil.IsAttackSlot(configDataCharacterInfo.ActorSign, _1);
			int num = GetStaticActorFollowId(_1)?._0024BFC() ?? 0;
			GetStaticActorFollowId(_1)?._0024AIC(flag, _1, _1, num);
			if (_1 > 0 && _1 != _1 && GodDemonUIUtil.IsGodDemon(_1))
			{
				ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
				StaticActor staticActorFollowId = GetStaticActorFollowId(_1);
				int slotCharSlotId = GodDemonUIUtil.GetSlotCharSlotId(staticActorFollowId, _1);
				flag = GodDemonUIUtil.IsAttackSlot(configDataCharacterInfo2.ActorSign, slotCharSlotId);
				staticActorFollowId?._0024AIC(flag, slotCharSlotId, 0, 0);
			}
		}
	}

	private void AddActor(Grid2D _1, int _1)
	{
		DoAddActor(_1, _1);
	}

	private void DoAddActor(Grid2D _1, int _1)
	{
		int weaponGrade = m_playerContext.GetWeaponGrade(_1);
		int num = m_playerContext.GetSkinId(_1);
		if (num == 0)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
			if (configDataCharacterInfo != null)
			{
				num = configDataCharacterInfo.CharacterShowId;
			}
		}
		LoaderCharacterBase loaderCharacterBase = new LoaderCharacterBase(_1, weaponGrade, num);
		Singleton<LoaderManager>.Instance.AddLoader(loaderCharacterBase);
		Singleton<LoaderManager>.Instance.StartLoad(() =>
		{
			CreateAndAddActor(_1, _1);
			GodDemonConflictTip(_1);
			TryClearCharacterPool();
		});
	}

	private void GodDemonConflictTip(int _1)
	{
		FormationStaticActor formationStaticActor = null;
		foreach (FormationStaticActor canFormationActor in m_canFormationActors)
		{
			if (canFormationActor.CharacterId == _1)
			{
				formationStaticActor = canFormationActor;
				break;
			}
		}
		BattleHelper._0024cvb(formationStaticActor, m_formationStaticActors);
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
		ResourceManager.Instance.UnloadAllBundle("FormationUITask.TryClearCharacterPool");
		ResourceManager.Instance.UnloadUnusedResourceAll();
	}

	private void CreateAndAddActor(Grid2D _1, int _1)
	{
		Transform battleSceneActorRootTransform = Singleton<BattleSceneManager>.Instance.GetBattleSceneActorRootTransform();
		int weaponGrade = m_playerContext.GetWeaponGrade(_1);
		int skinId = m_playerContext.GetSkinId(_1);
		NormalSceneActor normalSceneActor = SceneActorUtility.CreateNormalSceneActor(_1, weaponGrade, skinId, battleSceneActorRootTransform);
		normalSceneActor.SetActorPosition(SceneUtility.GetPhysicsPosition(Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(_1)));
		Grid2D grid2D = m_battleSceneInfo._0024LnA(_1);
		normalSceneActor.SetActorDirection(new Vector3(grid2D.m_x - _1.m_x, 0f, grid2D.m_y - _1.m_y));
		m_formationSceneActors.Add(_1, normalSceneActor);
		if (!m_sceneActorActionOrders.Contains(_1))
		{
			m_sceneActorActionOrders.Add(_1);
		}
		if (!m_formationActors.ContainsKey(_1))
		{
			m_formationActors.Add(_1, _1);
		}
		UpdateInfo();
		m_historyFormationCharacters.set_Item(normalSceneActor.CharacterId, normalSceneActor.CharacterShowInfo.ID);
		Singleton<BattleSceneManager>.Instance.GetBattleSceneTask().NewCharacterManager.AddActor(_1, normalSceneActor);
	}

	private void RemoveActor(Grid2D _1)
	{
		if (m_formationSceneActors.TryGetValue(_1, out var value))
		{
			m_formationSceneActors.Remove(_1);
			if (m_sceneActorActionOrders.Contains(value.CharacterId))
			{
				m_sceneActorActionOrders.Remove(value.CharacterId);
			}
			if (m_formationActors.ContainsKey(value.CharacterId))
			{
				m_formationActors.Remove(value.CharacterId);
			}
			Singleton<BattleSceneManager>.Instance.GetBattleSceneTask().NewCharacterManager.RemoveActor(value.CharacterId);
			value.UnInitialize();
			SceneActorUtility.DespawnTransform(value.transform);
		}
	}

	private void ShowOrHideSceneActor(bool _1, Grid2D _1)
	{
		if (m_formationSceneActors.TryGetValue(_1, out var value))
		{
			value.gameObject.SetActive(_1);
		}
	}

	private void ChangeActorPose(Grid2D _1, Grid2D _1)
	{
		NormalSceneActor normalSceneActor = m_formationSceneActors.get_Item(_1);
		normalSceneActor.SetActorPosition(SceneUtility.GetPhysicsPosition(Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(_1)));
		NormalSceneActor normalSceneActor2 = m_formationSceneActors.get_Item(_1);
		normalSceneActor2.SetActorPosition(SceneUtility.GetPhysicsPosition(Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(_1)));
		m_formationSceneActors.set_Item(_1, normalSceneActor2);
		m_formationActors.set_Item(normalSceneActor2.CharacterId, _1);
		m_formationSceneActors.set_Item(_1, normalSceneActor);
		m_formationActors.set_Item(normalSceneActor.CharacterId, _1);
	}

	private void MoveActor(Grid2D _1, Grid2D _1)
	{
		NormalSceneActor normalSceneActor = m_formationSceneActors.get_Item(_1);
		m_formationSceneActors.Remove(_1);
		normalSceneActor.SetActorPosition(SceneUtility.GetPhysicsPosition(Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(_1)));
		m_formationSceneActors.Add(_1, normalSceneActor);
		m_formationActors.set_Item(normalSceneActor.CharacterId, _1);
	}

	private void CheckClickFacility(Grid2D _1)
	{
		ConfigDataGroundBufInfo configDataGroundBufInfo = null;
		foreach (BattleSceneGridBuffSetupInfo gridBuffSetup in m_battleSceneInfo.GridBuffSetups)
		{
			ConfigDataGroundBufInfo configDataGroundBufInfo2 = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(gridBuffSetup.GridBuffId);
			if (configDataGroundBufInfo2 != null && gridBuffSetup.X == _1.m_x && gridBuffSetup.Y == _1.m_y)
			{
				configDataGroundBufInfo = configDataGroundBufInfo2;
				break;
			}
		}
		ConfigDataFacilitieStateInfo configDataFacilitieStateInfo = null;
		foreach (BattleSceneFaciliteActorSetupInfo faciliteActorSetup in m_battleSceneInfo.FaciliteActorSetups)
		{
			ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(faciliteActorSetup.FaciliteId);
			if (configDataFacilitieInfo != null && faciliteActorSetup.X == _1.m_x && faciliteActorSetup.Y == _1.m_y)
			{
				configDataFacilitieStateInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(configDataFacilitieInfo.States.get_Item(0));
				break;
			}
		}
		if (configDataGroundBufInfo == null && configDataFacilitieStateInfo == null)
		{
			FormationUICtrl.FacilityUIController.HideFacilityInfo();
		}
		else if (configDataGroundBufInfo != null)
		{
			FormationUICtrl.FacilityUIController.ShowFacilityInfo(configDataGroundBufInfo);
		}
		else
		{
			FormationUICtrl.FacilityUIController.ShowFacilityInfo(configDataFacilitieStateInfo);
		}
	}

	private void SetDefensiveTeamReq(GuildBattleSetDefFormationInfo _1)
	{
		GuildSetDefensiveTeamReqNetTask guildSetDefensiveTeamReqNetTask = new GuildSetDefensiveTeamReqNetTask(m_guildBattleGroupIndex, _1);
		guildSetDefensiveTeamReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is GuildSetDefensiveTeamReqNetTask guildSetDefensiveTeamReqNetTask2))
			{
				Debug.LogError("SetDefensiveTeamReqNetTask == null");
			}
			else if (guildSetDefensiveTeamReqNetTask2.IsNetworkError)
			{
				Debug.LogError("SetDefensiveTeamReqNetTask.IsNetworkError");
			}
			else if (guildSetDefensiveTeamReqNetTask2.Result == 0)
			{
				Debug.LogError(" TODO SetDefensiveTeam Success");
				ReturnButtonClick(null);
			}
		};
		guildSetDefensiveTeamReqNetTask.Start();
	}
}
