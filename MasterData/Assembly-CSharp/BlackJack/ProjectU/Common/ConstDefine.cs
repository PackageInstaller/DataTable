namespace BlackJack.ProjectU.Common;

public static class ConstDefine
{
	public const string m_normalIdleTrigger = "NormalIdleTrigger";

	public const string m_blendIdleTrigger = "BlendIdleTrigger";

	public const string m_cutIdleTrigger = "CutIdleTrigger";

	public const string m_cutIdleImmTrigger = "CutIdleImmTrigger";

	public const string m_resetPoseTrigger = "ResetPose";

	public const string m_selectAnnounceTrigger = "SelectAnnounce";

	public const string m_normalIdleAnimName = "NormalIdle";

	public const string m_combatIdleAnimName = "Combat_Idle";

	public const string m_guardIdleAnimName = "GuardIdle";

	public static string m_combatAttackStateName = "Combat_Attack";

	public static string m_combatFightBackStateName = "Combat_FightBack";

	public static string m_combatDoubleAttackStateName = "Combat_DoubleHit";

	public static string m_combatChaseAttackStateName = "Combat_ChaseHit";

	public static string m_combatPreOnHitAttackStateName = "Combat_PreOnHitAttack";

	public static string m_combatAnnounceStateName = "Combat_Announce";

	public static string m_combatTakeAttackStateName = "Combat_TakeAttack";

	public static string m_combatDyingTakeAttackStateName = "Combat_DyingTakeAttack";

	public static string m_combatForwardStateName = "Combat_ReturnForward";

	public static string m_combatBackStateName = "Combat_ReturnBack";

	public static string m_combatOnHitStateName = "Combat_DummyOnHit";

	public static string m_combatOnHitTurnStateName = "Combat_OnHitTurn";

	public static string m_combatOnHitBlockTurnStateName = "Combat_OnHitBlockTurn";

	public static string m_combatDyingOnHitStateName = "Combat_DyingOnHit";

	public static string m_combatDummyStateName = "Combat_Dummy";

	public const string m_normalIdleStateName = "Idle.NormalIdle";

	public const string m_combatIdleStateName = "Idle.Combat_Idle";

	public static string m_dummyStateName = "Dummy";

	public static string m_dummyExtraStateName = "DummyExtra";

	public static string m_dummyClipName = "Dummy";

	public static string m_dummyExtraClipName = "DummyExtra";

	public static string m_onHitStateName = "OnHit";

	public static string m_deadStateName = "Dead";

	public static string m_dyingStateName = "Dying";

	public static string m_dyingDeadStateName = "DyingDead";

	public static string m_revivalStateName = "Revival";

	public const float m_commonFadeTime = 0.2f;

	public static string m_combatDeadAnimationClipName = "Combat_DeadRootMotion";

	public static string m_dyingAnimationClipName = "Dying";

	public static string m_hitAnimationClipName = "Combat_Dummy";

	public static string m_hitBlockAnimationClipName = "Combat_Dummy_Block";

	public static string m_announceAnimationClipName = "Combat_Announce";

	public static string m_sceneOnHitAnimationClipName = "OnHit";

	public static string m_combatForwardClipName = "Combat_ReturnForwardRootMotion";

	public static string m_combatBackClipName = "Combat_ReturnBackRootMotion";

	public static string m_combatPreOnHitAttackClipName = "Combat_PreOnHitAttack";

	public static string m_deadClipName = "Dead01";

	public static string m_combatDeadClipName = "Combat_DeadRootMotion";

	public static string m_combatAnnounceClipName = "Combat_Announce";

	public static string m_combatTakeAttackClipName = "Combat_TakeAttackRootMotion";

	public static string m_guardClipName = "Guard";

	public static string m_returnBackClipName = "Combat_ReturnBack";

	public static string m_returnForwardClipName = "Combat_ReturnForward";

	public static string m_selectAnnounceClipName = "SelectAnnounce";

	public static string m_cooperateAttackInAnimationClipName = "Combat_CooperateAttackIn";

	public static string m_cooperateAttackOutAnimationClipName = "Combat_CooperateAttackOut";

	public static int m_commonHitEfx = 26800004;

	public static string[] SmokeTagNameArray = new string[2] { "playDustEfx", "OnHit_DustEfx" };

	public static string[] HitTagNameArray = new string[1] { "OnHit_HitEfx" };

	public static string m_battleUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleUIPrefab.prefab";

	public static string m_battleVoteRetreatUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/VoteRetreatUIPrefab.prefab";

	public static string m_battleDanmuUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleDanmuDisplayUIPrefab.prefab";

	public static string m_combatBloodUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/CombatBloodUIPrefab.prefab";

	public static string m_combatUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/CombatUIPrefab.prefab";

	public static string m_loadingUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LoadingPrefab_ABS/LoadingPrefab.prefab";

	public static string m_commonLoadingUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LoadingPrefab_ABS/CommonLoadingUIPrefab.prefab";

	public static string m_arenaLoadingUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ArenaPrefab_ABS/ArenaAgainstLoadingUIPrefab.prefab";

	public static string m_topArenaLoadingUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/TopArenaAgainstLoadingUIPrefab.prefab";

	public static string m_souShenPvpLoadingUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPVPPrefab_ABS/SearchGodPVPUIPrefab.prefab";

	public static string m_levelSelectUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LevelSelectUI/LevelSelectUIPrefab03.prefab";

	public static string m_levelDescUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LevelSelectUI/LevelDesUI.prefab";

	public static string m_formationUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleFormationUIPrefab.prefab";

	public static string m_battleActionUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleActionUIPrefab.prefab";

	public static string m_formationConfirmTipUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/PreWarTipUIPrefab.prefab";

	public static string m_formationActorInfoUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/FormationActorInfoPrefab.prefab";

	public static string m_tipWindowUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/TipWindowUIPrefab.prefab";

