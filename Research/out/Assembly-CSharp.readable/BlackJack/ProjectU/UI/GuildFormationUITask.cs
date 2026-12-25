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

public class GuildFormationUITask(string p1) : FormationUITaskBase(p1)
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

	public static void StartGuildDefendFormation(int p1, int p2, bool p3, UITaskBase p4)
	{
		WorldMapTask.StopTask();
		CampMapTask.StopTask();
		TeamCampSceneTask.StopTask();
		CaveRaidSceneTask.StopTask();
		XuanYuanSwordMainSceneTask.StopTask();
		Action p5 = () =>
		{
			if (p4 != null)
			{
				p4.Stop();
			}
			BattleActorInfoManager.CreateBattleActorInfoManager();
			Singleton<BattleSceneManager>.Instance.Start(p1, SceneType.Guild, () =>
			{
				StartUITask(p1, p2, p3, () =>
				{
					LoadingUITask.StopLoadingUITask();
				});
			});
		};
		LoadingUITask.StartLoadingUITask(LoadingType.Normal, p5);
	}

	private static GuildFormationUITask StartUITask(int p1, int p2, bool p3, Action p4 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(GuildFormationUITask).Name);
		uIIntentCustom.SetParam("BattleSceneIdString", p1);
		uIIntentCustom.SetParam("BattleGroupIndexString", p2);
		uIIntentCustom.SetParam("UseHistoryFormationDataString", p3);
		uIIntentCustom.SetParam("FormationUILoadEndString", p4);
		return UIManager.Instance.StartUITask(uIIntentCustom) as GuildFormationUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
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
		}, p2: true);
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
		ShowOrHideSetupEfx(p1: true);
		foreach (KeyValuePair<int, Grid2D> formationActor in m_formationActors)
		{
			CreateAndAddActor(formationActor.Value, formationActor.Key);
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
		if (m_loadFormationUIEnd != null)
		{
			m_loadFormationUIEnd();
			m_loadFormationUIEnd = null;
		}
	}

	protected override void OnFilterButtonClick(UIControllerBase p1)
	{
		if (!IsDraging)
		{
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
		FormationUICtrl.UpdateFormationActorTotalPower(GetCurrentTotalBattlePower());
	}

	protected override bool IsSoulStonePackInFormation(SoulPlanInfo p1)
	{
		long[] soulInstanceIds = p1.m_soulInstanceIds;
		foreach (long p2 in soulInstanceIds)
		{
			if (m_playerContext.GamePlayer._0024ZID(p2))
			{
				int key = m_playerContext.GamePlayer._0024ajD(p2);
				if (m_formationActors.ContainsKey(key))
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
			FormationUICtrl.UpdateFormationActorTotalPower(GetCurrentTotalBattlePower());
		}
	}

	protected override List<int> GetFormationCharIdList()
	{
		return m_sceneActorActionOrders;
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
			StaticActor staticActorFollowId = GetStaticActorFollowId(m_selectCharacterId);
			InstanceBagItem p4 = m_playerContext.GamePlayer._0024LiD<InstanceBagItem>(p3);
			staticActorFollowId._0024fMd(p4);
			m_actorInfoCtrl.ShowAndUpdateInfo(staticActorFollowId, null, m_enablePreBattleQuickChange);
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_SuccessfulReplacement));
			OnChangeAccessoriesBtnClick();
			FormationUICtrl.UpdateFormationActorTotalPower(GetCurrentTotalBattlePower());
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
			FormationUICtrl.UpdateFormationActorTotalPower(GetCurrentTotalBattlePower());
		}
	}

	private void EventOnConfirmButtonClickCallBack(List<int> p1)
	{
		if (IsDraging)
		{
			return;
		}
		m_sceneActorActionOrders.Clear();
		foreach (int item in p1)
		{
			if (item != 0)
			{
				m_sceneActorActionOrders.Add(item);
			}
		}
		m_guildDefendActorOrderUIController.ShowOrHideMainPanel(p1: false);
	}

	private void OnActorOrderButtonClick(UIControllerBase p1)
	{
		if (!IsDraging)
		{
			m_guildDefendActorOrderUIController.UpdateInfo(m_sceneActorActionOrders);
		}
	}

	private void FormationSaveButtonClick(UIControllerBase p1)
	{
		if (IsDraging)
		{
			return;
		}
		if (m_sceneActorActionOrders.Count < m_formationActorCountMin)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_ArenaDefendFormationActorNumLessMin));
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
					SelectActiveSkills = staticActorFollowId._0024giC().ToList(),
					SelectPassiveSkills = staticActorFollowId._0024JiC().ToList()
				});
			}
		}
		SetDefensiveTeamReq(guildBattleSetDefFormationInfo);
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
		dictionary.Add("IsDefendSetting", true);
		Singleton<HappeningManager>.Instance.RecordBattleEndStep(BattleType.BattleType_GuildBattleAttack, dictionary, p3: false);
		CommonUITask.Instance.EnterWorldMap();
	}

	protected override void OnHeroItemClick(int p1, string p2)
	{
		base.OnHeroItemClick(p1, p2);
	}

	protected override void OnHeroItemDragBegin(int p1, string p2)
	{
		if (!IsDraging)
		{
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
			if (m_formationSceneActors.ContainsKey(p3))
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
			Singleton<BattleSceneGridManager>.Instance.ShowOrHideClickGrid(p1: false);
			return;
		}
		if (m_formationSceneActors.TryGetValue(p2, out var value))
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
		base.EventOnFingerClick(p1);
	}

	protected override void EventOnFingerDragBegin(Vector2 p1)
	{
		if (!IsDraging)
		{
			m_selectCharacterId = -1;
			if (MonoSingleton<BattleSceneCameraManager>.Instance.GetGrid2DByScreenPosition(p1, out var p2) && m_formationSceneActors.ContainsKey(p2))
			{
				m_sourceLocation = p2;
				m_selectCharacterId = m_formationSceneActors.get_Item(p2).CharacterId;
				IsDraging = true;
				FormationUICtrl.SetDragImagePos(p1);
				FormationUICtrl.UpdateDragImageInfo(GetStaticActorFollowId(m_selectCharacterId), m_playerContext.GamePlayer._0024qkD());
				ShowOrHideSceneActor(p1: false, p2);
			}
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
				if (m_formationSceneActors.ContainsKey(p3))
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
		Dictionary<int, GuildBattleSetDefFormationActorInfo> charActionInfos = new Dictionary<int, GuildBattleSetDefFormationActorInfo>();
		List<GuildBattleSetDefFormationActorInfo> list = new List<GuildBattleSetDefFormationActorInfo>();
		if (m_useHistoryFormationData)
		{
			GuildBattleSetDefFormationInfo guildBattleSetDefFormationInfo = m_playerContext.GamePlayer._0024yBe();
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
		Singleton<ClassPoolManager>.Instance.ReleaseCollection(m_canFormationActors, p2: true);
		m_canFormationActors.Clear();
		string userId = m_playerContext.GamePlayer._0024qkD();
		int p2 = m_playerContext.GamePlayer._0024jld(m_battleSceneInfo);
		foreach (IStaticActor item in m_playerContext.GamePlayer._0024GND(p1, p2)._0024QQd())
		{
			FormationStaticActor formationStaticActor = Singleton<ClassPoolManager>.Instance.Fetch<FormationStaticActor>();
			StaticActor staticActor = (StaticActor)item._0024rMD();
			if (charActionInfos.ContainsKey(item._0024IJC()))
			{
				GuildBattleSetDefFormationActorInfo guildBattleSetDefFormationActorInfo = charActionInfos.get_Item(item._0024IJC());
				staticActor._0024Rnd();
				staticActor._0024hiC(guildBattleSetDefFormationActorInfo.SelectActiveSkills);
				staticActor._0024KiC(guildBattleSetDefFormationActorInfo.SelectPassiveSkills);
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
		GuildBattleSetDefFormationInfo guildBattleSetDefFormationInfo = m_playerContext.GamePlayer._0024yBe();
		if (guildBattleSetDefFormationInfo != null)
		{
			foreach (GuildBattleSetDefFormationActorInfo actor in guildBattleSetDefFormationInfo.Actors)
			{
				list.Add(actor);
			}
		}
		list.Sort((GuildBattleSetDefFormationActorInfo p1, GuildBattleSetDefFormationActorInfo p2) =>
		{
			if (p1.ActionValue > p2.ActionValue)
			{
				return -1;
			}
			return (p1.ActionValue < p2.ActionValue) ? 1 : 0;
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
		return m_formationActors.Count >= m_formationActorCountMax;
	}

	protected override void OnChangeGodDemonSlotChar(int p1, int p2, int p3, int p4)
	{
		if (IsDraging)
		{
			return;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (configDataCharacterInfo != null && GodDemonUIUtil.IsGodDemon(p1))
		{
			bool p5 = GodDemonUIUtil.IsAttackSlot(configDataCharacterInfo.ActorSign, p2);
			int p6 = GetStaticActorFollowId(p3)?._0024xgC() ?? 0;
			GetStaticActorFollowId(p1)?._0024WjC(p5, p2, p3, p6);
			if (p4 > 0 && p4 != p1 && GodDemonUIUtil.IsGodDemon(p4))
			{
				ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p4);
				StaticActor staticActorFollowId = GetStaticActorFollowId(p4);
				int slotCharSlotId = GodDemonUIUtil.GetSlotCharSlotId(staticActorFollowId, p3);
				p5 = GodDemonUIUtil.IsAttackSlot(configDataCharacterInfo2.ActorSign, slotCharSlotId);
				staticActorFollowId?._0024WjC(p5, slotCharSlotId, 0, 0);
			}
		}
	}

	private void AddActor(Grid2D p1, int p2)
	{
		DoAddActor(p1, p2);
	}

	private void DoAddActor(Grid2D p1, int p2)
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

	private void CreateAndAddActor(Grid2D p1, int p2)
	{
		Transform battleSceneActorRootTransform = Singleton<BattleSceneManager>.Instance.GetBattleSceneActorRootTransform();
		int weaponGrade = m_playerContext.GetWeaponGrade(p2);
		int skinId = m_playerContext.GetSkinId(p2);
		NormalSceneActor normalSceneActor = SceneActorUtility.CreateNormalSceneActor(p2, weaponGrade, skinId, battleSceneActorRootTransform);
		normalSceneActor.SetActorPosition(SceneUtility.GetPhysicsPosition(Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(p1)));
		Grid2D grid2D = m_battleSceneInfo._0024BNA(p1);
		normalSceneActor.SetActorDirection(new Vector3(grid2D.m_x - p1.m_x, 0f, grid2D.m_y - p1.m_y));
		m_formationSceneActors.Add(p1, normalSceneActor);
		if (!m_sceneActorActionOrders.Contains(p2))
		{
			m_sceneActorActionOrders.Add(p2);
		}
		if (!m_formationActors.ContainsKey(p2))
		{
			m_formationActors.Add(p2, p1);
		}
		UpdateInfo();
		m_historyFormationCharacters.set_Item(normalSceneActor.CharacterId, normalSceneActor.CharacterShowInfo.ID);
		Singleton<BattleSceneManager>.Instance.GetBattleSceneTask().NewCharacterManager.AddActor(p2, normalSceneActor);
	}

	private void RemoveActor(Grid2D p1)
	{
		if (m_formationSceneActors.TryGetValue(p1, out var value))
		{
			m_formationSceneActors.Remove(p1);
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

	private void ShowOrHideSceneActor(bool p1, Grid2D p2)
	{
		if (m_formationSceneActors.TryGetValue(p2, out var value))
		{
			value.gameObject.SetActive(p1);
		}
	}

	private void ChangeActorPose(Grid2D p1, Grid2D p2)
	{
		NormalSceneActor normalSceneActor = m_formationSceneActors.get_Item(p1);
		normalSceneActor.SetActorPosition(SceneUtility.GetPhysicsPosition(Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(p2)));
		NormalSceneActor normalSceneActor2 = m_formationSceneActors.get_Item(p2);
		normalSceneActor2.SetActorPosition(SceneUtility.GetPhysicsPosition(Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(p1)));
		m_formationSceneActors.set_Item(p1, normalSceneActor2);
		m_formationActors.set_Item(normalSceneActor2.CharacterId, p1);
		m_formationSceneActors.set_Item(p2, normalSceneActor);
		m_formationActors.set_Item(normalSceneActor.CharacterId, p2);
	}

	private void MoveActor(Grid2D p1, Grid2D p2)
	{
		NormalSceneActor normalSceneActor = m_formationSceneActors.get_Item(p1);
		m_formationSceneActors.Remove(p1);
		normalSceneActor.SetActorPosition(SceneUtility.GetPhysicsPosition(Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(p2)));
		m_formationSceneActors.Add(p2, normalSceneActor);
		m_formationActors.set_Item(normalSceneActor.CharacterId, p2);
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

	private void SetDefensiveTeamReq(GuildBattleSetDefFormationInfo p1)
	{
		GuildSetDefensiveTeamReqNetTask guildSetDefensiveTeamReqNetTask = new GuildSetDefensiveTeamReqNetTask(m_guildBattleGroupIndex, p1);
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
