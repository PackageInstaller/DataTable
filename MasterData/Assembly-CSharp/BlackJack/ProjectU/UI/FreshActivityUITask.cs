using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public sealed class FreshActivityUITask(string _1) : UITask(typeof(FreshActivityUITask).Name)
{
	private Action mEndCB;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FreshActivityUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WorldPrefab_ABS/JourneyOfFateUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FreshActivityUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FreshActivityUIController"),
			m_ctrlName = "FreshActivityUIController"
		}
	};

	private FreshActivityUIController m_mainCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public static FreshActivityUITask StartTask(UIIntent _1, Action _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FreshActivityUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is FreshActivityUITask result))
		{
			Debug.LogError("start FreshActivityUITask error! ");
			return null;
		}
		return result;
	}

	public static void UpdateFreshActivityRedPoint()
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_ACTIVITY_FRESH, 0);
		if (playerContext.GamePlayer._0024qXD())
		{
			return;
		}
		int  = 0;
		if (!playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_SevenActivity, out ))
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataNoviceMissionRewardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataNoviceMissionRewardInfo())
		{
			for (int i = 0; i < item.Value.DropReward.Count; i++)
			{
				if (playerContext.GamePlayer._0024oXD(item.Key, i) == NoviceStageStatus.Reached)
				{
					Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_ACTIVITY_FRESH, 1);
					return;
				}
			}
			foreach (int extraPoint in item.Value.ExtraPoints)
			{
				int _2 = 0;
				if (playerContext.GamePlayer._0024rXD(item.Key, extraPoint, out _2))
				{
					Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_ACTIVITY_FRESH, 1);
					return;
				}
			}
		}
		int num = playerContext.GamePlayer._0024QXD() + 1;
		for (int j = 1; j <= 14 && num >= j; j++)
		{
			List<ILBGamePlayerProcessingMissionBase> list = playerContext.GamePlayer._0024OXD(j);
			if (list == null)
			{
				break;
			}
			foreach (ILBGamePlayerProcessingMissionBase item2 in list)
			{
				if (item2._0024tHe())
				{
					Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_ACTIVITY_FRESH, 1);
					return;
				}
			}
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

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		RegisterEvent();
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
		UnRegisterEvent();
	}

	protected override void OnPause()
	{
		base.OnPause();
		UnRegisterEvent();
	}

	private void OnMissionCompletedConfirmAck(int _1, ILBGamePlayerProcessingMissionBase _1, List<BagItem> _1, List<BagItem> _1, int _1)
	{
		if (_1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(_1);
			return;
		}
		if (_1.Count > 0)
		{
			ShowRewardUITask.StartUITask(_1);
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.UpdateMissionState(_1);
		}
	}

	private void OnNoviceRewardGetAck(int _1, List<BagItem> _1)
	{
		if (_1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(_1);
			return;
		}
		if (_1 != null && _1.Count > 0)
		{
			ShowRewardUITask.StartUITask(_1);
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.UpdateNoviceReward();
			m_mainCtrl.UpdateUpBtnRedPt();
			m_mainCtrl.UpdateExtraReward();
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		_ = (bool)m_mainCtrl;
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as FreshActivityUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_btnBack", delegate
			{
				Close(null);
			});
			m_mainCtrl.InitialProp(OnGotoTask);
		}
	}

	protected override void UpdateView()
	{
		if (m_mainCtrl != null)
		{
			if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
			{
				PlayUIProcessSafe(m_mainCtrl.CreateShowUIProcess());
				m_mainCtrl.UpdateView();
			}
			else
			{
				m_mainCtrl.UpdateView(false);
			}
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void Close(Action _1)
	{
		mEndCB = _1;
		OnQuitBtnCb();
	}

	private void OnQuitBtnCb()
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			Pause();
			ReturnPrevUITask();
			UpdateFreshActivityRedPoint();
			if (mEndCB != null)
			{
				mEndCB();
			}
		});
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		RegisterEvent();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnNewIntent(_1, _1);
	}

	private bool OnGotoTask(MissionCompleteCondInfo _1)
	{
		int _2 = 0;
		switch (_1.CondType)
		{
		case MissionCompleteCondType.MissionCompleteCondType_PlayerLevel:
			Close(null);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_WayPointEventFortuitousTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccWayPointEventFortuitousTimes:
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_WorldMapFortuitous, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_WorldMapFortuitous);
				return false;
			}
			if (CampMapTask.IsActive && !CampMapTask.Instance.CheckCanLeaveCamp())
			{
				return false;
			}
			if (!WorldMapTask.IsActive)
			{
				Stop();
				CommonUITask.Instance.EnterWorldMap();
				return true;
			}
			Close(null);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteWayPointEvent:
		{
			int p = _1.P1;
			if (CampMapTask.IsActive && !CampMapTask.Instance.CheckCanLeaveCamp())
			{
				return false;
			}
			if (PlayerContext.GamePlayer._0024CWD(p, out _2))
			{
				Stop();
				if (WorldMapTask.IsActive)
				{
					ReturnPrevUITask();
					WorldMapTask.Instance().EnterWayPointByScenarid(p);
				}
				else
				{
					CommonUITask.Instance.EnterWorldMap(p);
				}
				return true;
			}
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return false;
		}
		case MissionCompleteCondType.MissionCompleteCondType_CompleteRiftSection:
		{
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_Rift, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Rift);
				return false;
			}
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1.P1);
			if (configDataRiftSectionInfo == null)
			{
				return false;
			}
			if (!m_playerContext.GamePlayer._0024pWD(_1.P1, out _2))
			{
				int _3 = 0;
				if (!m_playerContext.GamePlayer._0024PWD(configDataRiftSectionInfo.ChapterInfo.ID, out _3))
				{
					CommonUtility.ShowDetailLevelLockTip(GameFunctionType.GameFunctionType_RiftChapter, _1.P1);
					return false;
				}
				CommonUtility.ShowErrorCodeStringInfo(_2);
				return false;
			}
			RiftMapUITask.StartTaskAndOpenStageInfoPanel(m_currIntent, configDataRiftSectionInfo.ChapterInfo, configDataRiftSectionInfo);
			return true;
		}
		case MissionCompleteCondType.MissionCompleteCondType_RiftWinTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccRiftWinTimes:
		case MissionCompleteCondType.MissionCompleteCondType_RiftChapterStarNums:
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_Rift, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Rift);
				return false;
			}
			RiftUITask.StartTask(m_currIntent);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_SelectCard:
		case MissionCompleteCondType.MissionCompleteCondType_AccSelectCard:
		case MissionCompleteCondType.MissionCompleteCondType_AccSelectCardRatiyCharacter:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStarNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterRatiyNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterRatiyCareerNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStarRirityNums:
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_CharacterSelect, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CharacterSelect);
				return false;
			}
			SelectCardUITask.StartTask(m_currIntent, null);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_ConsumeCrystal:
		case MissionCompleteCondType.MissionCompleteCondType_ConsumeGold:
		case MissionCompleteCondType.MissionCompleteCondType_AccConsumeCrystal:
		case MissionCompleteCondType.MissionCompleteCondType_AccConsumeGold:
			StoreUITask.StartUITask(StoreId.StoreId_OldWorldClassic);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_ConsumeEnergy:
		case MissionCompleteCondType.MissionCompleteCondType_AccConsumeEnergy:
			RiftUITask.StartTask(m_currIntent);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CrystalBuyEngeryTimes:
			PlayerContext.EventOnBuyEnergy -= OnBuyEnergyCallBack;
			PlayerContext.EventOnBuyEnergy += OnBuyEnergyCallBack;
			BuyEnergyUITask.StartUITask();
			return false;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterLearnSkill:
			CharacterListUITask.ShowCharacterTaskWithFade(m_currIntent, _1.P1, CharacterListMode.CharacterUniqueSkill);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterLevel:
			CharacterListUITask.ShowCharacterTaskWithFade(m_currIntent, _1.P1, CharacterListMode.DetailInfoMode);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterLevelNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipSectionNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterUseAddExpItem:
		case MissionCompleteCondType.MissionCompleteCondType_AccCharacterUseAddExpItem:
		case MissionCompleteCondType.MissionCompleteCondType_ResetSkillNums:
			CharacterListUITask.ShowCharacterTaskWithFade(m_currIntent);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnchantmentTimes:
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_EquipEnhantment, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_EquipEnhantment);
				return false;
			}
			CharacterListUITask.ShowCharacterTaskWithFade(m_currIntent);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnhanceTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnchantment:
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_EquipEnhance, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_EquipEnhance);
				return false;
			}
			CharacterListUITask.ShowCharacterTaskWithFade(m_currIntent);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGrade:
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_WeaponEnhance, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_WeaponEnhance);
				return false;
			}
			CharacterListUITask.ShowCharacterTaskWithFade(m_currIntent, _1.P1, CharacterListMode.CharacterWeapon);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponLevelNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGradeNums:
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_WeaponEnhance, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_WeaponEnhance);
				return false;
			}
			CharacterListUITask.ShowCharacterTaskWithFade(m_currIntent);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerGrade:
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_InnerPower, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_InnerPower);
				return false;
			}
			InnerUpgradeUITask.StartTask(_1.P1, m_currIntent);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerMaxGradeNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerGradeNums:
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_InnerPower, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_InnerPower);
				return false;
			}
			CharacterListUITask.ShowCharacterTaskWithFade(m_currIntent);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerLevelTimes:
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_InnerPower, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_InnerPower);
				return false;
			}
			CharacterListUITask.ShowCharacterTaskWithFade(m_currIntent);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingLevelUpTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingTotalLevelNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterAchievementPointsNums:
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_CharacterStargazingUI, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CharacterStargazingUI);
				return false;
			}
			DestinyUITask.StartUITask(m_currIntent);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_AccCharacterJoinBattle:
			Close(null);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_FriendInviteNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccFriendInviteNums:
		case MissionCompleteCondType.MissionCompleteCondType_FriendNums:
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_Friend, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Friend);
				return false;
			}
			if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Friend))
			{
				return false;
			}
			FriendUITask.StartTask(m_currIntent, null);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccArenaWinTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccArenaConsecutiveWin:
		case MissionCompleteCondType.MissionCompleteCondType_ArenaTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccArenaTimes:
		case MissionCompleteCondType.MissionCompleteCondType_ArenaChallengeMysteryNums:
		case MissionCompleteCondType.MissionCompleteCondType_ArenaPoints:
			if (!ArenaHelper._0024iDb())
			{
				return false;
			}
			ArenaUITask.StartUITask(ArenaPanelType.ArenaMain, null, m_currIntent);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteAllDailyMission:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteMission:
			MissionUITask.StartUITask(m_currIntent);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteDelegateMission:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteDelegateMissionNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccCompleteDelegateMissionNums:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteQualityDelegateMissionNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccCompleteQualityDelegateMissionNums:
		case MissionCompleteCondType.MissionCompleteCondType_DistrictPrestigeLevel:
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_DelegateMission, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_DelegateMission);
				return false;
			}
			DelegateUITask.StartTask(m_currIntent, null);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteSecretsSection:
		case MissionCompleteCondType.MissionCompleteCondType_SecretsVictoryTimes:
			switch ((SecretsCopyType)_1.P1)
			{
			case SecretsCopyType.SecretsCopyType_CreateLife:
				if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_CreateLife, out _2))
				{
					CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CreateLife);
					return false;
				}
				CreateLifeUITask.StartTask(m_currIntent);
				return true;
			case SecretsCopyType.SecretsCopyType_ExpInstance:
				if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_ExpInstance, out _2))
				{
					CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ExpInstance);
					return false;
				}
				ExpInstanceUITask.StartTask(m_currIntent);
				return true;
			case SecretsCopyType.SecretsCopyType_ArrestWarrant:
				if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_ArrestWarrant, out _2))
				{
					CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ArrestWarrant);
					return false;
				}
				ArrestWarrantUITask.StartTask(m_currIntent);
				return true;
			case SecretsCopyType.SecretsCopyType_SpiritLight:
				if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_SpiritLight, out _2))
				{
					CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SpiritLight);
					return false;
				}
				SpiritLightUITask.StartTask(m_currIntent);
				return true;
			default:
				return false;
			}
		case MissionCompleteCondType.MissionCompleteCondType_CompleteSpiritLvSections:
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_SpiritLight, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SpiritLight);
				return false;
			}
			SpiritLightUITask.StartTask(m_currIntent);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteCreateLifeLvSections:
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_CreateLife, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CreateLife);
				return false;
			}
			CreateLifeUITask.StartTask(m_currIntent);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_AccArrestWarrantDefeatNums:
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_ArrestWarrant, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ArrestWarrant);
				return false;
			}
			UnchartedUITask.StartTask(m_currIntent);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_SelectRecipeNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccSelectRecipeNums:
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_ItemDecompose, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SoulStoneSelect);
				return false;
			}
			ComposeUITask.StartTask(m_currIntent, null);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_ComposeItemNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccComposeItemNums:
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_ItemCompose, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ItemCompose);
				return false;
			}
			ComposeUITask.StartTask(m_currIntent, null, ComposeUIMode.Compose);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_AccDecomposeItemHeavenDustCount:
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_ItemDecompose, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ItemDecompose);
				return false;
			}
			ComposeUITask.StartTask(m_currIntent, null, ComposeUIMode.DeCompose);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_SoulStoneUpTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccSoulStoneUpTimes:
			BagUITask.StartTask(m_currIntent, BagType.BagType_Soul);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_AccBattleAchievementNums:
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_Rift, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Rift);
				return false;
			}
			RiftUITask.StartTask(m_currIntent);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_JoinGuild:
		case MissionCompleteCondType.MissionCompleteCondType_JoinGuildExpeditionNums:
		case MissionCompleteCondType.MissionCompleteCondType_GuildSharedAssistNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccJoinGuildExpeditionNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccGuildSharedAssistNums:
			if (!GuildUITask.CanOpenGuildPage())
			{
				return false;
			}
			Close(() =>
			{
				GuildUITask.StartTask(GuildPipelineMask.UpdateLayer, m_currIntent);
			});
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteMountainChapterTimes:
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_Mountain, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Mountain);
				return false;
			}
			Pause();
			CaveRaidSelectUITask.StartTask(m_currIntent);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_HaveSoulStone:
			BagUITask.StartTask(m_currIntent, BagType.BagType_Soul);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_ComposeSeal:
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_ItemComposeEnchantment, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ItemComposeEnchantment);
				return false;
			}
			ComposeUITask.StartTask(m_currIntent, null, ComposeUIMode.Compose, ComposeDisplayType.Enchant);
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueMission:
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_Diary, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Diary);
				return false;
			}
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_CliqueManual, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CliqueManual);
				return false;
			}
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_BambooRoom, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_BambooRoom);
				return false;
			}
			if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_CliqueManual))
			{
				return false;
			}
			if (!CampMapTask.IsActive)
			{
				Close(() =>
				{
					CommonUITask.Instance.EnterCamp(() =>
					{
						StartCampCliqueManualUITask();
						return true;
					});
				});
			}
			else
			{
				Close(() =>
				{
					StartCampCliqueManualUITask();
				});
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CompletedHalloweenNums:
			if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_Halloween, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Halloween);
				return false;
			}
			if (!CampMapTask.IsActive)
			{
				Close(() =>
				{
					CommonUITask.Instance.EnterCamp(() =>
					{
						CharacterSlotSetting characterSlotSetting = CampMapTask.Instance.FindCharacterSlotSettingBySlotType(CampSlotType.CampSlotType_DreamSeal);
						if (characterSlotSetting != null && characterSlotSetting.Character != null)
						{
							characterSlotSetting.Character.OnInteraction();
						}
						return true;
					});
				});
			}
			else
			{
				Close(() =>
				{
					CharacterSlotSetting characterSlotSetting = CampMapTask.Instance.FindCharacterSlotSettingBySlotType(CampSlotType.CampSlotType_DreamSeal);
					if (characterSlotSetting != null && characterSlotSetting.Character != null)
					{
						characterSlotSetting.Character.OnInteraction();
					}
				});
			}
			return true;
		default:
			return false;
		}
	}

	private void OnBuyEnergyCallBack(int _1)
	{
		m_mainCtrl.UpdateView(false);
	}

	private void RegisterEvent()
	{
		UnRegisterEvent();
		PlayerContext.EventOnMissionCompletedConfirmAck += OnMissionCompletedConfirmAck;
		PlayerContext.EventOnNoviceMissionReceiveRewardAck += OnNoviceRewardGetAck;
		PlayerContext.EventOnNoviceMissionReceiveExtraRewardAck += OnNoviceRewardGetAck;
		PlayerContext.EventOnPlayerInfoInitEnd += PlayerContext_OnPlayerInfoInitEnd;
	}

	private void UnRegisterEvent()
	{
		PlayerContext.EventOnMissionCompletedConfirmAck -= OnMissionCompletedConfirmAck;
		PlayerContext.EventOnNoviceMissionReceiveRewardAck -= OnNoviceRewardGetAck;
		PlayerContext.EventOnNoviceMissionReceiveExtraRewardAck -= OnNoviceRewardGetAck;
		PlayerContext.EventOnPlayerInfoInitEnd -= PlayerContext_OnPlayerInfoInitEnd;
	}

	private void PlayerContext_OnPlayerInfoInitEnd()
	{
		if (State == TaskState.Running)
		{
			UpdateView();
		}
	}

	private void StartCampCliqueManualUITask()
	{
		CampCliqueManualUITask.StartUITask(m_currIntent, () =>
		{
			CampBookUITask.StartUITask(m_currIntent, GameFunctionType.GameFunctionType_BambooRoom);
			WorldMapUITask.Instance.Pause();
			UIUtility.FindUITaskWithType(typeof(CampCliqueManualUITask))?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
		});
	}

	private void PlayUIProcessSafe(UIProcess _1, Action<UIProcess, bool> _1 = null)
	{
		if (_1 != null)
		{
			PlayUIProcess(_1, _1: true, _1);
		}
	}
}