	public static string m_loginUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LoginPrefab_ABS/LoginUIPrefab.prefab";

	public static string m_loginUIResPathOB1 = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LoginPrefab_ABS/LoginUIPrefabOB1.prefab";

	public static string m_serverListUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LoginPrefab_ABS/ChooseServerUIPrefab.prefab";

	public static string m_annoucementUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LoginPrefab_ABS/LoginAnnouncementUIPrefab.prefab";

	public static string m_playerInfoUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/PlayerInfoPrefab_ABS/PlayerInfoUIPrefab.prefab";

	public static string m_changeNameUIResPath = "Assets/GameProject/RuntimeAssets/UI/Worldmap/UI/ChangeNameUIPrefab.prefab";

	public static string m_playerSettingUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefabNew_ABS/SetupUIPrefab.prefab";

	public static string m_uploadLogSelectUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefabNew_ABS/LogSelectBoxUIPrefab.prefab";

	public static string m_playerChangeUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/PlayerInfoPrefab_ABS/HeadFrameUIPrefab.prefab";

	public static string m_playerHeadSuitUseBoxUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/PlayerInfoPrefab_ABS/SetUseBoxUIPrefab.prefab";

	public static string m_bagResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BagPrefab_ABS/BagListUIPrefab.prefab";

	public static string m_bagGiftResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BagPrefab_ABS/BagGiftUIPrefab.prefab";

	public static string m_bagItemDescResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/BagItemDescUIPrefab.prefab";

	public static string m_bagFullTipResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BagPrefab_ABS/BagTipUIPrefab.prefab";

	public static string m_energyDescResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WorldPrefab_ABS/EnegryDescUIPrefab.prefab";

	public static string m_levelDetailResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WorldPrefab_ABS/StoryReviewUIPrefab.prefab";

	public static string m_enterScenarioUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MainStoryImage_ABS/MainStoryUIPrefab.prefab";

	public static string m_smallScenarioUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WorldPrefab_ABS/EncounterUIPrefab.prefab";

	public static string m_newFuncUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WorldPrefab_ABS/NewEventOpenUIPrefab.prefab";

	public static string m_newEventUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CampPrefab_ABS/CampNewTaskUIPrefab.prefab";

	public static string m_platformAppraiseUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/IOSScorePrefab_ABS/IOSScorePrefab.prefab";

	public static string m_buffInfoUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BuffDescListUIPrefab.prefab";

	public static string m_characterResPath = "Assets/GameProject/RuntimeAssets/UI/CharacterUI/Prefab/CharacterUIPrefab.prefab";

	public static string m_messageBoxResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefabNew_ABS/MessageBoxUIPrefab.prefab";

	public static string m_battleMenuResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleDetailUIPrefab.prefab";

	public static string m_achievementResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/AchievenmentUIPrefab.prefab";

	public static string m_lootBoxResPath = "Assets/GameProject/RuntimeAssets/UI/Common/Prefab/LootBoxUIPrefab.prefab";

	public static string m_battleResultResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleResultUIPrefab.prefab";

	public static string m_battleResultChallengeRefreshResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BossChallengePrefab_ABS/ChangeTeamUIPrefab.prefab";

	public static string m_achievementGainResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/AchCompleteUIPrefab.prefab";

	public static string m_achievementItemResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/AchItemUIPrefab.prefab";

	public static string m_delegateResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MountainsAndRiversPrefab_ABS/MountainsAndRiversUIPrefab.prefab";

	public static string m_delegateDispatchResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MountainsAndRiversPrefab_ABS/DelegationUIPrefab.prefab";

	public static string m_delegateDispatchStartResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MountainsAndRiversPrefab_ABS/DelegationStartUIPrefab.prefab";

	public static string m_delegateDispatchDetailResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MountainsAndRiversPrefab_ABS/DispatchPanelPrefab.prefab";

	public static string m_delegateShopPreviewResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MountainsAndRiversPrefab_ABS/ReputationStoreUIPrefab.prefab";

	public static string m_prestigeLevelUpResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MountainsAndRiversPrefab_ABS/PrestigeLevelUpUIPrefab.prefab";

	public static string m_arenaLevelUpResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/ArenaLevelUpUIPrefab.prefab";

	public static string m_unchartedRootResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/UnchartedUIPrefab.prefab";

	public static string m_unchartedMaterialResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/LighthasmUIPrefab.prefab";

	public static string m_unchartedBossResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/MonsterUIPrefab.prefab";

	public static string m_unchartedExpResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/ExpInstanceUIPrefab.prefab";

	public static string m_unchartedMoneyResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/SeaArrestUIPrefab.prefab";

	public static string m_unchartedMoneySweepResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/SeaArrestTipUIPrefab.prefab";

	public static string m_unchartedBlessTipResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/BlessingUIPrefab.prefab";

	public static string m_sweepResultResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleSweepResultNewUIPrefab.prefab";

	public static string m_sweepResultResDetailPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/SweepDetailDescUIPrefab.prefab";

	public static string m_unchartedMoneyResultResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SeaArrestBattleResultUIPrefab.prefab";

	public static string m_arenaResultResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ArenaPrefab_ABS/ArenaSweepResultUIPrefab.prefab";

	public static string m_peakArenaResultDrawResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/TopArenaResultDrawUIPrefab.prefab";

	public static string m_peakArenaResultBo3ResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/TopArenaResultBO3UIPrefab.prefab";

	public static string m_peakArenaResultBo3WatchResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/TopArenaResultBO3WatchUIPrefab.prefab";

	public static string m_peakArenaResultRewardResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/TopArenaResultScoreUIPrefab.prefab";

	public static string m_peakArenaResultFinalWinResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/ToparenaContestWinUIPrefab.prefab";

	public static string m_peakArenaResultFinalEndResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/ToparenaContestEndUIPrefab.prefab";

