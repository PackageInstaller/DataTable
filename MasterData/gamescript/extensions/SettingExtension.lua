local SettingExtension = {}
SettingExtension = {
  FreeTrial = {
    models = {
      "FreeTrialModel"
    },
    controllers = {
      "FreeTrialController"
    },
    views = {
      "FreeTrialView"
    }
  },
  login = {
    models = {
      "LoginCharacterCreateModel",
      "LoginServerSelectModel",
      "LoginAccountListModel"
    },
    controllers = {
      "LoginCharacterCreateController",
      "LoginServerSelectController",
      "LoginAccountListController"
    },
    views = {
      "LoginSetGenderView",
      "LoginSetNameView",
      "LoginServerSelectView",
      "LoginAccountListView",
      "LoginAccountNoteInputView"
    }
  },
  mail = {
    models = {"MailModel"},
    controllers = {
      "MailController"
    },
    views = {
      "MailView",
      "TreasureMailView"
    }
  },
  ArtCollection = {
    models = {
      "ArtCollectionModel",
      "ArtCollectionRewardModel"
    },
    controllers = {
      "ArtCollectionController"
    },
    views = {
      "ArtCollectionView",
      "ArtCollectionStoryView",
      "ArtCollectionCGView",
      "ArtCollectionOSTView",
      "OrganizationListView",
      "OrganizationDetailView",
      "CommonConceptView",
      "MainCGView",
      "CGBaseView",
      "SceneCGView",
      "CollectionActivityView",
      "ArtCollectionRewardView",
      "ArtCollectionLoginPVModifyView"
    }
  },
  task = {
    models = {
      "TaskModel",
      "TaskParentChildModel",
      "TaskHomeAchievementModel",
      "TaskDispatchModel"
    },
    controllers = {
      "TaskController",
      "TaskDispatchController"
    },
    views = {
      "TaskMainView",
      "TaskCareerView",
      "TaskSchoolView",
      "TaskHomeAchievementView",
      "TaskPlayerLevelView",
      "TaskDispatchView",
      "TaskDispatchAppointComp"
    }
  },
  bp = {
    models = {
      "BpModel",
      "BpTaskModel",
      "BpWeaponModel",
      "BpRewardModel",
      "BpExchangeLevelModel",
      "BpRechargeModel"
    },
    controllers = {
      "BpController"
    },
    views = {
      "BpMainView",
      "BpRechargeView",
      "BpReviewView",
      "BpRewardView",
      "BpTaskView",
      "BpWeaponView",
      "BpExchangeLevelView"
    }
  },
  guideNote = {
    models = {
      "GuideNoteModel"
    },
    controllers = {
      "GuideNoteController"
    },
    views = {
      "GuideNoteMainView",
      "GuideNoteTaskView",
      "GuideNoteDailyTaskView",
      "GuideNoteWeeklyTaskView",
      "GuideNoteAwakerStrengthView",
      "GuideNotePermTrainingView"
    }
  },
  stageInitialState = {
    models = {
      "StageInitialStateModel"
    },
    views = {
      "StageInitialStateDetailView"
    }
  },
  bag = {
    models = {
      "BagExtModel",
      "BagItemDetailsModel",
      "TrinketSortingModel"
    },
    controllers = {
      "BagController",
      "TrinketFilterController"
    },
    views = {"BagView"}
  },
  teamBuilding = {
    models = {
      "TeamTrinketModel",
      "TeamWeaponModel"
    },
    controllers = {
      "TeamTrinketControllers"
    },
    views = {
      "TeamWeaponEquipView",
      "TeamTrinketEquipView",
      "TrinketGroupDetailTipsView"
    }
  },
  trinkets = {
    models = {
      "TrinketModel",
      "AwakerTrinketExtModel",
      "EditTrinketSuitPlanModel",
      "TrinketBindModel"
    },
    controllers = {
      "AwakerTrinketController",
      "TrinketPlanEditController"
    },
    views = {
      "TrinketEquipedView",
      "TrinketSuitPlaneSavedView",
      "TrinketPlanEditView",
      "TrinketAutoRefineSuccessView",
      "TrinketAwakerBindView",
      "TrinketAwakerUnBindView",
      "TrinketBindConfirmView"
    }
  },
  weapons = {
    models = {
      "AwakerWeaponExtModel"
    },
    controllers = {
      "AwakerWeaponController"
    },
    views = {}
  },
  Emoji = {
    models = {"EmojiModel"},
    controllers = {
      "EmojiController"
    },
    views = {
      "EmojiView",
      "EmojiShowView"
    }
  },
  awakerTalent = {
    models = {
      "AwakerTalentExtModel"
    },
    controllers = {
      "AwakerTalentController"
    },
    views = {
      "AwakerPopupExchangeTipView"
    }
  },
  Copy = {
    models = {
      "CopyExtModel",
      "CopyMainModel",
      "CopySubplotGroupModel",
      "CopySettleModel",
      "CopyVindicateModel",
      "CopyStageDetailModel",
      "CopyStoryGuideModel",
      "CopyChapterModel"
    },
    controllers = {
      "CopyController",
      "CopyStageDetailController",
      "CopyChapterController"
    },
    views = {
      "CopyMainView",
      "CopyMainChapterView",
      "CopyLargeBranchView",
      "CopySmallBranchView",
      "SubplotGroupView",
      "CopySettleBaseView",
      "CopyVindicateView",
      "CopyAbyssSettleView",
      "CopyStageDetailView",
      "CopyStageAchievementView",
      "CopyRelicStrengthView",
      "SubplotAvgReviewView",
      "CopySpecialBranchView",
      "CopyStoryGuideView",
      "CopyAchieveView",
      "CopyStarView",
      "CopyProgressRewardView",
      "CopyRelicGroupView",
      "CopyChapterView"
    }
  },
  copyReview = {
    models = {
      "CopyRecordsModel"
    },
    controllers = {
      "CopyRecordsController"
    },
    views = {}
  },
  activity = {
    models = {
      "ActivityDrawPrizeModel",
      "BonusCardModel"
    },
    controllers = {
      "ActivityDrawPrizeController",
      "ActivityController"
    },
    views = {
      "ActivityDrawPrizePoolView",
      "ActivityDrawPrizeMainView",
      "ActivityDrawPrizeResultView"
    }
  },
  donationbox = {
    models = {
      "DonationBoxModel"
    },
    controllers = {
      "DonationBoxController"
    },
    views = {
      "DonationBoxView"
    }
  },
  alchemy = {
    models = {
      "AlchemyMainExtModel",
      "AlchemyExchangeExtModel",
      "AlchemyDecomposeBaseExtModel",
      "AlchemyCompositeExtModel",
      "AlchemyDecomposeTrinketExtModel",
      "AlchemyDecomposeWeaponExtModel",
      "AlchemyDecomposeItemExtModel"
    },
    controllers = {
      "AlchemyController"
    },
    views = {
      "AlchemyMainView",
      "AlchemyExchangeView",
      "AlchemyExchangeItemBagView",
      "AlchemyExchangeConfirmView",
      "AlchemyDecomposeBaseView",
      "AlchemyDecomposeConfirmView",
      "AlchemyCompositeView",
      "AlchemyCompositeConfirmView",
      "AlchemyDecomposeWeaponView",
      "AlchemyDecomposeTrinketView",
      "AlchemyDecomposeItemView"
    }
  },
  awaker = {
    models = {
      "AwakerVoiceModel",
      "AwakerSelectShowingModel"
    },
    controllers = {
      "AwakerVoiceController",
      "AwakerSelectShowingController"
    },
    views = {
      "AwakerPaintingView",
      "AwakerSelectShowingView",
      "AwakerCardAppearanceView"
    }
  },
  social = {
    models = {
      "SocialExtModel"
    },
    controllers = {
      "SocialController"
    },
    views = {
      "SocialRankView",
      "SocialAwakerChooseView"
    }
  },
  MainInterface = {
    models = {},
    controllers = {
      "RenameController"
    },
    views = {"RenameView"}
  },
  dungeons = {
    models = {
      "DungeonMainModel",
      "DungeonMaterialModel",
      "AbyssExtModel",
      "AbyssExtChallengeModel",
      "DailyChallengeModel",
      "SchoolTowerModel",
      "AssistFilterModel",
      "DungeonTaskDataModel"
    },
    controllers = {
      "DungeonMaterialController",
      "AbyssController",
      "DailyChallengeController",
      "SchoolTowerController"
    },
    views = {
      "DungeonsMainView",
      "DungeonMaterialView",
      "DungeonMaterailSubView",
      "DungeonsTrinketView",
      "DungeonMaterialCell",
      "AssistFilterListView",
      "DungeonBattleTeachingView",
      "AbyssView",
      "AbyssProgressRewardView",
      "AbyssChallengeView",
      "AbyssPassRecordView",
      "AbyssRankView",
      "DailyChallengeDifficultyView",
      "DailyChallengeView",
      "DailyWeekAchieveRewardView",
      "DailyWeekRewardView",
      "SchoolTowerView",
      "SchoolTowerDetailView",
      "UICompCustomDiff",
      "DungeonStatisticsView",
      "CopyBattleStatisticsView"
    }
  },
  awakerFilter = {
    models = {
      "AwakerFilterListModel"
    },
    controllers = {
      "AwakerFilterListController"
    },
    views = {
      "AwakerFilterListView"
    }
  },
  weekBoos = {
    models = {
      "WeekBossExtModel"
    },
    controllers = {
      "WeekBossController"
    },
    views = {
      "WeekBossView"
    }
  },
  storyReview = {
    models = {
      "StoryReviewModel"
    },
    controllers = {
      "StoryReviewController"
    }
  },
  public = {
    models = {
      "ItemUseSelectModel"
    },
    controllers = {
      "PublicUIController"
    },
    views = {
      "PropertiesTipsView",
      "AgeVerificationView",
      "RebirthChargeView",
      "PopAchievementTipsView",
      "InvestigatorLevelUpView",
      "CommonillustrateView",
      "PvpillustrateView",
      "ReqMaskView",
      "KeyMaskView",
      "ActiveSuccessView",
      "MarqueeView",
      "ItemUseSelectView",
      "FeatureUnlockView",
      "CommonCardKeyWorldDescView",
      "SimpleListView",
      "TimelineVideoUIAddView"
    }
  },
  pvpReplay = {
    models = {
      "PvpReplayDataModel"
    },
    controllers = {
      "PvpReplayController"
    },
    views = {
      "PvpReplayDataDetailView"
    }
  },
  pvpPassword = {
    models = {
      "PvpPasswordModel"
    },
    controllers = {
      "PvpPasswordController"
    },
    views = {
      "PvpPasswordCreateView",
      "PvpPasswordEnterView",
      "PvpPasswordJoinView",
      "PvpPasswordRoleListView",
      "PvpPasswordWaitingView"
    }
  },
  pvp = {
    models = {
      "PvpModel",
      "PvpDraftModel",
      "PvpMatchModel"
    },
    controllers = {
      "PvpController"
    },
    views = {
      "PvpDraftView",
      "PVPTrainCardSelectView"
    }
  },
  seasonRotation = {
    models = {
      "SeasonRotationModel",
      "DailyChallengeBoardEntryPanelModel"
    },
    controllers = {
      "SeasonRotationController"
    },
    views = {}
  },
  pvpCollection = {
    models = {
      "PvpCollectionModel",
      "PvpCollectionListModel"
    },
    controllers = {
      "PvpCollectionController"
    },
    views = {
      "PvpCollectionMainView",
      "PvpCollectionListView"
    }
  },
  pvpFriend = {
    models = {
      "PvpFriendModel"
    },
    controllers = {
      "PvpFriendController"
    },
    views = {
      "PvpFriendMatchListView",
      "PvpFriendMatchPopTipView",
      "PvpFriendMatchWaitView",
      "PvpFriendMatchWaitFormationView"
    }
  },
  pvpLobby = {
    models = {
      "PvpLobbyModel"
    },
    controllers = {
      "PvpLobbyController"
    },
    views = {
      "PvpLobbyMainView",
      "PvpLobbyMatchingView",
      "PvpLobbyMatchRstView",
      "PvpLobbyFightRecordView",
      "PvpLobbyRankView",
      "PvpLobbyReplayWaitView"
    }
  },
  pvpSettle = {
    models = {},
    controllers = {},
    views = {
      "PvpSettleVictoryView",
      "PvpSettleDefeatView",
      "PvpSettleDataView",
      "PvpSettleRankView"
    }
  },
  pvpTeam = {
    models = {
      "PvpTeamModel"
    },
    controllers = {
      "PvpTeamController"
    },
    views = {
      "PvpTeamBuildMainView",
      "PvpTeamBuildMainOnlyEditView",
      "PvpFriendGameTeamView",
      "PvpPasswordTeamView",
      "PvpTeamRenameView",
      "PvpTeamSingleBuildView",
      "PvpTeamMultiBuildView"
    }
  },
  battle = {
    models = {
      "BattleVoiceModel"
    },
    controllers = {
      "BattleVoiceController",
      "BattleCardDisplayController"
    },
    views = {}
  },
  comment = {
    models = {
      "CommentModel"
    },
    controllers = {
      "CommentController"
    },
    views = {}
  },
  invitation = {
    models = {
      "InvitationCodeModel"
    },
    controllers = {
      "InvitationCodeController"
    },
    views = {
      "InvitationCodeView",
      "InvitationPlayerView"
    }
  },
  setting = {
    models = {
      "SettingModel"
    },
    controllers = {
      "SettingController"
    },
    views = {
      "SettingMainView",
      "SettingRedemptionCodeView",
      "SettingDropGroupView",
      "CommunityJumpView",
      "CommunityRatingTipsView",
      "GratitudeView"
    }
  },
  gm = {
    models = {"GmModel"},
    controllers = {
      "GmController"
    },
    views = {
      "GmView",
      "GmEntryView",
      "GmParamView",
      "GmParamEquipView",
      "GmAccountJsonRenameView"
    }
  },
  careerLevel = {
    models = {
      "CareerLevelModel"
    },
    controllers = {
      "CareerLevelController"
    },
    views = {}
  },
  stage = {
    models = {"StageModel"},
    controllers = {
      "StageController"
    },
    views = {}
  },
  newMap = {
    models = {"MapModel"},
    controllers = {
      "MapController"
    },
    views = {}
  },
  rank = {
    models = {"RankModel"},
    controllers = {
      "RankController"
    },
    views = {
      "RankWorldBossView"
    }
  },
  christmas = {
    models = {
      "ChristmasFreeChooseGiftModel"
    },
    controllers = {
      "ChristmasFreeChooseGiftController"
    },
    views = {
      "ChristmasFreeChooseGiftView"
    }
  },
  railWay = {
    models = {
      "RailWayModel"
    },
    controllers = {
      "RailWayController"
    },
    views = {
      "RailWayTaskView"
    }
  },
  RedDot = {
    models = {
      "RedDotModel"
    },
    controllers = {
      "RedDotController"
    },
    views = {}
  },
  NetworkProfiler = {
    models = {},
    controllers = {},
    views = {
      "NetworkProfilerView"
    }
  },
  summon = {
    models = {
      "SummonPanelModel",
      "SummonCategorySelectModel"
    },
    controllers = {
      "SummonController",
      "SummonCategorySelectController"
    },
    views = {
      "SummonPriorityNotEnoughView",
      "SummonView",
      "SummonResultView",
      "SummonedAwakerView",
      "SummonSkinResultView",
      "SummonNewItemView",
      "SummonOptionalLimitView",
      "SummonSelectAwakerView",
      "SummonUpAwakerWeaponView",
      "SummonSkinResultNextView",
      "SummonCareerSelectView",
      "SummonIntroView",
      "SummonSelectLimitView"
    }
  },
  alertConfirm = {
    views = {
      "AlertConfirmView",
      "AlertConfirm2View",
      "AlertConfirm3View",
      "DailyTaskOverItemTipView",
      "ItemObtainedTipView"
    }
  },
  alertToolTips = {
    views = {
      "AlertToolTipsView",
      "AlertIconToolTipsView",
      "AlertIconToolBattleTipsView"
    }
  },
  featureBottomTips = {
    views = {
      "FeatureBottomTipsView"
    }
  },
  UIMask = {
    views = {"UIMaskView"}
  },
  popMsg = {
    views = {"PopMsgView"}
  },
  showReward = {
    views = {
      "ShowRewardView"
    }
  },
  levelUnlockRelic = {
    views = {
      "LevelUnlockRelicView"
    }
  },
  itemExpired = {
    models = {
      "ItemExpiredModel"
    },
    controllers = {
      "ItemExpiredController"
    },
    views = {
      "ItemExpiredView"
    }
  },
  replenishEnergy = {
    models = {
      "ReplenishEnergyModel"
    },
    controllers = {
      "ReplenishEnergyController"
    },
    views = {
      "ReplenishEnergyView"
    }
  },
  resonance = {
    models = {
      "ResonanceModel"
    },
    controllers = {
      "ResonanceController"
    },
    views = {
      "ResonanceMainView",
      "ResonanceResetConfirmView"
    }
  },
  itemBuy = {
    views = {
      "ItemBuyView"
    }
  },
  itemDetails = {
    models = {
      "ItemDetailsModel"
    },
    controllers = {
      "ItemDetailsController"
    },
    views = {
      "ItemDetailsView"
    }
  },
  itemUse = {
    models = {
      "AwakerLevelUpItemUseAwakerModel",
      "AwakerLevelUpItemUseModel"
    },
    controllers = {
      "ItemUseController"
    },
    views = {
      "ItemUseView",
      "EnergyItemUseView",
      "EnergyItemPayView",
      "AwakerLevelUpItemUseView"
    }
  },
  share = {
    controllers = {
      "ShareSummonController"
    },
    views = {
      "ShareSummonView",
      "ShareOneAwakerView",
      "ShareOneSkinView",
      "ShareOneWeaponView",
      "ShareTwoAwakerView",
      "ShareTwoWeaponView",
      "ShareAwakerAndWeaponView"
    }
  },
  Announcement = {
    models = {
      "AnnouncementModel"
    },
    controllers = {
      "AnnouncementController"
    },
    views = {
      "AnnouncementView"
    }
  },
  tutorialMain = {
    models = {
      "TutorialMainModel"
    },
    controllers = {
      "TutorialMainController"
    },
    views = {
      "TutorialMainView"
    }
  },
  tutorialSimple = {
    models = {
      "TutorialSimpleModel"
    },
    controllers = {
      "TutorialSimpleController"
    },
    views = {
      "TutorialSimpleView"
    }
  },
  tutorialPopTip = {
    models = {
      "TutorialPopTipModel"
    },
    controllers = {
      "TutorialPopTipController"
    },
    views = {
      "TutorialPopTipView"
    }
  },
  guide = {
    models = {"GuideModel"},
    controllers = {
      "GuideController"
    },
    views = {"GuideView"}
  },
  newbieGuide = {
    models = {
      "NewbieGuideModel"
    },
    controllers = {
      "NewbieGuideController"
    },
    views = {
      "NewbieGuideView",
      "NewbieGuideBattleView"
    }
  },
  FreeChoiceChest = {
    models = {
      "FreeChoiceChestDataModel"
    },
    controllers = {
      "FreeChoiceChestController"
    },
    views = {
      "FreeChoiceChestView"
    }
  },
  appearancePreview = {
    views = {
      "AppearancePreviewView"
    }
  },
  backTrack = {
    models = {
      "BackTrackSelectModel"
    },
    controllers = {
      "BackTrackController"
    },
    views = {
      "BackTrackSelectView",
      "BackTrackAwardPreviewView"
    }
  },
  KeeperSkill = {
    models = {
      "KeeperSkillModel"
    },
    controllers = {
      "KeeperSkillController"
    },
    views = {
      "KeeperSkillView",
      "KeeperSkillObtainView",
      "BattlePopupKeeperSkillTip"
    }
  },
  Pvp = {
    controllers = {
      "PvpReplayRoundController"
    },
    views = {
      "PvpBattleFailTip",
      "PvpBattleWinTip",
      "PvpReplayRoundView"
    }
  },
  WorldStage = {
    models = {
      "WorldStageMainModel"
    },
    controllers = {
      "WorldStageMainController"
    },
    views = {
      "WorldStageMainView",
      "WorldStageStarDetailView",
      "WorldStageBattleSettleTip",
      "WorldStageGetAwardTip",
      "WorldStageEnterView",
      "WorldStageOpeningAnim",
      "WorldStageRelicShowView",
      "WorldStageShopConfirmView",
      "WorldStageBattleRewardView",
      "WorldStageEventView",
      "WorldStageCardFlyView",
      "WorldStageNewShopView",
      "WorldStageBattleCardView",
      "WorldStageDescView",
      "WorldStageDailyChallengeDescView",
      "WorldStageCardViewEx",
      "WorldStageShopCardView",
      "WorldStageEventOptionView",
      "WorldStageRelicThreeSelectView",
      "WorldStageCardSelectView",
      "WorldStageRelicSelectView",
      "WorldStageSelectSingleCardView",
      "WorldStageCopyAwakerSelectionView"
    }
  },
  DiamondShop = {
    models = {
      "DiamondShopModel"
    },
    views = {
      "DiamondShopView",
      "DiamondDonateFundView"
    }
  },
  ChargeShop = {
    models = {
      "ChargeModel"
    },
    controllers = {
      "ChargeController"
    },
    views = {
      "ChargeView",
      "ChargeVoucherCostConfirmView"
    }
  },
  MainShop = {
    models = {
      "ShopExtModel",
      "MainShopModel"
    },
    controllers = {
      "MainShopController"
    },
    views = {
      "MainShopView",
      "ActivityShopView",
      "MainShopOneKeyPurchaseView",
      "MainShopSingleBuyConfirmView",
      "MainShopGiftBagBuyConfirmView",
      "MainShopLimitView",
      "MainShopEnergyMonthCardTips",
      "MainShopMonthCardRewardView"
    }
  }
}
return SettingExtension