	public static string m_simpleResultResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/ArenaReplayResultUIPrefab.prefab";

	public static string m_battleWinResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleWinUIPrefab.prefab";

	public static string m_battleResultExpResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/ExpResultUIPrefab.prefab";

	public static string m_battleResultRewardResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/RewardUIResultPrefab.prefab";

	public static string m_battleFailedResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleFailedUIPrefab.prefab";

	public static string m_loginQueueResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefabNew_ABS/LoginQueueUIPrefab.prefab";

	public static string m_teamUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TeamPrefab_ABS/TeamUIPrefab.prefab";

	public static string m_teamModifyUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TeamPrefab_ABS/TeamModifyUIPrefab.prefab";

	public static string m_teamReadyUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TeamPrefab_ABS/EnterTeamPrefab.prefab";

	public static string m_teamInviteListUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TeamPrefab_ABS/TeamInviteListUIPrefab.prefab";

	public static string m_entrustResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/EntrustDetailUIPrefab.prefab";

	public static string m_entrustTipResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/EntrustTipsUIPrefab.prefab";

	public static string m_caveRaidSelectResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/CaveRaidSelectUIPrefab.prefab";

	public static string m_caveRaidRewardPreviewResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/CaveRaidRewardPreviewUIPrefab.prefab";

	public static string m_caveRaidBuyResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/CaveRaidBuyUIPrefab.prefab";

	public static string m_caveRaidCollectionResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/CaveRaidCollectionUIPrefab.prefab";

	public static string m_caveRaidLevelInfoResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/CaveRaidLevelInfoUIPrefab.prefab";

	public static string m_caveRaidResultResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/CaveRaidResultUIPrefab.prefab";

	public static string m_caveRaidScrollResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/CaveRaidScrollUIPrefab.prefab";

	public static string m_caveRaidShopResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/CaveRaidShopUIPrefab.prefab";

	public static string m_caveRaidPrayResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/CaveRaidWishUIPrefab.prefab";

	public static string m_caveRaidRewardFlyResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/CaveRaidRewardFlyUIPrefab.prefab";

	public static string m_moziRoadResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/MoZiDao/MoZiDaoUIPrefab.prefab";

	public static string m_moziRoadLevelInfoResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/MoZiDao/MoZiDaoStageInfoUIPrefab.prefab";

	public static string m_moziRoadSelectSkillResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/MoZiDao/MoZiDaoItemDescUIPrefab.prefab";

	public static string m_moziRoadRewardResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/MoZiDao/MoZiDaoRewardPreviewUIPrefab.prefab";

	public static string m_moziRoadMissionResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/MoZiDao/MoZiDaoMissionUIPrefab01.prefab";

	public static string m_moziRoadGotUnitResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/MoZiDao/MoZiDaoTipsUIPrefab.prefab";

	public static string m_moziRoadUnitDescResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/MoZiDao/MoZiDaoItemSimpleDescUIPrefab.prefab";

	public static string m_xuanHaiYaoResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/XuanHaiYao/XuanHaiYaoUIPrefab.prefab";

	public static string m_xuanHaiYaoLevelInfoResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/XuanHaiYao/XuanHaiYaoStageInfoUIPrefab.prefab";

	public static string m_xuanHaiYaoSelectSkillResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/XuanHaiYao/XuanHaiYaoItemDescUIPrefab.prefab";

	public static string m_xuanHaiYaoRewardResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/XuanHaiYao/XuanHaiYaoRewardPreviewUIPrefab.prefab";

	public static string m_xuanHaiYaoMissionResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/XuanHaiYao/XuanHaiYaoMissionUIPrefab.prefab";

	public static string m_xuanHaiYaoGotUnitResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/XuanHaiYao/XuanHaiYaoTipsUIPrefab.prefab";

	public static string m_xuanHaiYaoUnitDescResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/XuanHaiYao/XuanHaiYaoItemSimpleDescUIPrefab.prefab";

	public static string m_tianJingShaResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/TianJingSha/TianJingShaUIPrefab.prefab";

	public static string m_tianJingShaLevelInfoResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/TianJingSha/TianJingShaStageInfoUIPrefab.prefab";

	public static string m_tianJingShaSelectSkillResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/TianJingSha/TianJingShaItemDescUIPrefab.prefab";

	public static string m_tianJingShaRewardResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/TianJingSha/TianJingShaRewardPreviewUIPrefab.prefab";

	public static string m_tianJingShaMissionResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/TianJingSha/TianJingShaMissionUIPrefab.prefab";

	public static string m_tianJingShaGotUnitResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/TianJingSha/TianJingShaTipsUIPrefab.prefab";

	public static string m_tianJingShaUnitDescResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/TianJingSha/TianJingShaItemSimpleDescUIPrefab.prefab";

	public static string m_replayResultResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/ArenaBattleRePlayPrefab.prefab";

	public static string m_soushenReplayResultResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/ArenaBattleRePlayPrefabNew.prefab";

	public static string m_peakArenaGradeUpResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/TopArenaLevelUpPrefab.prefab";

	public static string m_peakArenaBanPickResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/TopArenaBanickPrefab.prefab";

	public static string m_peakArenaBanPickEndResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/TopArenaAgainstLoadingUIPrefabNew.prefab";

	public static string m_peakArenaBuildTeamResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/TopArenaMyTeamPrefab.prefab";

	public static string m_peakArenaHeroDetailsResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/TopArenaHeroDetailUIPrefab.prefab";

	public static string m_guideResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/GuideUIPrefab.prefab";

	public static string m_guideGMResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/GuideGMUIPrefab.prefab";

	public static string m_selectCardResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SelectCardPrefab_ABS/SelectCardUIPrefab.prefab";

	public static string m_characterWeaponResPath = "Assets/GameProject/RuntimeAssets/UI/WeaponUI/WeaponUIPrefab.prefab";

	public static string m_chatUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ChatPrefab_ABS/ChatUIPrefab.prefab";

	public static string m_emotionUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/EmotionUIPrefab.prefab";

	public static string m_chatReportUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/ReportUIPrefab.prefab";

	public static string m_gmUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/GmPrefab_ABS/GmUIPrefab.prefab";

	public static string m_gmHeroUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/GmPrefab_ABS/GmHeroUIPrefab.prefab";

	public static string m_gmBagUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/GmPrefab_ABS/GmBagUIPrefab.prefab";

	public const string m_gmConfigDataUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/GmPrefab_ABS/GmConfigDataUIPrefab.prefab";

	public static string m_bagItemResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/CommonItemIconUIPrefab.prefab";

	public static string m_skinItemResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/SkinIconUIPrefab.prefab";

	public static string m_rewardItemWithTagResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/RewardItemWithTagUIPrefab.prefab";

	public static string m_soulItemResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/SoulItemUIPrefab.prefab";

	public static string m_equiptItemResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/EquipItemUIPrefab.prefab";

	public static string m_weaponItemResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/WeaponItemUIPrefab.prefab";

	public static string m_selectSkillResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/SkillChangeUIPrefab.prefab";

	public static string s_selectSoulStonePackResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/SoulStoneChangeUIPrefab.prefab";

	public static string s_selectAccessoriesResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/EquipChangeUIPrefab.prefab";

	public static string m_skillDescResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/SkillDescUIPrefab.prefab";

	public static string m_skillItemResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/SkillItemUIPrefab.prefab";

	public static string m_soulGroupDescResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/SoulGroupDescInfoPrefab.prefab";

	public const string m_abyssOfSoulPrefabResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/AybssOfSoul_ABS/AbyssOfSoulMainUIPrefab.prefab";

	public const string m_abyssOfSoulRankPrefabResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/AybssOfSoul_ABS/AbyssOfSoulRankUIPrefab.prefab";

	public const string m_abyssOfSouLRaidPrefabResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/AybssOfSoul_ABS/AbyssRaidUIPrefab.prefab";

	public const string m_catBlindBoxPrefabResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CatBoxPrefab_ABS/CatBoxMainUIPrefab.prefab";

	public const string m_catBlindBoxRewardPreviewPrefabResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CatBoxPrefab_ABS/CatDescUIPrefab.prefab";

	public const string m_summonGiftPrefabResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SelectCardPrefab_ABS/SummonGiftPrefab.prefab";

	public static string m_riftResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/RiftPrefab_ABS/RiftLevelUIPrefab.prefab";

	public static string m_riftWorldResPath = "Assets/GameProject/RuntimeAssets/UI/RiftMapPrefab/RiftMapUIPrefab.prefab";

	public static string m_riftWorldChapterPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/RiftPrefab_ABS/RiftChapterUIPrefab.prefab";

	public static string m_itemForgeResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/ItemForgeUIPrefabNew.prefab";

	public static string m_soulInsertResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/InsetUIPrefabNew.prefab";

	public static string m_soulIntensifyResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/SoulIntensifyUIPrefabNew.prefab";

	public static string m_soulProprefineResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/SoulCondenseUIPrefab.prefab";

	public static string m_characterItemResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/HeroItemUIPrefab.prefab";

	public static string m_characterBreakResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/BreakEffectUIPrefab.prefab";

	public static string m_characterEnchantingDescUResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/EnchantingDescUIPrefab.prefab";

	public static string m_weaponManualResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/WeaponManualUIPrefab.prefab";

	public static string m_destinyheroiconResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/HeroItemUIPrefab.prefab";

	public static string m_arenaDefendResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ArenaPrefab_ABS/ArenaDefendActorOrderUIPrefab.prefab";

	public static string m_missionResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MissionPrefab_ABS/MissionUIPrefab.prefab";

	public static string m_signResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/SignUIPrefab.prefab";

	public static string m_mailResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MailPrefab_ABS/MailUIPrefab.prefab";

	public static string m_characterCreateUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CreatePlayerPrefab_ABS/CreatePlayerUIPrefab.prefab";

	public static string m_composeUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SmeltPrefab_ABS/SmeltUIPrefab.prefab";

	public static string m_diaryUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CampPrefab_ABS/CampDiaryUIPrefab.prefab";

	public static string m_diaryLevelUpUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CampPrefab_ABS/KnowledgeLevelUpUIPrefab.prefab";

	public static string m_teamLevelUpUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/TeamLevelUpUIPrefab.prefab";

	public static string m_previewRewardUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/PreviewRewardUIPrefab.prefab";

	public static string m_buyEnergyUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/BuyEnegryUIPrefabPanel.prefab";

	public static string m_addTicketUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/AddEnegryUIPrefab.prefab";

	public static string m_showRewardUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/RewardUIPrefab.prefab";

	public static string m_playerCardUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/PlayerInfoPrefab_ABS/PlayerCardPrefab.prefab";

	public static string m_campBookUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CampPrefab_ABS/CampBookUIPrefab.prefab";

	public static string m_campBookBottomUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CampPrefab_ABS/CampBookBottomUIPrefab.prefab";

	public static string m_campLiftRecordUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CampPrefab_ABS/LiftRecordBookInfoUIPrefab.prefab";

	public static string m_functionAchUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WorldPrefab_ABS/AchievementBoxUIPrefab.prefab";

	public static string m_characterSkinItemResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/HeroSkinItemUIPrefab.prefab";

	public static string m_characterSkinCurrencyItemResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/HeroSkinItemHead_Item.prefab";

	public static string m_xianJianShiLiPoEntryUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XianJianQiXia_ABS/ShilipoEntryUIPrefab.prefab";

	public static string m_xianJianShiLiPoGameUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XianJianQiXia_ABS/ShilipoGameUIPrefab.prefab";

	public static string m_tianLuNaCaiEntryUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFestivalPrefab_ABS/TianlunacaiEntryUIPrefab.prefab";

	public static string m_tianLuNaCaiGameUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFestivalPrefab_ABS/TianlunacaiGameUIPrefab.prefab";

	public static string m_activityCatDiceUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/AcitivtyPrefab_ABS/CatDiceUIPrefab.prefab";

	public static string m_activityCatDiceExchangeUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/AcitivtyPrefab_ABS/CatDiceTreasurePrefab.prefab";

	public static string m_activityCatDiceRecordUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/AcitivtyPrefab_ABS/CatDiceRecordPrefab.prefab";

	public static string m_skinSignUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/BoardGroupPrefab.prefab";

	public static string m_XYSResultUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/XuanYuanRaidResultUIPrefab.prefab";

	public static string m_XYSTreasureCardUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/MagicBookUIPrefab.prefab";

	public static string m_XYSTeamDetailUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/XuanYuanSwordTeamDetailUIPrefab.prefab";

	public static string m_XYSCharacterSelectUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/ChoiceHeroUIPrefabNew.prefab";

	public static string m_springMusicSelectUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFestivalPrefab_ABS/SpringMusicSelectUIPrefa.prefab";

	public static string m_springMusicTipUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFestivalPrefab_ABS/SpringMusicTipUIPrefa.prefab";

	public static string m_springMusicResultUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFestivalPrefab_ABS/SpringMusicResultUIPrefab.prefab";

	public static string m_wushiNanSpine = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/wushi_ABS/wushi_Nan_ABS/wushi_Nan_Graphic_Prefab.prefab";

	public static string m_wushiNvSpine = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/wushi_ABS/wushi_Nv_ABS/wushi_Nv_Graphic_Prefab.prefab";

	public static string m_homeUpdateUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/HomeUpdateUIPrefab.prefab";

	public static string m_buildingUpdateUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/BuildingUpdateUIPrefab.prefab";

	public static string m_singleBuildingUpdateUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/SingleBuildingUpdateUIPrefab.prefab";

	public static string m_homeCommonUpgradeBtnUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/HomeCommonUpgradeButton.prefab";

	public static string m_homeCookingGameUIPrefab = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/HomeCookingGameUIPrefab.prefab";

	public static string m_homeCookingEntryUIPrefab = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/HomeCookingEntryUIPrefab.prefab";

	public static string m_homeCookingAchievementUIPrefab = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/HomeCookAchievementUIPrefab.prefab";

	public static string m_homeCookingMenuUIPrefab = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/HomeCookingManuUIPrefab.prefab";

	public static string m_homeCookingResultUIPrefab = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/HomeCookResultUIPrefab.prefab";

	public static string m_homeCookingIngredientDetailPrefab = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/CookStuffDetailUIPrefab.prefab";

	public static string m_homeMusicGameUIPrefab = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/HomeMusicGameUIPrefab.prefab";

	public static string m_homeTravelCarriageSpine = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/jiayuan_ABS/mache/mache_Graphic_Prefab.prefab";

	public static string m_baoQingTianJudgeUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/BaoQingTian_ABS/BaoQingTianReasoningUIPrefab.prefab";

	public const string m_common3CSkillAnnounceDrama = "Assets/GameProject/RuntimeAssets/Characters/Common_ABS/3CSkillAnnounceDrama.prefab";

	public const string m_soundDummyObjPath = "Assets/GameProject/RuntimeAssets/Characters/Common_ABS/DummySoundObj.prefab";

	public const string m_commonPullScreenDrama = "Assets/GameProject/RuntimeAssets/Characters/Common_ABS/PullScreenDrama.prefab";

	public const string m_levelRewardPreviewPanel = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/JiuRuTa/RewardsPreviewUIPrefab.prefab";

	public const string m_ArenaKnockoutsSituationMainUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/TopArenaKnockoutPrefab.prefab";

	public const string m_ArenaKnockoutsWatchBattlePanelUiResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/TopArenaInBattleUIPrefab.prefab";

	public const string m_panelTitlePrefab = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/JiangHu_ABS/JiangHuPanelTitleUIPrefab.prefab";

	public const string m_enchantmentSetPrefab = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/EquipProgramUIPrefabPanel.prefab";

	public static string m_tianDiZhanJiMainUIPrefab = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TiandizhanPrefab_ABS/TiandizhanjiMainUIPrefab.prefab";

	public static string m_soulItemListFilterPrefab = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/TongHunListPanel.prefab";

	public static string m_SoulFilterPanelV2Prefab = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/SortListPanel.prefab";

	public static string m_huanshouCrystalFilterPrefab = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuanShouPrefab_ABS/HuanShouFilterPanel.prefab";

	public const string EmptyULRBoxPrefabPath = "Assets/GameProject/RuntimeAssets/Scenes/DianCang01Series/Props_ABS/Prefabs/DianCang01_Box_03_Stc.prefab";

	public const string m_hotSpringGameTimeline = "Assets/GameProject/RuntimeAssets/Timeline/Timeline/Story/Timeline_WenQuan/Prefab/CutScene_WenQuan_01.prefab";

	public const string GridMatPathOfNormalDecal = "Assets/GameProject/RuntimeAssets/Materials_ABS/GridMaterial/GridMatPathOfNormalDecal.mat";

	public const string GridMatPathOfAimRange = "Assets/GameProject/RuntimeAssets/Materials_ABS/GridMaterial/GridMatPathOfAimRange.mat";

	public const string GridMatPathOfSelected = "Assets/GameProject/RuntimeAssets/Materials_ABS/GridMaterial/GridMatPathOfSelected.mat";

	public const string GridMatPathOfGuidePath = "Assets/GameProject/RuntimeAssets/Materials_ABS/GridMaterial/GridMatPathOfGuidePath.mat";

	public static string GridMatPathOfDangerRange = "Assets/GameProject/RuntimeAssets/Materials_ABS/GridMaterial/GridMatPathOfDangerRange.mat";

	public static string GridMatPathOfBounceDamageRange = "Assets/GameProject/RuntimeAssets/Materials_ABS/GridMaterial/GridMatPathOfSkill01.mat";

	public const string MineSetupArrowPath = "Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SetupArrowPrefab_Mine.prefab";

	public const string MineSetupPath = "Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SetupPrefab_Mine.prefab";

	public const string EnemySetupArrowPath = "Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SetupArrowPrefab_Enemy.prefab";

	public const string EnemySetupPath = "Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SetupPrefab_Enemy.prefab";

	public const string AttackableEffectPath = "Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/Attackable.prefab";

	public const string ActiveEffectPath = "Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/Activable.prefab";

	public const string ActiveSelectedEffectPath = "Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/Active.prefab";

	public const string SkillRangeRedPath = "Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SkillRangeOfRed.prefab";

	public const string SkillRangeBluePath = "Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SkillRangeOfBlue.prefab";

	public const string SkillRangeGreenPath = "Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SkillRangeOfGreen.prefab";

	public const string SkillDirPath = "Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SkillDirRange.prefab";

	public const string RedAimRangeGridEffectPath = "Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SkillRangeOfdiamond.prefab";

	public const string BlueAimRangeGridEffectPath = "Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SkillRangeOfdiamond2.prefab";

	public const string SpecialSkillSign1 = "Assets/GameProject/RuntimeAssets/FX/SkillFX_ABS/Hero1041/Prefab/PlayEFx_Hero1041_Caution.prefab";

	public const string MineGoldSetupPath = "Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SetupPrefab_Mine_Gold.prefab";

	public const string BattleLineRenderPrefabPath = "Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonFX_ABS/BattleLineRenderFX/Prefab/BattleLine.prefab";

	public const string SkillLandingPreviewLinePrefabPath = "Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonFX_ABS/BattleLineRenderFX/Prefab/BattleLinePreview.prefab";

	public const string SkillLandingPreviewMatPath = "Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Preview.mat";

	public const string MapResPath = "Assets/GameProject/RuntimeAssets/Scenes/{0}{1}{2}.unity";

	public const string MapResPathHeader = "Assets/GameProject/RuntimeAssets/Scenes/";

	public const string CinemachineCameraPrefabPath = "Assets/GameProject/RuntimeAssets/Scenes/CommonPrefab_ABS/CinemachineCameraPrefab.prefab";

	public const string FogOfWarPrefabPath = "Assets/GameProject/RuntimeAssets/Scenes/CommonPrefab_ABS/FogOfWarPrefab.prefab";

	public const string ImageGrayMatPath = "Assets/GameProject/RuntimeAssets/UI/Material/GrayUIMaterial.mat";

	public const string ImageGrayFilterPath = "Assets/GameProject/RuntimeAssets/Materials_ABS/UIMaterial/UIGrayFliter.mat";

	public const string ImageXCullPath = "Assets/GameProject/RuntimeAssets/Materials_ABS/UIMaterial/UIXCull.mat";

	public const string ImagexGrayCullPath = "Assets/GameProject/RuntimeAssets/Materials_ABS/UIMaterial/UIXCullGray.mat";

	public const string OnHitIceMatPath = "Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Ice.mat";

	public const string OnHitFireMatPath = "Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Fire.mat";

	public const string OnHitThunderMatPath = "Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Thunder.mat";

	public const string OnHitLightMatPath = "Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Light.mat";

	public const string OnHitDarkMatPath = "Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Dark.mat";

	public const string OnHitDuskMatPath = "Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Dusk.mat";

	public const string OnHitGodMatPath = "Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Aacred.mat";

	public const string OnHitDemonMatPath = "Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Demon.mat";

	public const string SummonMatPath = "Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Summon.mat";

	public const string ProjectUBattleCameraShakeAsset = "Assets/GameProject/RuntimeAssets/Noise_ABS/Presets/Noise/ProjectUBattleCameraShake.asset";

	public const int SceneActorDeadEffectId = 10000007;

	public const string SceneRectEclipseCornerPath = "Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonFX4_ABS/Fog_FX/Prefab/FX_FogHorn.prefab";

	public const string SceneRectEclipseEdgePath = "Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonFX4_ABS/Fog_FX/Prefab/FX_FogEdge.prefab";

	public const string CommonRarityNImg = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_N.png@Font_N";

	public const string CommonRarityRImg = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_R.png@Font_R";

	public const string CommonRaritySRImg = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_SR.png@Font_SR";

	public const string CommonRaritySSRImg = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_SSR.png@Font_SSR";

	public const string CommonRaritySRPImg = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_SR_P.png@Font_SR_P";

	public const string CommonRarityLLRImg = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_ULR.png@Font_ULR";

	public const string CommonAskNImage = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/N.png@N";

	public const string CommonAskRImage = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/R.png@R";

	public const string CommonAskSRImage = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/SR.png@SR";

	public const string CommonAskSSRImage = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/SSR.png@SSR";

	public const string CommonRarityNBg = "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_HeroN.png@Frame_HeroN";

	public const string CommonRarityRBg = "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_HeroR.png@Frame_HeroR";

	public const string CommonRaritySRBg = "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_HeroSR.png@Frame_HeroSR";

	public const string CommonRaritySSRBg = "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_HeroSSR.png@Frame_HeroSSR";

	public const string CommonRarityLLRBg = "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_HeroULR.png@Frame_HeroULR";

	public const string CommonItemNBg = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Pattern_SkillN.png@Pattern_SkillN";

	public const string CommonItemRBg = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Pattern_SkillR.png@Pattern_SkillR";

	public const string CommonItemSRBg = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Pattern_SkillSR.png@Pattern_SkillSR";

	public const string CommonItemSSRBg = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Pattern_SkillSSR.png@Pattern_SkillSSR";

	public const string CommonItemLLRBg = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Pattern_SkillSSR.png@Pattern_SkillSSR";

	public const string SongEvaluateR = "Assets/GameProject/RuntimeAssets/UI/UIImage/SpringFestivalImage_ABS/NoTag/Font_shangke.png@Font_shangke";

	public const string SongEvaluateSR = "Assets/GameProject/RuntimeAssets/UI/UIImage/SpringFestivalImage_ABS/NoTag/Font_chuchen.png@Font_chuchen";

	public const string SongEvaluateSSR = "Assets/GameProject/RuntimeAssets/UI/UIImage/SpringFestivalImage_ABS/NoTag/Font_tianlai.png@Font_tianlai";

	public const string EnergyIcon = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Icon/Icon_Physical.png@Icon_Physical";

	public const string EnergyBigIcon = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Icon/Icon_Physica3.png@Icon_Physica3";

	public const string EnergyMultipleIcon = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Icon/Icon_Physical_2.png@Icon_Physical_2";

	public const string ExpIcon = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Icon/Item_Exp.png@Item_Exp";

	public const string EmptyHeroIcon = "Assets/GameProject/RuntimeAssets/UI/UIImage/WorldImage_ABS/Pattern_EmptyHero.png@Pattern_EmptyHero";

	public static string[] StoreItemRarityBg = new string[4] { "Assets/GameProject/RuntimeAssets/UI/UIImage/StoreImage_ABS/Icon_quality01.png@Icon_quality01", "Assets/GameProject/RuntimeAssets/UI/UIImage/StoreImage_ABS/Icon_quality02.png@Icon_quality02", "Assets/GameProject/RuntimeAssets/UI/UIImage/StoreImage_ABS/Icon_quality03.png@Icon_quality03", "Assets/GameProject/RuntimeAssets/UI/UIImage/StoreImage_ABS/Icon_quality04.png@Icon_quality04" };

	public const string RankChampion = "Assets/GameProject/RuntimeAssets/UI/UIImage/TopArenaImage_ABS/Font_GuanJun.png@Font_GuanJun";

	public const string RankSecond = "Assets/GameProject/RuntimeAssets/UI/UIImage/TopArenaImage_ABS/Font_YaJun.png@Font_YaJun";

	public const string RankThird = "Assets/GameProject/RuntimeAssets/UI/UIImage/TopArenaImage_ABS/Font_JiJun.png@Font_JiJun";

	public const string EyeCharacter = "Assets/GameProject/RuntimeAssets/UI/UIImage/Icon/Property_ABS/EyeCharacter.png@EyeCharacter";

	public const string NormalSkillIcon = "Assets/GameProject/RuntimeAssets/UI/UIImage/Icon/Skill_ABS/Skill_Guard_1012.png@Skill_Guard_1012";

	public const string CharacterInnerEffect1 = "Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonUIFX_ABS/UIFx/Prefab/PlayEFx_ui_Fire01.prefab";

	public const string CharacterInnerEffect2 = "Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonUIFX_ABS/UIFx/Prefab/PlayEFx_ui_Fire02.prefab";

	public const string CharacterInnerEffect3 = "Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonUIFX_ABS/UIFx/Prefab/PlayEFx_ui_Fire03.prefab";

	public const string CharacterInnerEffect4 = "Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonUIFX_ABS/UIFx/Prefab/PlayEFx_ui_Fire04.prefab";

	public const string NeedPlayOpeningFormat = "NeedPlayOpening_{0}";

	public const string ReconnectCountFormat = "ReconnectCount_{0}";

	public const string ReconnectBattleIdFormat = "ReconnectBattleId_{0}";

	public const string AppraiseOverPrefName = "AppraiseOver";

	public const int ReconnectTryCount = 2;

	public const string m_makeMoneyBrozenCoinResPath = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/nacai_ABS/tongbi/tongbi_Graphic_Prefab.prefab";

	public const string m_makeMoneySilverCoinResPath = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/nacai_ABS/yinyuanbao/yinyuanbao_Graphic_Prefab.prefab";

	public const string m_makeMoneyGoldCoinResPath = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/nacai_ABS/jinyuanbao/jinyuanbao_Graphic_Prefab.prefab";

	public const string m_makeMoneyZhaDanResPath = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/nacai_ABS/zhadan/zhadan_Graphic_Prefab.prefab";

	public const string m_xianJianShiLiPoBuffBResPath = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/denglong1/denglong1_Graphic_Prefab.prefab";

	public const string m_xianJianShiLiPoBuffAResPath = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/denglong2/denglong2_Graphic_Prefab.prefab";

	public const string m_xianJianShiLiPoBuffDResPath = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/denglong3/denglong3_Graphic_Prefab.prefab";

	public const string m_xianJianShiLiPoBuffCResPath = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/denglong4/denglong4_Graphic_Prefab.prefab";

	public const string m_xianJianShiLiPoEnemyJiu = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/jiu/jiu_Graphic_Prefab.prefab";

	public const string m_xianJianShiLiPoEnemyMaoQiu = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/maoqiu/maoqiu_Graphic_Prefab.prefab";

	public const string m_xianJianShiLiPoEnemyYong = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/yong/yong_Graphic_Prefab.prefab";

	public const string m_xianJianShiLiPoEnemyMifeng = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/mifeng/mifeng_Graphic_Prefab.prefab";

	public const string m_xianJianShiLiPoIceBuffSpine = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/iceDebuff/iceDebuff_Graphic_Prefab.prefab";

	public const string m_xianJianShiLiPoHitBuffSpine = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/CriticalHit/CriticalHit_Graphic_Prefab.prefab";

	public const string m_m_XYSTreasureIconResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/MagicItemIconUIPrefab.prefab";

	public const string m_XYSHeroItemUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/XuanYuanSwordHeroItemUIPrefab.prefab";

	public const string m_XYSTreasureDesUIResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/TreasureDescUIPrefab.prefab";

	public const string AtlasEnchantmentBgR = "Assets/GameProject/RuntimeAssets/UI/UIImage/LinYanPu_ABS/Linyanpu_R.png@Linyanpu_R";

	public const string AtlasEnchantmentBgSR = "Assets/GameProject/RuntimeAssets/UI/UIImage/LinYanPu_ABS/Linyanpu_SR.png@Linyanpu_SR";

	public const string AtlasEnchantmentBgSSR = "Assets/GameProject/RuntimeAssets/UI/UIImage/LinYanPu_ABS/Linyanpu_SSR.png@Linyanpu_SSR";

	public const string AtlasHero3cSkillFrameFire = "Assets/GameProject/RuntimeAssets/UI/UIImage/LinYanPu_ABS/Linyanpu_30.png@Linyanpu_30";

	public const string AtlasHero3cSkillFrameIce = "Assets/GameProject/RuntimeAssets/UI/UIImage/LinYanPu_ABS/Linyanpu_28.png@Linyanpu_28";

	public const string AtlasHero3cSkillFrameThunder = "Assets/GameProject/RuntimeAssets/UI/UIImage/LinYanPu_ABS/Linyanpu_27.png@Linyanpu_27";

	public const string AtlasHero3cSkillFrameDark = "Assets/GameProject/RuntimeAssets/UI/UIImage/LinYanPu_ABS/Linyanpu_29.png@Linyanpu_29";

	public const string AtlasHero3cSkillFrameLight = "Assets/GameProject/RuntimeAssets/UI/UIImage/LinYanPu_ABS/Linyanpu_25.png@Linyanpu_25";

	public const string AtlasHero3cSkillFrameDusk = "Assets/GameProject/RuntimeAssets/UI/UIImage/LinYanPu_ABS/Linyanpu_26.png@Linyanpu_26";

	public const string AtlasHero3cSkillFrameGod = "Assets/GameProject/RuntimeAssets/UI/UIImage/LinYanPu_ABS/Linyanpu_Gold.png@Linyanpu_Gold";

	public const string AtlasHero3cSkillFrameDemon = "Assets/GameProject/RuntimeAssets/UI/UIImage/LinYanPu_ABS/Linyanpu_Demon.png@Linyanpu_Demon";

	public static string m_faBaoMainPrefab = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MagicWeaponPrefab_ABS/MagicMainPrefab.Prefab";

	public static string m_faBaoSkillIconPrefab = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MagicWeaponPrefab_ABS/MagicSkillIconPrefab.Prefab";

	public static string m_faBaoSoulSlotLittleIconPrefab = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MagicWeaponPrefab_ABS/MagicItemLittle.Prefab";

	public static string m_faBaoSoulSlotBigIconPrefab = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MagicWeaponPrefab_ABS/MagicWeaponItemBig.Prefab";

	public const string CultivationCharId = "c_id";

	public const string ExpressionMark = "#";

	public const int MRootUICanvasScale = 100;

	public const int SoulRecipePoolInfoId = 1;

	public const int FirstSceneId = 20100100;

	public const float WorldMapLoadingDelayTime = 1.1f;

	public const float CloseFadeInTime = 0f;

	public const int AchievementPtItemId = 405000010;

	public const int ResultActorEmptyId = 100100000;

	public const int DelegateSlotMaxCount = 4;

	public const int ALiangCharId = 100100000;

	public const int YuXiCharId = 100100200;

	public const int LanYiYiCharId = 100100700;

	public const int GMBingLiCharId = 199999999;

	public const int MAX_COMBAT_SPEED_COUNT = 3;

	public const int MAX_COMBAT_ANI_MODE_COUNT = 3;

	public const int MAX_NAME_COUNT = 8;

	public const int FootPrintItemId = 405000033;

	public const int UploadBattleLog = -110;

	public const int GameServerAuthLoginResultOK = 0;

	public const int GameServerAuthLoginResultUnknown = -1;

	public const int GameServerAuthLoginResultNotLoginable = -2;

	public const int GameServerAuthLoginResultNoGS = -3;

	public const int GameServerAuthLoginResultClientVersion = -4;

	public const int GameServerAuthLoginResultErrorFormat = -5;

	public const int GameServerAuthLoginResultSignature = -6;

	public const int GameServerAuthLoginResultRelogin = -7;

	public const int GameServerAuthLoginResultTestAccountError = -8;

	public const int GameServerAuthLoginResultAccountBan = -9;

	public const int GameServerAuthLoginResultGameServerPlayerCountMax = -10;

	public const int GameServerAuthLoginResultTokenTimeout = -11;

	public const int GameServerSessionLoginResultOK = 0;

	public const int GameServerSessionLoginResultUnknown = -1;

	public const int GameServerSessionLoginResultVerifyFail = -2;

	public const int GameServerSessionLoginResultWrongServer = -3;

	public const int GameServerSessionLoginResultLoginConflict = -4;

	public const int GameServerSessionLoginResultSessionTimeout = -5;

	public const int GameServerSessionLoginResultClientVersion = -6;

	public const int GameServerSessionLoginResultAccountBan = -7;

	public const int GameServerSessionLoginRetry = -8;

	public const int GameServerSessionLoginResultGameServerPlayerCountMax = -10;

	public const int GameServerSessionLoginResultGameServerInitError = -11;

	public const int GameServerSessionLoginQueueSignNotMatch = -12;

	public const int GameServerSessionLoginQueueSignExpired = -13;

	public const int LoginVideoId = 9999999;

	public const int LoginVideoId2 = 9999997;

	public static int ReinforceHeroNum = 3;
}
