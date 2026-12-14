__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_LanguageConfig = readonly({
  LanguageConfig_24Resonance1_1_CN = {
    Text = "Randomly grant Orison to 2 Command Cards: \"(EnchantConfig.Arg1)\""
  },
  LanguageConfig_24Resonance1_2_CN = {
    Text = "Randomly grant Orison to 4 Command Cards: \"(EnchantConfig.Arg1)\""
  },
  LanguageConfig_24Resonance1_3_CN = {
    Text = "Gain 3 random Silver Relics"
  },
  LanguageConfig_24Resonance1_4_CN = {
    Text = "Gain 3 random Silver Relics or 1 random Golden Relic+"
  },
  LanguageConfig_2ndAnniversarySenderText_CN = {Text = "Ramona"},
  LanguageConfig_2ndAnniversaryText_CN = {
    Text = [[
No matter where you are, %player%.
Mythag has been trying to make a dimensional link, and perhaps we will see each other again soon.
Doll said she has pinpointed the dimension you are in, and I can't describe the joy it brings to my heart.
Even though I prefer clear, precise, and well-defined things, in this matter, any vague or even unrealistic hope is welcome.
I can hardly imagine a separation that will never lead to a reunion over a long wait.
If this time doesn't work, that's fine; next time, or the time after that, or a thousand times, no matter how many times it takes, all of us from Mythag will surely bring you back.
Although we are in two dimensions now, Mythag is still finding ways to gather some possibilities with Silver Technology to assist you. Please gather our past memories, create new memories, and let these gifts help you.
We all know you will definitely come back.
Because I am very good at waiting.]]
  },
  LanguageConfig_2ndAnniversaryTitleText_CN = {
    Text = "From the Other Shore"
  },
  LanguageConfig_2ndAnniversary_200DrawsText_CN = {
    Text = "Complete tasks to claim \"Luminous Core\" ×200!"
  },
  LanguageConfig_AbilityCard_Lock_CN = {
    Text = "Ability Sealed"
  },
  LanguageConfig_AboutToCompose_CN = {
    Text = "To be Synthesized"
  },
  LanguageConfig_AboutToDecompose_CN = {
    Text = "To be Dismantled"
  },
  LanguageConfig_AbyssAllClearanceChallengeScore_CN = {Text = "Total TP"},
  LanguageConfig_AbyssChallengeAwakerAssistRuleTitle_CN = {
    Text = "Support Instructions"
  },
  LanguageConfig_AbyssChallengeAwakerAssistRule_CN = {
    Text = [[
In the "D-Effect Zone," you can use 1 Combat Assist, and the Support Awakener and Wheel of Destiny will not be affected by the restriction rules. (The Keeper can view the detailed restriction rules in the Rules section of the D-Effect Zone.)
When resetting an Investigation team with a Support Awakener, you will regain 1 Combat Assist use.]]
  },
  LanguageConfig_AbyssChallengeBattleTips_CN = {
    Text = "*Once cleared, the Awakeners, Wheels of Destiny, and Posses cannot be deployed in other Regional D-Effect Zones."
  },
  LanguageConfig_AbyssChallengeEndTips_CN = {Text = "Ended"},
  LanguageConfig_AbyssChallengeHistoricalRecord_CN = {Text = "Extra"},
  LanguageConfig_AbyssChallengeObtainScore_CN = {
    Text = "Training Points:"
  },
  LanguageConfig_AbyssChallengePass_CN = {Text = "Cleared"},
  LanguageConfig_AbyssChallengePerfectPass_CN = {
    Text = "Perfect Clear"
  },
  LanguageConfig_AbyssChallengeRankNotOnTheList_CN = {Text = "Not Ranked"},
  LanguageConfig_AbyssChallengeRankPreviousPeriod_CN = {
    Text = "Previous Issue"
  },
  LanguageConfig_AbyssChallengeRankThisPeriod_CN = {Text = "This Issue"},
  LanguageConfig_AbyssChallengeResetTipsDateHour_CN = {
    Text = "Resets in {s1}d {s2}h"
  },
  LanguageConfig_AbyssChallengeResetTipsHourMinute_CN = {
    Text = "Resets in {s1}h {s2}m"
  },
  LanguageConfig_AbyssChallengeRevivalCostTips_CN = {
    Text = "You have less than 3 Emergency Gnosis. Proceed?"
  },
  LanguageConfig_AbyssChallengeRuleTitle_CN = {Text = "Rules"},
  LanguageConfig_AbyssChallengeScore_CN = {
    Text = "Total Points:"
  },
  LanguageConfig_AbyssChallengeStageClearance_CN = {Text = "Clear {s1}"},
  LanguageConfig_AbyssChallengeTipsTitle_CN = {Text = "Rules"},
  LanguageConfig_AbyssChallengeTipsV2_CN = {
    Text = "<Title:D-Effect Zone>\n\nThe D-Effect Zone is a high-difficulty gameplay system. Keepers need to flexibly assemble multiple challenge lineups to earn as many Training Points as possible and obtain more rewards.\n\n<Title:Basic Rules>\n\nThe D-Effect Zone is divided into 5 waves, each containing stages of varying difficulty levels.\nAfter clearing a stage, you can obtain the corresponding number of Training Points, which can be viewed in the stage details screen.\nOnce Training Points reach the specified requirements, in addition to claiming Silver and Black Offering, you can also obtain the rare materials Gnosis Fragment, Gnosis Primer and Refined Gnosis Fragment! These are mysterious Gnosis produced from the Black Pool deep beneath Mythag, capable of raising an Awakener's level cap up to level 90!\nThe D-Effect Zone periodically updates its stage content and rewards—generally once every 14 days. After the current period ends, any ongoing challenges from the previous period will immediately conclude, and unclaimed rewards will no longer be obtainable. Keepers, remember to complete and claim rewards in time~\n\n<Title:Special Rules>\n\nThe D-Effect Zone has its own unique restriction rules: the same Awakener and Posse, or Wheels of Destiny with the same name, cannot be fielded more than once. Keepers can flexibly choose their lineup for each challenge based on the starting Relics, enemies, and recommended level.\nAfter completing a challenge, if a Keeper finds a better combination, they can use the Reset function to reset the challenge lineup for the corresponding stage. After resetting, Awakeners, Posses, and Wheels of Destiny can be fielded again, but the Training Points earned from clearing that stage will also be deducted (this does not affect reward status).\nYou can use Support 1 time in the D-Effect Zone. The Support Awakener and Wheel of Destiny are not subject to the restriction rules. When resetting a challenge lineup that includes a Support Awakener, 1 use of Support will also be returned.\nDuring a challenge, you may use an Emergency Gnosis to assist with clearing. Each use consumes 3 Emergency Gnosis. Challenges completed after using one will be specially marked, and Training Point rewards can still be claimed normally, but they will not count toward the leaderboard.\n\n<Title:Extra Challenge>\n\nAfter clearing any stage, you can unlock that stage's Extra Challenge and face a higher-difficulty test.\nExtra Challenges require a separately assembled challenge lineup and are also subject to restriction rules: the same Awakener and Posse, or Wheels of Destiny with the same name, cannot be fielded more than once. Support uses are shared with normal challenges (1 use total across all modes).\nClearing an Extra Challenge grants 5 Training Points, which count toward the current period's total Training Points, helping you claim more rewards and improve your leaderboard ranking.\nYou can use the Reset function to separately reset the Extra Challenge lineup or the normal challenge lineup.\nIf you reset the normal challenge lineup after clearing the Extra Challenge, the Extra Challenge lineup will become the new normal challenge lineup, the Extra Challenge progress will be cleared, and the Extra Challenge Training Points will be deducted.\n\n<Title:Leaderboard>\n\nYou can now view the Training Points leaderboard for the current and previous periods, as well as other Keepers' clear information in the D-Effect Zone, providing reference intel for Keepers.\nThe leaderboard displays the Training Points and clear information at the time the highest Training Points for the current period were achieved. Resets will not affect rankings or the display of clear lineup information.\nPlease note that Training Points earned by clearing challenges using an Emergency Gnosis will be specially marked and will not count toward the leaderboard."
  },
  LanguageConfig_AbyssChallengeTips_CN = {
    Text = "<Title:\"D-Effect Zone\">\n·The D-Effect Zone is a high-difficulty gameplay system. Keepers need to flexibly assemble multiple challenge lineups to earn as many Training Points as possible and obtain more rewards.\n\n<Title:\"Zone Basic Rules\">\n·The D-Effect Zone is divided into 5 waves, each containing stages of varying difficulty levels.\n·After clearing a stage, you can obtain the corresponding number of Training Points, which can be viewed in the stage details screen.\n·Once Training Points reach the specified requirements, in addition to claiming \"Silver\" and \"Black Offering\", you can also obtain the rare materials \"Gnosis Primer\" and \"Refined Gnosis Primer\"! These are mysterious Dream Cores produced from the Black Pool deep beneath Mythag, capable of raising an Awakener's level cap by up to level 90!\n·The \"D-Effect Zone\" periodically updates its stage content and rewards—generally once every 14 days. After the current period ends, unclaimed rewards will no longer be obtainable. Keepers, remember to complete and claim rewards in time~\n\n<Title:\"Zone Special Rules\">\n·The D-Effect Zone has its own unique restriction rules: the same Awakener and Posse, or Wheels of Destiny with the same name, cannot be fielded more than once. Keepers can flexibly choose their lineup for each challenge based on the starting Relics, enemies, and recommended level.\n·After completing a challenge, if a Keeper finds a better combination, they can use the \"Reset\" function to reset the challenge lineup for the corresponding stage. After resetting, Awakeners, Posses, and Wheels of Destiny can be fielded again, but the Training Points earned from clearing that stage will also be deducted (this does not affect reward status).\n·You can use Support 1 time in the \"D-Effect Zone\". The Support Awakener and Wheel of Destiny are not subject to the restriction rules. When resetting a challenge lineup that includes a Support Awakener, 1 use of Support will also be returned.\n\n<Title:\"Extra Challenge\">\n·After clearing any stage, you can unlock that stage's \"Extra Challenge\" and face a higher-difficulty test.\n·Extra Challenges require a separately assembled challenge lineup and are also subject to restriction rules: the same Awakener and Posse, or Wheels of Destiny with the same name, cannot be fielded more than once. Support uses are shared with normal challenges (1 use total across all modes).\n·Clearing an Extra Challenge grants 5 Training Points, which count toward the current period's total Training Points, helping you claim more rewards and improve your leaderboard ranking.\n·You can use the \"Reset\" function to separately reset the Extra Challenge lineup or the normal challenge lineup.\n·If you reset the normal challenge lineup after clearing the Extra Challenge, the Extra Challenge lineup will become the new normal challenge lineup, the Extra Challenge progress will be cleared, and the Extra Challenge Training Points will be deducted.\n\n<Title:\"Leaderboard\">\n·You can now view the Training Points leaderboard for the current and previous periods, as well as other Keepers' clear information in the D-Effect Zone, providing reference intel for Keepers.\n·The leaderboard displays the Training Points and clear information at the time the highest Training Points for the current period were achieved. Resets will not affect rankings or the display of clear lineup information."
  },
  LanguageConfig_AbyssChallengeTitle_CN = {
    Text = "Regional D-Effect Zone"
  },
  LanguageConfig_AbyssChallengeWeaponCanNotFight_CN = {
    Text = "The current Wheel of Destiny is already in use in another Regional D-Effect Zone."
  },
  LanguageConfig_AbyssClearanceChallengeScore_CN = {
    Text = "Training Points"
  },
  LanguageConfig_AbyssExtraClearanceChallengeScore_CN = {
    Text = "Extra Clear TP"
  },
  LanguageConfig_AchievementGet_CN = {
    Text = "Achievements"
  },
  LanguageConfig_AchievementRewards_CN = {
    Text = "Achievements"
  },
  LanguageConfig_ActivationResonance_Tips_CN = {
    Text = "Resonance Highlight Hint"
  },
  LanguageConfig_ActiveSkill_CN = {
    Text = "Skill Activated"
  },
  LanguageConfig_ActivityDescriptionTitle_CN = {
    Text = "Event Description"
  },
  LanguageConfig_ActivityExtraDropTimes_CN = {Text = "Unlimited"},
  LanguageConfig_ActivityFull_CN = {
    Text = "Active Ion Maxed"
  },
  LanguageConfig_ActivityIsEnd_CN = {
    Text = "The event has ended."
  },
  LanguageConfig_ActivityLoginDays_CN = {
    Text = "Log in for {s1} days"
  },
  LanguageConfig_ActivityMarkHalfAYear_CN = {
    Text = "1st Anniversary"
  },
  LanguageConfig_ActivityMarkMouchetteCrossover_CN = {
    Text = "Collaboration"
  },
  LanguageConfig_ActivityMarkOneAndAHalfYears_CN = {
    Text = "1.5 Anniversary"
  },
  LanguageConfig_ActivityMarkReturn_CN = {
    Text = "Homecoming Event"
  },
  LanguageConfig_ActivityMarkTwoYears_CN = {
    Text = "2nd Anniversary"
  },
  LanguageConfig_ActivityResonanceRules_CN = {
    Text = [[
1. This limited-time event features exclusive Resonance. You can use Resonance Upgrade Materials to activate Resonance Effects, which will provide powerful assistance during investigations.
2. During the limited-time event, completing designated missions will reward you with Resonance Upgrade Materials.
3. Resonance Nodes will appear on the map. Moving onto a Resonance Node will grant you a Resonance Effect for the current exploration.]]
  },
  LanguageConfig_ActivityRewardNotReceived_CN = {
    Text = "<Receive:Available>"
  },
  LanguageConfig_ActivityRewardReceived_CN = {
    Text = "<Claimed:Claimed>"
  },
  LanguageConfig_ActivityRewardTitle_CN = {
    Text = "Achievements"
  },
  LanguageConfig_ActivityRewardday_CN = {
    Text = "<DayTime:Day {s1}>"
  },
  LanguageConfig_ActivityShopIsEnd_1_CN = {
    Text = "{s1}d {s2}h remaining"
  },
  LanguageConfig_ActivityShopIsEnd_2_CN = {
    Text = "{s1}h {s2}m remaining"
  },
  LanguageConfig_ActivitySignReceiveRewardTimeLabel_CN = {
    Text = "Remaining Awakenings:"
  },
  LanguageConfig_ActivityStageMadnessChallengeTips_CN = {
    Text = "First-Clear Reward Only"
  },
  LanguageConfig_ActivityStartTrial_CN = {
    Text = "Start Trial"
  },
  LanguageConfig_ActivityTaskGroupOpenCountDownFormat_CN = {
    Text = "Unlocking in {s1}d {s2}h {s3}m"
  },
  LanguageConfig_ActivityTaskTotalFinished_CN = {Text = "Complete"},
  LanguageConfig_ActivityTaskWeeklyTitle_CN = {
    Text = "Weekly Trial"
  },
  LanguageConfig_ActivityTimeCountdown_2_CN = {
    Text = "Ending in {s1}h {s2}m"
  },
  LanguageConfig_ActivityTimeCountdown_CN = {
    Text = "Ending in {s1}d {s2}h"
  },
  LanguageConfig_ActivityTimeExpired_CN = {Text = "Expired"},
  LanguageConfig_ActivityTimePermanent_CN = {Text = "Permanent"},
  LanguageConfig_ActorString_Sort_Ascend_CN = {Text = "▲ Low"},
  LanguageConfig_ActorString_Sort_Descend_CN = {Text = "▼ High"},
  LanguageConfig_Actor_Skill_Upgrade_MaxLeve_CN = {
    Text = "Level Maxed"
  },
  LanguageConfig_AffixConnect_CN = {Text = "of"},
  LanguageConfig_AfterTheNth_CN = {
    Text = "After No. {s1}"
  },
  LanguageConfig_AlchemyDecomposeCostItemNotEnoughTip_CN = {
    Text = "Insufficient materials for decomposition, unable to decompose"
  },
  LanguageConfig_AlchemyDecomposeEmptyResultTips_CN = {
    Text = "Please enter the correct answer"
  },
  LanguageConfig_AlchemyDecomposeItemRuleContent_CN = {
    Text = [[
1. Keepers can break down materials here. Once broken down, they cannot be recovered. Please choose carefully.
2. The specific results of the material breakdown can be viewed on the interface.]]
  },
  LanguageConfig_AlchemyDecomposeSelectLimitTips_CN = {
    Text = "The selected dismantling items have reached the upper limit."
  },
  LanguageConfig_AlchemyDecomposeTrinketConfirmTIps_CN = {
    Text = "This disassembly includes <Blue:Enhanced Covenants>, which are of high value. To proceed, enter the <Blue:correct answer> in the input box and click Confirm."
  },
  LanguageConfig_AlchemyDecomposeTrinketLockTip_CN = {
    Text = "The current Covenant is locked."
  },
  LanguageConfig_AlchemyDecomposeTrinketRuleContent_CN = {
    Text = [[
You can decompose a Covenant here; as decomposition is irreversible, please choose carefully.
2. If the selected Covenant is Enhanced, you must complete a quiz to proceed with decomposition.
3. Covenants currently used in a "Team Lineup," "Covenant Plan," or equipped on an Awakener cannot be decomposed.]]
  },
  LanguageConfig_AlchemyDecomposeWeaponConfirmTIps_CN = {
    Text = "This disassembly includes <Blue:SSR Wheel of Destiny or Ascended Wheels>, a high-value item. To confirm, enter the <Blue:correct answer> in the input box."
  },
  LanguageConfig_AlchemyDecomposeWeaponLockTip_CN = {
    Text = "The current Wheel of Destiny is locked."
  },
  LanguageConfig_AlchemyDecomposeWeaponRuleContent_CN = {
    Text = [[
1. Keepers can perform Wheel of Destiny disassembly here. Once disassembled, it cannot be restored, so Keepers should choose carefully. 
2. If the selected Wheel of Destiny to disassemble includes an SSR-level Wheel or a Wheel that has been Ascended, the Keeper must complete a quiz to disassemble it. 
3. Disassembling a non-limited SSR-level Wheel will yield 1 Fate Rewind Shard, and 2000 Rose Scrip. If a limited SSR-level Wheel is disassembled, the quantity of Fate Rewind Shards received will be doubled. 
4. Wheels currently used in any Lineup or Awakener cannot be disassembled.]]
  },
  LanguageConfig_AlchemyDecomposeWrongResultTips_CN = {
    Text = "Incorrect answer. Please try again."
  },
  LanguageConfig_AlchemyWorkshop_CN = {Text = "Foundry"},
  LanguageConfig_AlertBossKilled_CN = {
    Text = "All avatars of the Primordial Vision have been eliminated; no further challenges can be made."
  },
  LanguageConfig_AlertForceAssist_CN = {
    Text = "No Support Awakener. Cannot start the investigation."
  },
  LanguageConfig_AllAchievement_CN = {
    Text = "Achievements/All Achievements"
  },
  LanguageConfig_AllAwakerAwaked_CN = {
    Text = "All Awakeners have been Roused."
  },
  LanguageConfig_AlreadyGot_CN = {Text = "Acquired"},
  LanguageConfig_Aoerlagongminglianluo1_CN = {
    Text = "You may choose to compose a verse."
  },
  LanguageConfig_Aoerlagongminglianluo2_CN = {
    Text = "Upgrade an Imagery."
  },
  LanguageConfig_AppointTaskRewardAddTag_CN = {Text = "Extra"},
  LanguageConfig_ArchiveCollectionRewardsTitle_CN = {Text = "Rewards"},
  LanguageConfig_AssistAwakerSortTypeAttentionTime_CN = {Text = "Recent"},
  LanguageConfig_AssistAwakerSortTypeAwakerLevel_CN = {Text = "Level"},
  LanguageConfig_AssistAwakerSortTypeAwakerPotency_CN = {Text = "Enlighten"},
  LanguageConfig_AssistAwakerSortTypeAwakerSkill_CN = {Text = "Skill Lv."},
  LanguageConfig_AssistAwakerSortTypeAwakerTalentLv_CN = {
    Text = "Talent Level"
  },
  LanguageConfig_AssistAwakerSortTypeTrinketCompletion_CN = {Text = "Completion"},
  LanguageConfig_AssistAwakerSortTypeWeaponPotency_CN = {
    Text = "WoD Ascension Rank"
  },
  LanguageConfig_AssistanceSystemIntroduction_CN = {
    Text = "Set 1 Awakener as support. Mutually followed Keepers can use your Support Awakener in Dissolution Ruins, Verboten Covenant, and Phantasmal Dive.\nEach successful investigation by another Keeper using your Support Awakener grants you Rose Scrip ×1000, up to 20 times daily.\nAfter receiving Support Awakener rewards 50 times, you must claim the rewards to continue receiving more."
  },
  LanguageConfig_AssistanceSystemTitle_CN = {
    Text = "Support Rules"
  },
  LanguageConfig_AutoBattleClose_CN = {Text = "Disabled"},
  LanguageConfig_AutoBattleOpen_CN = {Text = "Enabled"},
  LanguageConfig_AutoBattleTxt_CN = {
    Text = "Auto Battle"
  },
  LanguageConfig_AutoFightForbid_CN = {
    Text = "To help you get a feel for their unique playstyle, Auto-battle is disabled in Trials. Enjoy the fight!"
  },
  LanguageConfig_AutocConversion_Title_CN = {
    Text = "Select Automatic Conversion Materials"
  },
  LanguageConfig_AwakerAchievement_CN = {
    Text = "Achievement/Awakener Achievements"
  },
  LanguageConfig_AwakerAssistRuleTitle_CN = {
    Text = "Support Rules"
  },
  LanguageConfig_AwakerAssistRule_CN = {
    Text = [[
When engaging in gameplay such as Dissolution Ruins, Verboten Covenant, Phantasmal Dive, and Arcane Dominion, you can choose to use 1 Support Awakener of a Keeper you have mutually followed as a combat assist unit.
The assisting Awakener must meet the realm restrictions of the current lineup; any assisting Awakener that does not meet the conditions cannot take the field. Keepers can return and adjust the lineup before participating.
Some events may have additional special combat assistance rules. Please refer to that event's "Activity Description" for details.]]
  },
  LanguageConfig_AwakerChipChestPreviewTitle_CN = {
    Text = "Awakener Shard Preview"
  },
  LanguageConfig_AwakerChipSelectTitle_CN = {
    Text = "Select an Awakener"
  },
  LanguageConfig_AwakerChipTypeName_CN = {
    Text = "Awakener Shard"
  },
  LanguageConfig_AwakerColletion_CN = {Text = "Filter"},
  LanguageConfig_AwakerDetailButton_CN = {Text = "Details"},
  LanguageConfig_AwakerFavorBreakThroughPopTip_CN = {
    Text = "Confirm using Token of Concord ×1 to perform Somatic Sync?"
  },
  LanguageConfig_AwakerFavorBreakThroughSuccessTip_CN = {
    Text = "Somatic Sync"
  },
  LanguageConfig_AwakerFavorBreakThrough_CN = {
    Text = "Somatic Sync"
  },
  LanguageConfig_AwakerFavorImproveActivity_CN = {
    Text = "Event Bonus"
  },
  LanguageConfig_AwakerFavorImproveAssist_CN = {
    Text = "Use Support"
  },
  LanguageConfig_AwakerFavorImproveBase_CN = {
    Text = "Base Affinity Reward"
  },
  LanguageConfig_AwakerFavorImproveFirst_CN = {
    Text = "First Clear"
  },
  LanguageConfig_AwakerFavorImproveResonance_CN = {
    Text = "Resonance Bonus"
  },
  LanguageConfig_AwakerFavorability_Description_Detail_CN = {
    Text = "<Title:[Affinity Acquisition]>\nComplete stages such as Investigations, Special Ops, Psyche Deepdive, and Phantasmal Dive to gain Affinity with deployed Awakeners.\nThe more cards an Awakener plays and the more Arithmetica and Aliemus consumed, the more Affinity gained; the higher the stage's recommended level, the more Affinity gained.\nThe more of the Keeper's Keyflare consumed, the more Affinity deployed Awakeners gain.\nAffinity gained during manual combat is 3 times that of when \"Auto-Combat\" is enabled.\nAfter clearing a stage using Support, your own Awakeners gain 50% more Affinity.\nAfter inviting an Awakener into the Dormitory, 1 Affinity point can be gained every 5 minutes.\nOnce offline storage exceeds 300 points, the acquisition rate drops to 1 point every 15 minutes, with a maximum storage of 3000 points.\n\n<Title:[Affinity Level]>\nIncreasing Affinity Levels grants Pure Cores and unlocks more Voice lines and Stories.\nAfter an Awakener's Affinity reaches Lv15, you can use \"Somatic Sync\" to consume \"Token of Concord\" to gradually raise the level cap to Lv20. Each level grants \"Refined Gnosis Fragment\" ×5, and reaching Lv20 additionally grants \"Scintilla.\"\nOnce an Awakener's Affinity reaches the current level cap, it will no longer accumulate; you must first complete Somatic Sync to continue gaining Affinity."
  },
  LanguageConfig_AwakerFavorability_Description_Title_CN = {
    Text = "Affinity Explanation"
  },
  LanguageConfig_AwakerFavorability_Str_LvUp_CN = {
    Text = "{s1}'s Affinity has increased to {s2}."
  },
  LanguageConfig_AwakerFormConflict_CN = {
    Text = "Cannot Be Deployed"
  },
  LanguageConfig_AwakerFragment_CN = {Text = "{s1} Shard"},
  LanguageConfig_AwakerHasColletion_CN = {Text = "Filtered"},
  LanguageConfig_AwakerLevelLimitIncreaseTo_CN = {
    Text = "The Awakener's level cap has been raised to {s1}. You may continue leveling up."
  },
  LanguageConfig_AwakerLevelMaxSelectTips_CN = {
    Text = "{s1} has reached the maximum Enlighten Level. Please select a different item."
  },
  LanguageConfig_AwakerMaxLevelBtnPreview_CN = {
    Text = "Lv. {s1} Preview"
  },
  LanguageConfig_AwakerNotObtained_CN = {
    Text = "Awakener Locked"
  },
  LanguageConfig_AwakerOverflowCraftLimitTips_CN = {
    Text = "Uses are drawn from your historical Awakener acquisition record. Once spent, they cannot be restored."
  },
  LanguageConfig_AwakerPoolGroupBtnTip_1_CN = {
    Text = "Switch designated Awakener"
  },
  LanguageConfig_AwakerPoolGroupTitle_1_CN = {
    Text = "Triune Verdant"
  },
  LanguageConfig_AwakerPoolGroupTitle_8_CN = {
    Text = "Before Memories Fade"
  },
  LanguageConfig_AwakerPotencyBtnText_CN = {Text = "Activate"},
  LanguageConfig_AwakerPreviewTitle_CN = {
    Text = "Awakener Preview"
  },
  LanguageConfig_AwakerRandomChestTipTitle_CN = {
    Text = "Random Awakener"
  },
  LanguageConfig_AwakerRandomSelectTitle_CN = {
    Text = "Random Awakener"
  },
  LanguageConfig_AwakerSelectPreviewDetailTips_CN = {
    Text = "Click on an Awakener to view details"
  },
  LanguageConfig_AwakerSelectTitle_CN = {
    Text = "Select Awakener"
  },
  LanguageConfig_AwakerSelectUseDetailTips_CN = {
    Text = "Long press an Awakener to view details"
  },
  LanguageConfig_AwakerSkillExaltTips_CN = {
    Text = "Consume Aliemus: {s1}"
  },
  LanguageConfig_AwakerSkillUpgradeTips_CN = {
    Text = "Edify to Tier {s1} to further upgrade"
  },
  LanguageConfig_AwakerSkillValueTips_CN = {Text = "{s1} Cost"},
  LanguageConfig_AwakerSkinTypeName_CN = {Text = "Skin"},
  LanguageConfig_AwakerSkin_CN = {
    Text = "Awakener Outfit"
  },
  LanguageConfig_AwakerStateInformation_CN = {Text = "Details"},
  LanguageConfig_AwakerStoryAge_CN = {Text = "Age"},
  LanguageConfig_AwakerStoryBasicI_CN = {Text = "Basic Info"},
  LanguageConfig_AwakerStoryBirth_CN = {Text = "Birthday"},
  LanguageConfig_AwakerStoryEpithet_CN = {Text = "Title"},
  LanguageConfig_AwakerStoryGender_CN = {Text = "Gender"},
  LanguageConfig_AwakerStoryHeight_CN = {Text = "Height"},
  LanguageConfig_AwakerStoryIcon_CN = {Text = "Stories"},
  LanguageConfig_AwakerStoryKnowsIndex_CN = {
    Text = "Gnostic Index"
  },
  LanguageConfig_AwakerStoryNameEn_CN = {
    Text = "English Name"
  },
  LanguageConfig_AwakerStoryName_CN = {Text = "Name"},
  LanguageConfig_AwakerStoryWeight_CN = {Text = "Weight"},
  LanguageConfig_AwakerSystemBack_CN = {Text = "Back"},
  LanguageConfig_AwakerSystemClose_CN = {Text = "Close"},
  LanguageConfig_AwakerTagName_CN = {Text = "Faction"},
  LanguageConfig_AwakerTrialActivityTitle_CN = {
    Text = "Awakener Trials"
  },
  LanguageConfig_AwakerTrinketStrengthenBtnText_CN = {Text = "Enhance"},
  LanguageConfig_AwakerTypeName_CN = {Text = "Awakener"},
  LanguageConfig_AwakerUpgradeBtnText_CN = {Text = "Upgrade"},
  LanguageConfig_AwakerUpgradeButton_CN = {Text = "Upgrade"},
  LanguageConfig_AwakerUpgradeMaterialCompose_CN = {
    Text = "Material Synthesis"
  },
  LanguageConfig_AwakerUpgradeMaxBtnText_CN = {
    Text = "Level Maxed"
  },
  LanguageConfig_AwakerUseTimesLimitTips_CN = {
    Text = "*After clearing, the Awakeners deployed will not be available for selection again."
  },
  LanguageConfig_AwakerVoiceIcon_CN = {Text = "Quotes"},
  LanguageConfig_AwakerWeaponSelectDetail_CN = {Text = "Details"},
  LanguageConfig_Awaker_LevelUp_Success_CN = {Text = "Upgraded"},
  LanguageConfig_Awaker_Select_Get_Tips1_CN = {
    Text = "Test Test Select Awakener"
  },
  LanguageConfig_Awaker_Select_Get_Tips2_UP_CN = {
    Text = "Select up to 2 Awakeners"
  },
  LanguageConfig_Awaker_Type_Assist_CN = {Text = "Chorus"},
  LanguageConfig_Awaker_Type_Atk_CN = {Text = "Assault"},
  LanguageConfig_Awaker_Type_Def_CN = {Text = "Warden"},
  LanguageConfig_AwardNodeGetItemButton_CN = {Text = "Confirm"},
  LanguageConfig_AwardNodeGetItemTitle_CN = {
    Text = "Obtain Item"
  },
  LanguageConfig_BPAdvanceBuyConfirmTipBottomDesc_CN = {
    Text = "Spend <Blue:{s1}> Silver Prime to purchase?"
  },
  LanguageConfig_BPAdvanceBuyConfirmTipTopDesc_CN = {
    Text = "After purchase, any unclaimed rewards from \"Basic Active Ions\" during this course period will be retroactively distributed"
  },
  LanguageConfig_BPAwardTab_CN = {Text = "Rewards"},
  LanguageConfig_BPBoxTab_CN = {Text = "Giftbox"},
  LanguageConfig_BPBuyLevelTxt_CN = {
    Text = "<size=30><color=#ffffff>Reach</color></size> %d <size=34><color=#ffffff>level to obtain the following rewards</color></size>"
  },
  LanguageConfig_BPChargeSuccessfulTips_CN = {
    Text = "Purchase Successful"
  },
  LanguageConfig_BPChooseColectDirectlyBtn_CN = {Text = "Claim Now"},
  LanguageConfig_BPChooseConfirmBtn_CN = {Text = "Confirm"},
  LanguageConfig_BPChooseNextBtn_CN = {Text = "Next"},
  LanguageConfig_BPChooseSelectHint_CN = {
    Text = "Please select rewards"
  },
  LanguageConfig_BPExpWeeklyLimitTxt_CN = {
    Text = "Weekly Topic EXP Maxed"
  },
  LanguageConfig_BPExpireTips_CN = {
    Text = "New Curriculum Semester Available"
  },
  LanguageConfig_BPExtraLvAwardTxt_CN = {
    Text = "Extra Rewards"
  },
  LanguageConfig_BPLevelLimitTxt_CN = {
    Text = "Topic Level Maxed"
  },
  LanguageConfig_BPMultiChooseLastHint_CN = {
    Text = "This is the final reward"
  },
  LanguageConfig_BPMultiChooseTitleNum_CN = {
    Text = "({s1}/{s2})"
  },
  LanguageConfig_BPMultiChooseTitle_CN = {
    Text = "Please select rewards"
  },
  LanguageConfig_BPNewOpenContent_CN = {
    Text = [[
New Curriculum Season Available!
Complete various tasks in "Daily Drills" and "Weekly Trails" to raise your Topic Level and claim rewards.]]
  },
  LanguageConfig_BPNewOpenTitle_CN = {
    Text = "New Topic Unlocked"
  },
  LanguageConfig_BPOpenPreviewTxt_CN = {
    Text = "New Curriculum in {s1}d {s2}h"
  },
  LanguageConfig_BPRuleTxt2_CN = {
    Text = "\n\n<Title:[Special Curriculum]>\nThis Special Curriculum runs from {s1} to {s2} (GMT+8). Complete tasks to earn 2× Topic EXP and accelerate your progress."
  },
  LanguageConfig_BPRuleTxt_CN = {
    Text = "<Title:[Topic Categories]>\nFor each issue, Basic Topics are unlocked by default. Keepers can also unlock Advanced Topics to earn a wider variety of rewards.\nStandard issues last for 28 days. Occasionally, Mythag opens Special Topics with shorter durations; during these events, Topic EXP is doubled to help Keepers complete the Topic faster!\n<Blue:Standard Topics (28 Days):>\nUnlocking \"Advanced Topics\" requires Silver Prime ×680 (you immediately receive Silver ×680).\nUnlocking \"Premium Topics\" requires Silver Prime ×1280 (you immediately receive Silver ×1460).\nUpgrading from \"Advanced\" to \"Premium\" requires Silver Prime ×780 (you immediately receive Silver ×780).\n<Blue:Special Topics:>\nTopic EXP gained during the period is doubled.\nUnlocking \"Advanced Topics\" requires Silver Prime ×680 (you immediately receive Silver ×680).\nUnlocking \"Premium Topics\" requires Silver Prime ×980 (you immediately receive Silver ×1070).\nUpgrading from \"Advanced\" to \"Premium\" requires Silver Prime ×390 (you immediately receive Silver ×390).\n<Title:[Premium Topic Privileges]>\nUnlocking \"Premium Topics\" grants specific privileges for the duration of the current issue:\nDuring this Curriculum Season, Basic Active Ions Rewards (Reality Verges, Pure Cores, Silvers, EXP) are tripled. (If you completed Daily Drills before purchasing Premium, the 3× bonus rewards are granted retroactively).\nYou can use \"Time Reversal\" in battles to return to previous turns for an unlimited amount of times.\nYou temporarily unlock all cards in \"Traphase.\"\n<Title:[Topic Levels]>\nKeepers gain Topic EXP by completing Topic Tasks to increase their Topic Level and claim rewards.\nDaily Drills refresh at 09:00, and Weekly Trials refresh every Monday at 09:00 (GMT+8).\nAfter reaching Level 50, you will receive an extra reward for every subsequent Level increase."
  },
  LanguageConfig_BPSingleChooseTitle_CN = {
    Text = "Please select rewards"
  },
  LanguageConfig_BPTaskSubTabDaily_CN = {
    Text = "Daily Tasks"
  },
  LanguageConfig_BPTaskSubTabMonthly_CN = {
    Text = "Weekly Tasks"
  },
  LanguageConfig_BPTaskSubTabPeriod_CN = {
    Text = "Semester Tasks"
  },
  LanguageConfig_BPTaskTab_CN = {Text = "Tasks"},
  LanguageConfig_BPTimeFormat_CN = {
    Text = "Remaining: {s1}"
  },
  LanguageConfig_BackTrack_CN = {Text = "Reset"},
  LanguageConfig_BacktrackAwaker_Rules_CN = {
    Text = [[
<Title:[Development Reset]>
This operation will reset all upgrades, edifications, skills, and Gnostic Advance states of the Awakener. All consumed materials and gold vouchers will be fully returned.
All consumed Realm Edify Materials by the Awakener will be returned as "Basic Edify Coffer," "Medium Edify Coffer," or "Premium Edify Coffer" of equivalent quantity and rarity. You can choose any Realm Edify Materials of equivalent quantity and rarity.
All consumed Realm Skill Materials by the Awakener will be returned as "Basic Skill Supplies," "Medium Skill Supplies," or "Premium Skill Supplies" of equivalent quantity and rarity. You can choose any Realm Skill Materials of equivalent quantity and rarity.
All consumed "Lucky Candy," "Wax Sculpture Clay," "Ebon Shackles," "Dimension Crystal," and "Devout Soul" by the Awakener will be returned as 30 times the quantity of "Mimetic Crystal".
<Title:[Enlightenment Reset]>
This operation will reset the Enlightenment state of the Awakener and reset the Level Cap brought by Enlightenment. All consumed materials will be fully returned.
All consumed or unused Enlightenment Shards by the Awakener will be returned as different items based on their Obtain Source.
Those obtained from "Prototype Horizon" will be returned as "Prototype Horizon".
Those converted from Limited-Time Awakeners will be returned as "Soul Rewind Core".
"Doll," "Ogier," and "Lotan" will return "Investigation Badge" *2500.
"Ramona" and "Timeworn: Ramona" will return "Shard: Ramona".
Aigis, Aurita, and Erica will return D-Jewel *8000.
Those obtained through other means will be returned as Protoparadise.

<Title:[Genesis Return]>
In addition to all the effects of "Development Reset," this operation will also reset the Awakener itself, returning it to an unlocked state.
The Awakener's equipped Wheel of Destiny and Covenant will be removed, and its avatar will become unavailable. If currently in use, it will switch to the default avatar.
The Awakener's Edify Reward receipt status, Affinity, and Affinity Reward receipt status will all be retained and inherited when obtaining the Awakener again.
The Awakener itself will be returned as different items depending on its source. Limited-Time Awakeners obtained through Limited-Time Awakening will be returned as "Soul Rewind Core"; those obtained through other means will be returned as "Protoparadise".
<Title:[Item Description]>
"Basic Edify Coffer": When used, you can choose one of Pale Notes, Tempered Instinct, Memory Replica, or Cognitive Template.
"Medium Edify Coffer": When used, you can choose one of Pale Files, Tempered Reason, Emotion Replica, or Psyche Template.
"Premium Edify Coffer": When used, you can choose one of Pale Tomes, Tempered Spirit, Sentience Replica, or Gnosis Template.
"Basic Skill Supplies": When used, you can choose one of Faded Crystalfly, Short Sea Lily, Dried Pupa, or Damaged Ore.
"Medium Skill Supplies": When used, you can choose any one of the following: Shining Crystalfly, Tall Sea Lily, Worm Pupa, or Meteorite Fragment.
"Premium Skill Supplies": When used, you can choose any one of the following: Chaos Crystal, Uintacrinus, Spore Polymer, or Yucatan's Star.
"Prototype Horizon": When used, you can select a shard of an unlocked SSR Character Awakener.
"Protoparadise": When used, you can select an Awakener from "Realms Research".
"Soul Rewind Core": When used, you can select an Awakener from "Realms Research," past Character Events, and current Character Events.]]
  },
  LanguageConfig_BacktrackCannotSkipTips_CN = {
    Text = "In investigation. Cannot switch."
  },
  LanguageConfig_BacktrackDailyFreeTimesTips_CN = {
    Text = "Daily Free Attempts {s1}/{s2}"
  },
  LanguageConfig_BacktrackMoreTimesBtn_CN = {
    Text = "More Attempts"
  },
  LanguageConfig_BacktrackRedirectHint_CN = {
    Text = "Go to Unlock"
  },
  LanguageConfig_BacktrackRichText1_CN = {
    Text = "Remaining Attempts {s1}"
  },
  LanguageConfig_BacktrackRichText2_CN = {
    Text = "Remaining Attempts <color=#FF0000>{s1}</color>"
  },
  LanguageConfig_BacktrackTimesLeft_CN = {
    Text = "The Reset feature will be disabled after {s1}."
  },
  LanguageConfig_BacktrackTips1_CN = {
    Text = "Special Awakeners are only available for \"Development Reset.\""
  },
  LanguageConfig_BacktrackTips2_CN = {
    Text = "After 'Development Reset' or 'Enlightenment Reset', you can no longer perform 'Genesis Return'."
  },
  LanguageConfig_BacktrackTips3_CN = {
    Text = "Special Awakeners are not available for \"Genesis Return.\""
  },
  LanguageConfig_BacktrackWeapon_Rules_CN = {
    Text = [[
<Title:[Ascension Recovery]>
This operation will reset all ascension states of the Wheel of Destiny, and all consumed materials will be fully refunded.
stacks activated through "Timeloop Copy" will be refunded as "Timeloop Copy"; stacks activated from limited awakenings will be refunded as "Fate Rewind Core"; and stacks activated through other means will be refunded as "Book of Rotation."
<Title:[Black Pool Refund]>
This operation, in addition to all effects of "Development Reset," will also reset the Wheel of Destiny itself.
The limited Wheel of Destiny obtained from limited awakenings will be refunded as "Fate Rewind Core"; those obtained through other means will be refunded as "Book of Rotation."
<Title:[Item Description]>
The following items can be used in the Inventory interface.
"Timeloop Copy": Can be used as an upgrade material for any SSR Wheel of Destiny.
"Book of Rotation": When used, you can choose one from the "Wheels of Rotation" SSR Wheels of Destiny.
"Fate Rewind Core": When used, you can choose one from the "Wheels of Rotation," previous Wheel of Destiny events, and current Wheel of Destiny events.]]
  },
  LanguageConfig_BagCapacity_CN = {
    Text = "Count {s1} / {s2}"
  },
  LanguageConfig_BagEmptyTitle_CN = {
    Text = "No {s1} Items Available"
  },
  LanguageConfig_BagItemUseBtnText_CN = {Text = "Use"},
  LanguageConfig_BagKeeperSkillTitle_CN = {Text = "Posse"},
  LanguageConfig_BagMaterialEmptyDesc_CN = {
    Text = "Can be obtained through Investigation and Interludes."
  },
  LanguageConfig_BagMaterialTitle_CN = {Text = "Materials"},
  LanguageConfig_BagSpecialEmptyDesc_CN = {
    Text = "Can be obtained through specific means."
  },
  LanguageConfig_BagSpecialTitle_CN = {Text = "Consumable"},
  LanguageConfig_BagTitle_CN = {Text = "Inventory"},
  LanguageConfig_BagTrinketEmptyDesc_CN = {
    Text = "Obtainable Through Verboten Covenant"
  },
  LanguageConfig_BagTrinketTitle_CN = {Text = "Covenant"},
  LanguageConfig_BagWeaponEmptyDesc_CN = {
    Text = "Can Be Obtained Through Awaken"
  },
  LanguageConfig_BagWeaponTitle_CN = {
    Text = "Wheel of Destiny"
  },
  LanguageConfig_BattleAchievement_CN = {
    Text = "Achievements/Battle Achievements"
  },
  LanguageConfig_BattleBuff_1_CN = {Text = "ATK"},
  LanguageConfig_BattleBuff_2_CN = {
    Text = "Increase DMG"
  },
  LanguageConfig_BattleBuff_3_CN = {Text = "DEF"},
  LanguageConfig_BattleBuff_4_CN = {
    Text = "Increase Shield"
  },
  LanguageConfig_BattleBuff_5_CN = {
    Text = "Tentacle Strength"
  },
  LanguageConfig_BattleBuff_6_CN = {
    Text = "Increase Tentacle DMG"
  },
  LanguageConfig_BattlePassLeftTimeLess_CN = {
    Text = "{s1}h {s2}m"
  },
  LanguageConfig_BattlePassLeftTimeMore_CN = {
    Text = "{s1}d {s2}h"
  },
  LanguageConfig_BattlePassLevel_CN = {Text = "Level %d"},
  LanguageConfig_BattleSchoolEffectTipsTitle_CN = {
    Text = "Realm Mechanic"
  },
  LanguageConfig_BattleSim_Err_NoActor_CN = {
    Text = "Character slots are empty, unable to enter battle."
  },
  LanguageConfig_BattleString_01_CN = {
    Text = "Remaining Turns: {s1}"
  },
  LanguageConfig_BattleString_02_CN = {
    Text = "Insufficient Arithmetica; unable to use command card."
  },
  LanguageConfig_BattleTeachingEntryBtnTxt_CN = {
    Text = "Start Training"
  },
  LanguageConfig_BattleTeachingLabel_CN = {
    Text = "Combat Tutorial"
  },
  LanguageConfig_BattleTeachingRuleDesc_CN = {
    Text = [[
1. Keepers can learn and practice relevant combat content in the corresponding Stages.
2. When Keepers Clear the corresponding Combat Training Stages, rewards can be claimed in "Combat Tutorial".]]
  },
  LanguageConfig_BattleWaves_CN = {
    Text = "Wave {s1}/{s2}"
  },
  LanguageConfig_Battle_Begin_Boss_CHN_CN = {
    Text = "Highest Alert"
  },
  LanguageConfig_Battle_Begin_CHN_CN = {
    Text = "Battle Start"
  },
  LanguageConfig_Battle_Begin_Elite_CHN_CN = {
    Text = "Danger Alert"
  },
  LanguageConfig_Battle_BoutCount_CN = {
    Text = "Total Turns"
  },
  LanguageConfig_Battle_Btn_BeDamageInfo_CN = {
    Text = "Total Enemy DMG"
  },
  LanguageConfig_Battle_Btn_GoldInfo_CN = {
    Text = "Black Sigil"
  },
  LanguageConfig_Battle_Btn_TurnInfo_CN = {Text = "Turns"},
  LanguageConfig_Battle_CardGroup_CN = {Text = "Draw Pile"},
  LanguageConfig_Battle_Cards_Number_CN = {
    Text = "{s1}<size=20>    /     {s2}</size>"
  },
  LanguageConfig_Battle_ChooseCardToHand_CN = {
    Text = "Choose {s1} cards to add to your hand"
  },
  LanguageConfig_Battle_ChooseCard_CN = {
    Text = "Select Command Card"
  },
  LanguageConfig_Battle_Cooldown_CN = {
    Text = "On Cooldown..."
  },
  LanguageConfig_Battle_DeathResist_CN = {
    Text = "Death Resistance"
  },
  LanguageConfig_Battle_Defeated_Title_CHN_CN = {
    Text = "You Lost..."
  },
  LanguageConfig_Battle_DisCardGroup_Str_CN = {
    Text = "Discard Pile ({s1})"
  },
  LanguageConfig_Battle_Discard_Title_CN = {
    Text = "Discard Pile"
  },
  LanguageConfig_Battle_DrawCardGroup_Str_CN = {
    Text = "Draw Pile({s1})"
  },
  LanguageConfig_Battle_Draw_Title_CN = {Text = "Draw Pile"},
  LanguageConfig_Battle_Elite_Tips_CN = {Text = "High Risk"},
  LanguageConfig_Battle_EndTurn_CHN_CN = {Text = "End Turn"},
  LanguageConfig_Battle_EnemyTurn_Title_CHN_CN = {Text = "Enemy Turn"},
  LanguageConfig_Battle_Exhaust_Title_CN = {
    Text = "Exhaust Cards"
  },
  LanguageConfig_Battle_ExtraTurn_Desc_CHN_CN = {
    Text = "Ultra Leap!"
  },
  LanguageConfig_Battle_ExtraTurn_Desc_EN_CN = {
    Text = "Enter Ultra State, unlock the full potential of the Ultra Awakener"
  },
  LanguageConfig_Battle_ExtraTurn_Title_CHN_CN = {Text = "Extra Turn"},
  LanguageConfig_Battle_Gain_Card_CN = {Text = "Acquire"},
  LanguageConfig_Battle_Gain_Relic_CN = {Text = "Acquire"},
  LanguageConfig_Battle_GiveUp_Card_CN = {Text = "Give Up"},
  LanguageConfig_Battle_GiveUp_Relic_CN = {Text = "Give Up"},
  LanguageConfig_Battle_GiveUp_Stone_CN = {
    Text = "Stop acquiring the Black Sigil in all battles."
  },
  LanguageConfig_Battle_PlayerTurn_Title_CHN_CN = {Text = "Your Turn"},
  LanguageConfig_Battle_PlayerTurn_Title_EN_CN = {Text = "YOUR TURN"},
  LanguageConfig_Battle_RelicList_Title_CN = {
    Text = "Relics Held"
  },
  LanguageConfig_Battle_ResonanceBuff_Str_CN = {Text = "Resonance"},
  LanguageConfig_Battle_State_Layer_CN = {
    Text = "{s1} <plural value=\"{s1}\" singular=\"stack\" plural=\"stacks\">"
  },
  LanguageConfig_Battle_Str_DeathResist_CN = {
    Text = "Death Resistance!"
  },
  LanguageConfig_Battle_Str_Round_CN = {Text = "Turn"},
  LanguageConfig_Battle_Strengthen_Str_CN = {Text = "Enhance"},
  LanguageConfig_Battle_Threat_Save_CN = {Text = "Safe"},
  LanguageConfig_Battle_Threat_Unknown_CN = {Text = "???"},
  LanguageConfig_Battle_Tips_BeDamageInfo_CN = {
    Text = "The total incoming DMG from all enemies this turn. Gain Shield to block the DMG."
  },
  LanguageConfig_Battle_Tips_Block_CN = {Text = "Block"},
  LanguageConfig_Battle_Tips_BloodName_CN = {
    Text = "Embryo Fusion"
  },
  LanguageConfig_Battle_Tips_BloodTips_CN = {
    Text = [[
At the start of each turn, <CardKeyWord:Embryo Fusion> +20 (increases with HP lost, up to 40); upon reaching the limit, place 1 <CardKeyWord:"Embryo"> into your Hand.
The "Exalt" of the Caro Realm will consume <CardKeyWord:"Embryo"> to trigger the <CardKeyWord:Devour> Effect.]]
  },
  LanguageConfig_Battle_Tips_BoutCount_CN = {
    Text = "Total turns count."
  },
  LanguageConfig_Battle_Tips_DeathResist_CN = {
    Text = [[
When receiving a fatal attack, there is a chance to survive with 1 HP instead. After triggering:
-Gain 2 Arithmetica and draw 2 more cards next turn.
-<CardKeyWord:Death Resistance> is halved for the rest of the investigation, including all future gains.
If at least 1 Chaos Awakener is in the team, starting <CardKeyWord:Death Resistance> +100%.]]
  },
  LanguageConfig_Battle_Tips_DimensionName_CN = {
    Text = "Ultra Space"
  },
  LanguageConfig_Battle_Tips_DimensionTips_CN = {
    Text = [[
The first Command Card played each turn will trigger "Singularity Warp" and be temporarily copied into <CardKeyWord:Ultra Realm> and triggers its Leap effect.
When the Ultra Realm reaches its limit, gain an extra Ultra Round. During this turn, no cards are drawn, but all cards from the Ultra Realm are added to your hand. The Ultra Round can trigger all Leap effects.]]
  },
  LanguageConfig_Battle_Tips_EffectEnd_CN = {
    Text = "{s1} effect ends"
  },
  LanguageConfig_Battle_Tips_EnergyInfo_CN = {
    Text = [=[
Energy at Start: [ene_init]
Auto Energy Regen: [ene_passive]
Reduced Energy Consumption: [ene_return]]=]
  },
  LanguageConfig_Battle_Tips_GoldInfo_CN = {
    Text = "The number of Black Sigils in hand. Used for transactions with D-Mark, exchanging for Relics and Orisons to enhance Battle Abilities. Black Sigils can be obtained by defeating enemies or visiting Events."
  },
  LanguageConfig_Battle_Tips_HpHeal_CN = {
    Text = "At the start of your turn, restore this amount of HP."
  },
  LanguageConfig_Battle_Tips_HpHeal_Title_CN = {
    Text = "HP Auto Recovery"
  },
  LanguageConfig_Battle_Tips_Immune_CN = {Text = "Immune"},
  LanguageConfig_Battle_Tips_LuckyEnchant_CN = {
    Text = "Orisons obtained after battle or at D-Mark Store have a chance to be upgraded."
  },
  LanguageConfig_Battle_Tips_MonsterDimensionTips_CN = {
    Text = "Playing your first Command Card each turn copies it to the Dimensional Rift; enemies may trigger effects on cards held there."
  },
  LanguageConfig_Battle_Tips_PhiloStoneDropBonusesTips_CN = {
    Text = "Increases Black Sigils dropped after battles by percentage."
  },
  LanguageConfig_Battle_Tips_PhiloStoneDropBonuses_CN = {
    Text = "Sigil Yield Bonus"
  },
  LanguageConfig_Battle_Tips_TentacleName_CN = {Text = "Tentacle"},
  LanguageConfig_Battle_Tips_TentacleTips_CN = {
    Text = [[
At the start of each battle, spawn 1 Tentacle. Tentacles attack the front-row enemy at turn end.
Whenever an enemy dies, tentacle DMG is permanently increased.]]
  },
  LanguageConfig_Battle_Tips_TurnInfo_CN = {
    Text = "Number of turns in this battle. Enemies gradually grow stronger with each turn."
  },
  LanguageConfig_Battle_Transcendent_Title_CN = {
    Text = "Activate Ultra Space"
  },
  LanguageConfig_Battle_Uenergy_Float_CN = {
    Text = "{s1} Aliemus"
  },
  LanguageConfig_Battle_Win_Return_CN = {
    Text = "Return to Command Card Selection"
  },
  LanguageConfig_Battle_Win_Select1_CN = {
    Text = "Selected: 0/1"
  },
  LanguageConfig_Battle_Win_Select2_CN = {
    Text = "Selected: 0/2"
  },
  LanguageConfig_Battle_Win_SelectCard_CN = {
    Text = "Select Command Card"
  },
  LanguageConfig_Battle_Win_SelectRelic_CN = {Text = "Relic"},
  LanguageConfig_Battle_Win_Title_CHN_CN = {Text = "Victory!"},
  LanguageConfig_Battle_expect_Str_hurt_CN = {
    Text = "Monster Turn DMG"
  },
  LanguageConfig_BenyuanDuoerHuodong1_CN = {
    Text = "Choose a research that has not yet been conducted."
  },
  LanguageConfig_BenyuanDuoerHuodong2_CN = {
    Text = "Choose 3 Command cards to engrave the \"Ensemble\" Orison."
  },
  LanguageConfig_BigMeal_CN = {
    Text = "A luxurious feast!"
  },
  LanguageConfig_BigPotencyDesc_CN = {
    Text = "Dream Core Enlighten (Deprecated)"
  },
  LanguageConfig_Billing_Total_Damage_CN = {
    Text = "Total Damage"
  },
  LanguageConfig_BlackOfferingShopRules_CN = {
    Text = [[
1. Keepers can redeem items by consuming a certain amount of "Lightless Offerings".
2. When the Keeper Level increases, the Lightless Exchange Store will upgrade and unlock new content.
3. The inventory in the Lightless Exchange Store automatically updates stock at regular intervals.
4. Keepers can obtain "Lightless Offerings" through the "Lightless Realm" or the "D-Effect Zone".]]
  },
  LanguageConfig_BlackPoolBackTrack_CN = {
    Text = "Genesis Return"
  },
  LanguageConfig_Blessing_Select_CN = {
    Text = "Genuine Fairy blessings, one hundred percent real! Step right up and take your pick!"
  },
  LanguageConfig_BlockText_CN = {Text = "Shield"},
  LanguageConfig_BloodAbilityCoolDown_CN = {
    Text = "\"Crimson Furnace\" on cooldown. {s1} turns remaining"
  },
  LanguageConfig_BonusAffix_A24Activity_CN = {
    Text = "Rational Bonus"
  },
  LanguageConfig_BonusAffix_Activity_CN = {
    Text = "Event Bonus"
  },
  LanguageConfig_BonusAffix_HamelnActivity_CN = {Text = "Aria Bonus"},
  LanguageConfig_BonusAffix_HorlaActivity_CN = {
    Text = "Poetry Bonus"
  },
  LanguageConfig_BonusAffix_MagicStoryActivity_CN = {
    Text = "Insight Bonus"
  },
  LanguageConfig_BonusAffix_MiryamActivity_CN = {
    Text = "Sacrificial Bonus"
  },
  LanguageConfig_BonusAffix_MurphyActivity_CN = {
    Text = "Embryo Bonus"
  },
  LanguageConfig_BonusAffix_OriginDollActivity_CN = {
    Text = "Doll Components Bonus"
  },
  LanguageConfig_BonusAffix_OriginHelotActivity_CN = {Text = "Bud Bonus"},
  LanguageConfig_BonusAffix_RykerActivity_CN = {Text = "Chip Bonus"},
  LanguageConfig_BonusAffix_SalvadorActivity_CN = {
    Text = "Radiance Bonus"
  },
  LanguageConfig_BonusAffix_SorelActivity_CN = {
    Text = "Feather Fan Bonus"
  },
  LanguageConfig_BonusAffix_TawilActivity_CN = {
    Text = "End Pointer Bonus"
  },
  LanguageConfig_BonusAffix_ThaisActivity_CN = {
    Text = "Desire Bonus"
  },
  LanguageConfig_BonusAffix_TuluActivity_CN = {
    Text = "Thoughts Bonus"
  },
  LanguageConfig_BonusAffix_WandaActivity_CN = {
    Text = "Treasure Bonus"
  },
  LanguageConfig_BonusCardAwardText_CN = {
    Text = "Desire Bonus"
  },
  LanguageConfig_BonusCardRateText_CN = {
    Text = "\"Seed of Abundance\" drop rate buff: <NetworkDelayGreen:{s1}>"
  },
  LanguageConfig_BonusCardTipsContent_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Seed of Abundance" in "Chaotic Desire" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Thais": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Merciful Nurturing": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Kiss of Farewell": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusCardTipsTitle_CN = {
    Text = "Greed Bonus Rules"
  },
  LanguageConfig_BonusRuleContent_A24Activity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Memory Puzzle" in "Memory Encoding" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "24": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Aberrant Devour": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Silver Cod's Determination": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_ArachneActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "A-Reserve Ticket" in "The Puppet's Stage" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Arachne": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Eternal Weave": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Rota Fortunae": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_CarabooActivity_CN = {
    Text = [[
1. Keepers who own specific Awakeners or Wheels of Destiny (not required to be deployed) can earn additional drop bonuses for "Crimson Apple", "Golden Apple", and "Candy Apple" in "Umapati's Treasures" stage mission rewards. The specific bonuses are as follows:
Awakener "Caraboo": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Honeyed Deceit": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Serene Truth": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_CastorActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "General Studies Textbook," "Mathematics Textbook," and "Literature Textbook" in "Soaring Through the Azure Sky" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Castor": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Unbearable Freedom": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Lone Feather": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_ClementineActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Diagnostic Report" in "Fear Healing" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Clementine": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Veiled Anguish": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Hypnotic Pendulum": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_DaffodilActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Pale Beast Skull," "Shadowy Beast Skull," and "Crimson Beast Skull" in "Witch's Shop" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Daffodil": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Most Precious Collection": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Witch's Wide-brimmed Hat": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_DoresainActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Rotten Phalanges" in "Soulsfeast" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Doresain": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Kiss of Repose": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Macabre Delicacies": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_GenesisOgierActivity_CN = {
    Text = [[
1. Keepers who own specific Awakeners or Wheels of Destiny (not required to be deployed) can earn additional drop bonuses for "Medal of Old" in "Quest for the Grail" stage mission rewards. The specific bonuses are as follows:
Awakener "Ogier: Oathbound": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Ever Sunward": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Shadowed by the Past": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_GenesisTinctActivity_CN = {
    Text = "1. Keepers who own specific Awakeners or Wheels of Destiny (fielding not required) can gain additional drop bonuses for \"Temporary Text\", \"Temporary Text\", and \"Temporary Text\" in the stage mission rewards of \"Temporary Text\" stages. The specific bonuses are as follows:\n·Awakener \"Tinct: Vespera\": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.\n·SSR Wheel of Destiny \"Temporary Text\": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.\n·SR Wheel of Destiny \"Temporary Text\": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.\n2. The [Activity] bonuses from different Awakeners or Wheels of Destiny are calculated in a stacking manner."
  },
  LanguageConfig_BonusRuleContent_HamelnActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Aria's Peak" in "Booming Sound" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Hameln": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Eternal Requiem": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Never-Ending Performance": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_HorlaActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Poems of Sorrow", "Poems of Regret", and "Poems of Joy" in "Garden of Recollections" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Horla": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "The Last Verse": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Poetic Bygone Days": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. Event Bonuses from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_KathiguRaActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Seal of Wealth," "Seal of Death," and "Seal of War" in "Hunt of the Charred" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Kathigu-Ra": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Amber-Tinted Death": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Impending Sun": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_LotanCetarchon_CN = {
    Text = [[
1. Keepers who own specific Awakeners or Wheels of Destiny (not required to be deployed) can earn additional drop bonuses for "Crimson Sacrifice" in "Greed and Bloodlust" stage mission rewards (including Reenact). The specific bonuses are as follows:
Awakener "Lotan: Cetarchon": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Cetus Occasus": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Undying Hungerbone": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_MagicStoryActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Drifting Inspiration" in "Plotted Mystery" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Lily": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Grace Through Pain": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "35mm Magic": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_MiryamActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Sacrificial Tears," "Sacrificial Blood," and "Sacrificial Marrow" in "Divine Rebirth" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Miryam": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Power of the Pious": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Call of the Aequor": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_MoskActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Conch One," "Conch Two," and "Conch Three" in "Vortice and the Sea" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Vortice": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "The Faraway Eden": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Imprisoned Madness": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_MouchetteActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for event currency in "The Lost Self" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Mouchette": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Doomsday Rampage": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Light of Intellect": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_MurphyActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Embryo of Unknowing," "Embryo of Desirelessness," and "Embryo of Insatiable" in "Dark Womb" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Murphy": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Shrouded Birth": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Slumber Beneath the Glacier": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_OriginDollActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Doll Parts" in "Gate of Oblivion" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Doll: Inferno": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Manikin of Oblivion": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Shepherd's Staff": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_OriginHelotActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Frozen Bud," "Silver Frost Bud," and "Sunlight Bud" in "Beast's Ambition" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Helot: Catena": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Drowning in Crimson": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Til the Snow Melts": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_OriginMurphyActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Soothing Incense," "Calming Incense," and "Dreamy Incense" in "Week of Theophany" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Murphy: Fauxborn": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Uteri Somnia": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Blue-Ringed Toxin": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_PickmanActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Paint of Truth," "Paint of Dreams," and "Paint of Madness" in "Bizarre Sketch" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Pickman": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Paradoxical Realism": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Thirsting Brush": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_PolluxActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Audience Oblation," "Contrite Oblation," and "Devoted Oblation" in "Everbright Nightfall" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Pollux": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Twisted Knight Ballad": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "The Divus' Visage": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_PontosActivity_CN = {
    Text = "1. Keepers who own specific Awakeners or Wheels of Destiny (not required to be deployed) can gain additional drop bonuses for \"Fresh \"Prey\"\", \"Colossal \"Prey\"\", and \"Primordial \"Prey\"\" in the \"The High House Hunt\" Stage mission rewards. The specific bonuses are as follows:\n·Awakener \"Pontos\": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.\n·SSR Wheel of Destiny \"The Living Cage\": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.\n·SR Wheel of Destiny \"Compass to False North\": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.\n2. The \"Activity Bonus\" from different Awakeners or Wheels of Destiny is calculated in a stacking manner."
  },
  LanguageConfig_BonusRuleContent_RykerActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Deciding Chips" in "Moonlit Tales" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Ryker": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Hour of Fortune": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Fate Roulette": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_SalvadorActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Charity Coupons" in "Path of the Church" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Salvador": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Tablet of Scriptures": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Man in the Mirror": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_SayaActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Pale Scale Dust," "Red Scale Dust," and "Shiny Scale Dust" in "Dark Chamber Notes" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Saya": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Fragrant Morphogenesis": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Muddied Fairy Tale": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_SorelActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Medium Feather Fan" in "Rose Memories" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Sorel": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "By Rose Alone": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Million Loving Gaze": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_StElmosFireActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Signal Flag" in "Lost in Deep Sea" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Corposant": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Flamebound Navigator": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Navigator at Sea": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_Summer2Activity_CN = {
    Text = [[
1. Unlock the "Premium Archives" in "Vacation Archives" to get an additional 100% drop bonus for "Seaside Shells" in the stage "New Things Under the Sun" (including Reenact).
2. Notably, the first-clear challenge rewards on Madness Difficulty will not be affected by the "Event Bonus."]]
  },
  LanguageConfig_BonusRuleContent_TaisuiActivity_CN = {
    Text = "1. Keepers who own specific Awakeners or Wheels of Destiny (not required to be deployed) can obtain additional drop bonuses for \"Placeholder Text\" in the Stage mission rewards of \"Placeholder Text\". The specific bonuses are as follows:\n·Awakener \"Taisui\": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.\n·SSR Wheel of Destiny \"Placeholder Text\": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.\n·SR Wheel of Destiny \"Placeholder Text\": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.\n2. The \"Event Bonus\" from different Awakeners or Wheels of Destiny is calculated in a cumulative manner."
  },
  LanguageConfig_BonusRuleContent_TawilActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Final Pointer" in "Final Test" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Tawil": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Wheel Unseen": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Gateway of Truth": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_ThaisActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Seed of Abundance" in "Chaotic Desire" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Thais": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Merciful Nurturing": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Kiss of Farewell": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_TuluActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Weary Thoughts," "Sad Reflections," and "Joyful Musings" in "Aequor Stare" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Tulu": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Hymn of the Sovereign": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Blue Stone Throne": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_TuluGodkingActivity_CN = {
    Text = "1,Keepers who possess a specific Awakener or Wheel of Destiny (no deployment required) can receive additional drop bonuses for the \"Temporary Text\" in the Stage task rewards for \"Temporary Text.\" The specific bonuses are as follows:\n·Awakener \"Tulu: Godking\": Enlighten 0/1/2/3 and above, bonus 20%/30%/40%/50%.\n·SSR Wheel of Destiny \"Temporary Text\": Ascension 0/1/2/3 and above, bonus 20%/30%/40%/50%.\n·SR Wheel of Destiny \"Temporary Text\": Ascension 0/1/2/3 and above, bonus 20%/30%/40%/50%.\n2,Activity bonuses from different Awakeners or Wheels of Destiny are calculated cumulatively."
  },
  LanguageConfig_BonusRuleContent_VivianActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Dire Toad Token," "Pale Toad Token," and "Toad Belle Token" in "Murder Mystery Night" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Vivian": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "The Seer's Riddle": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "She and Her Tree Hole": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_WandaActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Original Tibia," "Tornoceras," and "Spiral Ruins" in "Feast of Flames" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Wanda": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Queen's Edict": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "The Gaze of Isarawu": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleContent_XuActivity_CN = {
    Text = [[
1. Keepers owning specific Awakeners or Wheels of Destiny (deployment not required) gain additional drop bonuses for "Pear Syrup Candy" in "Obsidian Matriarch" stage mission rewards (including Reenact). Specific bonuses are as follows:
Awakener "Xu": Enlighten 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SSR Wheel of Destiny "Vain Regrets": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
SR Wheel of Destiny "Magnolia's Lure": Ascension 0/1/2/3 or above, bonus 20%/30%/40%/50%.
2. "Event Bonuses" from different Awakeners or Wheels of Destiny are calculated cumulatively.]]
  },
  LanguageConfig_BonusRuleTitle_Activity_CN = {
    Text = "Bonus Description"
  },
  LanguageConfig_BonusTips_A24Activity_CN = {
    Text = "Gain \"Memory Puzzle\" Bonus: <NetworkDelayGreen:{s1}>"
  },
  LanguageConfig_BonusTips_Activity_CN = {
    Text = "Event Bonus: <NetworkDelayGreen:{s1}>"
  },
  LanguageConfig_BonusTips_HamelnActivity_CN = {
    Text = "Gain Aria's Peak Bonus: <NetworkDelayGreen:{s1}>"
  },
  LanguageConfig_BonusTips_HorlaActivity_CN = {
    Text = "Gain Poetry Bonus: <NetworkDelayGreen:{s1}>"
  },
  LanguageConfig_BonusTips_MagicStoryActivity_CN = {
    Text = "Gain Insight Bonus: <NetworkDelayGreen:{s1}>"
  },
  LanguageConfig_BonusTips_MiryamActivity_CN = {
    Text = "Gain Sacrificial Bonus: <NetworkDelayGreen:{s1}>"
  },
  LanguageConfig_BonusTips_MurphyActivity_CN = {
    Text = "Gain Embryo Bonus: <NetworkDelayGreen:{s1}>"
  },
  LanguageConfig_BonusTips_OriginDollActivity_CN = {
    Text = "Gain Doll Components Bonus: <NetworkDelayGreen:{s1}>"
  },
  LanguageConfig_BonusTips_OriginHelotActivity_CN = {
    Text = "Gain Bud Bonus: <NetworkDelayGreen:{s1}>"
  },
  LanguageConfig_BonusTips_RykerActivity_CN = {
    Text = "Gain Chip Bonus: <NetworkDelayGreen:{s1}>"
  },
  LanguageConfig_BonusTips_SalvadorActivity_CN = {
    Text = "Gain Charity Coupon Bonus: <NetworkDelayGreen:{s1}>"
  },
  LanguageConfig_BonusTips_SorelActivity_CN = {
    Text = "Gain Feather Fan Bonus: <NetworkDelayGreen:{s1}>"
  },
  LanguageConfig_BonusTips_TawilActivity_CN = {
    Text = "Gain End Pointer Bonus: <NetworkDelayGreen:{s1}>"
  },
  LanguageConfig_BonusTips_ThaisActivity_CN = {
    Text = "Greed Bonus: <NetworkDelayGreen:{s1}>"
  },
  LanguageConfig_BonusTips_TuluActivity_CN = {
    Text = "Receive Thoughts Bonus: <NetworkDelayGreen:{s1}>"
  },
  LanguageConfig_BonusTips_WandaActivity_CN = {
    Text = "Receive Treasure Bonus: <NetworkDelayGreen:{s1}>"
  },
  LanguageConfig_BoutBloodSkillMaxTimesTips_CN = {
    Text = "The Crimson Furnace cannot be used again this turn"
  },
  LanguageConfig_BpRewardSourceName_CN = {
    Text = "Premium Topics"
  },
  LanguageConfig_BpUnPurchaseLevelClickTips_CN = {
    Text = "Cannot purchase levels now"
  },
  LanguageConfig_BreakThroughCondition_1_CN = {Text = "<Gray:I>"},
  LanguageConfig_BreakThroughCondition_2_CN = {Text = "<Gray:II>"},
  LanguageConfig_BreakThroughCondition_3_CN = {Text = "<Gray:III>"},
  LanguageConfig_BreakThrough_Btn_Str_CN = {Text = "Edify"},
  LanguageConfig_BreakThrough_Completed_Deblock_Skill_Str_CN = {
    Text = "New Skill Available"
  },
  LanguageConfig_BreakThrough_Completed_Title_Str_CN = {
    Text = "Successfully Edified"
  },
  LanguageConfig_BreakThrough_Detail_Btn_Str_CN = {Text = "Edify"},
  LanguageConfig_BreakThrough_Detail_Deblock_Skill_Str_CN = {
    Text = "New Skill Available"
  },
  LanguageConfig_BreakThrough_Detail_Item_Str_CN = {Text = "Materials"},
  LanguageConfig_BreakThrough_Detail_Unmet_Tips_CN = {
    Text = "Insufficient Materials"
  },
  LanguageConfig_BreakThrough_PlayLevel_Requirement_CN = {
    Text = "Reach Keeper Lv.{s1} to be Edified."
  },
  LanguageConfig_BreakThrough_Preview_Btn_Str_CN = {Text = "Claim"},
  LanguageConfig_BreakThrough_Preview_Completed_Tips_CN = {Text = "Edified"},
  LanguageConfig_BreakThrough_Preview_Completed_Tips_Str_CN = {
    Text = "Rewards Claimed"
  },
  LanguageConfig_BreakThrough_Preview_Item_Str_CN = {Text = "Materials"},
  LanguageConfig_BreakThrough_Preview_Not_Completed_Tips_CN = {
    Text = "To Edify, reach Awakener Level {s1} and Keeper Level {s2}"
  },
  LanguageConfig_BreakThrough_Preview_Title_Str_CN = {Text = "Preview"},
  LanguageConfig_BreakThrough_Skill_Active_Requirement_CN = {
    Text = "Requires {s1} to Be Activated"
  },
  LanguageConfig_BreakThrough_Skill_Active_Success_CN = {
    Text = "Activation Successful"
  },
  LanguageConfig_BreakThrough_Skill_Block_Str_CN = {
    Text = "Level Maxed"
  },
  LanguageConfig_BreakThrough_Skill_Deblock_Str_CN = {
    Text = "Unlocks at Edification Tier {s1}"
  },
  LanguageConfig_BreakThrough_Task_Requirement_CN = {
    Text = "To Edify, complete any of the prerequisites listed"
  },
  LanguageConfig_BreakThrough_Unmet_Tips_CN = {
    Text = "Reach Keeper Level {s1}"
  },
  LanguageConfig_BreakthroughTitleText_CN = {Text = "Tier {s1}"},
  LanguageConfig_BuffOffset_CN = {Text = "Negated"},
  LanguageConfig_Buff_Tips_DispelBuff_CN = {
    Text = "Cannot Be Dispelled"
  },
  LanguageConfig_Burning_Opera_01_CN = {
    Text = "The entire theater has been set on fire... While flame grants you strength, be careful of the cards that keep burning!"
  },
  LanguageConfig_Buy_Jewel_Btn_Sure_CN = {Text = "Return"},
  LanguageConfig_Buy_Jewel_Str_Price_CN = {Text = "Price"},
  LanguageConfig_Buy_Jewel_Str_Title_CN = {
    Text = "Purchase Silver"
  },
  LanguageConfig_C05AFNotUseCard_CN = {
    Text = "Insufficient Black Sigils"
  },
  LanguageConfig_C15AFNotUseCard_CN = {
    Text = "Insufficient Keyflare"
  },
  LanguageConfig_CanEquipOneSSRWeaonRuleDesc_CN = {
    Text = "Each Awakener may only equip 1 SSR WoD"
  },
  LanguageConfig_CanEquipTwoSSRWeaonRuleDesc_CN = {
    Text = "This Awakener may now equip 2 SSR WoDs"
  },
  LanguageConfig_CancelAutoBattle_CN = {
    Text = "Auto-Battle has been canceled"
  },
  LanguageConfig_CancelSelectAllAwaker_CN = {
    Text = "Deselect All"
  },
  LanguageConfig_CanceledText_CN = {Text = "Cancelled"},
  LanguageConfig_CardString_01_CN = {Text = "DMG"},
  LanguageConfig_CardString_02_CN = {Text = "Ability"},
  LanguageConfig_CardString_03_CN = {Text = "State"},
  LanguageConfig_CardString_04_CN = {Text = "Skill"},
  LanguageConfig_CardString_05_CN = {Text = "Symptom"},
  LanguageConfig_CardString_06_CN = {Text = "Shield"},
  LanguageConfig_CardTip_Destroy_CN = {
    Text = [[
<CardTip:Destroy>
Once played, this card will be permanently removed from the deck.]]
  },
  LanguageConfig_CardTip_Innate_CN = {
    Text = [[
<CardTip:Innate>
At battle start, this card appears in your hand.]]
  },
  LanguageConfig_CardTip_Metallicize_CN = {
    Text = [[
<CardTip:Metallize>
At the end of each turn, gain Shield equal to the current number of Fortify stacks.]]
  },
  LanguageConfig_Card_Awaker_Select_CN = {
    Text = "Choose an Ability"
  },
  LanguageConfig_Card_Bag_Title_CN = {
    Text = "Command Card"
  },
  LanguageConfig_Card_Select_Act_Tips1_CN = {
    Text = "Choose 1 Action Intent"
  },
  LanguageConfig_Card_Select_Act_Tips2_CN = {
    Text = "Choose 2 Action Intents"
  },
  LanguageConfig_Card_Select_CN = {
    Text = "Choose {s1} <plural value=\"{s1}\" singular=\"card\" plural=\"cards\">"
  },
  LanguageConfig_Card_Select_Copy_Tips1_CN = {
    Text = "Choose 1 card to copy"
  },
  LanguageConfig_Card_Select_Copy_Tips1_Ruins_CN = {
    Text = "Choose 1 card to reduce its Arithmetica Cost and gain the Resonance Effect"
  },
  LanguageConfig_Card_Select_Del_Tips1_CN = {
    Text = "Choose 1 card to remove"
  },
  LanguageConfig_Card_Select_Del_Tips1_Curse_CN = {
    Text = "Choose 1 Symptom Card to remove"
  },
  LanguageConfig_Card_Select_Del_Tips1_Ruins_CN = {
    Text = "Choose 1 card to remove and gain the Resonance Effect"
  },
  LanguageConfig_Card_Select_Del_Tips1_UP_CN = {
    Text = "Choose up to 1 card to remove"
  },
  LanguageConfig_Card_Select_Del_Tips2_CN = {
    Text = "Choose 2 cards to remove"
  },
  LanguageConfig_Card_Select_Del_Tips2_Curse_CN = {
    Text = "Choose 2 Symptom Cards to remove"
  },
  LanguageConfig_Card_Select_Del_Tips2_Ruins_CN = {
    Text = "Choose 2 cards to remove and gain the Resonance Effect"
  },
  LanguageConfig_Card_Select_Del_Tips2_Up_CN = {
    Text = "Choose up to 2 cards to remove"
  },
  LanguageConfig_Card_Select_Del_Tips3_CN = {
    Text = "Choose 3 cards to remove"
  },
  LanguageConfig_Card_Select_Del_Tips4_Curse_CN = {
    Text = "Choose 4 Symptom Cards to remove"
  },
  LanguageConfig_Card_Select_Del_Tips5_Up_CN = {
    Text = "Select up to 5 cards to delete"
  },
  LanguageConfig_Card_Select_Del_Tips6_Curse_CN = {
    Text = "Choose 6 Symptom Cards to remove"
  },
  LanguageConfig_Card_Select_Del_Tips6_Curse_Up_CN = {
    Text = "Choose up to 6 Symptom Cards to remove"
  },
  LanguageConfig_Card_Select_Del_Tipskelaimenting_CN = {
    Text = "Choose 1 Command Card to place in your hand."
  },
  LanguageConfig_Card_Select_Del_Tipsnaogang2_CN = {
    Text = "Choose up to 3 cards to add to your hand"
  },
  LanguageConfig_Card_Select_Del_Tipsnaogang_CN = {
    Text = "Choose up to 2 Cards to remove, placing them into the \"Spare Brain Vat.\""
  },
  LanguageConfig_Card_Select_Discard_Tips2_CN = {
    Text = "Choose 2 Cards to Discard"
  },
  LanguageConfig_Card_Select_Exhaust_CN = {
    Text = "Choose a card to put into the Cauldron as an ingredient."
  },
  LanguageConfig_Card_Select_Get_Tips1_CN = {
    Text = "Choose 1 card to add to your hand"
  },
  LanguageConfig_Card_Select_Get_Tips1_Ceremony_CN = {
    Text = "Choose 1 Ritual"
  },
  LanguageConfig_Card_Select_Get_Tips1_KeeperSkill_CN = {
    Text = "Choose 1 Posse"
  },
  LanguageConfig_Card_Select_Get_Tips1_Use_CN = {
    Text = "Choose 1 card to play"
  },
  LanguageConfig_Card_Select_Get_Tips1_jingji1_CN = {
    Text = "Choose an Additional Effect"
  },
  LanguageConfig_Card_Select_Get_Tips1_qianmian1_CN = {
    Text = "Choose 1 Thousand Mirage to add to your hand"
  },
  LanguageConfig_Card_Select_Get_Tips1_qianmian2_CN = {
    Text = "Choose an extra Effect for the Thousand Mirage"
  },
  LanguageConfig_Card_Select_Get_Tips2_CN = {
    Text = "Choose 2 cards to add to your hand"
  },
  LanguageConfig_Card_Select_Get_Tips33_CN = {
    Text = "Choose up to 3 cards to add to your hand"
  },
  LanguageConfig_Card_Select_Get_Tips3_CN = {
    Text = "Choose 3 cards to add to your hand"
  },
  LanguageConfig_Card_Select_Get_TipsMingWen_CN = {
    Text = "Choose 1 \"Glyph\" to add to your hand, grant it \"Retain\", and set its cost to 0."
  },
  LanguageConfig_Card_Select_Get_Tips_Caroboo_CN = {
    Text = "Coins or chocolates? Let's see if you've got the eyes for it!"
  },
  LanguageConfig_Card_Select_Get_Tips_GLY1_CN = {
    Text = "Choose an Effect to Activate"
  },
  LanguageConfig_Card_Select_Get_Tips_ShiWen_CN = {
    Text = "Choose an Effect to Activate"
  },
  LanguageConfig_Card_Select_Get_Tips_mofei_CN = {
    Text = "Choose \"Arithmetica\" or \"Draw Cards\""
  },
  LanguageConfig_Card_Select_Get_Tips_waiyu_CN = {
    Text = "Choose either \"Elation\" or \"Curse\""
  },
  LanguageConfig_Card_Select_Get_Tipsbaiyin_CN = {
    Text = "Choose 1 common Relic."
  },
  LanguageConfig_Card_Select_Get_Tipsfengrang_CN = {
    Text = "Choose 1 card from your hand, shuffle 3 duplicates into the Draw Pile."
  },
  LanguageConfig_Card_Select_Get_Tipshuangjin_CN = {
    Text = "Choose 1 rare Relic."
  },
  LanguageConfig_Card_Select_Get_Tipslamengna2_CN = {
    Text = "Choose 1 card to grant an \"Echo\" Orison; place the remaining cards into the Discard Pile."
  },
  LanguageConfig_Card_Select_Get_Tipslamengna3_CN = {
    Text = "Discard any number of cards, then draw that many cards."
  },
  LanguageConfig_Card_Select_Get_Tipslamengna4_CN = {
    Text = "Choose 1 card, reduce its Arithmetica Cost by 1."
  },
  LanguageConfig_Card_Select_Get_Tipslamengna5_CN = {
    Text = "Choose 1 Non-Derived Command Card"
  },
  LanguageConfig_Card_Select_Get_Tipslamengna6_CN = {
    Text = "Choose any number of cards to discard. For each card discarded, Temporary Crit. DMG +15%"
  },
  LanguageConfig_Card_Select_Get_Tipslamengna7_CN = {
    Text = "Select 1 card, place its Temporary Copy with -1 Arithmetica Cost into hand."
  },
  LanguageConfig_Card_Select_Get_Tipslamengna_CN = {
    Text = "Choose 1 card to add to your hand and place the rest in the Discard Pile."
  },
  LanguageConfig_Card_Select_Get_Tipslaxiang_CN = {
    Text = "Choose 1 card in hand, making its Arithmetica Cost 0."
  },
  LanguageConfig_Card_Select_Get_Tipslengcai_CN = {
    Text = "Choose 1 wondrous Relic."
  },
  LanguageConfig_Card_Select_Get_Tipslianyao_CN = {
    Text = "Choose 1 Potion ingredient to add to the Cauldron."
  },
  LanguageConfig_Card_Select_Get_Tipspikeman1_CN = {
    Text = "Choose 1 card to add to your hand, and grant it \"Exhaust\" and \"Retain\"."
  },
  LanguageConfig_Card_Select_Get_Tipspikeman2_CN = {
    Text = "Select and obtain 1 Relic Painted by Pickman, remove it at the start of the next turn."
  },
  LanguageConfig_Card_Select_Get_Tipstiaojiu1_CN = {
    Text = "Choose 1 seasoning, and it will be permanently added to \"Soulsfeast Special Blend\" in this battle."
  },
  LanguageConfig_Card_Select_Get_Tipsxiaomao_CN = {
    Text = "Choose 1 Awakener and place their Support Card in your hand."
  },
  LanguageConfig_Card_Select_Get_Tipszhiyuan_CN = {
    Text = "Choose 1 Support Card to add to your hand."
  },
  LanguageConfig_Card_Select_Get_Tipszhuiyi_CN = {
    Text = "Select 1 Remembrance effect and unleash."
  },
  LanguageConfig_Card_Select_Get_Unit4BossBuff_CN = {
    Text = "Choose 1 Blessing"
  },
  LanguageConfig_Card_Select_Get_Unit4BossDeBuff_CN = {
    Text = "Choose 1 Blessing and twist it into a Curse"
  },
  LanguageConfig_Card_Select_Get_Unit7Resonance_CN = {
    Text = "Consume Inscriptions to choose and rally a faction."
  },
  LanguageConfig_Card_Select_Get_tawil_CN = {
    Text = "Choose 3 Command Cards to Exhaust"
  },
  LanguageConfig_Card_Select_Puppet_Tips_CN = {
    Text = "Choose 1 card and force it to be played."
  },
  LanguageConfig_Card_Select_Redraw_Tips3_CN = {
    Text = "Discard up to 3 cards and draw an equal number of cards"
  },
  LanguageConfig_Card_Select_Retain_Tips1_CN = {
    Text = "Choose 1 card to Retain in hand"
  },
  LanguageConfig_Card_Select_Retain_Tips2_CN = {
    Text = "Choose 1 card to keep in hand, and reduce its Arithmetica Cost by 1."
  },
  LanguageConfig_Card_Select_Sell_Tips1_CN = {
    Text = "Choose 1 card to sell"
  },
  LanguageConfig_Card_Select_Tips1_CN = {
    Text = "Choose 1 Card"
  },
  LanguageConfig_Card_Select_Tips1_consume_CN = {
    Text = "Choose 1 Card to Exhaust"
  },
  LanguageConfig_Card_Select_Tips1_cost1_CN = {
    Text = "Choose 1 card to reduce its Arithmetica cost to 1"
  },
  LanguageConfig_Card_Select_Tips1_hamulin_CN = {
    Text = "Choose 1 Melody and release it"
  },
  LanguageConfig_Card_Select_Tips1_huihuana_CN = {
    Text = "Choose 1 Card to add \"Rodino\""
  },
  LanguageConfig_Card_Select_Tips1_huihuanb_CN = {
    Text = "Choose 2 Cards to add \"Rodino\""
  },
  LanguageConfig_Card_Select_Tips1_kelaimenting_CN = {
    Text = "Choose to convert \"Symbiosis\" into \"Psychic Trauma\" or \"Phobic Fixation.\""
  },
  LanguageConfig_Card_Select_Tips1_tawei_CN = {
    Text = "Choose 1 \"Memories\" and trigger its Effect"
  },
  LanguageConfig_Card_Select_Tips1_xu_CN = {
    Text = "Choose \"Betroth\" or \"Enthrall\"."
  },
  LanguageConfig_Card_Select_Tips_2ndAnniversaryBOSS_CN = {
    Text = "Choose up to 3 Cards to Grant \"Aftershock\""
  },
  LanguageConfig_Card_Select_Up_Tips1_CN = {
    Text = "Choose an Engraved card to enhance its Orison"
  },
  LanguageConfig_Card_Select_Upyixiang_Tips1_CN = {
    Text = "Choose 1 Imagery to Upgrade"
  },
  LanguageConfig_Card_Select_yixiang_Tips1_CN = {
    Text = "Choose to Gain 1 Imagery"
  },
  LanguageConfig_Card_Tip_Ability_CN = {
    Text = [[
<CardTip:Rouse>
This effect can only be triggered once per Awakener and cannot stack.]]
  },
  LanguageConfig_Card_Tip_Anger_CN = {
    Text = "<CardTip:Blade's Dominion>\nSpend 2 Arithmetica to deal ATK*200% DMG to all enemies. Strength has 3× Effect on this DMG. Exhaust."
  },
  LanguageConfig_Card_Tip_Artifact_CN = {
    Text = [[
<CardTip:Tenacity>
Each stack of Tenacity grants immunity to one debuff.]]
  },
  LanguageConfig_Card_Tip_Blood_CN = {
    Text = [[
<CardTip:Embryo Fusion>
When Embryo Fusion reaches its limit, place an Embryo into hand that can Enhance the Caro Realm Genesis Arrival.]]
  },
  LanguageConfig_Card_Tip_Bramble_CN = {
    Text = [[
<CardTip:Spike>
When attacked, deal DMG equal to the number of Spike stacks to the attacker.]]
  },
  LanguageConfig_Card_Tip_CantRemove_CN = {
    Text = [[
<CardTip:Cannot Be Removed>
This card cannot be removed from the deck throughout the entire expedition.]]
  },
  LanguageConfig_Card_Tip_CardDestroy_CN = {
    Text = [[
<CardTip:Destroy>
Can only be used once during the entire exploration. Once played, it will be permanently removed from the deck.]]
  },
  LanguageConfig_Card_Tip_Condition_CN = {
    Text = [[
<CardTip:State>
This card is removed from your deck after battle ends.]]
  },
  LanguageConfig_Card_Tip_Consume_CN = {
    Text = [[
<CardTip:Exhaust>
Removed from the deck until the end of battle.]]
  },
  LanguageConfig_Card_Tip_Critical_CN = {
    Text = [=[
Crit. Rate: [critical]
Crit. DMG: [critical_damage]]=]
  },
  LanguageConfig_Card_Tip_Dexterity_CN = {
    Text = [[
<CardTip:Alert>
Increase the amount of Shield gained from Command Cards.]]
  },
  LanguageConfig_Card_Tip_Energy_CN = {
    Text = [=[
Energy at Start: [ene_init]
Auto Energy Regen: [ene_passive]
Reduced Energy Consumption: [ene_return]]=]
  },
  LanguageConfig_Card_Tip_Ethereal_CN = {
    Text = [[
<CardTip:Fleeting>
If this card is discarded from hand or shuffled into the deck, it will be exhausted.]]
  },
  LanguageConfig_Card_Tip_Fire_CN = {
    Text = [[
<CardTip:Soulfire>
Soulfire increases the <BuffTipDamage:DMG> dealt by Guardian Hatchling.]]
  },
  LanguageConfig_Card_Tip_Frail_CN = {
    Text = [[
<CardTip:Fragile>
Shield gained -50%.]]
  },
  LanguageConfig_Card_Tip_Free_CN = {
    Text = [[
<CardTip:Arithmetica-Free>
The Arithmetica cost of Command Cards becomes 0.]]
  },
  LanguageConfig_Card_Tip_Goat_CN = {
    Text = [[
<CardTip:Scion of Purity>
0 Cost. While in hand, transforms into a 0 Cost copy of the last card played. Exhaust, Retain.]]
  },
  LanguageConfig_Card_Tip_Innate_CN = {
    Text = [[
<CardTip:Innate>
At battle start, this card appears in your hand.]]
  },
  LanguageConfig_Card_Tip_LifeSteal_CN = {
    Text = [[
<CardTip:Life Drain>
Restore HP equal to the DMG dealt not blocked by Shield.]]
  },
  LanguageConfig_Card_Tip_Marking_CN = {
    Text = [[
<CardTip:Tentacle Mark>
Tentacles will focus their attacks on the last marked target.]]
  },
  LanguageConfig_Card_Tip_Multiprotection_CN = {
    Text = [[
<CardTip:Multiple Ward>
At turn end, gain Shield equal to the current number of Guard stacks. Each time you take DMG, Guard loses 1 stack.]]
  },
  LanguageConfig_Card_Tip_NoDiscard_CN = {
    Text = [[
<CardTip:Retain>
Cards with Retain are not discarded at turn end.]]
  },
  LanguageConfig_Card_Tip_Regenerate_CN = {
    Text = [[
<CardTip:Regeneration>
At turn end, restore HP equal to the number of Regeneration stacks.]]
  },
  LanguageConfig_Card_Tip_Strength_CN = {
    Text = [[
<CardTip:STR>
Increase DMG dealt.]]
  },
  LanguageConfig_Card_Tip_TentacleStrength_CN = {
    Text = [[
<CardTip:Tentacle DMG>
Increase DMG dealt by Tentacles.]]
  },
  LanguageConfig_Card_Tip_Useless_CN = {
    Text = [[
<CardTip:Unplayable>
This card cannot be played from your hand.]]
  },
  LanguageConfig_Card_Tip_Vnlnerable_CN = {
    Text = [[
<CardTip:Vulnerable>
Increase DMG taken by 50%.]]
  },
  LanguageConfig_Card_Tip_Weak_CN = {
    Text = [[
<CardTip:Weakness>
Reduce DMG dealt by 25%.]]
  },
  LanguageConfig_Card_Tip_Wind_CN = {
    Text = [[
<CardTip:Poison>
Each time Poison is applied, stacks accumulate. At the end of the enemy's turn, the target takes DMG equal to the current Poison stacks.]]
  },
  LanguageConfig_Card_Tip_Wing_CN = {
    Text = [[
<CardTip:Appendage>
Appendages increase the <BuffTipDamage:DMG> of Sanctum Warden.]]
  },
  LanguageConfig_Card_Tip_devour_CN = {
    Text = [[
<CardTip:Devour>
Consume 1 Caro Embryo from your hand to trigger an additional effect.]]
  },
  LanguageConfig_Card_Upgrade_CN = {Text = "Enhance"},
  LanguageConfig_Card_Upgrade_Desc_CN = {
    Text = "Choose 1 card to Enhance"
  },
  LanguageConfig_CellCardHint_CN = {
    Text = "Cards that are sold will be permanently removed from this investigation. Please choose carefully."
  },
  LanguageConfig_ChangeDress_CN = {Text = "Switch"},
  LanguageConfig_ChangeGenderCost_CN = {
    Text = "This will consume {s1}."
  },
  LanguageConfig_ChangeGenderFreeTips_CN = {
    Text = "Free Try ×1"
  },
  LanguageConfig_ChaosSchool_RelicTips_CN = {
    Text = "Choose a Relic"
  },
  LanguageConfig_Chaos_Tips_Title2_CN = {
    Text = "Primordial Breath"
  },
  LanguageConfig_Chaos_Tips_Title_CN = {
    Text = "Silver Key Resonance"
  },
  LanguageConfig_Chapter7Resonance1_1_CN = {
    Text = "and other Resonance Effects"
  },
  LanguageConfig_Chapter7Resonance1_2_CN = {
    Text = "; Gain 3 random symptoms"
  },
  LanguageConfig_ChargeItemNoChargeTest_CN = {
    Text = "The recharge function is unavailable in this test."
  },
  LanguageConfig_Charge_NotOpen_CN = {
    Text = "Top-up Not Yet Available"
  },
  LanguageConfig_ChestPreviewTitle_CN = {
    Text = "Asset Preview"
  },
  LanguageConfig_ChestTypeName_CN = {
    Text = "Treasure Chest"
  },
  LanguageConfig_ChooseItemForDecompose_CN = {
    Text = "No materials selected for dismantling."
  },
  LanguageConfig_ChooseModel_CN = {
    Text = "Select Mode"
  },
  LanguageConfig_Choose_CN = {Text = "Select"},
  LanguageConfig_ClearCopy_Btn_CN = {
    Text = "Sweep {s1} <plural value=\"{s1}\" singular=\"time\" plural=\"times\">"
  },
  LanguageConfig_ClearCopy_Str_Title_CN = {
    Text = "Reenact Reward"
  },
  LanguageConfig_ClearCopy_Tips_CN = {
    Text = "Use Sweep for quick battles!"
  },
  LanguageConfig_ClearCopy_Tips_Unlock_CN = {
    Text = "Unlock after clearing the stage with a three-star rating"
  },
  LanguageConfig_CloseExpression_PVP_CN = {Text = "Emotes Off"},
  LanguageConfig_CollaborationSubplotTipsText_CN = {
    Text = [[
<Title:Multiverse Link>
1. To unlock Multiverse Link:
Complete the corresponding Investigation Operation;
Use the designated amount of "Reality Verge" to unlock.
2. During Limited Time Multiverse Link events, they can be unlocked for free without consuming "Reality Verge." Investigation Progress will be preserved after the event ends.
3. Clear Multiverse Link Investigations for the first time to get a Pure Core.]]
  },
  LanguageConfig_CollaborationSubplotTipsTitle_CN = {Text = "Rules"},
  LanguageConfig_CollectionBoxCollectCountdown_CN = {
    Text = "Til Claimable: {s1}"
  },
  LanguageConfig_CollectionBoxFillUpCountdown_CN = {
    Text = "Til Storage Limit: {s1}"
  },
  LanguageConfig_CollectionBoxProduceSpeed_CN = {Text = "{s1}/hour"},
  LanguageConfig_CollectionHall_Progress_ActivityCG_CN = {
    Text = "Event Collection"
  },
  LanguageConfig_CollectionHall_Progress_Creation_CN = {
    Text = "Relic Collection"
  },
  LanguageConfig_CollectionHall_Progress_Default_CN = {Text = "Progress"},
  LanguageConfig_CollectionHall_Progress_Event_CN = {
    Text = "Event Collection"
  },
  LanguageConfig_CollectionHall_Progress_Music_CN = {
    Text = "Phonograph Collection"
  },
  LanguageConfig_CollectionHall_Progress_PromotionVideo_CN = {
    Text = "PV Collection"
  },
  LanguageConfig_CollectionHall_Progress_RadioDrama_CN = {
    Text = "Radio Drama Collection"
  },
  LanguageConfig_CollectionHall_Progress_Role_CN = {
    Text = "Character Collection"
  },
  LanguageConfig_CollectionHall_Progress_ScenesCG_CN = {
    Text = "Background CG Collection"
  },
  LanguageConfig_CollectionHall_Progress_StoryLineCG_CN = {
    Text = "Story CG Collection"
  },
  LanguageConfig_CollectionHall_Progress_Trinket_CN = {
    Text = "Covenant Collection"
  },
  LanguageConfig_CollectionHall_Progress_Weapon_CN = {
    Text = "WoD Collection"
  },
  LanguageConfig_CollectionHall_Progress_WorldView_CN = {
    Text = "After Flood World Collection"
  },
  LanguageConfig_CollectionNumber_CN = {
    Text = "Collections"
  },
  LanguageConfig_CollectionUnlockItemTitle_CN = {Text = "Unlock"},
  LanguageConfig_CollectionUnlockItem_CN = {
    Text = [[
Unlocking this background animation requires <Blue:"{s1}"*{s2}>.
After unlocking, it can be set as the dormitory background.]]
  },
  LanguageConfig_Collection_Reward_Desc_CN = {Text = "Collect"},
  LanguageConfig_CombatEffectiveness_CN = {
    Text = "Combat Power"
  },
  LanguageConfig_CommentDataNull_CN = {
    Text = "No comments yet"
  },
  LanguageConfig_CommonItemAchievement_CN = {
    Text = "Achievements"
  },
  LanguageConfig_CommonItemBattle_CN = {Text = "Battle"},
  LanguageConfig_CommonItemDailyFirst_CN = {
    Text = "First Clear Today"
  },
  LanguageConfig_CommonItemDoubleOutputActivity_CN = {Text = "Rewards"},
  LanguageConfig_CommonItemExplore_CN = {Text = "Explore"},
  LanguageConfig_CommonItemFirst3Star_CN = {
    Text = "Three Stars"
  },
  LanguageConfig_CommonItemFirst_CN = {
    Text = "First Clear"
  },
  LanguageConfig_CommonItemHide_CN = {Text = "Hidden"},
  LanguageConfig_CommonItemShop_CN = {
    Text = "Mythag Shop"
  },
  LanguageConfig_CommonItemTalent_CN = {Text = "Resonance"},
  LanguageConfig_CommonReceive_CN = {Text = "Claim"},
  LanguageConfig_CommonTabAll_CN = {Text = "All"},
  LanguageConfig_CommonTipsOwnedText_CN = {
    Text = "In Possession: {s1}"
  },
  LanguageConfig_Common_Button_Confirm_CN = {Text = "Confirm"},
  LanguageConfig_CommonlyAssistCount_CN = {
    Text = "Quantity: <color=#ffffff>{s1}</color>/{s2}"
  },
  LanguageConfig_CommunityJumpTipsTitle_CN = {
    Text = "Official Communities"
  },
  LanguageConfig_CommunityJumpTips_CN = {
    Text = "Join our official communities below!"
  },
  LanguageConfig_CommunityJump_1_CN = {Text = "Facebook"},
  LanguageConfig_CompilingShaders_CN = {
    Text = "Compiling Shaders"
  },
  LanguageConfig_ComposeButtonText_CN = {Text = "Synthesize"},
  LanguageConfig_ComposeTimes_CN = {
    Text = "Synthesis Amount"
  },
  LanguageConfig_ComposeTitle_CN = {
    Text = "Material Synthesis"
  },
  LanguageConfig_CompositeRemainTips_CN = {
    Text = "Remaining Syntheses: <color=#ffffff>{s1}</color>"
  },
  LanguageConfig_ComsumeSet_CN = {Text = "Settings"},
  LanguageConfig_ConductPasswordBattle1_CN = {
    Text = "Password Battle: All Pick"
  },
  LanguageConfig_ConductPasswordBattle2_CN = {
    Text = "Password Battle: Draft Pick"
  },
  LanguageConfig_ConfessionEventRulesDesc_CN = {
    Text = [[
<Title:Rules>
1. After clearing Main Story 7-3: Normal, "Reproductive Frenzy" will be unlocked!
2. Influenced by mysterious forces, the Awakeners have fallen into a "Reproductive Frenzy" state... Please be cautious, Keepers!
3. When an Awakener's Affinity reaches Level 10, their "Reproductive Frenzy Event" can be unlocked by consuming 3 "Reality Verge," and upon completion, you can obtain 1 "Pure Core"!]]
  },
  LanguageConfig_ConfessionEventRulesTitle_CN = {Text = "Rules"},
  LanguageConfig_ConfirmationNoLongerPromptsText_1_CN = {
    Text = "No more reminders today"
  },
  LanguageConfig_ConfirmationNoLongerPromptsText_2_CN = {
    Text = "No reminders for {s1} days."
  },
  LanguageConfig_ConitinueSurvey_CN = {Text = "Continue"},
  LanguageConfig_ConsumeItemTypeName_CN = {Text = "Consumable"},
  LanguageConfig_Contact_Tips_1_CN = {
    Text = "1 Relic Retain slot unlocked."
  },
  LanguageConfig_ContainOneSchool_CN = {
    Text = "Must include:"
  },
  LanguageConfig_ContinueChanllengeBtnTxt_CN = {
    Text = "Continue Challenge"
  },
  LanguageConfig_ConvertedToFragment_CN = {Text = "Converted"},
  LanguageConfig_CopyAchievementBtnGroupName_CN = {
    Text = "Achievements"
  },
  LanguageConfig_CopyCollectBtnGroupName_CN = {Text = "Rating"},
  LanguageConfig_CopyLeftLineup_CN = {
    Text = "Copy Left Lineup"
  },
  LanguageConfig_CopyLineup_CN = {
    Text = "Copy Lineup"
  },
  LanguageConfig_CopyPassword_CN = {
    Text = "Copy <color=#5EF2FF>Password</color>"
  },
  LanguageConfig_CopyRecording_CN = {
    Text = "Copy Replay"
  },
  LanguageConfig_CopyResonanceBtnGroupName_CN = {Text = "Resonance"},
  LanguageConfig_CopyRightLineup_CN = {
    Text = "Copy Right Lineup"
  },
  LanguageConfig_CopySettleNoData_CN = {
    Text = "Data Not Yet Updated"
  },
  LanguageConfig_CopySettleTeamDataBlood_CN = {
    Text = "Remaining HP"
  },
  LanguageConfig_CopySettleTeamDataResist_CN = {
    Text = "Death Resistance"
  },
  LanguageConfig_CopySettleTeamDataRevival_CN = {
    Text = "Emergency Gnosis"
  },
  LanguageConfig_CopySettleTeamDataRound_CN = {
    Text = "Boss Fight Turns"
  },
  LanguageConfig_CopySettleTitle_CN = {Text = "Overview"},
  LanguageConfig_CopySettleUncleared_CN = {Text = "None"},
  LanguageConfig_CopySweepBtnText_CN = {Text = "Reenact"},
  LanguageConfig_Copy_Lock_CN = {
    Text = "Unlock {s3} when {s1} reaches {s2}"
  },
  LanguageConfig_Copy_Recommend_Level_CN = {
    Text = "Rec. Level:"
  },
  LanguageConfig_Copy_Recommend_School_CN = {
    Text = "Rec. Realm:"
  },
  LanguageConfig_CosmeticsRandChestRateText_CN = {
    Text = "<Title:Probability>\n1. Each use grants:\n  - 10% chance: \"Formless One's Voucher\" (exclusive avatar & Traphase emote)\n  - 90% chance: Limited avatars/emotes from past Premium Topics & Traphase seasons\n\n2. All exclusive items have equal 10% drop rates. See \"Exclusive Avatar and Traphase Emote List\" below.\n\n3. Availability timeline:\n  - Premium Topic items: Added to drops ~1 year after Curriculum ends\n  - Traphase season items: Added immediately after season ends\n\n4. Past-limited items share 90% probability:\n  - Includes \"Formless One's Invitation\"\n  - When no other past-limited items exist, \"Formless One's Invitation\" occupies full 90%\n\n5. Duplicate conversion:\n  - Owned items → 1 \"Formless One's Invitation\"\n  - Collect Invitations to redeem any unobtained item from \"Formless One's Gift Card\"\n\n<Title:Exclusive Avatar and Combat Emote List>\n1. Exclusive Avatars:\n  - By the Silver Key: [Alva, Goliath, Uvhash, Casiah, Czort, Dexter, Sylvia, William]\n\n2. Exclusive Traphase Emotes:\n  - Crazy Mythag: [Uvhash: Gimme, Brown: Confused, Helot: Kill!]\n  - Easy Mythag: [Sylvia: Tea Time, Czort: Night Owl, Ogier: Salute, Lotan: Bro!, Ramona: Facepalm, Doll: Battery Low]\n  - Traphase Comm: Keeper: Me?\n  - Wisdom Mythag: [Goliath: Strong, Leigh: Tears, Nautila: Eh?, Jenkin: Pondering, Agrippa: Stare, Caecus: Grudge]\n  - Little Mythag: Jenkin: Bleh"
  },
  LanguageConfig_CosmeticsRandChestRateTitle_CN = {
    Text = "Probability Description"
  },
  LanguageConfig_CostTips_CN = {
    Text = "Arithmetica +{s1}"
  },
  LanguageConfig_CounterTagAwaker_CN = {
    Text = "Bonus Awakener"
  },
  LanguageConfig_CoursePopMultiTipText_CN = {
    Text = "Multiple tutorials..."
  },
  LanguageConfig_CurUenergyValue_CN = {
    Text = "Aliemus: {s1}"
  },
  LanguageConfig_CurrRefineLevelEffect_CN = {
    Text = "Current Effect"
  },
  LanguageConfig_CurrencyNotEnoughText_CN = {
    Text = "Insufficient \"Silver Prime.\" Would you like to go to Prime Extraction?"
  },
  LanguageConfig_CurrencyNotEnoughTitle_CN = {
    Text = "Insufficient Silver Prime"
  },
  LanguageConfig_CurrencyUnitWan_CN = {Text = "10K"},
  LanguageConfig_CurrencyUnitYi_CN = {Text = "100M"},
  LanguageConfig_CurrentLevelFavorability_1_CN = {
    Text = "(Current: {s1})"
  },
  LanguageConfig_CurrentLevelFavorability_2_CN = {
    Text = "<TaskFinish:(Current: {s1})>"
  },
  LanguageConfig_CurrentTrinketSet_CN = {
    Text = "Current Plan: {s1}"
  },
  LanguageConfig_CutClass_Btn_Finish_CN = {Text = "Completed"},
  LanguageConfig_CutClass_Btn_NoRecord_CN = {
    Text = "Not Available"
  },
  LanguageConfig_CutClass_Btn_Normal_CN = {
    Text = "Field Agent"
  },
  LanguageConfig_D05EX_Activity_Card_Tips_CN = {
    Text = "Face suspicion and make a decision."
  },
  LanguageConfig_D05EX_Activity_Light_String_CN = {
    Text = ", add 3 members"
  },
  LanguageConfig_DBG_Sweep_Count_CN = {
    Text = "{s1}/{s2} cards"
  },
  LanguageConfig_DFDESideDia10_CN = {
    Text = "A \"small gift\"—how will you choose?"
  },
  LanguageConfig_DFDESideDia11_CN = {
    Text = "Refusing a lady's gift will bring you misfortune, you know."
  },
  LanguageConfig_DFDESideDia12_CN = {
    Text = "Oh my, it seems to have no effect in the current situation."
  },
  LanguageConfig_DFDESideDia1_CN = {
    Text = "It rages over its lost youth."
  },
  LanguageConfig_DFDESideDia2_CN = {
    Text = "Finally got rid of that noisy thing."
  },
  LanguageConfig_DFDESideDia3_CN = {
    Text = "Don't look directly into its eye sockets."
  },
  LanguageConfig_DFDESideDia4_CN = {
    Text = "It has strict standards for its prey's body fat percentage."
  },
  LanguageConfig_DFDESideDia5_CN = {
    Text = "Beware—it will eat your brain."
  },
  LanguageConfig_DFDESideDia6_CN = {
    Text = "It has a peculiar fondness for things long gone..."
  },
  LanguageConfig_DFDESideDia7_CN = {
    Text = "A record of the dull, unchanging scenery on the outskirts of Mythag."
  },
  LanguageConfig_DFDESideDia8_CN = {
    Text = "I'll teach you how to defend against the attack of the \"Hounds\"."
  },
  LanguageConfig_DFDESideDia9_CN = {
    Text = "A rare film capturing glimpses of Ramona's everyday life."
  },
  LanguageConfig_DaFuDaiErHuodong1_CN = {
    Text = "Customize your \"Taboo Trade\"."
  },
  LanguageConfig_DailyChallengeAll_CN = {Text = "All"},
  LanguageConfig_DailyChallengeAttrBonus_CN = {
    Text = "Attributes +50%"
  },
  LanguageConfig_DailyChallengeAwardIllustrateContent_CN = {
    Text = [[
1. The D-jewel reward is determined by the highest difficulty cleared in Phantasmal Dive on the current day, with rewards corresponding to each difficulty as follows:
Phantasmal Dive I: D-jewel * 300
Phantasmal Dive II: D-jewel * 400
Phantasmal Dive III: D-jewel * 500
Phantasmal Dive IV: D-jewel * 600
Phantasmal Dive V: D-jewel * 700
Phantasmal Dive VI: D-jewel * 800
Phantasmal Dive VII: D-jewel * 900
Phantasmal Dive: Madness: D-jewel * 900
2. Rewards will be sent the next day via settlement mail; please remember to check, Keeper.
3. If the Keeper participates in both "Phantasmal Dive" and "Field Agent," or in "Traphase" on the same day, the D-jewel reward settled at 9 AM the next day will be based on the higher D-jewel reward between the daily Phantasmal Dive rewards and the "Traphase" ranking rewards.]]
  },
  LanguageConfig_DailyChallengeAwardIllustrateTitle_CN = {Text = "Rules"},
  LanguageConfig_DailyChallengeAwardPreviewTitle_CN = {
    Text = "Rewards Preview"
  },
  LanguageConfig_DailyChallengeAwardSendTimeText_CN = {
    Text = "Rewards will be sent to your mailbox the next day at %s."
  },
  LanguageConfig_DailyChallengeBloodDimension_CN = {Text = "Caro Ultra"},
  LanguageConfig_DailyChallengeBlood_CN = {Text = "Pure Caro"},
  LanguageConfig_DailyChallengeChallengeNoneText_CN = {
    Text = "No Challenge Records for Today"
  },
  LanguageConfig_DailyChallengeChaos_CN = {Text = "Pure Chaos"},
  LanguageConfig_DailyChallengeChosenResonanceTitle_CN = {
    Text = "Selected Resonance"
  },
  LanguageConfig_DailyChallengeChosenStar_CN = {
    Text = "Current Star Level"
  },
  LanguageConfig_DailyChallengeClearButton_CN = {Text = "Clear"},
  LanguageConfig_DailyChallengeCountdown_Hour_CN = {
    Text = "Weekly Trial Rewards Reset: {s1}d {s2}h"
  },
  LanguageConfig_DailyChallengeCountdown_Minute_CN = {
    Text = "Weekly Trial Rewards Reset: {s1}h {s2}m"
  },
  LanguageConfig_DailyChallengeCountdown_Week_CN = {
    Text = "Weekly Ranking Reset: {s1}"
  },
  LanguageConfig_DailyChallengeDimension_CN = {Text = "Pure Ultra"},
  LanguageConfig_DailyChallengeEmptyTips_CN = {Text = "No Records"},
  LanguageConfig_DailyChallengeEnterButtonGreyTips_CN = {
    Text = "Please select a Resonance challenge item."
  },
  LanguageConfig_DailyChallengeEnterButton_CN = {Text = "Challenge"},
  LanguageConfig_DailyChallengeExpAttenuationRulesTipsAlert_CN = {
    Text = "EXP Diminishment"
  },
  LanguageConfig_DailyChallengeExpAttenuationRulesTipsTitle_CN = {Text = "Rules"},
  LanguageConfig_DailyChallengeExpAttenuationRulesTips_CN = {
    Text = "If the \"Keeper Level\" or \"Team Average Level\" is significantly higher than recommended level, Deepdive EXP will be reduced."
  },
  LanguageConfig_DailyChallengeExpOutAttenuation_CN = {
    Text = "Diminishment"
  },
  LanguageConfig_DailyChallengeExpOutBase_CN = {
    Text = "Base Reward"
  },
  LanguageConfig_DailyChallengeExpRewardCoefficientLevelTips_CN = {
    Text = [[
If Rec. Level is higher than (your Keeper Level - 40), successful challenges will earn you Basic Dive EXP.
If Rec. Level is higher than (your Keeper Level -20), successful challenges will earn you Double Dive EXP.]]
  },
  LanguageConfig_DailyChallengeExpRewardTask1_CN = {Text = "Challenge"},
  LanguageConfig_DailyChallengeExpRewardTask2_CN = {
    Text = "Transcendence"
  },
  LanguageConfig_DailyChallengeInstructionsExample_CN = {
    Text = "({s1})\"{s2}\": {s3}"
  },
  LanguageConfig_DailyChallengeInstructionsV2_CN = {
    Text = "<Title:[Phantasmal Dive]>\nInitial Relics and Stage Relics refresh every Monday at 9:00 AM (GMT+8).\nEach challenge randomly enters a unique scenario.\n<Title:[Deep Dive EXP]>\nWhen \"Keeper Level\" aligns with the Stage's recommended level, completing the challenge fulfills Deep Dive Achievements and grants \"Deep Dive EXP\".\n\"Challenge Journey\": Earn base Deep Dive EXP when the challenge difficulty's \"Recommended Level\" exceeds \"Keeper Level\" - 40.\n\"Transcendence Journey\": Warn additional base Deep Dive EXP when the challenge difficulty's \"Recommended Level\" exceeds \"Keeper Level\" - 20.\n<Title:[Deep Dive Level]>\nUpon reaching sufficient Deep Dive EXP, Deep Dive Level increases. Each level up grants abundant rewards.\n<Title:[Season Update]>\nSeason typically resets every 28 days.\nInvestigation scores are calculated upon completion. Each season records the highest investigation score for rankings. Repeated attempts can improve scores. Identical scores result in tied rankings.\nAt season end, rankings are finalized and rewards delivered via mail. Access ranking rewards through \"Leaderboard\" —\"Rewards\".\nEach season features Seasonal Quests. Completing them grants abundant rewards. Quests reset at season end.\n<Title:[Seasonal Awakener Enhancement]>\nEach season, two random Awakeners per Realm become frenzied during Phantasmal Dive, increasing CON, ATK, and DEF by 50%.\n<Title:[Investigation Score]>\nInvestigation scores combine the Stage's base difficulty score with completed scoring items. Higher difficulty yields higher base scores.\nScoring items:\n1. \"Sandglass\": The initial round count is 50, with an additional 20 points for each remaining round.\n2. \"Abyss Summon\": When 1 / 2 / 3 / 4 enhanced Awakeners are deployed, earn 250 / 500 / 750 / 1000 points.\n3. \"Timely Rescue\": Each time 1 Emergency Gnosis is used, the investigation score -20%, with multiple triggers multiplying the reduction.\n4. \"Phantasmal Pioneer\": Earn 500 points for the first play of each day."
  },
  LanguageConfig_DailyChallengeInstructions_CN = {
    Text = [[
<Title:Phantasmal Dive>
Initial Relics and Stage Relics change every Monday at 9:00 (GMT+8).
Each challenge randomly enters a different challenge scene.

<Title:Dive EXP>
Keepers gain "Dive EXP" by clearing Dive achievements when their "Keeper Level" is close to the stage's recommended level.
"Challenge Journey": Obtain basic Dive EXP when the recommended level is higher than [Keeper Level - 40].
"Transcendence Journey": Obtain an additional portion of basic Dive EXP when the recommended level is higher than [Keeper Level - 20].

<Title:Dive Level>
As Dive EXP reaches certain milestones, your Dive Level increases, granting abundant rewards at each level.

<Title:Season Reset>
Under normal circumstances, seasons reset every 28 days.
Investigations grant a score. The highest score each season is recorded for the seasonal ranking. You may repeat investigations to improve your score. Tied scores result in the same rank.
Seasonal rankings are settled at the end of each season, and ranking rewards are sent via mail. View rewards via "Leaderboard" - "Ranking Rewards."
Each season features seasonal missions. Complete them to earn abundant rewards. Seasonal missions reset at the end of the season.

<Title:Seasonal Enhanced Awakeners>
Each season, two random Awakeners from each Realm become "Manic" in Phantasmal Dive, increasing their CON, ATK, and DEF by 50%.

<Title:Investigation Score>
Scores are calculated based on the stage's base difficulty score and completed scoring items. Higher difficulties offer higher base scores.
Scoring items:
1. "Sandglass": Starts at 50 turns; gain 20 points for each remaining turn.
2. "Call of the Abyss": Gain 250 / 500 points for deploying 1/2 Enhanced Awakeners.
3. "Phantasmal Rescue": Each use of Emergency Gnosis reduces the investigation score by 20% (multiplicative).
4. "Dream Pioneer": Gain 500 points for the first play of the day.]]
  },
  LanguageConfig_DailyChallengeLevel_CN = {Text = "Lv. {s1}"},
  LanguageConfig_DailyChallengeLimitedDoubleLessTip_CN = {Text = "Double"},
  LanguageConfig_DailyChallengeLimitedDoubleShortTip_CN = {
    Text = "Limited-Time Double"
  },
  LanguageConfig_DailyChallengeLimitedDoubleTip_CN = {
    Text = "Limited-Time Double EXP"
  },
  LanguageConfig_DailyChallengeLiquidation_CN = {
    Text = "Ranking settlement in progress..."
  },
  LanguageConfig_DailyChallengeLockedResonanceTips_CN = {
    Text = "Unlocked by completing a higher-tier Resonance Challenge."
  },
  LanguageConfig_DailyChallengeMagnificationDescribe_CN = {
    Text = "Current investigation score multiplier: ×{s1}. The final score will be determined upon completion of the investigation."
  },
  LanguageConfig_DailyChallengeOceanBlood_CN = {
    Text = "Aequor Caro"
  },
  LanguageConfig_DailyChallengeOceanDimension_CN = {
    Text = "Aequor Ultra"
  },
  LanguageConfig_DailyChallengeOcean_CN = {
    Text = "Pure Aequor"
  },
  LanguageConfig_DailyChallengeRankingRuleDesc_CN = {
    Text = [[
1. The ranking range for Phantasmal Dive titles dynamically adjusts based on the total number of participants:
Legendary: Top 0.2%
Dominator: 0.2% to 1%
Champion: 1% to 5%
Prodigy: 5% to 15%
Veteran: 15% to 35%
Adept: 35% to 75%
Novice: Below 75%.
If Keepers have a tie score, ranking is sorted by challenge time, but the reward granted will be for the highest rank achieved with that score.]]
  },
  LanguageConfig_DailyChallengeRankingRuleTitle_CN = {
    Text = "Ranking Rules"
  },
  LanguageConfig_DailyChallengeResonanceSelectTips_CN = {
    Text = "Select Resonance on the right."
  },
  LanguageConfig_DailyChallengeResonanceSelectTitle_CN = {
    Text = "Optional Resonance"
  },
  LanguageConfig_DailyChallengeRewardButtonText_CN = {
    Text = "Reward Rules"
  },
  LanguageConfig_DailyChallengeRewardCount_CN = {
    Text = "Cumulative Rewards {s1}/{s2}"
  },
  LanguageConfig_DailyChallengeRewardPreview_CN = {
    Text = "Rewards Preview"
  },
  LanguageConfig_DailyChallengeRewardTips_1_CN = {
    Text = "Select a higher difficulty to earn more rewards."
  },
  LanguageConfig_DailyChallengeRewardTips_2_CN = {
    Text = "All rewards have been obtained"
  },
  LanguageConfig_DailyChallengeRewardTips_CN = {
    Text = "Challenge Difficulty Reached"
  },
  LanguageConfig_DailyChallengeRightWeeklyTitle_CN = {
    Text = "Weekly P-Dive Records"
  },
  LanguageConfig_DailyChallengeRules_CN = {
    Text = "Deep Dive Rules"
  },
  LanguageConfig_DailyChallengeScoreBase_CN = {
    Text = "Difficulty Base Points: <OptionHighlight_Dadly: {s1}>"
  },
  LanguageConfig_DailyChallengeScoreMultiple_CN = {
    Text = "Score Multiplier <OptionHighlight_Dadly:× {s1}>"
  },
  LanguageConfig_DailyChallengeStarAwardShort_CN = {
    Text = "{s1} more <Star> to earn the next reward."
  },
  LanguageConfig_DailyChallengeTips_CN = {
    Text = "Interlude Drill: All Awakeners' levels and skill levels are set to 1. The strength of Relics matches the Keeper Level at level 1."
  },
  LanguageConfig_DailyChallengeTodayRelicGetConfirmButton_CN = {Text = "Confirm"},
  LanguageConfig_DailyChallengeTodayRelicGetTitle_CN = {
    Text = "Gain a Daily Relic"
  },
  LanguageConfig_DailyChallengeTodayRelicTitle_CN = {
    Text = "Relic of the Day"
  },
  LanguageConfig_DailyChallengeTodayStarTitle_CN = {
    Text = "Highest Star Rating Today"
  },
  LanguageConfig_DailyChallengeUnlockNewResonanceConfirmButton_CN = {Text = "Confirm"},
  LanguageConfig_DailyChallengeUnlockNewResonanceTitle_CN = {
    Text = "Unlock New Resonance"
  },
  LanguageConfig_DailyChallenge_CN = {
    Text = "D-Jewel Exchange"
  },
  LanguageConfig_DailyChallenge_CurrentProgress_CN = {
    Text = "(Current: {s1})"
  },
  LanguageConfig_DailyChallengexSettlementBasicScoreTips_CN = {
    Text = "Base Score earned from Stage Difficulty"
  },
  LanguageConfig_DailyChallengexSettlementBasicScoreTitle_CN = {Text = "Base Score"},
  LanguageConfig_DailyCopyChallengeBtnText_CN = {Text = "Challenge"},
  LanguageConfig_DailyCopyRules_CN = {
    Text = [[
1. Clearing the corresponding stages in the Dissolution Ruins rewards a large amount of Awakener Edify materials, "Gnosis Elixirs," and "Rose Scrip"!
2. Unlock Reenact after completing stage challenges; Reenact allows you to instantly receive the task rewards for that stage. Each Reenact consumes an amount of Menophin equivalent to the cost of the investigation.
3. Skill material stages unlock after reaching Keeper Level 20.
4. If you clear a high-difficulty stage with three stars, lower-difficulty challenge progress will automatically be marked as three-star clears.]]
  },
  LanguageConfig_DailyCopy_Start_CN = {Text = "Challenge"},
  LanguageConfig_DailyCopy_Str_Blood_Title_CN = {
    Text = "Bloody Residue"
  },
  LanguageConfig_DailyCopy_Str_Dialog_CN = {
    Text = [[
After clearing a Stage, you can obtain materials.
If there's loot to grab, take it all.]]
  },
  LanguageConfig_DailyCopy_Str_Dimension_Title_CN = {
    Text = "Cosmic Residue"
  },
  LanguageConfig_DailyCopy_Str_Money_Exp_CN = {
    Text = "Potion Tempering"
  },
  LanguageConfig_DailyCopy_Str_Money_Title_CN = {
    Text = "Rose Scrip Hunting"
  },
  LanguageConfig_DailyCopy_Str_Ocean_Title_CN = {
    Text = "Abyssal Residue"
  },
  LanguageConfig_DailyCopy_Str_Title_CN = {
    Text = "Dissolution Ruins"
  },
  LanguageConfig_DailyCopy_Str_TrinketCopy_CN = {
    Text = [[
After clearing a Stage, you can obtain Covenants.
If there's stuff to grab, might as well take it all.]]
  },
  LanguageConfig_DailyHistoryLevelViewTitle_DailyChallenge_CN = {
    Text = "Deep Dive Rewards"
  },
  LanguageConfig_DailyHistoryLevelViewTitle_DailyChallenge_ExpProgress_CN = {
    Text = "Deep Dive EXP {s1}"
  },
  LanguageConfig_DailyResetTips_CN = {
    Text = "Daily Refresh, Return to Main Screen"
  },
  LanguageConfig_Daily_First_Finish_CN = {
    Text = "First Clear"
  },
  LanguageConfig_Daily_First_Finish_Tips_CN = {
    Text = "Claim next-stage reward on clear."
  },
  LanguageConfig_DataStatistics_CN = {Text = "Statistics"},
  LanguageConfig_DataTransmissionTips_CN = {
    Text = "Data transfer in progress. Please wait."
  },
  LanguageConfig_DayChallengeOptionalDifficuly1_10_CN = {
    Text = "Enemy HP +750%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly1_11_CN = {
    Text = "Enemy HP +1000%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly1_12_CN = {
    Text = "Enemy HP +1100%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly1_13_CN = {
    Text = "Enemy HP +1200%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly1_14_CN = {
    Text = "Enemy HP +1300%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly1_15_CN = {
    Text = "Enemy HP +1400%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly1_16_CN = {
    Text = "Enemy HP +1500%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly1_1_CN = {
    Text = "No Difficulty Bonus"
  },
  LanguageConfig_DayChallengeOptionalDifficuly1_2_CN = {
    Text = "Enemy HP +25%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly1_3_CN = {
    Text = "Enemy HP +75%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly1_4_CN = {
    Text = "Enemy HP +125%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly1_5_CN = {
    Text = "Enemy HP +200%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly1_6_CN = {
    Text = "Enemy HP +275%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly1_7_CN = {
    Text = "Enemy HP +350%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly1_8_CN = {
    Text = "Enemy HP +450%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly1_9_CN = {
    Text = "Enemy HP +600%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly2_10_CN = {
    Text = "Enemy DMG +150%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly2_11_CN = {
    Text = "Enemy DMG +200%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly2_12_CN = {
    Text = "Enemy DMG +220%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly2_13_CN = {
    Text = "Enemy DMG +240%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly2_14_CN = {
    Text = "Enemy DMG +260%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly2_15_CN = {
    Text = "Enemy DMG +280%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly2_16_CN = {
    Text = "Enemy DMG +300%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly2_1_CN = {
    Text = "No Difficulty Bonus"
  },
  LanguageConfig_DayChallengeOptionalDifficuly2_2_CN = {
    Text = "Enemy DMG +5%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly2_3_CN = {
    Text = "Enemy DMG +15%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly2_4_CN = {
    Text = "Enemy DMG +25%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly2_5_CN = {
    Text = "Enemy DMG +40%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly2_6_CN = {
    Text = "Enemy DMG +55%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly2_7_CN = {
    Text = "Enemy DMG +70%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly2_8_CN = {
    Text = "Enemy DMG +90%"
  },
  LanguageConfig_DayChallengeOptionalDifficuly2_9_CN = {
    Text = "Enemy DMG +120%"
  },
  LanguageConfig_Day_CN = {Text = "d"},
  LanguageConfig_DeathResistFail_CN = {
    Text = "<color=#FF7370>Death Resistance Failed</color>"
  },
  LanguageConfig_DeathResist_1_CN = {
    Text = "Death Resistance!"
  },
  LanguageConfig_DeathResistance_CN = {
    Text = "<color=#E3FFE3>Death Resistance</color>"
  },
  LanguageConfig_DecomposeButtonText_CN = {Text = "Dismantle"},
  LanguageConfig_DecomposeTimes_CN = {
    Text = "Dismantle Amount"
  },
  LanguageConfig_DecomposeTitle_CN = {
    Text = "Wheels Dismantle"
  },
  LanguageConfig_DeepSeaInvasionDefensiveActiviityTips10_CN = {
    Text = "Level Adjusted"
  },
  LanguageConfig_DeepSeaInvasionDefensiveActiviityTips11_CN = {
    Text = "Level Correction On"
  },
  LanguageConfig_DeepSeaInvasionDefensiveActiviityTips12_CN = {
    Text = "Level Correction On"
  },
  LanguageConfig_DeepSeaInvasionDefensiveActiviityTips13_CN = {
    Text = "In \"Tides of Silver Paws,\" there is a level compensation mechanism so that all Keepers can participate in the capture together!\nThe level compensation rules are as follows:\nAwakeners in the investigation team whose Level is below 60 will be compensated to Level 60 for this challenge.\nAwakeners in the investigation team whose skill Level is below 5 will be compensated to Level 5 for this challenge.\nAwakeners in the investigation team whose \"Madness Omen\" is below Level 6 will be compensated to Level 6 for this challenge.\nAwakeners in the investigation team whose \"Soulforge Aptitude\" is below Level 5 will be compensated to Level 5 for this challenge.\n ·If a Keeper's Level is below 60, they will be compensated to Level 60 for this challenge."
  },
  LanguageConfig_DeepSeaInvasionDefensiveActiviityTips14_CN = {
    Text = "The cluster of this Bleak Tide has been eliminated, and the Challenge cannot continue."
  },
  LanguageConfig_DeepSeaInvasionDefensiveActiviityTips15_CN = {
    Text = "All Bleak Tide clusters have been eliminated. Cannot continue the challenge."
  },
  LanguageConfig_DeepSeaInvasionDefensiveActiviityTips1_CN = {
    Text = "Fight alongside other Keepers and obtain rare rewards"
  },
  LanguageConfig_DeepSeaInvasionDefensiveActiviityTips2_CN = {
    Text = "All Bleak Tide clusters have been eliminated."
  },
  LanguageConfig_DeepSeaInvasionDefensiveActiviityTips3_CN = {Text = "Challenge"},
  LanguageConfig_DeepSeaInvasionDefensiveActiviityTips4_CN = {
    Text = "Today's Challenge {s1}"
  },
  LanguageConfig_DeepSeaInvasionDefensiveActiviityTips5_CN = {
    Text = "World Boss Progress"
  },
  LanguageConfig_DeepSeaInvasionDefensiveActiviityTips7_CN = {
    Text = "Today's Challenge {s1}"
  },
  LanguageConfig_DeepSeaInvasionDefensiveActiviityTips8_CN = {
    Text = "Today's Challenge {s1}"
  },
  LanguageConfig_DeepSeaInvasionDefensiveActiviityTips9_CN = {
    Text = "Level Compensation"
  },
  LanguageConfig_DefaultName_CN = {Text = "Sylvester"},
  LanguageConfig_DefaultWord_CN = {Text = "Default"},
  LanguageConfig_DerivedCardDesc_CN = {
    Text = "Derived Card Description"
  },
  LanguageConfig_DestroyWeapon_CN = {
    Text = "WoD Destroyed"
  },
  LanguageConfig_Dev_EnterAccount_CN = {
    Text = "Please enter your account"
  },
  LanguageConfig_Dev_SelectServer_CN = {
    Text = "Please select a server"
  },
  LanguageConfig_DiamondDonateDesc_CN = {
    Text = [[
Every drop of Silver Prime you donate is precious. It will be used for Dissolution research and campus construction, contributing to our fight against oblivion.
May the Silver Key guide us.]]
  },
  LanguageConfig_DiamondDonateTipContent_CN = {
    Text = "<Title:Donation Rules>\nThe Silver Prime consumed via a \"Silver Prime Donation\" counts toward the total donation value.\nSource Liquid directly donated due to insufficient Silver during an \"Awakening\" will also be counted.\n<Title:Reward Rules>\nFor every drop of Source Liquid donated, you will receive 1 Contribution Point.\nEvery 2,500 Contribution Points grants you 1 Special Reward.\nEvery 20 Special Rewards constitutes a complete cycle.\nThe total rewards for each cycle include: \"Refined Gnosis Primer\" ×1, \"Gnosis Primer\" ×3, \"Aetheric Stone\" ×6, \"Remembrance Quill\" ×800, \"Formless One's Gift Card\" ×100, \"Thousand Faces Seal\" ×5,000, \"Rose Scrip\" ×50,000,000."
  },
  LanguageConfig_DiamondDonateTipTitle_CN = {Text = "Rules"},
  LanguageConfig_DiamondShop_Str_Title_CN = {
    Text = "Purchase Silver"
  },
  LanguageConfig_DimensionAbilityCoolDown_CN = {
    Text = "\"Annihilation\" on cooldown. {s1} turns remaining"
  },
  LanguageConfig_DisasterReliefKuroshioEntryNameFormat_CN = {Text = "{s1}: {s2}"},
  LanguageConfig_DisasterReliefKuroshioTipsDesc_CN = {
    Text = "Attention: As the investigation progresses, the D-Tide environment changes."
  },
  LanguageConfig_DisasterReliefKuroshio_CN = {Text = "D-Tide"},
  LanguageConfig_DispatchAgain_CN = {Text = "Redeploy"},
  LanguageConfig_DispatchClear_CN = {Text = "Clear"},
  LanguageConfig_DispatchClose_CN = {Text = "Close"},
  LanguageConfig_DispatchNoReceiveTask_CN = {
    Text = "No completed Assignments for now"
  },
  LanguageConfig_DispatchNormal_CN = {Text = "Dispatch"},
  LanguageConfig_DispatchOneClickFormation_CN = {
    Text = "Quick Deploy"
  },
  LanguageConfig_DispatchReceiveAll_CN = {Text = "Claim All"},
  LanguageConfig_DispatchSucessfulTip_CN = {
    Text = "Assignment Successful"
  },
  LanguageConfig_Dispel_Tips_CN = {
    Text = "Dispel {s1}"
  },
  LanguageConfig_DissolutionJewelShopRules_CN = {
    Text = [[
1. Keepers can redeem items by consuming a certain amount of "D-Jewel."
2. When the Keeper Level increases, the D-Jewel Exchange Store will upgrade and unlock new content accordingly.
3. The goods in the D-Jewel exchange shop will automatically refresh their inventory after a certain period of time.
4. The Keeper can obtain "D-Jewel" through the "Regular Training Task: Weekly Trial."]]
  },
  LanguageConfig_Dot_CN = {Text = "."},
  LanguageConfig_DoubleExperience_01_CN = {Text = "2× EXP"},
  LanguageConfig_DoubleExperience_02_CN = {Text = "Extra"},
  LanguageConfig_DoubleExperience_03_CN = {
    Text = "Double Topic EXP"
  },
  LanguageConfig_DoubleKill_CN = {
    Text = "Double Kill!"
  },
  LanguageConfig_DoubleOutputActivityBonusHead_CN = {
    Text = "Reward +100%"
  },
  LanguageConfig_DoubleOutputActivityRemainTimes_CN = {
    Text = "{s1} Chances Left"
  },
  LanguageConfig_DoubleOutputActivityStageTips_CN = {
    Text = "2× Rewards Attempts Today: <DoubleOutputActivityTimes:{s1}/{s2}>"
  },
  LanguageConfig_DoubleOutputActivityTimesHead_CN = {
    Text = "Reward +{s1}%"
  },
  LanguageConfig_DoubleOutputActivityTimesRunOut_CN = {
    Text = "Out of 2× Rewards Attempts Today"
  },
  LanguageConfig_DoubleOutputActivityTimes_CN = {
    Text = "Today's Extra Reward +50%"
  },
  LanguageConfig_DownloadStorageSpaceTips_CN = {
    Text = "Insufficient storage space. At least {s1} of storage must be reserved, or resources may be lost during runtime."
  },
  LanguageConfig_DrawEmptyStr_CN = {
    Text = "All Claimed"
  },
  LanguageConfig_DrawOneStr_CN = {Text = "1× Pull"},
  LanguageConfig_DressingWord_CN = {Text = "Equipped"},
  LanguageConfig_DropItemTypeName_CN = {Text = "Giftbox"},
  LanguageConfig_DynamicStageRuleDesc_CN = {
    Text = "Stage difficulty is linked to the Keeper's level. The higher the Keeper's level, the stronger the enemies, and the rewards for Rose Scrip, Gnosis Elixir, and Affinity will see a slight increase upon completion."
  },
  LanguageConfig_DynamicStageRuleTitle_CN = {Text = "Rules"},
  LanguageConfig_EffectDescription_CN = {
    Text = "Effect Description"
  },
  LanguageConfig_EmojiCommonDesc_CN = {Text = "[Emotes]"},
  LanguageConfig_EnchantDesc_CN = {
    Text = "Orison Description"
  },
  LanguageConfig_EnchantGroup_1_CN = {Text = "Orison"},
  LanguageConfig_EnchantGroup_2_CN = {
    Text = "Special Orison"
  },
  LanguageConfig_EnchantStoreTitle_CN = {
    Text = "Orison D-Mark"
  },
  LanguageConfig_EnchantmentAwardButton_CN = {Text = "Engrave"},
  LanguageConfig_EnchantmentAwardFull_CN = {
    Text = "All cards are already engraved."
  },
  LanguageConfig_EnchantmentAwardLevelUp_CN = {
    Text = "Lucky Orison"
  },
  LanguageConfig_EnchantmentAwardTitle2_CN = {
    Text = "Choose two cards to Engrave"
  },
  LanguageConfig_EnchantmentAwardTitle_CN = {
    Text = "Choose a card to Engrave"
  },
  LanguageConfig_EnchantmentAwardUncheck_CN = {
    Text = "Choose a card to Engrave"
  },
  LanguageConfig_EnchantmentUnit8_Title1_CN = {
    Text = "Select 1 Card to Learn the Lex Genis"
  },
  LanguageConfig_EnchantmentUnit8_Title1_plus_CN = {
    Text = "Select 1 Card to Fully Comprehend the Lex Genis"
  },
  LanguageConfig_EnchantmentUnit8_Title2_CN = {
    Text = "Select 1 Card to Learn the Lex Volis"
  },
  LanguageConfig_EnchantmentUnit8_Title2_plus_CN = {
    Text = "Select 1 Card to Fully Comprehend the Lex Volis"
  },
  LanguageConfig_EnchantmentUnit8_Title3_CN = {
    Text = "Select 1 Card to Learn the Lex Nous"
  },
  LanguageConfig_EnchantmentUnit8_Title3_plus_CN = {
    Text = "Select 1 Card to Fully Comprehend the Lex Nous"
  },
  LanguageConfig_EnchantmentUnit8_Title4_CN = {
    Text = "Choose up to 2 cards to grant the \"Abyss Echo\" Orison."
  },
  LanguageConfig_EnergyCommonAutoRecoverTips_CN = {
    Text = "Current refill rate: 5min/unit"
  },
  LanguageConfig_EnergyMonthCardCountDownDesc_CN = {
    Text = "Claimable in: <color=#21849a>{s1}</color> days"
  },
  LanguageConfig_EnergyMonthCardDailyRewardDesc_CN = {
    Text = "Daily Mail Rewards for 30 Days"
  },
  LanguageConfig_EnergyMonthCardImmediateRewardDesc_CN = {
    Text = "Obtain immediately after purchase"
  },
  LanguageConfig_EnergyMonthCardOutLimitDayTips_CN = {
    Text = "Cannot purchase if the remaining {s1} duration exceeds {s2} days."
  },
  LanguageConfig_EnergyMonthCardRuleContent_CN = {
    Text = "[In-Sheath Supply Introduction]\nEach time you buy In-Sheath Supply, you will immediately obtain 680 Silver and a 30-day In-Sheath Supply duration.\nDuring the In-Sheath Supply duration, you can receive 300 Menophin and 30 Remembrance Quills daily from your mail, which resets at 9:00 AM [GMT+8].\n\n[Notes]\nThe total In-Sheath Supply duration will only be extended if you repurchase when the remaining duration is ≤180 days.\nYou cannot purchase again if the remaining In-Sheath Supply duration is >180 days.\nIf duplicate purchases occur due to special reasons, the total duration will not be added, and 680 Silver will be directly refunded.\nUnclaimed Menophin and Remembrance Quills during the In-Sheath Supply duration will not be refunded."
  },
  LanguageConfig_EnergyMonthCardRuleTitle_CN = {
    Text = "Description"
  },
  LanguageConfig_EnergyOverAutoRecoverTips_CN = {
    Text = "Current refill rate: 15min/unit"
  },
  LanguageConfig_Energy_Buy_Item_Acess_CN = {
    Text = "Current Silver"
  },
  LanguageConfig_Energy_Buy_Item_Used_CN = {
    Text = "Exhaust Silver"
  },
  LanguageConfig_Energy_Countdown_Str_CN = {
    Text = "Restoring 1 Menophin after {s1}"
  },
  LanguageConfig_Energy_Revert_Str_Content_CN = {
    Text = "Restore Menophin?"
  },
  LanguageConfig_Energy_Revert_Str_Num_CN = {Text = "Menophin"},
  LanguageConfig_Energy_Revert_Str_Time_CN = {
    Text = "(Today's remaining replies: {s1}/{s2} <plural value=\"{s2}\" singular=\"time\" plural=\"times\">)"
  },
  LanguageConfig_Energy_Revert_Str_Title_CN = {
    Text = "Menophin Restore"
  },
  LanguageConfig_EnhancedPrompt_CN = {
    Text = "This season, {s1} enjoys +50% CON, ATK, DEF in Phantasmal Dive"
  },
  LanguageConfig_EnterPassword_CN = {
    Text = "Input <color=#5EF2FF>Password</color>"
  },
  LanguageConfig_Event_ItemOwnCnt_CN = {
    Text = "In Possession: {s1}"
  },
  LanguageConfig_Event_ItemUseCancel_CN = {Text = "Cancel"},
  LanguageConfig_Event_ItemUseCnt_CN = {
    Text = "Number of Uses"
  },
  LanguageConfig_Event_ItemUseConfirm_CN = {Text = "Confirm"},
  LanguageConfig_Event_ItemUseLeftCnt_CN = {
    Text = "Remaining: {s1}"
  },
  LanguageConfig_Event_ItemUseTitle_CN = {Text = "Quick Use"},
  LanguageConfig_Event_Shop_BuyBtn_N_CN = {Text = "Cancel"},
  LanguageConfig_Event_Shop_BuyBtn_Y_CN = {Text = "Confirm"},
  LanguageConfig_Event_Shop_BuyTip_1_CN = {
    Text = "Insufficient Black Sigils"
  },
  LanguageConfig_Event_Shop_BuyTip_2_CN = {
    Text = "Insufficient Black Sigils"
  },
  LanguageConfig_Event_Shop_String_5_CN = {Text = "Sold Out"},
  LanguageConfig_ExaltUpgradeDescription_CN = {
    Text = "Equals Average Lv. of other Skills"
  },
  LanguageConfig_ExchangeConfirmText_CN = {
    Text = "Insufficient \"Silver,\" would you like to use \"Silver Prime\" × {s1} to exchange for an equal amount of \"Silver\""
  },
  LanguageConfig_ExchangeConfirmTitle_CN = {
    Text = "Insufficient Silvers"
  },
  LanguageConfig_ExchangeConfirm_CN = {
    Text = "Confirm Exchange"
  },
  LanguageConfig_ExchangeCostInfoPreviewTips_CN = {
    Text = "You will obtain <Blue:{s1}> <Blue:{s2}> through exchange."
  },
  LanguageConfig_ExchangeCostItemEnoughTips_CN = {
    Text = "Exchanged Product"
  },
  LanguageConfig_ExchangeCostItemNotEnoughTips_CN = {
    Text = "Insufficient Materials"
  },
  LanguageConfig_ExchangeCostItemNumNotEnoughTips_CN = {
    Text = "Insufficient selected materials: {s1}, unable to proceed with the exchange."
  },
  LanguageConfig_ExchangeCostItemNumReachLimitTips_CN = {
    Text = "The quantity of the currently selected consumable item has reached the limit."
  },
  LanguageConfig_ExchangeCostSelectLimitTips_CN = {
    Text = "You can select up to 6 types of materials and cannot choose more."
  },
  LanguageConfig_ExchangeCostSelectPanelTips_CN = {
    Text = "Consume the selected materials to obtain <Blue:{s1}> new materials"
  },
  LanguageConfig_ExchangeCostSelectPanelTitle_CN = {
    Text = "Select Materials"
  },
  LanguageConfig_ExchangeNumZeroText_CN = {
    Text = "The exchange quantity cannot be 0."
  },
  LanguageConfig_ExchangePlanSaveTips_CN = {
    Text = "Thousand Faces Seal Conversion Settings Saved"
  },
  LanguageConfig_ExchangeShopRules_CN = {
    Text = [[
<Title:Exchange Shop>
: Keepers can exchange items at various Exchange Shops by spending the corresponding currency.
: When a Keeper's Investigation Level increases, the Exchange Shop will upgrade accordingly and unlock new content.
: Items in the Exchange Shop will automatically restock after a set period of time.

<Title:Rose Scrip Exchange>
: Keepers can obtain "Rose Scrip" by clearing a main story Investigation Event for the first time, or through "Dissolution Ruins: Rose Scrip Hunting," "Assignment Rewards," "Course Rewards," and limited-time event rewards.

<Title:Radix Sediment Exchange>
: Keepers can obtain "Radix Sediment" by Awakening.

<Title:Investigation Exchange>
: Keepers can obtain "Investigation Badge" by achieving a three-star rating in main story Investigation Event stages or through "Arcane Dominion".

<Title:Lightless Exchange>
: Keepers can obtain "Black Offering" through "Lightless Realm" or "D-Effect Zone".

<Title:D-Jewel Exchange>
: Keepers can obtain "D-Jewel" through "Training Tasks: Weekly Trial".]]
  },
  LanguageConfig_ExchangeTips_CN = {
    Text = "Are you sure you want to consume the following materials to obtain <Blue:{s2}> <Blue:{s3}>?"
  },
  LanguageConfig_ExchangeTitle_CN = {
    Text = "Redeem Silver"
  },
  LanguageConfig_Exchange_Start_CN = {
    Text = "Substitution"
  },
  LanguageConfig_ExitInvestigation_CN = {Text = "Quit"},
  LanguageConfig_ExpFullTips_CN = {Text = "Full"},
  LanguageConfig_ExpiredConvertText_CN = {
    Text = "Some items have been converted"
  },
  LanguageConfig_ExpiredText_CN = {
    Text = "The following items have expired and can no longer be used."
  },
  LanguageConfig_ExploreCurseConfirm_CN = {
    Text = "Press On (Stress Deprecated)"
  },
  LanguageConfig_ExploreCurseDesc_CN = {
    Text = [[
Under immense pressure, your mind grows ever taut, inching closer to an unseen Critical Point. (Stress Deprecated)

You obtained {s1} "{s2}" card(s).]]
  },
  LanguageConfig_ExploreCurseTitle_CN = {
    Text = "Symptoms (Stress Deprecated)"
  },
  LanguageConfig_ExploreSpiritDesc_CN = {
    Text = "An unseen gaze bears down on you with an almost physical weight. You struggle to breathe as your vision slowly blurs... (Stress Deprecated)"
  },
  LanguageConfig_ExploreSpiritTitle_CN = {
    Text = "Stress Overload (Stress Deprecated)"
  },
  LanguageConfig_ExploreStressMaxReduceMaxHP_CN = {
    Text = "{s1} Max HP"
  },
  LanguageConfig_ExploreStressRaise_CN = {
    Text = "+{s1} Pressure"
  },
  LanguageConfig_ExtraGift_CN = {Text = "Bonus"},
  LanguageConfig_ExtraSSRWeaponRuleContent_CN = {
    Text = [[
<Title:Overlimit Causality>
Under normal circumstances, an Awakener can only equip up to one SSR Wheel of Destiny.
When the Awakener equips a +12 SSR Wheel of Destiny, "Overlimit Causality" activates, allowing the Awakener to equip two SSR Wheels of Destiny simultaneously.]]
  },
  LanguageConfig_ExtraSSRWeaponRuleTitle_CN = {Text = "Rules"},
  LanguageConfig_ExtraSSRWeaponUnlockTips_CN = {
    Text = "Overlimit Causality Activated!"
  },
  LanguageConfig_FailureConfirm_CN = {Text = "Retreat"},
  LanguageConfig_FailureHint_CN = {
    Text = "Strengthen your Awakeners to overcome the challenges ahead."
  },
  LanguageConfig_FastPromotionTypeName_CN = {
    Text = "Gnosis Amplifier"
  },
  LanguageConfig_FavorSettleShowSourceTabActivity_CN = {
    Text = "Event Bonus"
  },
  LanguageConfig_FavorSettleShowSourceTabAssist_CN = {
    Text = "Support Bonus"
  },
  LanguageConfig_FavorSettleShowSourceTabCard_CN = {Text = "Play card"},
  LanguageConfig_FavorSettleShowSourceTabCost_CN = {
    Text = "Arithmetica"
  },
  LanguageConfig_FavorSettleShowSourceTabKeeper_CN = {Text = "Keyflare"},
  LanguageConfig_FavorSettleShowSourceTabManual_CN = {Text = "Manual"},
  LanguageConfig_FavorSettleShowSourceTabTotal_CN = {Text = "Total"},
  LanguageConfig_FavorSettleShowSourceTabUlti_CN = {Text = "Aliemus"},
  LanguageConfig_FavorSettleShowSourceTabWeapon_CN = {Text = "WoD Bonus"},
  LanguageConfig_FavorabilityIncrease_CN = {
    Text = "{s1}'s Affinity <color=#1AE8F5>+{s2}</color>!"
  },
  LanguageConfig_FavorabilityLimit_description_02_CN = {
    Text = "The following Awakeners' Affinity has maxed:"
  },
  LanguageConfig_FavorabilityLimit_description_CN = {
    Text = "Affinity Base Cap: 42000"
  },
  LanguageConfig_FavorabilityUnlockCondition_1_CN = {
    Text = "Unlocks when {s1}'s Affinity reaches {s2}."
  },
  LanguageConfig_FavorabilityUnlockCondition_2_CN = {
    Text = "<Gray1:Unlocks when {s1}'s Affinity reaches {s2}.>"
  },
  LanguageConfig_FightAgain_CN = {
    Text = "Retry Battle"
  },
  LanguageConfig_FilterAwakerOptionsTipsDesc_CN = {
    Text = "See what teams are available for the Awakener selected."
  },
  LanguageConfig_FilterAwakerOptionsTipsTitle_CN = {
    Text = "Select Awakener"
  },
  LanguageConfig_FilterAwakerUnableSelect_CN = {
    Text = "Cannot Select"
  },
  LanguageConfig_FinalBoss_Bubble1_CN = {
    Text = "Such... presumption..."
  },
  LanguageConfig_FinalBoss_Bubble2_CN = {
    Text = "There is no need... to struggle..."
  },
  LanguageConfig_FinalBoss_Bubble3_CN = {
    Text = "Silver Six Wings, grant thee protection."
  },
  LanguageConfig_FinalBoss_Bubble4_CN = {
    Text = "Twin Wings... the silver key tilts here."
  },
  LanguageConfig_FinalBoss_Bubble5_CN = {
    Text = "Four Wings... the radiant feathers shine here."
  },
  LanguageConfig_FinalBoss_Bubble6_CN = {
    Text = "Six Wings... the end descends here!"
  },
  LanguageConfig_FinalBoss_Name_CN = {
    Text = "\"Tawil: Gateway of All Realms\""
  },
  LanguageConfig_FinalBoss_Tips1_CN = {
    Text = "Even an omniscient deity has weaknesses. Using a Posse will cause it to change its intent, so adapting your strategy can help you overcome it more effectively."
  },
  LanguageConfig_FinalBoss_Tips2_CN = {
    Text = "Playing a large number of Command Cards will cause it to accelerate its Actions—prepare your defenses in advance!"
  },
  LanguageConfig_FinalBoss_Tips3_CN = {
    Text = "Its abilities are enhanced, and switching between different intents will trigger additional effects. Proceed with caution!"
  },
  LanguageConfig_FirstTimeNormalRewardTagText_CN = {
    Text = "First Clear Double Rewards"
  },
  LanguageConfig_FirstUnity_Monster_Tips_1_CN = {
    Text = "Silver Six Wings, grant thee protection."
  },
  LanguageConfig_FirstUnity_Monster_Tips_2_CN = {
    Text = "Twin wings unfurled, Aliemus converges."
  },
  LanguageConfig_FirstUnity_Monster_Tips_3_CN = {
    Text = "Four wings unfurled, silver feathers shine!"
  },
  LanguageConfig_FirstUnity_Monster_Tips_4_CN = {
    Text = "Six wings unfurled, judgment is nigh!"
  },
  LanguageConfig_FirstUnity_Monster_Tips_5_CN = {
    Text = "Aliemus is full—judgment is nigh!"
  },
  LanguageConfig_FiveFreePullsTips_CN = {
    Text = "Free Awakening ×{s1}"
  },
  LanguageConfig_Float_Tip_BloodDevour_CN = {
    Text = "Devouring effect activated!"
  },
  LanguageConfig_Float_Tip_DefenceCrash_CN = {
    Text = "Shield Broken!"
  },
  LanguageConfig_Float_Tip_DimensionJump_CN = {
    Text = "Leap effect activated!"
  },
  LanguageConfig_Float_Tip_EnergyDown_CN = {
    Text = "Energy decreasing..."
  },
  LanguageConfig_Float_Tip_Revive_CN = {Text = "Rebirth"},
  LanguageConfig_Float_Tip_TentacleFull_CN = {
    Text = "Tentacles overflowing!"
  },
  LanguageConfig_ForceAssistTeam_CN = {
    Text = "You must deploy 1 Support Awakener."
  },
  LanguageConfig_ForgedRelicTypeName_CN = {
    Text = "<OrangeRelic:Golden Relic>"
  },
  LanguageConfig_Formation_Administration_CombatNum_String_CN = {
    Text = "Total Power"
  },
  LanguageConfig_Formation_Administration_Current_Team_String_CN = {
    Text = "Current Team"
  },
  LanguageConfig_Formation_Administration_Sure_Btn_CN = {Text = "Select"},
  LanguageConfig_Formation_Administration_Title_String_CN = {
    Text = "Team Management"
  },
  LanguageConfig_Formation_CurrentTeam_AvgLevelNum_String_CN = {
    Text = "Current Team Average Level"
  },
  LanguageConfig_Formation_Default_TeamName_String1_CN = {Text = "Team 1"},
  LanguageConfig_Formation_Default_TeamName_String2_CN = {Text = "Team 2"},
  LanguageConfig_Formation_Default_TeamName_String3_CN = {Text = "Team 3"},
  LanguageConfig_Formation_Default_TeamName_String4_CN = {Text = "Team 4"},
  LanguageConfig_Formation_Default_TeamName_String5_CN = {Text = "Team 5"},
  LanguageConfig_Formation_EnterCopy_Btn_CN = {
    Text = "Investigate"
  },
  LanguageConfig_Formation_Fast_Btn_CN = {
    Text = "Quick Lineup"
  },
  LanguageConfig_Formation_Fast_Sure_Btn_CN = {Text = "Save"},
  LanguageConfig_Formation_RecommendLevel_CN = {Text = "Rec. Level"},
  LanguageConfig_Formation_RecommendTeam_LevelNum_String_CN = {
    Text = "Rec. Level for the Stage"
  },
  LanguageConfig_Formation_RenameTeam_Back_Btn_CN = {Text = "Cancel"},
  LanguageConfig_Formation_RenameTeam_CurrentTeam_String_CN = {
    Text = "Current Name:"
  },
  LanguageConfig_Formation_RenameTeam_Recommend_String_CN = {
    Text = "Click to Edit"
  },
  LanguageConfig_Formation_RenameTeam_Sure_Btn_CN = {Text = "Confirm"},
  LanguageConfig_Formation_RenameTeam_Title_String_CN = {
    Text = "Edit Team Name"
  },
  LanguageConfig_Formation_Role_ForceAssist_Recommend_CN = {
    Text = "<Blue:Deploy Support Awakener>"
  },
  LanguageConfig_Formation_Role_Recommend_String_CN = {
    Text = "Tap to Deploy"
  },
  LanguageConfig_Formation_SelectRole_Details_Btn_CN = {Text = "Details"},
  LanguageConfig_Formation_SelectRole_DifferentOccupation_String_CN = {
    Text = "Realm Conflict"
  },
  LanguageConfig_Formation_SelectRole_NotBattle_String_CN = {
    Text = "Not Available"
  },
  LanguageConfig_Formation_SelectRole_Nothing_Tips_CN = {
    Text = "No Awakeners of his Realm"
  },
  LanguageConfig_Formation_SelectRole_Recommend_String1_CN = {
    Text = "No Awakener Selected"
  },
  LanguageConfig_Formation_SelectRole_Recommend_String2_CN = {
    Text = "Select Awakeners from the left"
  },
  LanguageConfig_Formation_SelectRole_Sure_Btn1_CN = {Text = "Remove"},
  LanguageConfig_Formation_SelectRole_Sure_Btn2_CN = {Text = "Deploy"},
  LanguageConfig_Formation_SelectRole_Sure_Btn3_CN = {Text = "Replace"},
  LanguageConfig_Formation_SelectRole_Title_String_CN = {
    Text = "Select Awakener"
  },
  LanguageConfig_FreeTrialRuleDesc_CN = {
    Text = [[
In the Awakener Trials, Keepers can participate in all Awakener Trial Stages to help you master the basics of using Awakeners.
The Permanent Awakener Trial Stage will provide First Clear Rewards of Silver and Pure Core!
The Limited Awakener Trial Stage will provide First Clear Rewards of Radix Sediment.]]
  },
  LanguageConfig_FreeTrialRuleTitle_CN = {Text = "Rules"},
  LanguageConfig_FreeTrialTitle_CN = {
    Text = "Awakener Trial"
  },
  LanguageConfig_Frenzy_CN = {Text = "Hehehehehe"},
  LanguageConfig_FriendGameCount_CN = {
    Text = "Friendly Match {s1}<size=24>Invitations</size>"
  },
  LanguageConfig_FriendGameInviteTipsDraft_CN = {
    Text = "Inviting you to participate in Draft Pick Mode..."
  },
  LanguageConfig_FriendGameInviteTipsNormal_CN = {
    Text = "Inviting you to participate in All Pick Mode..."
  },
  LanguageConfig_FriendGameNull_CN = {
    Text = "Invitation Canceled"
  },
  LanguageConfig_FriendGameWaitAccept_CN = {
    Text = "Accept the Friendly Match Invitation"
  },
  LanguageConfig_FriendGameWaitFormation_CN = {
    Text = "Edit Roster"
  },
  LanguageConfig_FriendGame_CN = {
    Text = "Friendly Match"
  },
  LanguageConfig_FriendInvitationCopy_CN = {Text = "Copy"},
  LanguageConfig_FriendInvitationPaste_CN = {Text = "Paste"},
  LanguageConfig_FriendInvitationRule_CN = {
    Text = [[
<Title:Mythag Enrollment Invite>
1. Invite new Keepers to join Mythag by sharing invitation codes, embarking on an adventurous journey together.
2. After the invited Keepers complete their tasks, you can claim task rewards to obtain "Glimmer". When the amount of "Glimmer" reaches certain goals, you can claim various rewards!
3. When the invited Keeper's Level reaches 5/10/15/20, you can obtain 20/20/20/40 respectively  "Glimmer".
4. Each Keeper can obtain task rewards from at most 50 invited Keepers; no further rewards will be provided for exceeding this number.
5. The invited Keepers will only be counted toward the total number of invitations after their Keeper Level reaches Level 5.
<Title:Bind Invitation>
1. Keepers can fill in the invitation code to bind with the inviting player and immediately receive a reward of Silver*300!
2. Each Keeper can only enter an invitation code within the first 7 days after arriving at Mythag. After this period, the "Bind Invite" option will be closed.]]
  },
  LanguageConfig_FriendInvitationShareText_CN = {
    Text = [[
Join Morimens and embark on an adventure journey! Download using my invitation code {s1} to claim exclusive rewards!
{s2}]]
  },
  LanguageConfig_FriendInvitationTips_Accepted_CN = {
    Text = "The invitation from <Blue:{s1}> has been accepted!"
  },
  LanguageConfig_FrozenResentment_CN = {
    Text = "See no evil. Hear no evil. Do not walk into the @1..."
  },
  LanguageConfig_FunctionNotComplete_CN = {
    Text = "Feature not yet completed"
  },
  LanguageConfig_GMNowVersionShowDirty_CN = {
    Text = "(Not Latest)"
  },
  LanguageConfig_GMNowVersionShow_CN = {
    Text = "{s1} Version: <color=#75ecff>{s2}</color> ({s3})"
  },
  LanguageConfig_GMUserIdText_CN = {Text = "UID: {s1}"},
  LanguageConfig_GMVersionText_CN = {Text = "Ver: v{s1}"},
  LanguageConfig_GamePassportTip_CN = {
    Text = [[
Unlock Premium Archives
Claim Extra Task Rewards]]
  },
  LanguageConfig_GamePassportTitle_CN = {Text = "Curriculum"},
  LanguageConfig_GenderChangeConfirmContent_CN = {
    Text = "Switch the gender of the Keeper to <Blue:\"{s1}\"> and experience the game's storyline."
  },
  LanguageConfig_GenderChangeConfirmFreeTips_CN = {
    Text = "This modification is free. Future modifications will consume <Blue:\"{s1}\"*{s2}>."
  },
  LanguageConfig_GenderChangeConfirmTitle_CN = {
    Text = "Switch Gender"
  },
  LanguageConfig_GenderChangeSuccessfulTips_CN = {
    Text = "Gender has been changed to: {s1}"
  },
  LanguageConfig_GetConditionStr_CN = {
    Text = "May drop starting at attempt {s1}"
  },
  LanguageConfig_GetRelic_CN = {
    Text = "Obtain Relic"
  },
  LanguageConfig_GetSSRDecompose_CN = {
    Text = "SSR Disassembly Obtained"
  },
  LanguageConfig_GiftDiamondDeductTip_CN = {
    Text = [[
<size=30><color=#ACBFCA>When consuming "Silver Prime", gifted "Silver Prime" will be deducted first.
(Extracted: {s1}, Gifted: {s2})</color></size>]]
  },
  LanguageConfig_GiveAwayItem_CN = {Text = "Gift"},
  LanguageConfig_GoGetWord_CN = {Text = "Purchase"},
  LanguageConfig_GoTo_CN = {Text = "Proceed"},
  LanguageConfig_GoldShopRefreshDesc_CN = {
    Text = "{s1}h {s2}m"
  },
  LanguageConfig_GoldShopRefreshTimesOutTips_CN = {
    Text = "Manual Refresh Limit Reached"
  },
  LanguageConfig_GoldShopRuleTitle_CN = {
    Text = "Gold Voucher Redemption Guide"
  },
  LanguageConfig_GoldenWeekSummonDesc1_CN = {
    Text = "<SummonOrange:Selected Awakener & WoD> Rate-Up Banner!"
  },
  LanguageConfig_GoldenWeekSummonDesc2_CN = {
    Text = "Cannot be changed once selected"
  },
  LanguageConfig_GoodSourcePVP_CN = {Text = "Traphase"},
  LanguageConfig_GoodSourceSocial_CN = {
    Text = "Keeper Profile"
  },
  LanguageConfig_GuideNote_Breakthrough_CN = {
    Text = "Meet any of the Conditions:"
  },
  LanguageConfig_GuideNote_CrazyOmen_CN = {
    Text = [[
Madness Omen
A type of Awakener Talent. The Awakener starts each Exploration with more Aliemus.

How to level up:]]
  },
  LanguageConfig_GuideNote_ExplorationProgress_CN = {
    Text = "Current Progress"
  },
  LanguageConfig_GuideNote_Format_CN = {Text = [[

   {s1}]]},
  LanguageConfig_GuideNote_MaterialMet_CN = {
    Text = "You Have All Items"
  },
  LanguageConfig_GuideNote_MaterialNeeded_CN = {
    Text = "Items Still Needed"
  },
  LanguageConfig_GuideNote_MoreImprovement_CN = {
    Text = "More Upgrades"
  },
  LanguageConfig_GuideNote_RecTeam_Text_Rec_Abyss_CN = {
    Text = "High usage in D-Effect Zone"
  },
  LanguageConfig_GuideNote_RecTeam_Text_Rec_CN = {
    Text = "Suggested Lineup"
  },
  LanguageConfig_GuideNote_RecTeam_Text_Rec_DailyChallenge_CN = {
    Text = "High usage in Phantasmal Dive"
  },
  LanguageConfig_GuideNote_RecommendMystic_CN = {
    Text = "Recc. Covenant"
  },
  LanguageConfig_GuideNote_Recommend_Attributes_CN = {
    Text = "Rec. Attributes:"
  },
  LanguageConfig_GuideNote_ResExploration_MainCopy_CN = {
    Text = "Investigation"
  },
  LanguageConfig_GuideNote_ResExploration_Tag_Achieve_CN = {
    Text = "Achievements"
  },
  LanguageConfig_GuideNote_ResExploration_Tag_First_CN = {
    Text = "First Clear"
  },
  LanguageConfig_GuideNote_ResExploration_Tag_Hide_CN = {Text = "Hidden"},
  LanguageConfig_GuideNote_ResExploration_Tag_Perfect_CN = {
    Text = "Three Stars"
  },
  LanguageConfig_GuideNote_ResSummary_Achievement_CN = {
    Text = "Achievements"
  },
  LanguageConfig_GuideNote_ResSummary_Infinity_CN = {Text = "Unlimited"},
  LanguageConfig_GuideNote_ResSummary_Shop_CN = {
    Text = "Shop Exchange"
  },
  LanguageConfig_GuideNote_ResetTime_CN = {Text = "Reset Time"},
  LanguageConfig_GuideNote_Rules_Description3_CN = {
    Text = [[
<Title:Growth Guide>
Select an Awakener to view required materials and recommended Team Lineups & Covenants. Material costs are calculated based on what you currently have and your reachable limit.]]
  },
  LanguageConfig_GuideNote_Rules_Title1_CN = {
    Text = "Daily Drills"
  },
  LanguageConfig_GuideNote_Rules_Title2_CN = {
    Text = "Weekly Trials"
  },
  LanguageConfig_GuideNote_Rules_Title3_CN = {
    Text = "Growth Guide"
  },
  LanguageConfig_GuideNote_Rules_Title4_CN = {
    Text = "Taboo Quests"
  },
  LanguageConfig_GuideNote_Rules_Title5_CN = {
    Text = "Argent Journey"
  },
  LanguageConfig_GuideNote_Rules_Title6_CN = {
    Text = "Silver Survey"
  },
  LanguageConfig_GuideNote_SkillImprovement_CN = {
    Text = "Requirements"
  },
  LanguageConfig_GuideNote_Title1_CN = {Text = "Handbook"},
  LanguageConfig_GuideNote_Title2_CN = {
    Text = "Periodic Tasks"
  },
  LanguageConfig_GuideNote_Title3_CN = {
    Text = "Weekly Trials"
  },
  LanguageConfig_GuideNote_Title4_CN = {
    Text = "Growth Guide"
  },
  LanguageConfig_GuideNote_Title5_CN = {
    Text = "Taboo Quests"
  },
  LanguageConfig_GuideNote_Title6_CN = {
    Text = "Argent Journey"
  },
  LanguageConfig_GuideNote_Title7_CN = {
    Text = "Silver Survey"
  },
  LanguageConfig_HZWMainDia1_CN = {
    Text = "Outlander, don't you dare underestimate us!"
  },
  LanguageConfig_HZWMainDia2_CN = {
    Text = "Don't cause trouble here, outlander!"
  },
  LanguageConfig_HalfBleeding_CN = {
    Text = "Bleed Halved"
  },
  LanguageConfig_HolyRelicTypeName_CN = {
    Text = "<OrangeRelic:Blessed Relic>"
  },
  LanguageConfig_Hour_CN = {Text = "h"},
  LanguageConfig_HowToPlayTxt_CN = {
    Text = "Event Rules"
  },
  LanguageConfig_ImmuneSpDown_CN = {
    Text = "Immune to Arithmetica reduction"
  },
  LanguageConfig_InGameDownloadChecking_CN = {
    Text = "Verifying resources, please wait...{s1}%"
  },
  LanguageConfig_InGameDownloadReady_CN = {
    Text = "Preparing to Download Resources"
  },
  LanguageConfig_InGameDownloadRedownloading_CN = {
    Text = "Re-downloading resources, please wait...{s1}%"
  },
  LanguageConfig_InGameDownloadUnzipStart_CN = {
    Text = "Preparing to Extract Resources"
  },
  LanguageConfig_InGameDownloadUnziping_CN = {
    Text = "Extracting resources, please wait...{s1}%"
  },
  LanguageConfig_InGameDownloadingProg_CN = {
    Text = "Downloading {s1}"
  },
  LanguageConfig_InGameDownloadingTips_CN = {
    Text = "Disabling power-saving strategies or low battery mode allows background downloads, and enabling notification permissions will provide updates on the download status"
  },
  LanguageConfig_InGameDownloadingTitle_CN = {
    Text = "Resource Download"
  },
  LanguageConfig_InheritConsumeDrawItemConvertTips_CN = {
    Text = "About to transform into \"Pure Core\""
  },
  LanguageConfig_InterludeStageRewardsTitle_CN = {
    Text = "3-Star Rewards"
  },
  LanguageConfig_InvestAchievement_CN = {
    Text = "Achievements/Investigation Achievements"
  },
  LanguageConfig_InvestigationBadgeShopRules_CN = {
    Text = [[
1. Keepers can redeem items by consuming a certain number of "Investigation Badges."
2. When the Keeper Level increases, the Investigation Exchange Shop will upgrade and unlock new content.
3. The stock in the Investigation Exchange Shop will automatically refresh at regular intervals.
4. Keepers can obtain "Investigation Badges" by achieving three stars in main story investigation events or through "Arcane Dominion."]]
  },
  LanguageConfig_Investigation_Failed_CN = {
    Text = "Investigation Terminated"
  },
  LanguageConfig_Investigation_Successful_CN = {
    Text = "Investigation Complete"
  },
  LanguageConfig_InviteAwaker_CN = {
    Text = "Free Awakening"
  },
  LanguageConfig_InviteWeapon_CN = {
    Text = "Select Wheel of Destiny"
  },
  LanguageConfig_IsNewDotText_CN = {Text = "HOT"},
  LanguageConfig_ItemByDecompose_CN = {
    Text = "Materials obtained from dismantling"
  },
  LanguageConfig_ItemEquipping_CN = {Text = "Current"},
  LanguageConfig_ItemForCompose_CN = {Text = "Recipe"},
  LanguageConfig_ItemGain_AwakerGainLikeReward_CHN_CN = {
    Text = "Affinity Reward"
  },
  LanguageConfig_ItemGain_String_LevelUpGet_CHN_CN = {
    Text = "Overflow XP Refund"
  },
  LanguageConfig_ItemGain_String_MainCont_CHN_CN = {
    Text = "Tap the screen to continue"
  },
  LanguageConfig_ItemGain_String_MainTitle_CHN_CN = {Text = "New Items"},
  LanguageConfig_ItemGain_String_MainTitle_CN = {Text = "New Items"},
  LanguageConfig_ItemGain_String_MainTitle_ENG_CN = {Text = "ITEMS"},
  LanguageConfig_ItemGain_String_ShareTitle_CN = {
    Text = "Share Rewards"
  },
  LanguageConfig_ItemGain_String_SpecialItemUse_CN = {Text = "New Items"},
  LanguageConfig_ItemGain_String_WorkCont_CHN_CN = {
    Text = "Tap the screen to continue"
  },
  LanguageConfig_ItemGain_String_WorkTitle_CHN_CN = {Text = "New Items"},
  LanguageConfig_ItemNameNumNextLineShow_CN = {
    Text = "{s1}\n×{s2}"
  },
  LanguageConfig_ItemNameNumShow_CN = {
    Text = "\"{s1}\" × {s2}"
  },
  LanguageConfig_ItemNameShow_CN = {Text = "{s1}"},
  LanguageConfig_ItemNeed_CN = {Text = "Requires"},
  LanguageConfig_ItemType_Awaker_CN = {Text = "Awakener"},
  LanguageConfig_ItemType_HeadAndEmoji_CN = {
    Text = "Avatar and Emote"
  },
  LanguageConfig_ItemType_Material_CN = {Text = "Material"},
  LanguageConfig_ItemType_Specail_CN = {Text = "Special"},
  LanguageConfig_ItemType_Trinket_CN = {Text = "Covenant"},
  LanguageConfig_ItemType_Weapon_CN = {
    Text = "Wheel of Destiny"
  },
  LanguageConfig_ItemUseTimes_CN = {
    Text = "Number of Uses"
  },
  LanguageConfig_ItemUsingDesc_CN = {Text = "In Use"},
  LanguageConfig_KMMainDia1_CN = {
    Text = "Run... quickly..."
  },
  LanguageConfig_KMMainDia2_CN = {
    Text = "Ugh... it hurts..."
  },
  LanguageConfig_KPLevel_CN = {Text = "Keeper"},
  LanguageConfig_KarenActivityRewardBottomText_CN = {
    Text = "Current Cleaning Tools {s1}"
  },
  LanguageConfig_KarenActivityRewardTitle_CN = {
    Text = "Cleaning Allowance"
  },
  LanguageConfig_KeeperSkillCannotChange_CN = {
    Text = "Posses cannot be changed in the current dungeon"
  },
  LanguageConfig_KeeperSkillEnergyConsume_CN = {
    Text = "Keyflare Consumption: {s1}"
  },
  LanguageConfig_KeeperSkillEnergy_CN = {
    Text = "Keyflare {s1}"
  },
  LanguageConfig_KeeperSkillEquipPrompt_CN = {
    Text = "Posse {s1} selected"
  },
  LanguageConfig_KeeperSkillTitle_CN = {Text = "Posse"},
  LanguageConfig_Keeper_Cost_CN = {
    Text = "Consumption:"
  },
  LanguageConfig_KilledMonsterCount_CN = {
    Text = "<color=#5EF2FF> {s1} </color> Cats Captured"
  },
  LanguageConfig_LLMainDia1_CN = {
    Text = "Who—am—I?"
  },
  LanguageConfig_LLMainDia2_CN = {Text = "Mama?"},
  LanguageConfig_LLMainDia3_CN = {
    Text = "I will... protect"
  },
  LanguageConfig_LLMainDia4_CN = {
    Text = "Not... painful... at all."
  },
  LanguageConfig_LTMainDia1_CN = {
    Text = "Great! We never settled things last time!"
  },
  LanguageConfig_LTMainDia2_CN = {
    Text = "Check this out!"
  },
  LanguageConfig_LTMainDia3_CN = {
    Text = "Haha, this is way more fun than last time. I'm going all out!"
  },
  LanguageConfig_LTMainDia4_CN = {
    Text = "Now, the warm-up is over."
  },
  LanguageConfig_LackOfGoldCoin_CN = {
    Text = "Insufficient Rose Scrips"
  },
  LanguageConfig_LackOfItemForCompose_CN = {
    Text = "Insufficient materials"
  },
  LanguageConfig_LackOfItemForDecompose_CN = {
    Text = "No materials available for dismantling."
  },
  LanguageConfig_LackOfTrinketForRecast_CN = {
    Text = "No unequipped SSR Covenant."
  },
  LanguageConfig_LargeSubplotResonanceRules_CN = {
    Text = "1. Some Investigation Events in \"Special Ops\" have exclusive Resonances. Resonance upgrade materials can be used to activate Resonance effects, which provide powerful assistance during Investigations.\n2. During limited-time Awakener events, completing designated missions grants Resonance upgrade materials. After the event ends, 1 additional Resonance upgrade material can be exchanged by consuming \"Rose Scrip\" × 5000.\n3. Resonance nodes will appear on the map. Moving to a Resonance node will grant Resonance effects for the current exploration."
  },
  LanguageConfig_LargeSubplotTipsText_CN = {
    Text = [[
<Title:Special Ops>
1. To unlock Special Ops:
Complete the corresponding Investigation Operation;
Use "Reality Verge" *7 to unlock.
2. During Limited Time Special Ops events, they can be unlocked for free without consuming "Reality Verge." Investigation Progress will be preserved after the event ends.
3. Complete Special Ops Investigations for the first time to get Pure Cores, Keeper EXP, and Investigation Badges.]]
  },
  LanguageConfig_LargeSubplotTipsTitle_CN = {Text = "Rules"},
  LanguageConfig_LargeSubplotTitle_CN = {
    Text = "Special Ops"
  },
  LanguageConfig_LeaveSpStore_Tips_CN = {
    Text = [[
The writhing D-Mark lets out a hoarse whisper:
Leave, and you'll never be able to meet it here again.]]
  },
  LanguageConfig_LeftCountText_CN = {
    Text = "Attempts Remaining"
  },
  LanguageConfig_Less_Sweep_Item_CN = {
    Text = "Insufficient Sweep Tickets"
  },
  LanguageConfig_LevelDetailBattle_Boss_Tips_CN = {Text = "Boss"},
  LanguageConfig_LevelDetailBattle_Elite_Tips_CN = {Text = "Elite"},
  LanguageConfig_LevelDetailEnchantGroup_CN = {Text = "Orison"},
  LanguageConfig_LevelDetailRelicEnchantGroupNone_CN = {
    Text = "No Relics or Orisons Available"
  },
  LanguageConfig_LevelDetailRelicGroup_CN = {Text = "Relic"},
  LanguageConfig_LevelFailureGuide_CN = {
    Text = [[
Upgrade Awakeners
Enhance Awakener Skills
WoD Ascension
Enhance Covenant
Activate Enlighten]]
  },
  LanguageConfig_LevelLimitIncrease_CN = {
    Text = "Level Cap Increase"
  },
  LanguageConfig_LevelSuppression_Description_Detail_CN = {
    Text = "The recommended level indicates the Investigation's difficulty. If the team's average level or your Keeper Level is below this recommendation, significant challenges should be expected."
  },
  LanguageConfig_LevelSuppression_Description_Title_CN = {Text = "Rec. Level"},
  LanguageConfig_LevelSuppression_tips_CN = {
    Text = "Team Attributes {s1}"
  },
  LanguageConfig_LevelUnlockDesc_CN = {
    Text = "Unlock after Clearing {s1}"
  },
  LanguageConfig_LevelUpGamePassport_CN = {Text = "Upgrade"},
  LanguageConfig_LevelUpTipsAccountDamagerText_CN = {
    Text = "Stage Relic and Orison effects enhanced."
  },
  LanguageConfig_LevelUpTipsHpMultiplierText_CN = {
    Text = "CON now converts to <TipsHighlightText_1:{s1} > Max HP."
  },
  LanguageConfig_Level_Up_Energy_Str_CN = {Text = "Menophin"},
  LanguageConfig_Level_Up_Level_Str_CN = {Text = "Level"},
  LanguageConfig_Level_Up_Max_Energy_Str_CN = {
    Text = "Menophin Cap"
  },
  LanguageConfig_Level_Up_Tips_CN = {
    Text = "Keeper Level Up"
  },
  LanguageConfig_Level_Up_Title_CN = {Text = "Level Up"},
  LanguageConfig_LikeBounusTips_CN = {
    Text = "{s1} Affinity Bonus"
  },
  LanguageConfig_LikeSourceCollectionHallComment_CN = {
    Text = "Library Collections Comment"
  },
  LanguageConfig_LikeSourcePvpCollectionComment_CN = {
    Text = "Traphase Card Comments"
  },
  LanguageConfig_LilyResonance1_1_CN = {
    Text = "; Choose 1 out of 3 Normal Orisons"
  },
  LanguageConfig_LilyResonance1_2_CN = {
    Text = "; Choose 1 out of 3 Advanced Orisons"
  },
  LanguageConfig_LilyResonance4_1_CN = {
    Text = "; Gain 1 \"Insight\" card"
  },
  LanguageConfig_LilyResonance4_2_CN = {
    Text = "; Gain 2 \"Insight\" cards"
  },
  LanguageConfig_LimitedTimeFreeUnlock_CN = {
    Text = "Free Unlock Event"
  },
  LanguageConfig_LinkageActivityTitle_CN = {
    Text = "Multiverse Link"
  },
  LanguageConfig_Localized_CN = {Text = "Localized"},
  LanguageConfig_LoginInterface_Announcement_CN = {Text = "Notice"},
  LanguageConfig_LoginInterface_Btn_Enter_CN = {
    Text = "Enter Mythag"
  },
  LanguageConfig_LoginPV1_Name_CN = {Text = "Morimens"},
  LanguageConfig_LoginPV2_Name_CN = {
    Text = "May the Silver Key Guide Us"
  },
  LanguageConfig_LoginPV3_Name_CN = {
    Text = "Ex Oblivione  <▼>"
  },
  LanguageConfig_LoginPV4_Name_CN = {
    Text = "When the Stars Are Right"
  },
  LanguageConfig_LoginPlatFormActivityTxt_CN = {
    Text = "Complete profile, play and extract Silver Prime from different devices to win rewards."
  },
  LanguageConfig_LoginPvModifyTipDesc_CN = {
    Text = "The selected animation will play on each subsequent login. However, when the investigation reaches a new stage, the new animation will play first before reverting to your selection. Clearing game data or reinstalling the app will reset your animation selection."
  },
  LanguageConfig_LoginPvModifyTipTitle_CN = {
    Text = "Description"
  },
  LanguageConfig_Login_ResetLoginBackground_CN = {
    Text = "Reset Login Background"
  },
  LanguageConfig_Login_SetLoginBackground_CN = {
    Text = "Set as Login Background"
  },
  LanguageConfig_LotteryCoreRewardLabel_CN = {Text = "Special"},
  LanguageConfig_LotteryCoreRewardResetTimes_CN = {
    Text = "Remaining resets for special items: {s1}"
  },
  LanguageConfig_LotteryCoreReward_CN = {
    Text = "Special Items"
  },
  LanguageConfig_LotteryDrawBtnText_CN = {
    Text = "Poetry Exchange"
  },
  LanguageConfig_LotteryNormalReward_CN = {
    Text = "Common Items"
  },
  LanguageConfig_LotteryPhoneticDialogue10_CN = {
    Text = "Be more devout, offer more sacrifices... the Divine Realm watches your prayers and will answer you one day."
  },
  LanguageConfig_LotteryPhoneticDialogue11_CN = {
    Text = "Even the most ordinary soul can be moved by these verses... This flower blooms for you!"
  },
  LanguageConfig_LotteryPhoneticDialogue12_CN = {
    Text = "Poems carry their own emotions, just as flowers carry their own meanings. This one is for you."
  },
  LanguageConfig_LotteryPhoneticDialogue13_CN = {
    Text = "Behold, I shall fight on forever."
  },
  LanguageConfig_LotteryPhoneticDialogue14_CN = {
    Text = "Have you come to witness my triumph?"
  },
  LanguageConfig_LotteryPhoneticDialogue15_CN = {
    Text = "Struggle all you like, my dear. Would you like the teacher to give you a pat on the head?"
  },
  LanguageConfig_LotteryPhoneticDialogue16_CN = {
    Text = "With nothing but junk like this, what do you think you can save?"
  },
  LanguageConfig_LotteryPhoneticDialogue17_CN = {
    Text = "Oh, you got quite lucky, dear customer. Would you like to try again?"
  },
  LanguageConfig_LotteryPhoneticDialogue18_CN = {
    Text = "Would you like to take another look? My shop has even more precious items in stock."
  },
  LanguageConfig_LotteryPhoneticDialogue19_CN = {
    Text = "This report is quite delectable. My thanks for the treat."
  },
  LanguageConfig_LotteryPhoneticDialogue1_CN = {
    Text = "Thank you for your kindness, dear."
  },
  LanguageConfig_LotteryPhoneticDialogue20_CN = {
    Text = "Mm, I'll take it. Anything else?"
  },
  LanguageConfig_LotteryPhoneticDialogue21_CN = {
    Text = "Thank you for your gift. Please accept these in return."
  },
  LanguageConfig_LotteryPhoneticDialogue22_CN = {
    Text = "I've found some rare materials. I hope they'll be of use to you."
  },
  LanguageConfig_LotteryPhoneticDialogue23_CN = {
    Text = "A simple appetizer, bon appétit."
  },
  LanguageConfig_LotteryPhoneticDialogue24_CN = {
    Text = "This dish was prepared by His Majesty's own hand. We hope it pleases your palate."
  },
  LanguageConfig_LotteryPhoneticDialogue25_CN = {
    Text = "Don't be too caught up in techniques and rules."
  },
  LanguageConfig_LotteryPhoneticDialogue26_CN = {
    Text = "Rationality only teaches you to mimic, while madness allows you to create."
  },
  LanguageConfig_LotteryPhoneticDialogue27_CN = {
    Text = "People fear madness because they have never glimpsed the truth."
  },
  LanguageConfig_LotteryPhoneticDialogue28_CN = {
    Text = "Did you see it? The real world!"
  },
  LanguageConfig_LotteryPhoneticDialogue29_CN = {
    Text = "I saw the true colors. How magnificent."
  },
  LanguageConfig_LotteryPhoneticDialogue2_CN = {
    Text = "My, what wonderful luck! Take good care of it."
  },
  LanguageConfig_LotteryPhoneticDialogue30_CN = {
    Text = "Madness and absurdity are the beauty of reality and the beauty of art!"
  },
  LanguageConfig_LotteryPhoneticDialogue31_CN = {
    Text = "Darkness. The stain remains. Keep going, you must wash away your sins."
  },
  LanguageConfig_LotteryPhoneticDialogue32_CN = {
    Text = "How beautiful, I see your pure soul..."
  },
  LanguageConfig_LotteryPhoneticDialogue33_CN = {
    Text = [[
Hey, Keeper! Even if things played out exactly the same, you'd still save me, right?
...Then I can sleep easily. Th-ahem, I mean, thank you.]]
  },
  LanguageConfig_LotteryPhoneticDialogue34_CN = {
    Text = "I've been dreaming about the past constantly lately. It's driving me mad. This better be useful."
  },
  LanguageConfig_LotteryPhoneticDialogue35_CN = {
    Text = "The Divine Mother has made a noble sacrifice for Lemuria, and we are willing to exchange everything for her peace."
  },
  LanguageConfig_LotteryPhoneticDialogue36_CN = {
    Text = "Thank you for your tribute to the Divine Mother; I hope this brings her a good night's sleep."
  },
  LanguageConfig_LotteryPhoneticDialogue37_CN = {
    Text = "This dream will cycle on without end, and you...\nBe grateful—I shall permit you to be part of it."
  },
  LanguageConfig_LotteryPhoneticDialogue38_CN = {
    Text = "Have you ever seen what my dreams look like? That kind of filth, utterly corrupt to the core..."
  },
  LanguageConfig_LotteryPhoneticDialogue39_CN = {
    Text = "How redundant worldly possessions are. If you have any wish, why not whisper it straight to me...?"
  },
  LanguageConfig_LotteryPhoneticDialogue3_CN = {
    Text = "You've truly struck gold, young one! Everything in my shop is an ancient relic!"
  },
  LanguageConfig_LotteryPhoneticDialogue40_CN = {
    Text = "If you find yourself amid the desolate ruins of the Far East, beware—do not offer worship recklessly. Ghosts or demons? Heh... those are hardly worth mentioning."
  },
  LanguageConfig_LotteryPhoneticDialogue41_CN = {
    Text = "Coalsie, the best!"
  },
  LanguageConfig_LotteryPhoneticDialogue42_CN = {
    Text = "Coalsie, awesome!"
  },
  LanguageConfig_LotteryPhoneticDialogue43_CN = {
    Text = "Shiny! For you, Coalsie!"
  },
  LanguageConfig_LotteryPhoneticDialogue44_CN = {
    Text = "Friend, like it! Vortice, Coalsie, exchange!"
  },
  LanguageConfig_LotteryPhoneticDialogue45_CN = {
    Text = "Conch, so beautiful! Vortice, collect! Coalsie, prizes!"
  },
  LanguageConfig_LotteryPhoneticDialogue46_CN = {
    Text = "Vortice, likes it! Thank you, Coalsie!"
  },
  LanguageConfig_LotteryPhoneticDialogue47_CN = {
    Text = "That's right... You who have been forsaken by fate, now shatter its cage!"
  },
  LanguageConfig_LotteryPhoneticDialogue48_CN = {
    Text = "Ah, a cruel little jest of Fate."
  },
  LanguageConfig_LotteryPhoneticDialogue49_CN = {
    Text = "Breeding, growing up—without love, none of these things could happen for me."
  },
  LanguageConfig_LotteryPhoneticDialogue4_CN = {
    Text = "Chosen by such powerful magic... Could you be the legendary Chosen One?"
  },
  LanguageConfig_LotteryPhoneticDialogue50_CN = {
    Text = "When I arrived in that world alone, still very young, I learned so much from a certain person. I've kept pushing myself to learn every day since."
  },
  LanguageConfig_LotteryPhoneticDialogue51_CN = {
    Text = [[
Have you ever been loved by someone without reservation, or loved someone with everything you had? 
I think... it's a very beautiful thing.]]
  },
  LanguageConfig_LotteryPhoneticDialogue52_CN = {
    Text = [[
Human love, no, the love of living beings, is truly wonderful..
You'll have someone more important than yourself, more important than anything else.]]
  },
  LanguageConfig_LotteryPhoneticDialogue53_CN = {
    Text = "Please wait with me for the start of that radiant, glorious, and beautiful world."
  },
  LanguageConfig_LotteryPhoneticDialogue54_CN = {
    Text = "Thank you for the gift. It will surely bring us new discoveries."
  },
  LanguageConfig_LotteryPhoneticDialogue55_CN = {
    Text = "What? Seriously? You just hit the jackpot?!"
  },
  LanguageConfig_LotteryPhoneticDialogue56_CN = {
    Text = "You'd believe a word out of some little girl?"
  },
  LanguageConfig_LotteryPhoneticDialogue57_CN = {
    Text = "Wonderful! No, what I'm looking for isn't here... but I'm so happy for what everyone else has won."
  },
  LanguageConfig_LotteryPhoneticDialogue58_CN = {
    Text = "I... I am sure your wishes will all come true. I have faith in that."
  },
  LanguageConfig_LotteryPhoneticDialogue59_CN = {
    Text = "Hehe, Come on, don't run away now~ Savor it properly, this is the real thing—the fairy's own blessing!"
  },
  LanguageConfig_LotteryPhoneticDialogue5_CN = {
    Text = "Huh? Oh, take it. Thanks for your kindness, or whatever."
  },
  LanguageConfig_LotteryPhoneticDialogue60_CN = {
    Text = "So close, just the teensiest bit more! One more try, hmm?"
  },
  LanguageConfig_LotteryPhoneticDialogue61_CN = {
    Text = "Hehe... Think you can lay your hands on the almighty potion? A weakling like you? You can dream!"
  },
  LanguageConfig_LotteryPhoneticDialogue62_CN = {
    Text = "What?! Did you just steal my potion? Impossible! Stop running!!"
  },
  LanguageConfig_LotteryPhoneticDialogue63_CN = {
    Text = "It's all right. Stray onto the wrong path we may, eventually we'll reach the fabled Apple Isle."
  },
  LanguageConfig_LotteryPhoneticDialogue64_CN = {
    Text = "I knew you could do it!"
  },
  LanguageConfig_LotteryPhoneticDialogue65_CN = {
    Text = "Yaaawn—still no luck? Hurry it up, I need my nap."
  },
  LanguageConfig_LotteryPhoneticDialogue66_CN = {
    Text = "Mm-hmm, sure. Take whatever you want."
  },
  LanguageConfig_LotteryPhoneticDialogue6_CN = {
    Text = "Oh, not bad luck at all. Unlike Big John next door, my wares are all about practical results. Hope it serves you well."
  },
  LanguageConfig_LotteryPhoneticDialogue7_CN = {
    Text = "Reveal your deepest desires to me... I will grant you what you crave."
  },
  LanguageConfig_LotteryPhoneticDialogue8_CN = {
    Text = "I can sense your yearning... Then long for me, desire me."
  },
  LanguageConfig_LotteryPhoneticDialogue9_CN = {
    Text = "Listen quietly. This crisp sound is the response from the Divine Realm."
  },
  LanguageConfig_LotteryProgressText_CN = {
    Text = "Remaining: {s1}/{s2}"
  },
  LanguageConfig_LotteryResetBtnText_CN = {
    Text = "Reset {s1}/{s2}"
  },
  LanguageConfig_LotteryRuleContent_CN = {
    Text = [[
1. "Colette's Flower House" has three gardens with the following opening times:
"Iris Garden": Opens on July 15 at 9:00 AM.
"Platycodon Flower Bed": Opens on July 17 at 9:00 AM.
"Rose Garden": Opens on July 19 at 9:00 AM.
2. Each exchange will consume 1,000 "Poems of Sorrow"/"Poems of Regret"/"Poems of Joy," randomly granting five item rewards from the garden.
3. The item rewards in each garden are divided into "Special Items" and "Common Items." When resetting, the remaining quantity of special items can be reset to the limit. The specific rules are as follows:
(1) For the first two resets: When there are no remaining "Special Items," the Keeper can choose to reset. After resetting, both the remaining quantities of "Special Items" and "Common Items" will be reset to the limit. Alternatively, they can continue exchanging. If there are no remaining "Common Items," a reset is required to continue exchanging.
(2) From the third reset onward: A reset can only be performed when there are no remaining "Common Items." This will reset the remaining quantity of "Common Items" to the limit, while "Special Items" will no longer reset.
4. After August 5 at 9:00 AM (GMT+8), any remaining "Poems" that have not been exchanged will be converted at a rate of 200 Poems for "Rose Scrip *5000." Keepers are advised to check their mails.]]
  },
  LanguageConfig_LotteryRuleTitle_CN = {Text = "Rules"},
  LanguageConfig_LuckyBagRedDotText_CN = {Text = "HOT"},
  LanguageConfig_LuckyTime_1_CN = {
    Text = "Lucky Time: 1"
  },
  LanguageConfig_LuckyTime_2_CN = {
    Text = "Lucky Time: 2"
  },
  LanguageConfig_LuckyTime_3_CN = {
    Text = "Lucky Time: 3"
  },
  LanguageConfig_LuckyTime_4_CN = {
    Text = "Lucky Time - Great Luck: 4!"
  },
  LanguageConfig_LuckyTime_5_CN = {
    Text = "Lucky Time - Great Luck: 5!"
  },
  LanguageConfig_MLYMResonance1_1_CN = {
    Text = "[Sacrifice Beloved] Randomly lose 1 card from \"Warm Family,\" \"Sincere Friends,\" or \"Stable Life\"."
  },
  LanguageConfig_MLYMResonance1_2_CN = {
    Text = "[Consecrate Beloved] Choose to lose 1 card from \"Warm Family,\" \"Sincere Friends,\" or \"Stable Life,\" and add 1 \"Divine Realm's Illusion\"."
  },
  LanguageConfig_Mail_BackpackFull_Message_CN = {
    Text = "Dear Keeper, the rewards you earned in {s1} could not be claimed due to a full inventory. These items have been sent to your mailbox. Please clear your inventory at your earliest convenience."
  },
  LanguageConfig_Mail_BackpackFull_Sender_CN = {
    Text = "Z1 Project Team"
  },
  LanguageConfig_Mail_BackpackFull_Title_CN = {
    Text = "Reward Compensation"
  },
  LanguageConfig_Mail_CheckPrompt_CN = {
    Text = "Select a mail"
  },
  LanguageConfig_Mail_CollectAll_CN = {Text = "Claim All"},
  LanguageConfig_Mail_CountDown_Day_CN = {
    Text = "Expires in {s1} Days"
  },
  LanguageConfig_Mail_CountDown_Hour_CN = {
    Text = "Expires in {s1}h"
  },
  LanguageConfig_Mail_CountDown_Soon_CN = {
    Text = "Expiring Soon"
  },
  LanguageConfig_Mail_DeleteRead_CN = {
    Text = "Delete Read"
  },
  LanguageConfig_Mail_Description_Detail_CN = {
    Text = [[
<Title:[Mailbox Capacity]>
The mailbox can store up to 100 mails.
When the limit is reached, the system will automatically delete the oldest mails.
Each mail has an expiration date and will be automatically deleted upon expiration.

<Title:[Saved Mails]>
Special mails, such as birthday wishes, will be moved to the Saved Mails folder after rewards are claimed and will have permanent validity.]]
  },
  LanguageConfig_Mail_Description_Title_CN = {Text = "Mail Info"},
  LanguageConfig_Mail_Number_Treasures_CN = {
    Text = "Collection {s1}/{s2}"
  },
  LanguageConfig_Mail_Recive_CN = {Text = "Claim"},
  LanguageConfig_Mail_SendTime_CN = {Text = "Time: {s1}"},
  LanguageConfig_Mail_Sender_CN = {
    Text = "Sender: {s1}"
  },
  LanguageConfig_Mail_Title_CN = {Text = "Mail"},
  LanguageConfig_Mail_Treasures_CN = {
    Text = "Saved Mails"
  },
  LanguageConfig_MainCopyOutPanelTrinketMaxTips_CN = {
    Text = "Your Convenant backpack is full. Newly acquired Covenants have been sent via mail."
  },
  LanguageConfig_MainCopyTitle_CN = {
    Text = "Investigation"
  },
  LanguageConfig_MainInterface_Awaker_CN = {Text = "Awakener"},
  LanguageConfig_MainInterface_Bag_CN = {Text = "Inventory"},
  LanguageConfig_MainInterface_Battlepass_CN = {
    Text = "Pass Permit"
  },
  LanguageConfig_MainInterface_Btn_Arena_CN = {Text = "Interlude"},
  LanguageConfig_MainInterface_Btn_BOSS_CN = {
    Text = "Arcane Dominion"
  },
  LanguageConfig_MainInterface_Btn_DailyChallenge_CN = {
    Text = "Phantasmal Dive"
  },
  LanguageConfig_MainInterface_Btn_DailyCopy_CN = {
    Text = "Dissolution Ruins"
  },
  LanguageConfig_MainInterface_Btn_MultiTeamArena_CN = {
    Text = "Erosion Training (alpha)"
  },
  LanguageConfig_MainInterface_Btn_Send_CN = {Text = "Assignment"},
  LanguageConfig_MainInterface_Btn_TrinketCopy_CN = {
    Text = "Verboten Covenant"
  },
  LanguageConfig_MainInterface_Btn_WeekChallenge_CN = {
    Text = "Lightless Realm"
  },
  LanguageConfig_MainInterface_Challenge_CN = {Text = "Interlude"},
  LanguageConfig_MainInterface_Home_CN = {
    Text = "Research Center"
  },
  LanguageConfig_MainInterface_MainCopy_CN = {Text = "NEXT"},
  LanguageConfig_MainInterface_Recharge_CN = {Text = "Shop"},
  LanguageConfig_MainInterface_Shop_CN = {Text = "Store"},
  LanguageConfig_MainInterface_Summon_CN = {Text = "Awaken"},
  LanguageConfig_MainLinesChallenge_CN = {
    Text = "Investigate"
  },
  LanguageConfig_MainLinesDetail_CN = {
    Text = "Stage Details"
  },
  LanguageConfig_MainLinesHard_CN = {Text = "Hard"},
  LanguageConfig_MainLinesInvestigationResult_CN = {Text = "Evaluation"},
  LanguageConfig_MainLinesInvestigation_CN = {
    Text = "Investigate"
  },
  LanguageConfig_MainLinesSimple_CN = {Text = "Normal"},
  LanguageConfig_MainLines_AchieveCondition_CN = {
    Text = "Achievement Conditions ({s1}/{s2})"
  },
  LanguageConfig_MainLines_Chapter0_CN = {Text = "Prologue"},
  LanguageConfig_MainLines_Chapter1_CN = {Text = "Chapter 1"},
  LanguageConfig_MainLines_Chapter2_CN = {Text = "Chapter 2"},
  LanguageConfig_MainLines_Chapter3_CN = {Text = "Chapter 3"},
  LanguageConfig_MainLines_Chapter4_CN = {Text = "Chapter 4"},
  LanguageConfig_MainLines_Chapter5_CN = {Text = "Chapter 5"},
  LanguageConfig_MainLines_Chapter6_CN = {Text = "Chapter 6"},
  LanguageConfig_MainLines_Chapter9_CN = {Text = "Finale"},
  LanguageConfig_MainLines_Chapterx_CN = {
    Text = "Chapter {s1}"
  },
  LanguageConfig_MainLines_CompleteInvestigation_CN = {Text = "Complete"},
  LanguageConfig_MainLines_CurrentProgressGreen_CN = {
    Text = "Current: <GreenQuality:{s1}>"
  },
  LanguageConfig_MainLines_CurrentProgressRed_CN = {
    Text = "Current: <RedQuality:{s1}>"
  },
  LanguageConfig_MainLines_DiamondMapNodeTips_CN = {
    Text = "This is a special experience; no items will be obtained."
  },
  LanguageConfig_MainLines_HideCondition_CN = {
    Text = "Hidden Conditions ({s1}/{s2})"
  },
  LanguageConfig_MainLines_Investigation_Reward_CN = {Text = "Rewards"},
  LanguageConfig_MainLines_NextStep_CN = {Text = "Next"},
  LanguageConfig_MainLines_StopThere_CN = {Text = "Exit"},
  LanguageConfig_MainLines_ThreeStarConditionTips_CN = {Text = "Evaluation"},
  LanguageConfig_MainLines_ThreeStarCondition_CN = {
    Text = "3-Star Conditions ({s1}/{s2})"
  },
  LanguageConfig_MainLines_Ways_To_Lift_CN = {
    Text = "Power-up Suggestions:"
  },
  LanguageConfig_MainShopSingleBuyConfirmPanel_Lock_CN = {Text = "Locked"},
  LanguageConfig_MainShopSingleBuyConfirmPanel_MaxPotency_CN = {
    Text = "Enlighten Level Maxed"
  },
  LanguageConfig_MainShopSingleBuyConfirmPanel_SellOut_CN = {Text = "Sold Out"},
  LanguageConfig_Main_Title_3_CN = {Text = "Progress"},
  LanguageConfig_MapEvent_Key_Tips1_CN = {
    Text = "You already own the key."
  },
  LanguageConfig_MapNodeChaosName_CN = {Text = "Mist Node"},
  LanguageConfig_MapNodeKeyDescription_CN = {
    Text = "A set of keys. Opens Rusted Doors."
  },
  LanguageConfig_MatchSuccessful_CN = {Text = "Prepare"},
  LanguageConfig_MatchingPasswordBattle_CN = {
    Text = "Please wait..."
  },
  LanguageConfig_MaxHp_CN = {Text = "Max HP"},
  LanguageConfig_MaxLevelWeaponShopTips_CN = {
    Text = "Fully Ascended"
  },
  LanguageConfig_MaxLevel_Tips_CN = {
    Text = "Level Maxed"
  },
  LanguageConfig_MaxLevel_Tips_Exp_CN = {
    Text = "Level Maxed"
  },
  LanguageConfig_MaxPotencyAwakerShopTips_CN = {
    Text = "Psyche Surge Maxed"
  },
  LanguageConfig_Minute_CN = {Text = "m"},
  LanguageConfig_MockDungeonTitle_CN = {
    Text = "Simulation Training"
  },
  LanguageConfig_MonsterHideIntention_CN = {Text = "???"},
  LanguageConfig_MonsterMeatReaction1_CN = {
    Text = "It's not... my... fault..."
  },
  LanguageConfig_MonsterMeatReaction2_CN = {
    Text = "Itﾉ'S nOｲt... §M8y... fAﾃUlｬt..."
  },
  LanguageConfig_MonsterMeatReaction3_CN = {
    Text = "Just want to... survive..."
  },
  LanguageConfig_MonsterMeatReaction4_CN = {
    Text = "JuﾗSt wｸaNt Tﾎo... sｸUﾑrvｦiVe¿..."
  },
  LanguageConfig_MonsterMeatTips1_CN = {
    Text = "Thﾑe fｦleJshﾒ reｩCoｧgｯNiｸzes Awｯakeﾙnerｸ3 CaRﾝdsﾔ†, Bｽut oｱVerﾏ-coGｮniﾌTion Coﾙrr.ﾈUp3tS iｽt..."
  },
  LanguageConfig_MonsterMeatTips2_CN = {
    Text = "The flesh recognizes Awakener Cards, but over-cognition corrupts it..."
  },
  LanguageConfig_MonsterMeat_Bubble1_CN = {
    Text = "ThðｿInG7s... tHｾat cﾐA4n bE eAtæeNﾙ..."
  },
  LanguageConfig_MonsterMeat_Bubble2_CN = {
    Text = "Things... that can be eaten..."
  },
  LanguageConfig_MonsterMeat_Name_CN = {
    Text = "Bizarre Flesh"
  },
  LanguageConfig_Monster_2ndAnniversary_WorldBoss1_CN = {
    Text = "The enemy's influence makes it difficult to play cards! Follow the Silver Key's guidance to defeat the incarnation of Sorrow!"
  },
  LanguageConfig_Monster_2ndAnniversary_WorldBoss2_CN = {
    Text = "The means to release Exalt seems to be limited; unleash more Exalt to break through the avatar of Fear."
  },
  LanguageConfig_Monster_2ndAnniversary_WorldBoss3_CN = {
    Text = "Awakeners' abilities will gradually dissolve; try to pool strength on one to defeat the avatar of Scathe!"
  },
  LanguageConfig_Monster_2ndAnniversary_WorldBoss4_CN = {
    Text = "The enemy's chains affect your ability to act multiple times; overcoming sealed state by releasing Exalt can defeat the avatar of Deceit!"
  },
  LanguageConfig_Monster_2ndAnniversary_WorldBoss5_CN = {
    Text = "The usual means of attack don't seem to work... Try a different approach to break the avatar of Heresy..."
  },
  LanguageConfig_Monster_2ndAnniversary_WorldBoss6_CN = {
    Text = "The enemy's madness will cause you to lose yourself; recycle more command cards to defeat the avatar of Madness!"
  },
  LanguageConfig_Monster_2ndAnniversary_WorldBoss7_CN = {
    Text = "The enemy has strong regenerative abilities and can clear state effects; deliver consistent DMG each turn to break the incarnation of Birth!"
  },
  LanguageConfig_Monster_6unit_B0006_Tips1_CN = {
    Text = "Awakened... from... the daughter's..."
  },
  LanguageConfig_Monster_6unit_B0006_Tips2_CN = {
    Text = "Metamorphosis... born from this moment..."
  },
  LanguageConfig_Monster_6unit_B0006_Tips3_CN = {
    Text = "The temporary quelling of the Abyss... No... I must not..."
  },
  LanguageConfig_Monster_6unit_C0602_tips1_CN = {
    Text = "Reborn from the host..."
  },
  LanguageConfig_Monster_6unit_C0602boss_tips1_CN = {
    Text = "\"I... saw you...\""
  },
  LanguageConfig_Monster_6unit_C0602boss_tips2_CN = {
    Text = "The enemy is regenerating HP at an alarming rate! Deal DMG to stop it!"
  },
  LanguageConfig_Monster_6unit_C0603_BOSSSIZE_Tips1_CN = {
    Text = "Behold... witness the divine grace bestowed upon this vessel...!"
  },
  LanguageConfig_Monster_6unit_C0603_Tips1_CN = {
    Text = "Birth... *hiss*... birth..."
  },
  LanguageConfig_Monster_6unit_C0603_tips1_CN = {
    Text = "My coral... I hope you like it..."
  },
  LanguageConfig_Monster_6unit_C0603_tips2_CN = {
    Text = "Each time the enemy loses a certain amount of HP, a \"Mutated Coral\" will emerge from within!"
  },
  LanguageConfig_Monster_6unit_EndBoss_Select_Card_Tips_CN = {
    Text = "Choose an Effect to Activate"
  },
  LanguageConfig_Monster_8unit_EndBoss_Num3_Tips_CN = {
    Text = "Do not attack the Child of Light! Defeat the Child of Dark to awaken her!"
  },
  LanguageConfig_Monster_8unit_EndBoss_Select_TaweiCard_Tips1_CN = {
    Text = "Is that so? Amidst the Chains of Resentment... save your companions."
  },
  LanguageConfig_Monster_8unit_EndBoss_Select_TaweiCard_Tips2_CN = {
    Text = "Is that so? Among countless distortions... save the world you hold dear."
  },
  LanguageConfig_Monster_8unit_EndBoss_Select_TaweiCard_Tips3_CN = {
    Text = "Is that so? Amidst the loss of direction... save yourself."
  },
  LanguageConfig_Monster_8unit_EndBoss_Select_TaweiCard_Tips4_CN = {
    Text = "Silence, hesitation, weakness... Your flaws are fatal, Keeper."
  },
  LanguageConfig_Monster_8unit_EndBoss_Select_TaweiCard_Tips_CN = {
    Text = "Answer Tawil"
  },
  LanguageConfig_Monster_AF_C09_CN = {
    Text = "Pandia will severely punish any naughty child who dares to attack her..."
  },
  LanguageConfig_Monster_ALKNSpider_DarkTips_CN = {
    Text = "Cry! Laugh! The fated Finale is almost upon us!"
  },
  LanguageConfig_Monster_ALKNSpider_LightTips_CN = {
    Text = "Sleep now, sleep... The fated ending shall descend upon this place..."
  },
  LanguageConfig_Monster_ALKN_Bubble1_CN = {
    Text = "Spin, O spindle, and weave all things into being."
  },
  LanguageConfig_Monster_ALKN_Bubble2_CN = {
    Text = "Fate binds you and me. No one can escape..."
  },
  LanguageConfig_Monster_ALKN_Bubble3_CN = {
    Text = "Sever it—the irreversible fate."
  },
  LanguageConfig_Monster_ALKN_DarkTips1_CN = {
    Text = "The Finale of Fate is about to arrive..."
  },
  LanguageConfig_Monster_ALKN_DarkTips2_CN = {
    Text = "Accept it, Arachne... Fate will set you free!"
  },
  LanguageConfig_Monster_ALKN_DarkTips3_CN = {
    Text = "\"The past—sealed with the threads of fate, you shall plunge into the abyss of eternal silence!\""
  },
  LanguageConfig_Monster_ALKN_DarkTips4_CN = {
    Text = "\"The present—let all destinies and woven lies turn to ashes!\""
  },
  LanguageConfig_Monster_ALKN_DarkTips5_CN = {
    Text = "\"The future—bury this seed of thorns deep into the soil of tomorrow. In the future, we shall have nothing...\""
  },
  LanguageConfig_Monster_ALKN_DarkTips6_CN = {
    Text = "\"Break... break! Come, fate! With all the forsaken bones, I offer you this final dirge!\""
  },
  LanguageConfig_Monster_ALKN_Tips1_CN = {
    Text = "The first Command Card each turn will fall into the Dimensional Rift. Unleash a Posse to pull it back on track."
  },
  LanguageConfig_Monster_ALKN_Tips2_CN = {
    Text = "Cards in the Dimensional Rift have been Polluted by fallen Fate. Play them with caution!"
  },
  LanguageConfig_Monster_Agrippa_bubble_01_CN = {
    Text = "Wretched creature... How dare you treat me this way!"
  },
  LanguageConfig_Monster_Agrippa_bubble_tips_01_CN = {
    Text = "Beware! Enemy attacks inflict Poison."
  },
  LanguageConfig_Monster_Agrippa_bubble_tips_02_CN = {
    Text = "After taking a certain amount of DMG, the enemy will gain Fortress and switch to defensive stance."
  },
  LanguageConfig_Monster_Awaker_O04_Tips_1_CN = {
    Text = "Caecus is healing at an astonishing rate. Attack to disrupt his recovery!"
  },
  LanguageConfig_Monster_B0001_1_CN = {
    Text = "Your body feels heavy. It's getting harder to send commands..."
  },
  LanguageConfig_Monster_B0001_2_CN = {
    Text = "I'm sorry..."
  },
  LanguageConfig_Monster_B0001_3_CN = {
    Text = "Caution! Cards not played this turn will turn to stone..."
  },
  LanguageConfig_Monster_B0002_1_CN = {
    Text = "George is so hungry..."
  },
  LanguageConfig_Monster_B0002_2_CN = {
    Text = "Don't leave George, don't leave us...!"
  },
  LanguageConfig_Monster_B0002_Tips_1_CN = {
    Text = "George is rallying his comrades..."
  },
  LanguageConfig_Monster_B0003_Tips_1_CN = {
    Text = "Madness and Dissolution are devouring your cards. Played cards will be Exhausted."
  },
  LanguageConfig_Monster_B0003_Tips_2_CN = {
    Text = "Seal... the Gate of the World!"
  },
  LanguageConfig_Monster_B0004_1_CN = {
    Text = "\"Dimensional Hounds\" have set their sights on you... Watch out for Dimensional Rifts, and place Cards to protect yourself!"
  },
  LanguageConfig_Monster_B0004_2_CN = {
    Text = "Tear through... reality!"
  },
  LanguageConfig_Monster_B0005_1_CN = {
    Text = "\"You despicable... Insolent...\""
  },
  LanguageConfig_Monster_B0005_2_CN = {
    Text = "\"Our slumbering lord, hear my call...\""
  },
  LanguageConfig_Monster_B0005_3_CN = {
    Text = "\"In his house at @1, @1 waits dreaming...\""
  },
  LanguageConfig_Monster_B0005_4_CN = {
    Text = "\"Chaos will dissipate, and the stars... will return to their positions.\""
  },
  LanguageConfig_Monster_B0005_5_CN = {
    Text = "\"Lord, allow me to pass judgment on the disrespectful...!\""
  },
  LanguageConfig_Monster_B0005_6_CN = {
    Text = "\"No... No! Why do you stop me...!\""
  },
  LanguageConfig_Monster_B0005_7_CN = {
    Text = "\"Blasphemer... Face the ultimate punishment!\""
  },
  LanguageConfig_Monster_B0005_CN = {
    Text = "\"Sacrilegious... In the name of the Lord's proxy, I shall bring down divine punishment!\""
  },
  LanguageConfig_Monster_B0005_Tips_1_CN = {
    Text = "The creature once known as \"Miryam\" is praying for divine attention..."
  },
  LanguageConfig_Monster_B0007_SideDia1_CN = {
    Text = "The Mother Tree devoured a large amount of Aramites' flesh..."
  },
  LanguageConfig_Monster_B0007_SideDia2_CN = {
    Text = "The pulse of life emanates from within the Mother Tree's tumor..."
  },
  LanguageConfig_Monster_B0007_SideDia3_CN = {
    Text = "She is the source, She is abundance, She nurtures countless offsprings..."
  },
  LanguageConfig_Monster_B0008_Name1_CN = {
    Text = "\"Twin Statues\""
  },
  LanguageConfig_Monster_B0008_Name2_CN = {
    Text = "\"Child of Darkness\""
  },
  LanguageConfig_Monster_B0008_Name3_CN = {
    Text = "\"The Beginning of Oblivion\""
  },
  LanguageConfig_Monster_B0008_Name4_CN = {
    Text = "\"Final Truth of Oblivion\""
  },
  LanguageConfig_Monster_B0008_SideDia10_CN = {
    Text = "Sorry... Keeper... I can't hold on any longer..."
  },
  LanguageConfig_Monster_B0008_SideDia11_CN = {
    Text = "Juliette has given up on aiding the Twin Statues... Defeat them now!"
  },
  LanguageConfig_Monster_B0008_SideDia1_CN = {
    Text = "Watch the fusion level of the paradox! Once fully fused, Ramona's consciousness will be in danger."
  },
  LanguageConfig_Monster_B0008_SideDia2_CN = {
    Text = "Juliette has harnessed the power of the Gate; the statue's fusion level increases every turn."
  },
  LanguageConfig_Monster_B0008_SideDia3_CN = {
    Text = "\"Oblivion\"'s power affects the spirit dimension, rendering music unable to be transmitted."
  },
  LanguageConfig_Monster_B0008_SideDia4_CN = {
    Text = "Watch the twins' fusion rate! If it reaches 100%, Ramona's consciousness may be severely affected."
  },
  LanguageConfig_Monster_B0008_SideDia5_CN = {
    Text = "Futile struggle... The power of the Gate safeguards the birth of the statues."
  },
  LanguageConfig_Monster_B0008_SideDia6_CN = {
    Text = "Return, Ramona... Let us together embrace the final law of oblivion."
  },
  LanguageConfig_Monster_B0008_SideDia7_CN = {
    Text = "Perfect fusion... now! Reshape the light of all creation."
  },
  LanguageConfig_Monster_B0008_SideDia8_CN = {
    Text = "Why flee... the ultimate... purifying oblivion!"
  },
  LanguageConfig_Monster_B0008_SideDia9_CN = {
    Text = "Erode... Destroy... Forget... Purify!"
  },
  LanguageConfig_Monster_B0009_Name1_CN = {
    Text = "\"Tohuwabohu, the Eternal Chaos\""
  },
  LanguageConfig_Monster_B0009_SideDia1_CN = {Text = "*&...*&%&"},
  LanguageConfig_Monster_B0009_SideDia2_CN = {
    Text = "%& ... Restart ... & * ... shattered"
  },
  LanguageConfig_Monster_B0009_SideDia3_CN = {
    Text = "The Primordial Chaos will descend in a few turns... you must deal with these relentless Gazes first... Break the enemies' HP bars at the right moment for breathing room!"
  },
  LanguageConfig_Monster_B0009_SideDia4_CN = {
    Text = "&% ... Countless worlds % ... ¥ & * ... Arrival ..."
  },
  LanguageConfig_Monster_B0009_SideDia5_CN = {
    Text = "...Dissolution... Perish..."
  },
  LanguageConfig_Monster_B0009_SideDia6_CN = {
    Text = "...Supreme... Authority..."
  },
  LanguageConfig_Monster_B0009_SideDia7_CN = {
    Text = "...Oblivion..."
  },
  LanguageConfig_Monster_B0009_SideDia8_CN = {
    Text = "...Chains..."
  },
  LanguageConfig_Monster_B0009_SideDia9_CN = {
    Text = [[
The Dissolution Mist Shield has been broken! 
Memories of your adventure this far have returned to your Draw Pile. 
It fills you with determination...]]
  },
  LanguageConfig_Monster_B05EX_SideDia10_CN = {
    Text = "Show me the strength and resolve of the one who severs the Link, Keeper."
  },
  LanguageConfig_Monster_B05EX_SideDia11_CN = {
    Text = "The Link is gradually weakening... If this is truly the path you've chosen, then I will stand by you."
  },
  LanguageConfig_Monster_B05EX_SideDia12_CN = {
    Text = "Struggle within the endless tide of Dissolution—the Gate to the Abyss has already opened!"
  },
  LanguageConfig_Monster_B05EX_SideDia13_CN = {
    Text = "Watch out! Doll's \"Finale\" is piling up... At 10 stacks, she will usher in the true end..."
  },
  LanguageConfig_Monster_B05EX_SideDia15_CN = {
    Text = "The apocalypse... has finally arrived!"
  },
  LanguageConfig_Monster_B05EX_SideDia16_CN = {
    Text = "In the face of the dark unknown, fade into nothingness."
  },
  LanguageConfig_Monster_B05EX_SideDia17_CN = {
    Text = "After taking lethal DMG, Doll's split form will retreat to the back row and deal even greater DMG! Control the pace!"
  },
  LanguageConfig_Monster_B05EX_SideDia18_CN = {
    Text = "What a shame. Another spare body gone to waste."
  },
  LanguageConfig_Monster_B05EX_SideDia19_CN = {
    Text = "This is my first philosophy."
  },
  LanguageConfig_Monster_B05EX_SideDia1_CN = {
    Text = "Listen... to the whispers of the eternal ice...!"
  },
  LanguageConfig_Monster_B05EX_SideDia20_CN = {Text = "1..."},
  LanguageConfig_Monster_B05EX_SideDia21_CN = {Text = "2..."},
  LanguageConfig_Monster_B05EX_SideDia22_CN = {Text = "3..."},
  LanguageConfig_Monster_B05EX_SideDia23_CN = {Text = "4..."},
  LanguageConfig_Monster_B05EX_SideDia24_CN = {
    Text = "5... A little faster..."
  },
  LanguageConfig_Monster_B05EX_SideDia25_CN = {Text = "6..."},
  LanguageConfig_Monster_B05EX_SideDia26_CN = {Text = "7..."},
  LanguageConfig_Monster_B05EX_SideDia27_CN = {Text = "8..."},
  LanguageConfig_Monster_B05EX_SideDia28_CN = {Text = "9..."},
  LanguageConfig_Monster_B05EX_SideDia29_CN = {
    Text = "10! The end... has finally arrived!"
  },
  LanguageConfig_Monster_B05EX_SideDia2_CN = {
    Text = "The mountains... awaken in the frigid flame...!"
  },
  LanguageConfig_Monster_B05EX_SideDia30_CN = {
    Text = "The end is about to arrive...!"
  },
  LanguageConfig_Monster_B05EX_SideDia31_CN = {
    Text = "Witness the end with your own eyes!"
  },
  LanguageConfig_Monster_B05EX_SideDia32_CN = {
    Text = "This is my laboratory..."
  },
  LanguageConfig_Monster_B05EX_SideDia33_CN = {
    Text = "Long time no see, partner."
  },
  LanguageConfig_Monster_B05EX_SideDia3_CN = {
    Text = "Every 3 cards played will freeze 1 Command Card. Proceed with caution!"
  },
  LanguageConfig_Monster_B05EX_SideDia4_CN = {
    Text = "Remaining frozen cards will shatter this turn, converting into the enemy's power... Watch out!"
  },
  LanguageConfig_Monster_B05EX_SideDia5_CN = {
    Text = "Watch out! Doll's \"Finale\" is piling up... At 10 stacks, she will usher in the true end..."
  },
  LanguageConfig_Monster_B05EX_SideDia6_CN = {
    Text = "I have witnessed... the power of my lord."
  },
  LanguageConfig_Monster_B05EX_SideDia7_CN = {
    Text = "Breaking their Shield will deal massive DMG, but will also grant them temporary STR. Proceed with caution."
  },
  LanguageConfig_Monster_B05EX_SideDia8_CN = {
    Text = "I will uphold this vow forever!"
  },
  LanguageConfig_Monster_B05EX_SideDia9_CN = {
    Text = "As long as the Brain in a Vat does not perish, new copies of \"me\" can regenerate endlessly. Think before you act."
  },
  LanguageConfig_Monster_B05EX_bubble_01_CN = {
    Text = "Struggle all you want. The Chain only binds tighter."
  },
  LanguageConfig_Monster_B05EX_bubble_02_CN = {
    Text = "There's no escape. This is the end!"
  },
  LanguageConfig_Monster_B05EX_bubble_03_CN = {
    Text = "This grudge... will be repaid with your blood!"
  },
  LanguageConfig_Monster_B05EX_tips_01_CN = {
    Text = "Every Command Card played causes the enemy to gain \"Fervor\". Play your cards carefully!"
  },
  LanguageConfig_Monster_B05EX_tips_02_CN = {
    Text = "Shields are disabled this turn. Survive by any means necessary!"
  },
  LanguageConfig_Monster_B05EX_tips_03_CN = {
    Text = "While \"Bloodthirsty Flail\" is active, the \"Soul Reaper\" is immune to all damage and HP loss. Beware!"
  },
  LanguageConfig_Monster_B05_Tips1_CN = {
    Text = "Taste my despair and fury!!"
  },
  LanguageConfig_Monster_B11AF_bubble_01_CN = {
    Text = "Make way for the Fairy! Well? Where are my offerings?"
  },
  LanguageConfig_Monster_B11AF_bubble_02_CN = {
    Text = "Heh-heh, behold the Fairy's blessing! Trust me, it is bound to come true!"
  },
  LanguageConfig_Monster_B11AF_bubble_03_CN = {
    Text = "You cheapskate! Hmph, I'm giving you the evil eye!"
  },
  LanguageConfig_Monster_B11AF_bubble_04_CN = {
    Text = "Come now, swallow this sweet blessing!"
  },
  LanguageConfig_Monster_B11AF_bubble_05_CN = {
    Text = "Packed offerings! Love it!"
  },
  LanguageConfig_Monster_B11AF_bubble_06_CN = {
    Text = "What? You've got nothing?!"
  },
  LanguageConfig_Monster_B11AF_bubble_07_CN = {
    Text = "A half offering isn't bad~ Persevere~!"
  },
  LanguageConfig_Monster_B11AF_tips_01_CN = {
    Text = "\"Snow White the Fairy\" is collecting offerings. Those who offer will receive a blessing; those who refuse will be punished."
  },
  LanguageConfig_Monster_B11AF_tips_02_CN = {
    Text = "Attention! \"Snow White the Fairy\" will demand more Offerings."
  },
  LanguageConfig_Monster_BZLLZ_1_CN = {
    Text = "A Skull Hunter is hunting an Awakener, and their actions will enhance the Skull Hunter!"
  },
  LanguageConfig_Monster_C0102_AT_1_CN = {
    Text = "The enemy has gone mad! Attack them to reduce the threat!"
  },
  LanguageConfig_Monster_C0102_AT_2_CN = {
    Text = "The enemy is preparing a heavy blow!"
  },
  LanguageConfig_Monster_C0203_Tips_1_CN = {
    Text = "The wax sculptures have armed themselves with wax oil...!"
  },
  LanguageConfig_Monster_C0303_Tips_1_CN = {
    Text = "zzzzzZZZZZ....."
  },
  LanguageConfig_Monster_C0303_Tips_2_CN = {Text = "...???"},
  LanguageConfig_Monster_C0502_1_CN = {
    Text = "\"Rebirth, birth, rebirth, birth...\""
  },
  LanguageConfig_Monster_C0502_2_CN = {
    Text = "The enemy has implanted \"Sea Creature\" within your body! Playing cards will inflict Damage and weaken it!"
  },
  LanguageConfig_Monster_C0502_CN = {
    Text = "\"I... saw you...\""
  },
  LanguageConfig_Monster_C0503BOSS_Tips_1_CN = {
    Text = "The more cards you have left, the weaker the enemy's attack. Keep more cards to weaken their assault!"
  },
  LanguageConfig_Monster_C0503BOSS_Tips_2_CN = {
    Text = "The more cards left in your hand, the more barriers the enemy will get. Play your cards as much as possible!"
  },
  LanguageConfig_Monster_C0503BOSS_Tips_3_CN = {
    Text = "Beware! The enemy's heavy strike will discard all your cards!"
  },
  LanguageConfig_Monster_C0603BOSS_Tips_1_CN = {
    Text = "Every time the enemy loses a certain amount of life, a \"Child of Gnosis\" will be birthed from its belly!"
  },
  LanguageConfig_Monster_C0603_Title_CN = {
    Text = "Watch out! Unleashing Exalt grants enemies the \"Gestation\" state, enhancing their STR. At 5 stacks, a powerful skill will be unleashed!"
  },
  LanguageConfig_Monster_C06_Tips_1_CN = {
    Text = "\"Dissociative Patient\" is about to go berserk! Use the \"Serene Bell\" to reduce her Aliemus!"
  },
  LanguageConfig_Monster_C06_Tips_2_CN = {
    Text = "None shall escape death... Shattered!"
  },
  LanguageConfig_Monster_C09_Tips_1_CN = {
    Text = "Sweet Demon prepares to Counter::: !"
  },
  LanguageConfig_Monster_C11_SideDia1_CN = {
    Text = "I will protect the people of Aram!"
  },
  LanguageConfig_Monster_C11_SideDia2_CN = {
    Text = "The enemy is preparing to unleash Precision Slash! Break her Shield to reduce damage!"
  },
  LanguageConfig_Monster_C702BOSS_SideDia1_CN = {
    Text = "\"Holy River Nubia\" is about to launch a powerful attack! Defeat the other enemies to weaken it!"
  },
  LanguageConfig_Monster_C702_SideDia1_CN = {
    Text = "\"Serket\" is about to launch a powerful attack! Defeat the other enemies to weaken it!"
  },
  LanguageConfig_Monster_C702_SideDia2_CN = {
    Text = "The enemy is about to slip into the shadows to protect themselves..."
  },
  LanguageConfig_Monster_C702_SideDia3_CN = {
    Text = "&&...%Shadow)...Assault&...%"
  },
  LanguageConfig_Monster_C703_SideDia1_CN = {
    Text = "&...%...&Merged into *() one&...%"
  },
  LanguageConfig_Monster_C703_SideDia2_CN = {
    Text = "Watch out! When drawing a Symptom or State card, the \"Nubias\" will gain Temporary STR!"
  },
  LanguageConfig_Monster_C704BOSS_SideDia1_CN = {
    Text = "Form up! Hold your position!"
  },
  LanguageConfig_Monster_C704BOSS_SideDia2_CN = {
    Text = "Form ranks! Charge!"
  },
  LanguageConfig_Monster_C704BOSS_SideDia3_CN = {
    Text = "Your flesh returns to the Holy River!"
  },
  LanguageConfig_Monster_C704BOSS_SideDia4_CN = {
    Text = "Soldiers! Prepare to form up!"
  },
  LanguageConfig_Monster_C706BOSS_SideDia1_CN = {
    Text = "Buried in a sky of yellow sand... as your funeral..."
  },
  LanguageConfig_Monster_C706BOSS_SideDia2_CN = {
    Text = "Beware! Enemies will command the billowing sands to devour all Awakeners' Aliemus!"
  },
  LanguageConfig_Monster_Castor_01_CN = {
    Text = "No matter how long, I'll escape with him."
  },
  LanguageConfig_Monster_Castor_02_CN = {
    Text = "Your wishes, our wishes... I will not give up, no matter what."
  },
  LanguageConfig_Monster_Castor_03_CN = {
    Text = "The enemy is about to unleash all the Onyx Plumes at once..."
  },
  LanguageConfig_Monster_Chapter8_01_CN = {
    Text = "Recovery methods will be affected. Beware of the enemy's flying blades!"
  },
  LanguageConfig_Monster_Chapter8_02_CN = {
    Text = "Using Posse changes Erica's state. Find a way to utilize it!"
  },
  LanguageConfig_Monster_Chapter8_03_CN = {
    Text = "Unknown command received. Switching to attack mode."
  },
  LanguageConfig_Monster_Chapter8_04_CN = {
    Text = "Unknown command received. Switching to defense mode."
  },
  LanguageConfig_Monster_Chapter8_05_CN = {
    Text = "Weaken the enemy's attacks by playing cards with the Arithmetica Cost that matches their Intention. The card played will be Exhausted. Proceed with caution!"
  },
  LanguageConfig_Monster_Chapter8_06_CN = {
    Text = "Try to block \"Primal Chord\" as much as possible, or the enemy will greatly enhance themselves...!"
  },
  LanguageConfig_Monster_Chapter8_07_CN = {
    Text = "Try and withstand this... my ultimate strike!"
  },
  LanguageConfig_Monster_Chapter8_08_CN = {
    Text = "Master promised... My transformed self would endure forever!"
  },
  LanguageConfig_Monster_Chapter8_09_CN = {
    Text = "Children of my flesh... grow..."
  },
  LanguageConfig_Monster_Chapter8_10_CN = {
    Text = "Warning! The enemy is about to deal Pierce DMG and inflict many Fragile stacks. Your Shield will be affected!"
  },
  LanguageConfig_Monster_Chapter8_11_CN = {
    Text = "Be good, my little kitten."
  },
  LanguageConfig_Monster_Chapter8_12_CN = {
    Text = "Calm down, my child. I will guide you onto the right path."
  },
  LanguageConfig_Monster_Chapter8_13_CN = {
    Text = "Give a round of applause! The show is reaching its climax!"
  },
  LanguageConfig_Monster_Chapter8_14_CN = {
    Text = "For the Church...!"
  },
  LanguageConfig_Monster_Chapter8_15_CN = {
    Text = "The Lantern will grant us glorious evolution!"
  },
  LanguageConfig_Monster_Chapter8_16_CN = {
    Text = "\"N\" moved behind his doppelgangers... Find the right moment to strike!"
  },
  LanguageConfig_Monster_Chapter8_17_CN = {
    Text = "The enemy has gained high Fortress... Work with the Blood-Stained Wick to find an opportunity to end them!"
  },
  LanguageConfig_Monster_Corposant_01_CN = {
    Text = "Cold light, navigate from here..."
  },
  LanguageConfig_Monster_Corposant_02_CN = {
    Text = "Course is set. All hands, attention."
  },
  LanguageConfig_Monster_Corposant_03_CN = {
    Text = "Sacrifice is inevitable, and I am ready."
  },
  LanguageConfig_Monster_Corposant_04_CN = {
    Text = "Punish the rebels with thunder!"
  },
  LanguageConfig_Monster_Corposant_05_CN = {
    Text = "I will become St. Elmo's Fire and illuminate the path ahead."
  },
  LanguageConfig_Monster_Cursedbreath_Bubble_CN = {
    Text = "\"Blessed are they who have been cleansed...\""
  },
  LanguageConfig_Monster_Cursedbreath_Tips_CN = {
    Text = "Try to block enemy attacks as much as possible to keep them from summoning!"
  },
  LanguageConfig_Monster_D08_SideDia1_CN = {
    Text = "Hostile personnel detected. Electromagnetic cannon fully charged, targeting..."
  },
  LanguageConfig_Monster_DCD06_01_BOSSSIZE_SideDia1_CN = {
    Text = "The enemy will cover a random Awakener's card with Perception Warp!"
  },
  LanguageConfig_Monster_DCD06_01_BOSSSIZE_SideDia2_CN = {
    Text = "Let the memories of the past fade away with the withered branches."
  },
  LanguageConfig_Monster_DCD06_01_BOSSSIZE_SideDia3_CN = {
    Text = "Indulge in this poetic paradise..."
  },
  LanguageConfig_Monster_DCD06_01_SideDia1_CN = {
    Text = "The enemy will cover the card of a random Awakener with Paintover!"
  },
  LanguageConfig_Monster_DYQ_1_CN = {
    Text = "The enemy is surrounded by \"Dimension Barrier\" and will gain a massive Shield when its HP drops to a certain level."
  },
  LanguageConfig_Monster_Decay_Tips_CN = {
    Text = "Recover to above 50% HP to remove Decay state—"
  },
  LanguageConfig_Monster_DeepSeaAcolyte_Tips_CN = {
    Text = "The enemy's \"Blood Oath\" greatly increases Temporary Tentacles! Inflict damage to break the Oath!"
  },
  LanguageConfig_Monster_Doresain_01_CN = {
    Text = "Please don't disturb me while I dine..."
  },
  LanguageConfig_Monster_Doresain_02_CN = {
    Text = "Yes, let me feast on you..."
  },
  LanguageConfig_Monster_Doresain_03_CN = {
    Text = "You will pay for your actions..."
  },
  LanguageConfig_Monster_Doresain_04_CN = {
    Text = "Careful! The more Corpses he consumes, the more STR he will gain."
  },
  LanguageConfig_Monster_FL01_CN = {
    Text = "The Stagnation Effect makes it hard for you to play cards! Release Exalt frequently to defeat the embodiment of sorrow!"
  },
  LanguageConfig_Monster_FL02_CN = {
    Text = "The soul of the wax museum yearns for your Aliemus... Play more command cards to overcome the embodiment of fear!"
  },
  LanguageConfig_Monster_FL03_CN = {
    Text = "Specific cards will be gradually dissolved... Hold on to what you cannot abandon... to defeat the embodiment of scathe..."
  },
  LanguageConfig_Monster_FL04_CN = {
    Text = "Chains and dimensional barriers are the forte of the Dimensional Hounds... Try to deal damage each turn to defeat the embodiment of deceit..."
  },
  LanguageConfig_Monster_FL05_CN = {
    Text = "The usual means of attack don't seem to work... Try a different approach to break the avatar of Heresy..."
  },
  LanguageConfig_Monster_FL06_CN = {
    Text = "Enemies will drive you into madness... The Silver Key may help you regain a part of your sanity... Defeat the embodiment of madness!"
  },
  LanguageConfig_Monster_FL07_CN = {
    Text = "The enemy has an extremely strong regeneration ability and can clear various states! Try to defeat the embodiment of birth in one go!"
  },
  LanguageConfig_Monster_FL08_CN = {
    Text = "Sister... I originally wanted to tell you something..."
  },
  LanguageConfig_Monster_FL09_CN = {
    Text = "Let's embrace... If we stay together... we won't fade away..."
  },
  LanguageConfig_Monster_FL10_CN = {
    Text = "Please tell me, who are you truly?"
  },
  LanguageConfig_Monster_FL11_CN = {
    Text = "No, no... that's healing..."
  },
  LanguageConfig_Monster_FL12_CN = {
    Text = "This is my laboratory..."
  },
  LanguageConfig_Monster_FL13_CN = {
    Text = "The end is about to arrive...!"
  },
  LanguageConfig_Monster_FL14_CN = {
    Text = "Witness the end with your own eyes!"
  },
  LanguageConfig_Monster_FL15_CN = {
    Text = "@1go-@4 8's Dissolution Mist Shield has been broken. She will take a lot more DMG now. Seize this opportunity to win!"
  },
  LanguageConfig_Monster_FL16_CN = {
    Text = "@3 wants to give you @3 psychological counseling @3"
  },
  LanguageConfig_Monster_FL17_CN = {
    Text = "@4 pain... @2 more..."
  },
  LanguageConfig_Monster_FL18_CN = {
    Text = "The enemy is communicating with the Hive Mind, take this opportunity to launch an attack!"
  },
  LanguageConfig_Monster_FL19_CN = {
    Text = "Be careful, each time you unleash Exalt, the enemies will gain temporary Madness."
  },
  LanguageConfig_Monster_FL20_CN = {
    Text = "Doctor... Doctor! @1 save me!"
  },
  LanguageConfig_Monster_FL21_CN = {
    Text = "@2s, deliver... your @1's pain"
  },
  LanguageConfig_Monster_FL22_CN = {
    Text = "Link with me..."
  },
  LanguageConfig_Monster_FL23_CN = {
    Text = "The enemy has gained a massive amount of Strength! It has also acquired the Ancient Embers state, receiving increased DMG each turn..."
  },
  LanguageConfig_Monster_FL24_CN = {
    Text = "Choose 1 Awakener and seal all their cards and Exalts for 3 rounds."
  },
  LanguageConfig_Monster_FL25_CN = {
    Text = "Ultra @1 Pupa is accumulating cosmic ethereal energy, kill the insectoids to interrupt it as much as possible...!"
  },
  LanguageConfig_Monster_Faint_Bubble1_CN = {
    Text = "Tinct doesn't want me to leave the shell, but she's gone..."
  },
  LanguageConfig_Monster_Faint_Bubble2_CN = {
    Text = "Out of control... danger... stay away from me..."
  },
  LanguageConfig_Monster_Faint_Tips1_CN = {
    Text = "Faint is absorbing nutrients... Try to deal DMG to interrupt her!"
  },
  LanguageConfig_Monster_Faint_Tips2_CN = {
    Text = "Each time you play a Command Card, STR will be absorbed. Proceed with caution!"
  },
  LanguageConfig_Monster_Faros_bubble_tips_01_CN = {
    Text = "Watch out! Tentacle DMG blocked by Shield will inflict Poison!"
  },
  LanguageConfig_Monster_FishLeap_Bubble_CN = {
    Text = "Swarm Leap!!"
  },
  LanguageConfig_Monster_Ghoul_01_CN = {
    Text = "Necrovia, guard my soul..."
  },
  LanguageConfig_Monster_Ghoul_02_CN = {
    Text = "Turn to dust before the giant wave..."
  },
  LanguageConfig_Monster_Ghoul_03_CN = {
    Text = "A swift attack... but I will not fall...!"
  },
  LanguageConfig_Monster_Ghoul_04_CN = {
    Text = "For her... I must not fall...!"
  },
  LanguageConfig_Monster_Ghoul_05_CN = {
    Text = "Careful! The enemy has gone mad; they will gain Temporary STR with each damage received!"
  },
  LanguageConfig_Monster_Ghoul_06_CN = {
    Text = "The Seafarer's giant wave is about to strike... Deal Critical DMG to stop it!"
  },
  LanguageConfig_Monster_HDN_SideDia1_CN = {
    Text = "Master Houdini is picking a lucky child! Who will it be~?"
  },
  LanguageConfig_Monster_HDN_SideDia2_CN = {
    Text = "A breathtaking card-throwing performance!"
  },
  LanguageConfig_Monster_HDN_SideDia3_CN = {
    Text = "Master Houdini's magic show begins now~!"
  },
  LanguageConfig_Monster_HDN_SideDia4_CN = {
    Text = "Go, magic assistant! Bring Master Houdini's audience onto the stage!"
  },
  LanguageConfig_Monster_JL_Tips_1_CN = {
    Text = "Karen has entered the \"Well-Fed\" state! Every time you consume Arithmetica, Karen gains STR!"
  },
  LanguageConfig_Monster_KM_1_CN = {
    Text = "The enemy has gained \"Counter.\" Attack with caution!"
  },
  LanguageConfig_Monster_KXY_SideDia1_CN = {
    Text = "If you no longer want it, why not make it vanish!"
  },
  LanguageConfig_Monster_KXY_SideDia2_CN = {
    Text = "No matter which one you pick, it's all useless!"
  },
  LanguageConfig_Monster_KathiguRa_01_CN = {
    Text = "After Rouse, enemy will discard all your cards and inflict them with <BurningKeywords:Burn>!"
  },
  LanguageConfig_Monster_KathiguRa_02_CN = {
    Text = "Burn in the blaze of a billion suns!"
  },
  LanguageConfig_Monster_KathiguRa_03_CN = {
    Text = "Blazing fire, rise from ash and oblivion!"
  },
  LanguageConfig_Monster_KathiguRa_04_CN = {
    Text = "The enemy is about to unleash a powerful attack! Play Burn cards to weaken them."
  },
  LanguageConfig_Monster_LLZ_1_CN = {
    Text = "The Skull Hunter is on the prowl, and every card you draw catches his attention!"
  },
  LanguageConfig_Monster_LLZ_2_CN = {
    Text = "The Skull Hunter is hunting an Awakener, and their actions will trigger his tracking instincts!"
  },
  LanguageConfig_Monster_LL_1_CN = {
    Text = "The enemy will change its intent after taking a certain amount of DMG!"
  },
  LanguageConfig_Monster_LL_2_CN = {
    Text = "The enemy's Shield will convert to HP at turn end. Break it!"
  },
  LanguageConfig_Monster_LT_1_CN = {
    Text = "The enemy is about to unleash \"Rouse\" to turn the tide! Immune to all DMG for now..."
  },
  LanguageConfig_Monster_Liz_Bubble1_CN = {
    Text = "Purify in the Green Flames!"
  },
  LanguageConfig_Monster_Liz_Bubble2_CN = {
    Text = "Appreciate it with respect, Dance to Destruction..."
  },
  LanguageConfig_Monster_Liz_Tips1_CN = {
    Text = "After taking damage, the enemy will enhance itself; please act cautiously!"
  },
  LanguageConfig_Monster_Liz_Tips2_CN = {
    Text = "The enemy will perform Dance to Destruction, making you discard your hand to fuel its attack. Play as many cards as possible!"
  },
  LanguageConfig_Monster_Liz_Tips3_CN = {
    Text = "The enemy's Green Flames will burn brighter after taking DMG. Tread carefully!"
  },
  LanguageConfig_Monster_MLYM_Tips_CN = {
    Text = "Caution! Unleashing Exalt grants \"Call\" stacks, boosting enemy power. They unleash powerful skills at 5 stacks!"
  },
  LanguageConfig_Monster_MadHorse_1_CN = {
    Text = "Each instance of damage in a single turn will expand the enemy's Dissolution wounds."
  },
  LanguageConfig_Monster_MadHorse_2_CN = {
    Text = "If the DMG isn't fully blocked, gain an additional \"Wound\"."
  },
  LanguageConfig_Monster_Mofei_Tips_CN = {
    Text = "Damage dealt this turn is guaranteed to Crit—seize the opportunity!"
  },
  LanguageConfig_Monster_Mouchette_Bubble1_CN = {
    Text = "Shining☆Tornado"
  },
  LanguageConfig_Monster_Mouchette_Bubble2_CN = {
    Text = "Come on, come on! The slaughter has begun—let us fight to the very ends of the earth!"
  },
  LanguageConfig_Monster_Mouchette_Bubble3_CN = {
    Text = "Clang☆Clang! It's slaughter time—now it's my turn~"
  },
  LanguageConfig_Monster_Mouchette_Tips1_CN = {
    Text = "Note that every time the \"Sealed 'Dawn'\" attack is blocked, she becomes stronger!"
  },
  LanguageConfig_Monster_Mouchette_Tips2_CN = {
    Text = "Be careful! Every time \"Mistborne Sojourner\" deals DMG, she becomes crazier!"
  },
  LanguageConfig_Monster_Neurotoxin_Bubble_CN = {
    Text = "Act on the will of the \"Divine Mother\"!"
  },
  LanguageConfig_Monster_Neurotoxin_Tips_CN = {
    Text = "The enemy is about to deal pierce damage, be careful!"
  },
  LanguageConfig_Monster_NewUnit4_EndBoss_Bubble1_CN = {
    Text = "To fall into the cycle... to eternally enjoy paradise..."
  },
  LanguageConfig_Monster_NewUnit4_EndBoss_Bubble2_CN = {
    Text = "The glory of the Divine Realm shall shine upon the world!"
  },
  LanguageConfig_Monster_NewUnit4_EndBoss_Bubble3_CN = {
    Text = "You will... meet the nexus of all rebirth..."
  },
  LanguageConfig_Monster_NewUnit4_EndBoss_Bubble4_CN = {
    Text = "Ignorant unbeliever... you have long dwelled in Our Lord's realm."
  },
  LanguageConfig_Monster_NewUnit4_EndBoss_Tips1_CN = {
    Text = "Break the \"Dream Chain\" to reduce Stagnation; but it will also make \"Paradise Veil\" stronger..."
  },
  LanguageConfig_Monster_NewUnit4_EndBoss_Tips2_CN = {
    Text = "Play cards with Stagnation to reduce enemy damage hits!"
  },
  LanguageConfig_Monster_NewUnit5_EndBoss_Bubble1_CN = {
    Text = "Accept it, Arachne... Fate will set you free!"
  },
  LanguageConfig_Monster_NewUnit5_EndBoss_Tips1_CN = {
    Text = "Playing Command Cards will gradually reduce the enemy's Fate Binds, gaining Fervor..."
  },
  LanguageConfig_Monster_NewUnit5_EndBoss_Tips2_CN = {
    Text = "Playing a Command Card will enter a Dimensional Rift and grant the same-named card \"Shattered Fate\". Accumulate Shattered Fate and let Arachne correct this distorted fate!"
  },
  LanguageConfig_Monster_NewUnit6_EndBoss_Broken1_CN = {
    Text = "Key of Goetia Critically Damaged!"
  },
  LanguageConfig_Monster_NewUnit6_EndBoss_Broken2_CN = {
    Text = "Feather of Justice Critically Damaged!"
  },
  LanguageConfig_Monster_NewUnit6_EndBoss_Broken3_CN = {
    Text = "Eye of Ruin Critically Damaged!"
  },
  LanguageConfig_Monster_NewUnit6_EndBoss_Broken4_CN = {
    Text = "Thread of Fate Critically Damaged!"
  },
  LanguageConfig_Monster_NewUnit6_EndBoss_Broken5_CN = {
    Text = "Mirror of Foresight Critically Damaged!"
  },
  LanguageConfig_Monster_NewUnit6_EndBoss_Bubble1_CN = {
    Text = "Offer your worship, offer your oaths... You shall be swallowed by the flood!"
  },
  LanguageConfig_Monster_NewUnit6_EndBoss_Bubble2_CN = {
    Text = "Treasures... all mine... my power!"
  },
  LanguageConfig_Monster_NewUnit6_EndBoss_Bubble3_CN = {
    Text = "Let me savor you properly!"
  },
  LanguageConfig_Monster_NewUnit6_EndBoss_Bubble4_CN = {
    Text = "Reflect on your sins within my belly!"
  },
  LanguageConfig_Monster_NewUnit6_EndBoss_Bubble5_CN = {
    Text = "My flesh, my treasures, my power!! Give them back, give them all back!!"
  },
  LanguageConfig_Monster_NewUnit6_EndBoss_Hurt1_CN = {
    Text = "Key of Goetia Damaged!"
  },
  LanguageConfig_Monster_NewUnit6_EndBoss_Hurt2_CN = {
    Text = "Feather of Justice Damaged!"
  },
  LanguageConfig_Monster_NewUnit6_EndBoss_Hurt3_CN = {
    Text = "Eye of Ruin Damaged!"
  },
  LanguageConfig_Monster_NewUnit6_EndBoss_Hurt4_CN = {
    Text = "Thread of Fate Damaged!"
  },
  LanguageConfig_Monster_NewUnit6_EndBoss_Hurt5_CN = {
    Text = "Mirror of Foresight Damaged!"
  },
  LanguageConfig_Monster_NewUnit6_EndBoss_Name_CN = {
    Text = "Rlim Shaikorth"
  },
  LanguageConfig_Monster_NewUnit6_EndBoss_Tips1_CN = {
    Text = "The enemy has launched a rapid attack! Block the enemy's damage to prevent them from building up strength!"
  },
  LanguageConfig_Monster_NewUnit6_EndBoss_Tips2_CN = {
    Text = "The enemy has seized the power of a mighty treasure! Destroy the treasure to stabilize the situation!"
  },
  LanguageConfig_Monster_NewUnit6_EndBoss_Tips3_CN = {
    Text = "The effect of \"Fruit of Temptation\" has been removed, but a scathing chill is spreading... End this battle as quickly as possible!"
  },
  LanguageConfig_Monster_NewUnit6_N_Bless_CN = {
    Text = "<Italic:\"Rapture's blessing is nothing like that trickster fairy's, you know.\">"
  },
  LanguageConfig_Monster_NewUnit7_Nefraea_Bubble1_CN = {
    Text = "No one can escape the verdict of fate—not even fate itself."
  },
  LanguageConfig_Monster_NewUnit7_Nefraea_Bubble2_CN = {
    Text = "Come, children, take up the threads—let this grand tragedy begin!"
  },
  LanguageConfig_Monster_NewUnit7_Nefraea_Tips1_CN = {
    Text = "Beware! Unblocked DMG will inflict Final Verdict!"
  },
  LanguageConfig_Monster_O01_SideDia1_CN = {Text = "zzzZZZZ..."},
  LanguageConfig_Monster_O01_SideDia2_CN = {
    Text = "*&...%¥...@...&...zzzzZZZZ..."
  },
  LanguageConfig_Monster_O01_SideDia3_CN = {
    Text = "Who dares disturb This One's slumber...!"
  },
  LanguageConfig_Monster_O01_SideDia4_CN = {
    Text = "Nuisance... Repent for your foolishness!"
  },
  LanguageConfig_Monster_O01_SideDia5_CN = {
    Text = "Playing cards or releasing Exalt dispels Tulu's drowsiness..."
  },
  LanguageConfig_Monster_O01_SideDia6_CN = {Text = "3..."},
  LanguageConfig_Monster_O01_SideDia7_CN = {Text = "2..."},
  LanguageConfig_Monster_O01_SideDia8_CN = {Text = "1..."},
  LanguageConfig_Monster_O07_Tips1_CN = {
    Text = "Sacrifice yourself! Offer tribute to the Divine Realm!"
  },
  LanguageConfig_Monster_Ocean_Tips_CN = {
    Text = "At each turn start, all Tentacles perform 1 attack."
  },
  LanguageConfig_Monster_Ocean_Title_CN = {Text = "Tentacle"},
  LanguageConfig_Monster_Pickman_bubble_01_CN = {
    Text = "What is real? What is false?"
  },
  LanguageConfig_Monster_Pickman_bubble_02_CN = {
    Text = "Madness is the only truth of this world! It is the only truth of art!"
  },
  LanguageConfig_Monster_Pickman_bubble_tips_01_CN = {
    Text = "Attention! Playing Paintover cards now can reduce enemy damage."
  },
  LanguageConfig_Monster_Pickman_bubble_tips_02_CN = {
    Text = "The enemies have grown stronger, and the cognitive dissonance they inflict has taken on a strange new effect"
  },
  LanguageConfig_Monster_Pickman_bubble_tips_03_CN = {
    Text = "Caution! When you play a Perception Warp card, the enemy's Attack count increases."
  },
  LanguageConfig_Monster_Pollux_bubble_01_CN = {
    Text = "Confess your sins. Face the Lantern's judgement."
  },
  LanguageConfig_Monster_Pollux_bubble_02_CN = {
    Text = "Sinners steeped in guilt, confess before the Lightbearer!"
  },
  LanguageConfig_Monster_Pollux_bubble_tips_01_CN = {
    Text = "\"Divus: The White Night\" is preparing to unleash \"Sacred Heart\"!\nPlaying Command Cards will fuel his Fervor—tread carefully!"
  },
  LanguageConfig_Monster_Pollux_bubble_tips_02_CN = {
    Text = "\"Divus: The White Night\" will shoulder the Sin Marks generated by each action, and the cleansing effect of Expiation will be halved."
  },
  LanguageConfig_Monster_Pollux_bubble_tips_03_CN = {
    Text = "Suffering awaits release... The \"Sacred Heart\" may yet become its outlet."
  },
  LanguageConfig_Monster_Probe_Tips_CN = {
    Text = "More cards remaining grants the enemy more temporary counters!"
  },
  LanguageConfig_Monster_RMQ_SideDia1_CN = {
    Text = "The Lightbearer is with me!"
  },
  LanguageConfig_Monster_RMQ_SideDia2_CN = {
    Text = "I shall tear apart the impure!"
  },
  LanguageConfig_Monster_RMQ_SideDia3_CN = {
    Text = "Warning! Playing cards this turn will enhance the monster's skills, and each card played switches the effect."
  },
  LanguageConfig_Monster_RMQ_SideDia4_CN = {
    Text = "I will... traverse new worlds..."
  },
  LanguageConfig_Monster_RamonoPlus_Bubble1_CN = {
    Text = "Cause and effect close at this moment. Embrace your yesterday."
  },
  LanguageConfig_Monster_RamonoPlus_Bubble2_CN = {
    Text = "The blade carries ten thousand cycles of rebirth. You have Nowhere to Run!"
  },
  LanguageConfig_Monster_RamonoPlus_Tips1_CN = {
    Text = "Unleashing Posses causes the \"Perceiver\" to accumulate Loop. Use them wisely!"
  },
  LanguageConfig_Monster_RamonoPlus_Tips2_CN = {
    Text = "The \"Perceiver\" has foreseen several Cards. Playing them will grant the enemy Loop. Try to discard them instead."
  },
  LanguageConfig_Monster_S0103_1_CN = {
    Text = "The Dimensional Hole has drained some of your strength..."
  },
  LanguageConfig_Monster_S0103_2_CN = {
    Text = "The Dimensional Hole's attacks are filled with electric currents..."
  },
  LanguageConfig_Monster_S0202_1_CN = {
    Text = "*Gnashing*... (Teeth grinding)"
  },
  LanguageConfig_Monster_S0203_1_CN = {
    Text = "West-Whelp, here's a little gift for ya—catch!"
  },
  LanguageConfig_Monster_S0203_2_CN = {
    Text = "Jenkin has summoned a rat swarm... Attacking her will further infuriate the swarm!"
  },
  LanguageConfig_Monster_S0203_3_CN = {
    Text = "My head is spinning... It's getting harder to fend off attacks..."
  },
  LanguageConfig_Monster_S0302_1_CN = {
    Text = "Transcendent Gaze performs the Bloodfeast ritual, gaining Enhance every turn!..."
  },
  LanguageConfig_Monster_S0303_1_CN = {
    Text = "\"Listen to the Revelation\" has enhanced all enemies!"
  },
  LanguageConfig_Monster_S0303_2_CN = {
    Text = "\"Stubborn Obsession\" enhanced all enemies!"
  },
  LanguageConfig_Monster_S0303_AT_BOSSSIZE_SideDia1_CN = {
    Text = "Caution! The enemy's Dimensional Power has reached its limit! Dimensional Chains will activate 3 times this turn. Attack wisely!"
  },
  LanguageConfig_Monster_S0303_AT_BOSSSIZE_SideDia2_CN = {
    Text = "\"To Ensure Continuity\" strengthens all enemies!"
  },
  LanguageConfig_Monster_S0303_AT_BOSSSIZE_SideDia3_CN = {
    Text = "The enemy is surrounded by Dimensional Chains, which will Seal the first Awakener to attack her!"
  },
  LanguageConfig_Monster_S2B0002_Name1_CN = {
    Text = "\"Cosmos @2 Projection\""
  },
  LanguageConfig_Monster_SeaWandererBoss_bubble_01_CN = {
    Text = "On the night of the Putrid Tide... Obey Him... Devour!"
  },
  LanguageConfig_Monster_SeaWandererBoss_bubble_02_CN = {
    Text = "Heed our Lord... Embrace His Judgment...!"
  },
  LanguageConfig_Monster_SeaWandererBoss_tips_01_CN = {
    Text = "Doresain is channeling the Veil of Murmurs magic circle. Shield him from as much damage as possible!"
  },
  LanguageConfig_Monster_SeaWandererBoss_tips_02_CN = {
    Text = "The enemy's form is unstable; each time their HP bar breaks, their aggression decreases!"
  },
  LanguageConfig_Monster_SeaWandererBoss_tips_03_CN = {
    Text = "Beware of \"Seafarer Frenzy\" on Cards! Seafarer Excrescences will appear when played or discarded!"
  },
  LanguageConfig_Monster_Seamonsteronslaught_Bubble_CN = {
    Text = "\"Our Lord's Name must not be desecrated!\""
  },
  LanguageConfig_Monster_Snakerend_Tips_CN = {
    Text = "Fewer cards remaining increases the enemy's offensive strength!"
  },
  LanguageConfig_Monster_TDJZ_1_CN = {
    Text = "You are inflicted with the \"Bleed\" state, which can be removed through healing."
  },
  LanguageConfig_Monster_TDJZ_2_CN = {
    Text = "The \"Prayer\" state significantly increases attack count. Deal DMG to reduce it."
  },
  LanguageConfig_Monster_Tinct_Bubble1_CN = {
    Text = "Am I going to lose you again, sis...?"
  },
  LanguageConfig_Monster_Tinct_Bubble2_CN = {
    Text = "If the song echoes through the universe, can you hear it, sis...?"
  },
  LanguageConfig_Monster_Tinct_Tips1_CN = {
    Text = "Tinct's Illumination will cause \"Stagnation\"... Play the retained cards in your hand as much as possible!"
  },
  LanguageConfig_Monster_Tinct_Tips2_CN = {
    Text = "Hand cards will no longer be discarded automatically, make sure to handle Stagnation cards in time!"
  },
  LanguageConfig_Monster_TwistedFate1_CN = {
    Text = "Break @2! Devour @3!!!"
  },
  LanguageConfig_Monster_TwistedFate2_CN = {
    Text = "Exalt will change and Enhance the enemy's intent. Be careful!"
  },
  LanguageConfig_Monster_WDZZ_1_CN = {
    Text = "The Awakeners' Exalts are sealed this turn..."
  },
  LanguageConfig_Monster_XL_1_CN = {
    Text = "The enemy's \"STR\" has been greatly enhanced. Watch out!"
  },
  LanguageConfig_Monster_Z0001_SideDia1_CN = {
    Text = "What kind of trouble should I stir up today..."
  },
  LanguageConfig_Monster_Z0001_SideDia2_CN = {
    Text = "Let's have a gentleman's duel!"
  },
  LanguageConfig_Monster_Z0001_SideDia3_CN = {
    Text = "Oh no, the Silver has fallen out of the hat..."
  },
  LanguageConfig_Monster_Z0001_SideDia4_CN = {
    Text = "Meow—you can't treat a gentleman this way!"
  },
  LanguageConfig_Monster_Z0001_SideDia5_CN = {
    Text = "Let us spend a lively night together!"
  },
  LanguageConfig_Monster_shuilian1_CN = {
    Text = "Please don't come near me..."
  },
  LanguageConfig_Monster_shuilian2_CN = {
    Text = "I never wanted to hurt you..."
  },
  LanguageConfig_Monster_shuilian3_CN = {
    Text = "Please don't go any further..."
  },
  LanguageConfig_Monster_tawil_Bubble0_CN = {Text = "3..."},
  LanguageConfig_Monster_tawil_Bubble1_CN = {Text = "2..."},
  LanguageConfig_Monster_tawil_Bubble2_CN = {Text = "1..."},
  LanguageConfig_Monster_tawil_Bubble3_CN = {
    Text = "What will be your key to the Final Gate?"
  },
  LanguageConfig_Monster_tawil_Bubble4_CN = {
    Text = "I bear witness; I comprehend all. I... will descend."
  },
  LanguageConfig_Monster_tawil_Bubble5_CN = {
    Text = "The Ultimate Gate will open... The final \"Answer\" is here."
  },
  LanguageConfig_Monster_tawil_Bubble6_CN = {
    Text = "Chaos, entropy... all paths lead to the One!"
  },
  LanguageConfig_Monster_tawil_Tips1_CN = {
    Text = "Using cards will gradually strengthen the enemy's attacks; avoid acting recklessly!"
  },
  LanguageConfig_Monster_tawil_Tips2_CN = {
    Text = "Try to block enemy attacks as much as possible to avoid bearing the \"Time Paradox\"!"
  },
  LanguageConfig_Monster_xiluo0_CN = {
    Text = "Hearken to the wrath of the avenger!"
  },
  LanguageConfig_Monster_xiluo1_CN = {
    Text = "I will forsake my mission as Divine Maiden."
  },
  LanguageConfig_Monster_xiluo2_CN = {
    Text = "Is that an unforgivable act of mercy?"
  },
  LanguageConfig_Monster_xiluo3_CN = {
    Text = "I was once the apple of your eye..."
  },
  LanguageConfig_MonthCardLeftDaysText_CN = {
    Text = "{s1} Days Remaining"
  },
  LanguageConfig_MonthCardRuleText_CN = {
    Text = "<Title:[Moon Phase Observation Introduction]>\nPurchasing Moon Phase Observation grants you 300 Silver and a 30-day permit.\nDuring the active period of Moon Phase Observation, daily login provides 200 Silver. (Resets at 9 AM GMT+8)\n\n\n<Title:[Notes]>\nRenewing Moon Phase Observation when the remaining duration is ≤150 days extends the active period.\nSilver not claimed due to login absence during the active period will not be compensated."
  },
  LanguageConfig_MoppingUp_lock_Warn_CN = {
    Text = "Unlock Quick Investigation at Keeper Level 2"
  },
  LanguageConfig_MultiLifeReduceStar_CN = {
    Text = "The clear rating for this run will be reduced to {s1} stars."
  },
  LanguageConfig_MultiSelectBox_BuyConfirmText_CN = {
    Text = "Proceed with the selected items?"
  },
  LanguageConfig_MultiSelectBox_FixItemTitle_CN = {
    Text = "Guaranteed Items"
  },
  LanguageConfig_MultiSelectBox_SelectItemText_CN = {
    Text = "Please select the items you'd like!"
  },
  LanguageConfig_MultiSelectBox_SelectItemTitle_CN = {
    Text = "Self-Select Options"
  },
  LanguageConfig_MustBattle_CN = {Text = "Required"},
  LanguageConfig_NFYMainDia1_CN = {
    Text = "Sorry, I must stop you all."
  },
  LanguageConfig_NFYMainDia2_CN = {
    Text = "Mrs. Francis... I... I can't fall yet."
  },
  LanguageConfig_NameChangeTips_CN = {
    Text = "Once saved, further changes cannot be made for {s1} hours."
  },
  LanguageConfig_NeedToActivateTheFrontPotency_CN = {
    Text = "Activate the previous node first"
  },
  LanguageConfig_NetBlockMaskTips_CN = {
    Text = "Connecting to server... Please stand by."
  },
  LanguageConfig_NewLevelUp_alllClean_CN = {Text = "Clear All"},
  LanguageConfig_NewLevelUp_autoSet_CN = {Text = "Auto Add"},
  LanguageConfig_NewPreOrderPurchaseCountdownTips_CN = {
    Text = "Purchase in {s1} to claim Exclusive Rewards"
  },
  LanguageConfig_NewPreOrderPurchaseTobeClaimed_CN = {
    Text = "Offer Expires in {s1}"
  },
  LanguageConfig_NextRefineLevelEffect_CN = {Text = "New Effect"},
  LanguageConfig_NextStep_CN = {Text = "Next Step"},
  LanguageConfig_NoAwakerAwaked_CN = {
    Text = "No Roused Awakener"
  },
  LanguageConfig_NoCounterTagAwaker_CN = {
    Text = "No Bonusl Awakener Available"
  },
  LanguageConfig_Nonimagery_1_1_1_1_CN = {Text = "Crying"},
  LanguageConfig_Nonimagery_1_1_1_2_CN = {Text = "[Gaze]"},
  LanguageConfig_Nonimagery_1_1_1_3_CN = {Text = "Traverse"},
  LanguageConfig_Nonimagery_1_2_1_1_CN = {Text = "Yet"},
  LanguageConfig_Nonimagery_1_2_1_2_CN = {Text = "Or"},
  LanguageConfig_Nonimagery_1_2_1_3_CN = {Text = "Still"},
  LanguageConfig_Nonimagery_1_3_1_1_CN = {Text = "Waving"},
  LanguageConfig_Nonimagery_1_3_1_2_CN = {Text = "Leaping"},
  LanguageConfig_Nonimagery_1_3_1_3_CN = {Text = "Enduring"},
  LanguageConfig_Nonimagery_1_4_1_1_CN = {Text = "Until"},
  LanguageConfig_Nonimagery_1_4_1_2_CN = {Text = "No Matter"},
  LanguageConfig_Nonimagery_1_4_1_3_CN = {
    Text = "In Order to"
  },
  LanguageConfig_NormalGamePassport_CN = {
    Text = "Standard Archives"
  },
  LanguageConfig_NotOwned_CN = {Text = "Not Owned"},
  LanguageConfig_OffSell_CN = {Text = "Removed"},
  LanguageConfig_OpenExpression_PVP_CN = {Text = "Emotes On"},
  LanguageConfig_Option_RankListAchievementCount_CN = {
    Text = "Achievements"
  },
  LanguageConfig_Option_RankListAssistanceCount_CN = {Text = "Supports"},
  LanguageConfig_Option_RankListCollectionNum_CN = {
    Text = "Collections"
  },
  LanguageConfig_Option_RankListFollowerNum_CN = {Text = "Followers"},
  LanguageConfig_Option_RankListGetlikeCount_CN = {
    Text = "Likes Received"
  },
  LanguageConfig_Option_RankListHomologyRate_CN = {
    Text = "Total Affinity"
  },
  LanguageConfig_Option_RankListLikeCount_CN = {
    Text = "Likes Given"
  },
  LanguageConfig_Option_RankListLoginDays_CN = {
    Text = "Active Days"
  },
  LanguageConfig_Option_RankListPlayerLevel_CN = {
    Text = "Keeper Level"
  },
  LanguageConfig_OrangeEnchantConfigTypeName_CN = {
    Text = "<OrangeRelic:Advanced Orison>"
  },
  LanguageConfig_OrangeRelicTypeName_CN = {
    Text = "<OrangeRelic:Golden Relic>"
  },
  LanguageConfig_OtherAchievement_CN = {
    Text = "Achievements/Others"
  },
  LanguageConfig_OverLimitUtlSkill_CN = {
    Text = "<OverLimitUtlSkillKeywords:Over-Exaltation>"
  },
  LanguageConfig_Overload_CN = {
    Text = "Arithmetica Overload!"
  },
  LanguageConfig_OwnedCount_CN = {
    Text = "In Possession: {s1}"
  },
  LanguageConfig_Owned_CN = {
    Text = "In Possession"
  },
  LanguageConfig_PVETeamShareCode_CN = {
    Text = "Investigation Lineup\nKeeper: {1}（{2}） Team: {3}\n\n{10}, {21}, {23}, {25}\n{30}, {41}, {43}, {45}\n{50}, {61}, {63}, {65}\n{70}, {81}, {83}, {85}\n{4}\n\n{0}"
  },
  LanguageConfig_PVPAttentionBtnUnClickableStateTips_CN = {
    Text = "Already followed."
  },
  LanguageConfig_PVPAwakerTrain_CN = {
    Text = "Awakener Trial"
  },
  LanguageConfig_PVPBPLockTxt_CN = {
    Text = "Purchase Premium Topics to unlock all cards during this Curriculum Season."
  },
  LanguageConfig_PVPBPUnLockTxt_CN = {
    Text = "Premium Topics: all cards have been unlocked during this Curriculum duration."
  },
  LanguageConfig_PVPBattlePerformance_CN = {
    Text = "Battle Performance"
  },
  LanguageConfig_PVPBattle_Tips_NumberOfCards_CN = {
    Text = [[
Currently, you have {s1} cards in hand.
The default Hand Limit is 10.
Draw 5 cards at turn starts. No more cards will be drawn when the Hand Limit is reached.]]
  },
  LanguageConfig_PVPCollectFilterTypeName_All_CN = {Text = "All"},
  LanguageConfig_PVPCollectFilterTypeName_Blood_CN = {Text = "Caro"},
  LanguageConfig_PVPCollectFilterTypeName_Chaos_CN = {Text = "Chaos"},
  LanguageConfig_PVPCollectFilterTypeName_Dimension_CN = {Text = "Ultra"},
  LanguageConfig_PVPCollectFilterTypeName_KeeperSkill_CN = {Text = "Posse"},
  LanguageConfig_PVPCollectFilterTypeName_Ocean_CN = {Text = "Aequor"},
  LanguageConfig_PVPCollectFilterTypeName_Weapon_CN = {
    Text = "Wheel of Destiny"
  },
  LanguageConfig_PVPEmailRewardrTxt_CN = {
    Text = "Your unclaimed rank rewards from last season have been sent via this mail. Please check and collect them promptly."
  },
  LanguageConfig_PVPFailTips_CN = {
    Text = "Don't be discouraged! Try again, and you'll be stronger next time."
  },
  LanguageConfig_PVPFirstWinBonus_CN = {
    Text = "First Win Bonus"
  },
  LanguageConfig_PVPGoodBtnUnClickableStateTips_CN = {
    Text = "You've already liked this opponent."
  },
  LanguageConfig_PVPInstructions_CN = {
    Text = [[
<Title:[Traphase]>
 Traphase is a bonus game mode included with "Morimens". Each season, every card and the overall gameplay may undergo significant reworks and changes to create a more balanced and enjoyable game environment. Therefore, please be cautious about investing resources to unlock Traphase content.
<Title:[Matchmaking]>
 Traphase is a two-player competitive game that requires using the matchmaking feature to wait for a period of time to find a Rival. The matchmaking feature will prioritize finding a well-matched Rival to compete against you.
Simultaneous Matchmaking: Keepers can check both "All Pick" and "Draft Pick" to queue for multiple modes at the same time, which can effectively reduce the wait time to find a Rival.
Precision Matchmaking: Enabling this setting will search for a more evenly matched Rival, but it will increase the wait time to find a Rival. Disabling this setting will reduce the wait time to find a Rival, but the Rival may be relatively less evenly matched.
Simulated Rival: Enabling this setting will allow the system to assign a simulated Rival as needed during matchmaking, which reduces the wait time to find a Rival. Disabling this setting will only allow real players to be assigned as Rivals during matchmaking, which increases the wait time to find a Rival.
<Title:[Rankings]>
Score Rules: The starting score is 0. Keepers can earn points through ranked matches.
Score Changes: When both players have the same score, the winner will gain points equal to 5% of their total score, and the loser will lose the same amount.
Beginner Protection: When your score is below 1500, you will gain more points on a win and lose fewer points on a loss.
Strong Rival Challenge: Defeating a stronger Rival earns more points, while losing to a stronger Rival results in fewer points lost. Defeating a weaker Rival earns fewer points.
Independent Scores: "All Pick" and "Draft Pick" each have their own independent scores, but both follow the scoring rules described above.
<Title:[Season Updates]>
Season Reset: Under normal circumstances, the season resets every 28 days. After the reset, the portion of everyone's score exceeding 3000 will be halved.
Season Leaderboard: "All Pick" and "Draft Pick" each have their own independent seasons and season leaderboards. Season leaderboard rewards will be settled at the end of each season.
Leaderboard Eligibility: Participating in one match during the current season will place you on the season leaderboard for the corresponding mode, with your all-time high score during the season used as the ranking basis. Winning one match during the current season will qualify you to receive rewards based on your current season ranking at the end of the season.
Seasonal Mission: Both "All Pick" and "Draft Pick" have Seasonal Missions. Completing Seasonal Missions earns generous rewards. Seasonal Missions reset with each season update.
<Title:[All Pick]>
 "All Pick" is the foundational mode of Traphase. It uses a pre-prepared Lineup to compete against a Rival. Before matchmaking, you must select your Lineup to face a Rival with an Unknown Lineup.
<Title:[Draft Pick]>
"Draft Pick" is the advanced mode of Traphase. No pre-built team is required to queue. Before the battle begins, both players take turns selecting from a card pool containing Awakeners, Wheels of Destiny, and Posses to build their own Lineup for the subsequent match.
 In each match, the system will randomly select one Relic to take effect during the battle.]]
  },
  LanguageConfig_PVPMatchDefeat_CN = {
    Text = "You Lost..."
  },
  LanguageConfig_PVPMatchVictory_CN = {Text = "Victory"},
  LanguageConfig_PVPOpeningVoiceUnlockDesc_CN = {
    Text = "Unlock after triggering this dialogue in Traphase"
  },
  LanguageConfig_PVPRankRewardCountdown_CN = {
    Text = "The current season has {s1}d {s2}h remaining."
  },
  LanguageConfig_PVPRankingRuleDesc_CN = {
    Text = "<Title:[Ranked Leaderboard]>\n\"All Pick\" and \"Draft Pick\" each have their own independent seasons and seasonal leaderboards. Seasonal leaderboard rewards will be settled at the end of each season.\nParticipating in one match within the current season will place you on the seasonal leaderboard for the corresponding mode, with your all-time highest score in the season used as the ranking basis. Winning one match within the current season will qualify you to receive rewards based on your seasonal leaderboard standing at the end of the season.\n<Title:[Ranking Distribution]>\nDuel titles are assigned based on ranked score percentiles as follows:\n     ·Legendary: Top 2%\n     ·Dominator: 2%~10%\n     ·Grandmaster: 10%~25%\n     ·Veteran: 25%~50%\n     ·Adept: 50%~75%\n     ·Novice: 75% and Later\nWhen multiple Keepers share the same score, rankings will be determined by the order in which they entered the leaderboard; however, duel titles and rewards will still be based on the highest rank achieved at that score."
  },
  LanguageConfig_PVPRankingRuleTitle_CN = {
    Text = "Ranking Rules"
  },
  LanguageConfig_PVPRecordTime_Day_CN = {Text = "{s1}d ago"},
  LanguageConfig_PVPRecordTime_Hour_CN = {Text = "{s1}h ago"},
  LanguageConfig_PVPRecordTime_Minute_CN = {Text = "{s1}m ago"},
  LanguageConfig_PVPSeasonBonus_CN = {
    Text = "Season Bonus"
  },
  LanguageConfig_PVPSeasonCountdown_CN = {
    Text = "{s1}d {s2}h"
  },
  LanguageConfig_PVPSettleAccelerateField_CN = {
    Text = "Keeper EXP Boost"
  },
  LanguageConfig_PVPSpectateAttentionBtnUnClickableStateTips_CN = {
    Text = "Already following this player."
  },
  LanguageConfig_PVPSpectateGoodBtnUnClickableStateTips_CN = {
    Text = "You've already liked this player."
  },
  LanguageConfig_PVPTargetErrorTips_CN = {
    Text = "Skill target error, please reselect."
  },
  LanguageConfig_PVPTeamShareCode_CN = {
    Text = "Traphase Lineup\nKeeper: {1}（{2}）\n\nTeam: {3}\n{12}, {7}, {6}, {5}, {4}\n{13}, {11}, {10}, {9}, {8}\n\n{0}"
  },
  LanguageConfig_PVPTraning_ChooseKeeperSkill_CN = {
    Text = "Choose 1 Posse"
  },
  LanguageConfig_PVPTraning_ChooseWeapon_CN = {
    Text = "Choose 1 Wheel of Destiny"
  },
  LanguageConfig_PVPTraning_EnemyName_CN = {
    Text = "Mythag School Cat"
  },
  LanguageConfig_PVPTraning_ResetCooldown_CN = {
    Text = "Reset function on cooldown. Please try again later."
  },
  LanguageConfig_PVPWinningStreak_CN = {
    Text = "Winning Streak"
  },
  LanguageConfig_PVP_Opponent_Exited_CN = {
    Text = "Opponent has quit the game"
  },
  LanguageConfig_PVPandDailyChallengeExpTips_CN = {
    Text = "Keeper EXP can be earned through \"Phantasmal Dive\" and \"Traphase,\" with a daily cap of {s1} points. You have earned {s2} points today."
  },
  LanguageConfig_PassportAdvancedPurchased_Txt_CN = {
    Text = "Advanced Topics Purchased"
  },
  LanguageConfig_PassportAdvanced_Txt_CN = {
    Text = "Unlock to Claim <color=#5EF2FF><size=32>680</size></color> Silver"
  },
  LanguageConfig_PassportHoistDoubleUpgrade_Txt_CN = {
    Text = "Upgrading to Claim <color=#5EF2FF><size=32>390</size></color> Silver and Topic Level <color=#5EF2FF><size=32>20</size></color>"
  },
  LanguageConfig_PassportHoistDouble_Txt_CN = {
    Text = "Unlock to Claim <color=#5EF2FF><size=32>1070</size></color> Silver and Topic Level +<color=#5EF2FF><size=32>20</size></color>."
  },
  LanguageConfig_PassportHoistPurchased_Txt_CN = {
    Text = "Premium Topics Purchased"
  },
  LanguageConfig_PassportHoistUpgrade_Txt_CN = {
    Text = "Upgrade to Claim <color=#5EF2FF><size=32>780</size></color> Silver and Topic Level +<color=#5EF2FF><size=32>10</size></color>"
  },
  LanguageConfig_PassportHoist_Txt_CN = {
    Text = "Unlock to Claim <color=#5EF2FF><size=32>1460</size></color> Silver and Topic Level +<color=#5EF2FF><size=32>10</size></color>"
  },
  LanguageConfig_PasswordBattle1_CN = {Text = "All Pick"},
  LanguageConfig_PasswordBattle2_CN = {Text = "Draft Pick"},
  LanguageConfig_PasswordBattlePasswordPrompt_CN = {
    Text = "Please enter a 6-digit password."
  },
  LanguageConfig_PasswordBattleQueueButton_CN = {Text = "In Queue"},
  LanguageConfig_PasswordBattleRuleTips_CN = {
    Text = [[
Password Battle: After creating a battle, you can invite others via social media or messaging software by sharing the <color=#5EF2FF>Password</color>.
Other Keepers can join your battle by entering that same <color=#5EF2FF>Password</color>.
Since you can only initiate a battle with one person at a time, spots are first-come, first-served. Once the battle successfully starts, all other invited Keepers will be rejected.

Reject Battle: If you encounter a Keeper you do not wish to battle with, you can refuse the match.
Rejecting too many battles will trigger a block warning, which prevents that Keeper from joining your future battles until the block is lifted.]]
  },
  LanguageConfig_PasswordBattle_CN = {
    Text = "Password Battle"
  },
  LanguageConfig_PasswordBattle_FriendGame_CN = {
    Text = "Friendly Match"
  },
  LanguageConfig_PermanentActivityRuleContent_CN = {
    Text = [[
<Title:Arcade>
Events marked with "Arcade" will be included in "Arcade" after the event period ends, allowing players to continue experiencing the corresponding gameplay and story in "Arcade."

<Title:Recording Rules>
Events marked with "Arcade" provide a variety of limited-time rewards. After the event period ends, these rewards will no longer be claimable, so Keepers should collect them in time.
Once an event is recorded in "Arcade," previous progress will be automatically retained, allowing Keepers to continue their experience.]]
  },
  LanguageConfig_PermanentActivityRuleTitle_CN = {Text = "Rules"},
  LanguageConfig_PermanentActivityTitle_CN = {Text = "Arcade"},
  LanguageConfig_PhiloStone_CN = {
    Text = "Black Sigil"
  },
  LanguageConfig_PhiloStone_Desc_CN = {
    Text = "Mysterious Sigils sought after by the Dissolution. May be traded for their worth in various items."
  },
  LanguageConfig_PickCosmeticsAllEmojiGot_CN = {
    Text = "You have acquired all Emotes in the list"
  },
  LanguageConfig_PickCosmeticsAllPlayerAvatarsGot_CN = {
    Text = "You have acquired all Avatars in the list"
  },
  LanguageConfig_PlayerExpRateTxt_CN = {
    Text = "EXP Boost: {s1}%"
  },
  LanguageConfig_PlayerExpRuleContent_CN = {
    Text = [[
<Title:Highest Praise>
1. In the "Gift of Knowledge" event, completing tasks grants "Highest Praise, " boosting Keeper's EXP by up to 100%. When multiple effects exist, only the strongest applies.
2. Unlocking a higher-level "Highest Praise" immediately grants bonus EXP based on the boost percentage and your eligible EXP total.
3. With "Highest Praise" active, all EXP gains get bonus EXP matching the current boost percentage.
4. Note: Bonus EXP doesn't count toward future acceleration calculations.
5. Current eligible EXP: {s1}.
6. Bonus EXP gained: {s2} ({s3}%).]]
  },
  LanguageConfig_PlayerExpRuleTitle_CN = {Text = "About"},
  LanguageConfig_PlayerLevelTaskLabel_CN = {
    Text = "Journey Record"
  },
  LanguageConfig_PlayerLv_CN = {
    Text = "Keeper Level"
  },
  LanguageConfig_PlayerNotLoggedIn_CN = {
    Text = "Player - Not Logged In"
  },
  LanguageConfig_PlusGamePassport_CN = {
    Text = "Premium Archives"
  },
  LanguageConfig_Poem_CN = {Text = "Psalm"},
  LanguageConfig_PoetryFormatGroup_1_CN = {
    Text = [[
The mottled {s1} waits and waits, @2 lingers in @2's sting
In @2's room, when the sound of {s2} burning rises
{s3} fills the garden]]
  },
  LanguageConfig_PoetryFormatGroup_2_CN = {
    Text = [[
By {s1}'s side, in @2's fading @2
A dance @2 in pursuit, {s2} begins to take its bow.
@2, listen: tonight, I shall dance with {s3}.]]
  },
  LanguageConfig_PoetryFormatGroup_3_CN = {
    Text = "Drinking with {s1}, raising @2's cup\nThe @2 beyond the window belongs to {s2}—that is @2's time and space.\n@2's nightfall, @2's firelight—life yields to {s3}."
  },
  LanguageConfig_PoetryFormatGroup_4_CN = {
    Text = [[
A leaf lends @2 to {s1}
This is @2's futility: {s2} and @2, gazing at each other from afar
Only in falling do {s3} embrace]]
  },
  LanguageConfig_PoetryFormatGroup_5_CN = {
    Text = [[
Beyond the thorns, {s1} and @2 bloom.
The eternal {s2} falls from @2.
Into @2, into the solitary arms of {s3}.]]
  },
  LanguageConfig_PoetryFormatGroup_6_CN = {
    Text = [[
In the abyss, {s1} blooms from @2's grasp.
In @2's dream, O @2, I was @2's {s2}.
As @2 falls at {s3}, I will remember your desolate heart.]]
  },
  LanguageConfig_PontosHuoDong_Tips1_CN = {
    Text = "Choose \"Escort\" or \"Hunt\""
  },
  LanguageConfig_PoolGroupTitle_10_CN = {
    Text = "Astral Rendezvous"
  },
  LanguageConfig_PoolGroupTitle_11_CN = {
    Text = "Triune Verdant"
  },
  LanguageConfig_PoolGroupTitle_12_CN = {
    Text = "Sylvan Omen"
  },
  LanguageConfig_PoolGroupTitle_13_CN = {
    Text = "Triune Verdant"
  },
  LanguageConfig_PoolGroupTitle_14_CN = {
    Text = "Sylvan Omen"
  },
  LanguageConfig_PoolGroupTitle_15_CN = {
    Text = "Triune Verdant"
  },
  LanguageConfig_PoolGroupTitle_16_CN = {
    Text = "Sylvan Omen"
  },
  LanguageConfig_PoolGroupTitle_17_CN = {
    Text = "Triune Verdant"
  },
  LanguageConfig_PoolGroupTitle_18_CN = {
    Text = "Sylvan Omen"
  },
  LanguageConfig_PoolGroupTitle_19_CN = {
    Text = "Beyond the Calendar"
  },
  LanguageConfig_PoolGroupTitle_1_CN = {
    Text = "Triune Verdant"
  },
  LanguageConfig_PoolGroupTitle_20_CN = {
    Text = "Triune Verdant: II"
  },
  LanguageConfig_PoolGroupTitle_21_CN = {
    Text = "Sylvan Omen: II"
  },
  LanguageConfig_PoolGroupTitle_22_CN = {
    Text = "Stars in Full Bloom"
  },
  LanguageConfig_PoolGroupTitle_23_CN = {
    Text = "Triune Verdant"
  },
  LanguageConfig_PoolGroupTitle_24_CN = {
    Text = "Sylvan Omen"
  },
  LanguageConfig_PoolGroupTitle_25_CN = {
    Text = "Triune Verdant"
  },
  LanguageConfig_PoolGroupTitle_26_CN = {
    Text = "Sylvan Omen"
  },
  LanguageConfig_PoolGroupTitle_27_CN = {
    Text = "Triune Verdant"
  },
  LanguageConfig_PoolGroupTitle_28_CN = {
    Text = "Sylvan Omen"
  },
  LanguageConfig_PoolGroupTitle_29_CN = {
    Text = "Triune Verdant"
  },
  LanguageConfig_PoolGroupTitle_2_CN = {
    Text = "Sylvan Omen"
  },
  LanguageConfig_PoolGroupTitle_30_CN = {
    Text = "Sylvan Omen"
  },
  LanguageConfig_PoolGroupTitle_31_CN = {
    Text = "Triune Verdant"
  },
  LanguageConfig_PoolGroupTitle_32_CN = {
    Text = "Sylvan Omen"
  },
  LanguageConfig_PoolGroupTitle_33_CN = {
    Text = "Lightward Reminiscence"
  },
  LanguageConfig_PoolGroupTitle_34_CN = {
    Text = "Triune Verdant"
  },
  LanguageConfig_PoolGroupTitle_35_CN = {
    Text = "Sylvan Omen"
  },
  LanguageConfig_PoolGroupTitle_36_CN = {
    Text = "Triune Verdant"
  },
  LanguageConfig_PoolGroupTitle_37_CN = {
    Text = "Sylvan Omen"
  },
  LanguageConfig_PoolGroupTitle_38_CN = {
    Text = "Triune Verdant"
  },
  LanguageConfig_PoolGroupTitle_39_CN = {
    Text = "Sylvan Omen"
  },
  LanguageConfig_PoolGroupTitle_3_CN = {
    Text = "Before Memories Fade"
  },
  LanguageConfig_PoolGroupTitle_40_CN = {
    Text = "Triune Verdant"
  },
  LanguageConfig_PoolGroupTitle_41_CN = {
    Text = "Sylvan Omen"
  },
  LanguageConfig_PoolGroupTitle_42_CN = {
    Text = "Triune Verdant"
  },
  LanguageConfig_PoolGroupTitle_43_CN = {
    Text = "Sylvan Omen"
  },
  LanguageConfig_PoolGroupTitle_44_CN = {
    Text = "Triune Verdant"
  },
  LanguageConfig_PoolGroupTitle_45_CN = {
    Text = "Sylvan Omen"
  },
  LanguageConfig_PoolGroupTitle_46_CN = {
    Text = "Triune Verdant"
  },
  LanguageConfig_PoolGroupTitle_47_CN = {
    Text = "Sylvan Omen"
  },
  LanguageConfig_PoolGroupTitle_48_CN = {
    Text = "Triune Verdant"
  },
  LanguageConfig_PoolGroupTitle_49_CN = {
    Text = "Sylvan Omen"
  },
  LanguageConfig_PoolGroupTitle_4_CN = {
    Text = "Triune Verdant"
  },
  LanguageConfig_PoolGroupTitle_50_CN = {
    Text = "Triune Verdant"
  },
  LanguageConfig_PoolGroupTitle_51_CN = {
    Text = "Sylvan Omen"
  },
  LanguageConfig_PoolGroupTitle_52_CN = {
    Text = "Triune Verdant"
  },
  LanguageConfig_PoolGroupTitle_53_CN = {
    Text = "Sylvan Omen"
  },
  LanguageConfig_PoolGroupTitle_5_CN = {
    Text = "Sylvan Omen"
  },
  LanguageConfig_PoolGroupTitle_6_CN = {
    Text = "Triune Verdant"
  },
  LanguageConfig_PoolGroupTitle_7_CN = {
    Text = "Sylvan Omen"
  },
  LanguageConfig_PoolGroupTitle_8_CN = {
    Text = "Triune Verdant"
  },
  LanguageConfig_PoolGroupTitle_9_CN = {
    Text = "Sylvan Omen"
  },
  LanguageConfig_PotencyComingSoon_CN = {
    Text = "This Awakener's Over-Exaltation Ability is not yet available. Stay Tuned."
  },
  LanguageConfig_PotencyNumberOfLayers_CN = {Text = "Floor {s1}"},
  LanguageConfig_PotencyPopupTitle_CN = {
    Text = "Psyche Surge"
  },
  LanguageConfig_PotencyUnlockFormat_CN = {
    Text = "Unlocks at Psyche Surge {s1}"
  },
  LanguageConfig_Potency_LevelUp_Success_CN = {
    Text = "Enlightened"
  },
  LanguageConfig_PreOrderBeforePurchaseTips_CN = {
    Text = "Purchase to claim all rewards unlocked over time"
  },
  LanguageConfig_PreOrderNeedWaitTobeClaimed_CN = {
    Text = "Available in {s1}"
  },
  LanguageConfig_PreOrderNotPurchasedNeedWait_CN = {
    Text = "Purchase to unlock in {s1}"
  },
  LanguageConfig_PreOrderNotPurchasedTobeClaimed_CN = {
    Text = "Available on Purchase"
  },
  LanguageConfig_PreOrderPurchaseCountdownTips_CN = {
    Text = "Offer Expiring in: {s1}"
  },
  LanguageConfig_PreOrderPurchasedTips_CN = {
    Text = [[
Pre-Order Complete!
All Exclusive Rewards will be unlocked over time.]]
  },
  LanguageConfig_PreOrderTobeClaimed_CN = {Text = "Available"},
  LanguageConfig_PrerequisiteStagesRequired_CN = {
    Text = "Prerequisite stages must be completed."
  },
  LanguageConfig_PreviewClose_CN = {Text = "Close"},
  LanguageConfig_PrizeNum10_CN = {
    Text = "Tenth Prize"
  },
  LanguageConfig_PrizeNum1_CN = {
    Text = "First Prize"
  },
  LanguageConfig_PrizeNum2_CN = {
    Text = "Second Prize"
  },
  LanguageConfig_PrizeNum3_CN = {
    Text = "Third Prize"
  },
  LanguageConfig_PrizeNum4_CN = {
    Text = "Fourth Prize"
  },
  LanguageConfig_PrizeNum5_CN = {
    Text = "Fifth Prize"
  },
  LanguageConfig_PrizeNum6_CN = {
    Text = "Sixth Prize"
  },
  LanguageConfig_PrizeNum7_CN = {
    Text = "Seventh Prize"
  },
  LanguageConfig_PrizeNum8_CN = {
    Text = "Eighth Prize"
  },
  LanguageConfig_PrizeNum9_CN = {
    Text = "Ninth Prize"
  },
  LanguageConfig_PromoteMethod_CN = {
    Text = "How to Get Stronger"
  },
  LanguageConfig_PurpleRelicTypeName_CN = {
    Text = "<OrangeRelic:Special Relic>"
  },
  LanguageConfig_PvEReplayAddRoundsNum_CN = {
    Text = "Extra: Boss Turns"
  },
  LanguageConfig_PvEReplayCode_CN = {
    Text = "Investigation-{3} Battle Replay\nKeeper: {1}（{2}）\n\n{4}, {5}, {6}, {17}\n{7}, {8}, {9}, {18}\n{10}, {11}, {12}, {19}\n{13}, {14}, {15}, {20}\n{16}\n\n{0}"
  },
  LanguageConfig_PvEReplayDefeatTips_CN = {
    Text = "Investigation failed. Cannot share Replay"
  },
  LanguageConfig_PvEReplayRoundsNum_CN = {
    Text = "Boss Fight Turns"
  },
  LanguageConfig_PvEReplayTabNullDesc_CN = {
    Text = "No Investigation Records"
  },
  LanguageConfig_PvPChallengeBtnText_CN = {Text = "Challenge"},
  LanguageConfig_PvPExitReplay_CN = {
    Text = "Exit Recording"
  },
  LanguageConfig_PvPGiveUp_CN = {Text = "Surrender"},
  LanguageConfig_PvPMatchingText_CN = {
    Text = "Searching for a worthy opponent"
  },
  LanguageConfig_PvPMatchinging_CN = {
    Text = "Finding your best match from {s1} Keepers{s2}"
  },
  LanguageConfig_PvPMoreGameBeCancelTips_CN = {
    Text = "The opponent has canceled."
  },
  LanguageConfig_PvPMoreGameBeRefusedTips_CN = {
    Text = "The opponent has refused."
  },
  LanguageConfig_PvPMoreGameBtnActiveRefuseStateTips_CN = {
    Text = "You have already declined their request."
  },
  LanguageConfig_PvPMoreGameBtnOverWinStateTips_CN = {
    Text = "One of you has won twice. You cannot request another round."
  },
  LanguageConfig_PvPMoreGameBtnQuitStateTips_CN = {
    Text = "Your opponent has exited the match."
  },
  LanguageConfig_PvPMoreGameBtnRefuseStateTips_CN = {
    Text = "Your opponent has turned down your request."
  },
  LanguageConfig_PvPMoreGameTitle_CN = {
    Text = "Another Round"
  },
  LanguageConfig_PvPMoreGame_CN = {
    Text = "Another Round"
  },
  LanguageConfig_PvPPlayOrderFirst_CN = {Text = "First Move"},
  LanguageConfig_PvPPlayOrderSecond_CN = {Text = "Late Move"},
  LanguageConfig_PvPReplayCode_CN = {
    Text = "Traphase-{25} Battle Replay\n\n{3}（{26}）\n{12}, {7}, {6}, {5}, {4}\n{13}, {11}, {10}, {9}, {8}\n---------------VS----------------\n{14}（{27}）\n{23}, {18}, {17}, {16}, {15}\n{24}, {22}, {21}, {20}, {19}\n\n{0}"
  },
  LanguageConfig_PvPReplayCode_Copy_CN = {Text = "Copied"},
  LanguageConfig_PvPReplayCode_ErrorPaste_CN = {
    Text = "Input content invalid or expired"
  },
  LanguageConfig_PvPReplayModeDisp1_CN = {
    Text = "All Pick Mode"
  },
  LanguageConfig_PvPReplayModeDisp2_CN = {
    Text = "Draft Pick Mode"
  },
  LanguageConfig_PvPReplayModeDisp3_CN = {
    Text = "Password All Pick"
  },
  LanguageConfig_PvPReplayModeDisp4_CN = {
    Text = "Password Draft Pick"
  },
  LanguageConfig_PvPReplayModeDisp5_CN = {
    Text = "Friendly All Pick"
  },
  LanguageConfig_PvPReplayModeDisp6_CN = {
    Text = "Friendly Draft Pick"
  },
  LanguageConfig_PvPReplayTabNullDesc_CN = {Text = "No Records"},
  LanguageConfig_PvPReplay_CheckBot_CN = {
    Text = "Unable to View Simulated Opponent's Details"
  },
  LanguageConfig_PvPTeamBuildChallengeNotFullTips_CN = {
    Text = "You need to fill the lineup before matchmaking."
  },
  LanguageConfig_PvPTeamBuildPanelSaveBtnText_CN = {Text = "Deploy"},
  LanguageConfig_PvPTeamMultiBuildTitle_CN = {
    Text = "Edit Roster"
  },
  LanguageConfig_PvPTeamSingleBuildAwakerTitle_CN = {
    Text = "Select Awakener"
  },
  LanguageConfig_PvPTeamSingleBuildKeyTitle_CN = {
    Text = "Choose Posses"
  },
  LanguageConfig_PvPTeamSingleBuildWeaponTitle_CN = {
    Text = "Choose Wheels of Destiny"
  },
  LanguageConfig_PvPTrainGiveUp_CN = {Text = "Exit"},
  LanguageConfig_PvPWinCount_CN = {
    Text = "{s1} Victory"
  },
  LanguageConfig_PvpBattleRewardRankBonus_CN = {
    Text = "Points Bonus"
  },
  LanguageConfig_PvpCollectCommentBtnMine_CN = {
    Text = "My Comments"
  },
  LanguageConfig_PvpCollectCommentBtnPublish_CN = {Text = "Comment"},
  LanguageConfig_PvpCollectCommentEditLabel_CN = {
    Text = "{s1} characters max"
  },
  LanguageConfig_PvpCollectCommentEditTimeOutTips_CN = {
    Text = "Comments older than 30 days cannot be edited"
  },
  LanguageConfig_PvpCollectCommentLikeForbid_CN = {
    Text = "You cannot like your own comment"
  },
  LanguageConfig_PvpCollectCommentPublishTime_CN = {
    Text = "Posted {s1}"
  },
  LanguageConfig_PvpCollectCommentSortModePublishTime_CN = {Text = "Latest"},
  LanguageConfig_PvpCollectCommentSortModeRecommend_CN = {Text = "Rec."},
  LanguageConfig_PvpCollectCommentUpdateTime_CN = {
    Text = "Edited {s1}"
  },
  LanguageConfig_PvpCollectEditCommentViewTitle_CN = {
    Text = "Edit Comment"
  },
  LanguageConfig_PvpCommentTimeLessThan1Day_CN = {
    Text = "{s1} Hours Ago"
  },
  LanguageConfig_PvpCommentTimeLessThan1Hour_CN = {
    Text = "{s1} Minutes Ago"
  },
  LanguageConfig_PvpCommentTimeLessThan1Min_CN = {Text = "Just Now"},
  LanguageConfig_PvpCommentTimeLessThan1Month_CN = {
    Text = "{s1} Days Ago"
  },
  LanguageConfig_PvpCommentTimeLessThan1Year_CN = {
    Text = "{s1} Months Ago"
  },
  LanguageConfig_PvpCommentTimeMoreThan1Year_CN = {
    Text = "{s1} Years Ago"
  },
  LanguageConfig_PvpDraftAdjustPosReady_CN = {Text = "Ready"},
  LanguageConfig_PvpDraftClickConfirmWhenNotSelect_CN = {
    Text = "Please select Awakener/WoD/Posse first"
  },
  LanguageConfig_PvpDraftParamEntryLockTips_CN = {
    Text = "Unlocks after reaching {s1} Points"
  },
  LanguageConfig_PvpFriendBattle_CN = {
    Text = "Friendly Match"
  },
  LanguageConfig_PvpHistoryLevelViewTitle_Draft_CN = {
    Text = "Draft Pick Rewards"
  },
  LanguageConfig_PvpHistoryLevelViewTitle_Draft_ExpProgress_CN = {
    Text = "Draft Pick EXP {s1}"
  },
  LanguageConfig_PvpHistoryLevelViewTitle_PreBuild_CN = {
    Text = "All Pick Rewards"
  },
  LanguageConfig_PvpHistoryLevelViewTitle_PreBuild_ExpProgress_CN = {
    Text = "All Pick EXP {s1}"
  },
  LanguageConfig_PvpMatchBattle_CN = {
    Text = "\"Match Battle\""
  },
  LanguageConfig_PvpMatchCanceling_CN = {
    Text = "Cancelling..."
  },
  LanguageConfig_PvpMatchEmptyPvpTypeTips_CN = {
    Text = "Please select at least one first"
  },
  LanguageConfig_PvpOnlyKeeperSkillClickTips_CN = {
    Text = "This Posse is exclusive for \"Traphase\" and cannot be used in investigations for now"
  },
  LanguageConfig_PvpRecoverHideBtnText_CN = {Text = "Restore"},
  LanguageConfig_PvpRuleTipsCreationTitle_CN = {
    Text = "[Draft Mode Relic]"
  },
  LanguageConfig_PvpSpectateExitBtn_CN = {
    Text = "Exit Spectating"
  },
  LanguageConfig_PvpSpectateWaitTip_CN = {
    Text = "Entering spectator mode..."
  },
  LanguageConfig_PvpSpectateWaitTitle_CN = {Text = "Spectate"},
  LanguageConfig_PvpSpectateWatchingTip_CN = {Text = "Spectating"},
  LanguageConfig_PvpTaskViewTitle_CN = {
    Text = "Game Records"
  },
  LanguageConfig_PvpVoiceName_AwakerDied_CN = {Text = "Death"},
  LanguageConfig_PvpVoiceName_CountingStart_CN = {Text = "Urging"},
  LanguageConfig_PvpVoiceName_OperationImpossible_CN = {Text = "Blunder"},
  LanguageConfig_PvpVoiceName_OperationStop_CN = {Text = "Thinking"},
  LanguageConfig_PvpVoiceName_PlayerEnter_CN = {Text = "Opening"},
  LanguageConfig_PvpVoiceName_ReletedAwakerInEnemies_CN = {
    Text = "Chat: About {s1}"
  },
  LanguageConfig_PvpVoiceName_SkillReady_CN = {Text = "Fatal Blow"},
  LanguageConfig_QuantityHeld_CN = {
    Text = "In Possession: {s1}"
  },
  LanguageConfig_QuestionnaireEmailSender_CN = {
    Text = "Mythag Administration Office"
  },
  LanguageConfig_RPGJJC_Desc_CN = {
    Text = "You can consume \"Exercise Certificates\" to challenge the defensive teams set up by other Keepers. If the challenge is successful, your ranking will improve. You also need to carefully arrange your defensive team; otherwise, you may be successfully challenged by other Keepers, causing your rank to drop. The higher the rank, the more \"Exercise Badges\" are obtained per hour. \"Exercise Certificates\" will be automatically acquired over time. \"Exercise Badges\" can be exchanged for Rose Scrips, Gnosis Elixirs, and other items in the Exchange Shop."
  },
  LanguageConfig_RPGTeam_School_All_CN = {Text = "Overview"},
  LanguageConfig_RPGTeam_School_Have_No_Actor_CN = {
    Text = "No Awakener obtained in the current Realm"
  },
  LanguageConfig_RailHistoryLevelViewTitle_ExpProgress_CN = {
    Text = "VIP Points {s1}"
  },
  LanguageConfig_RailWayActivityRewardTitle_CN = {
    Text = "Track Traces"
  },
  LanguageConfig_RailWayCurProgress_CN = {
    Text = "Current Pts {s1}"
  },
  LanguageConfig_RailWayHistoryLevelViewTitle_CN = {
    Text = "Train Upgrades"
  },
  LanguageConfig_RailWayLevelAdjustmentTipsContent_CN = {
    Text = [[
In the "Hectic Skybound Rail," there is a Level Compensation mechanism, with the following rules: 
Awakeners in the investigation team with a level below 60 will be compensated to level 60 for this challenge. 
Awakeners in the investigation team with a skill level below 5 will be compensated to level 5 for this challenge. 
Awakeners in the investigation team with "Madness Omen" below level 6 will be compensated to level 6 for this challenge. 
Awakeners in the investigation team with "Soulforge Aptitude" below level 5 will be compensated to level 5 for this challenge. 
If the Keeper's level is below 60, they will be compensated to level 60 for this challenge.]]
  },
  LanguageConfig_RailWayLevelAdjustmentTipsTitle_CN = {
    Text = "Level Compensation"
  },
  LanguageConfig_RailWayLevelAdjustmentTips_CN = {
    Text = "Level Compensation"
  },
  LanguageConfig_RailWayMaxProgress_CN = {
    Text = "Highest Pts"
  },
  LanguageConfig_RailWayOutBreakRecordTips_CN = {
    Text = "New Record!"
  },
  LanguageConfig_RailWayOutMaxExp_CN = {
    Text = "{s1} VIP Points"
  },
  LanguageConfig_RailWayResonanceRuleContent_CN = {
    Text = [[
1. There are richer Resonance enhancements in "Hectic Skybound Rail" to provide powerful assistance to Keepers during challenges.
2. Resonance Upgrade Materials can be obtained in "Wayfare Frames," and consuming these materials can activate Resonance effects.
3. Each phase will have Investigation Resonance events, and upon entering these events, you will gain powerful Resonance effects corresponding to that chapter, which will last until the end of the entire investigation.
4. The Resonance effect obtained in "Little N's Help" will last from the start of the investigation until its conclusion.]]
  },
  LanguageConfig_RailWayRulesContentV2_CN = {
    Text = "<Title:Overview>\n1. \"Hectic Skybound Rail\" is a continuous challenge mode using \"Astral Reign\" rules. Keepers will continuously challenge multiple final bosses from past Investigations across a variety of random encounters!\n2. The maximum Relic holding limit can be raised up to 36 in this mode.\n3. During the challenge, you can simultaneously possess and enhance 3 powerful \"Resonance\" effects from Investigations.\n4. Each Emergency Gnosis used reduces the VIP Points earned in this challenge by 20%.\n5. Exiting mid-challenge is supported with progress retained, but the lineup's State will not be updated to reflect external growth changes. Progress is retained for at most 7 days after the last challenge; if no challenge is continued during the retention period, the challenge is considered abandoned and progress will no longer be retained.\n\n<Title:Level Compensation>\nParticipating in \"Journey's Start\" grants level compensation. The specific rules are as follows:\n  ·Awakeners in the investigation lineup below level 60 will be compensated to level 60 for this challenge.\n  ·Awakeners in the investigation lineup with skill levels below level 5 will be compensated to level 5 for this challenge.\n  ·Awakeners in the investigation lineup with \"Madness Omen\" below level 6 will be compensated to level 6 for this challenge.\n  ·Awakeners in the investigation lineup with \"Soulforge Aptitude\" below level 5 will be compensated to level 5 for this challenge.\n  ·If the Keeper's level is below 60, it will be compensated to level 60 for this challenge.\n\n<Title:Stage Phases>\n1. A single challenge is divided into three phases in total. The theme enemies and Resonance effects for each phase are randomly generated within the corresponding range:\n  ·Phase 1: Corresponds to Chapters 1–4 of \"Faded Legacy\".\n  ·Phase 2: Corresponds to Chapters 5–8 of \"Faded Legacy\".\n  ·Phase 3: Corresponds to Chapters 1–4 of \"Astral Reign\".\n ·On Madness Difficulty, after completing the Phase 3 challenge, an additional Phase 4 final boss challenge against \"Tawil\" will begin.\n2. After defeating a phase boss, you can choose one from 3 random \"Chrono Pendulums\".\n\n<Title:Difficulty & Starting Relics>\nThis challenge features three difficulty levels. Each difficulty has different stage rewards and starting Relics. Keepers can review the detailed information before selecting a challenge difficulty.\n\n<Title:Stage Rewards>\n1. VIP Points can be earned by defeating Elites and Bosses across all difficulties. VIP Points are used to raise the \"Train Upgrades\" level to obtain rewards.\n  ·Phase 1: Defeat Elite/Boss to earn VIP Points ×25/75\n  ·Phase 2: Defeat Elite/Boss to earn VIP Points ×50/150\n  ·Phase 3: Defeat Elite/Boss to earn VIP Points ×75/225\n2. The higher the challenge difficulty, the more VIP Points you will earn.\n  ·[Hard Difficulty]: VIP Points earned from completing all three phases increased by 150%\n\n  ·[Madness Difficulty]: VIP Points earned from completing all three phases increased by 400%\n ·After defeating the final boss \"Tawil\", you can earn an additional 1500 VIP Points.\n\n<Title:Season Updates>\n1. The \"VIP List\" records Keepers who perform exceptionally in challenges. Keepers who challenge at least once per season and successfully earn VIP Points will be added to the \"VIP List\".\n2. The seasonal ranking of the \"VIP List\" is based on the most VIP Points earned in a single challenge and the fewest rounds used. Challenges can be repeated to improve rankings.\n3. After the season ends, the ranking rewards for the season's \"VIP List\" will be distributed via mail.\n4. Each season has Seasonal Missions. Completing Seasonal Missions grants abundant rewards. Seasonal Missions reset with each season update.\n5. During a season transition, stages still in progress can directly complete the latest Seasonal Missions upon finishing the challenge, but cannot enter the \"VIP List\"."
  },
  LanguageConfig_RailWayRulesContent_CN = {
    Text = "<Title:Gameplay Overview>\n1. \"Hectic Skybound Rail\" is a continuous challenge mode using \"Astral Reign\" rules. Keepers will face a series of final bosses from various investigation actions in unpredictable random encounters!\n2. The maximum Relic capacity can be increased up to 36.\n3. You can simultaneously possess and enhance powerful \"Resonance\" effects from 3 different investigation actions.\n4. Each use of Emergency Gnosis reduces the VIP Points obtained in this challenge by 20%.\n5. Mid-progress exit is supported and progress is retained, but the team status will not sync with external development. Progress is kept for up to 7 days after the last challenge; if not continued, progress will be forfeited.\n\n<Title:Level Compensation>\nParticipating in \"Train Departure\" provides level compensation as follows:\nIn the investigation team, Awakeners below Lv. 60 will be boosted to Lv. 60.\nIn the investigation team, Awakeners with Skill Levels below 5 will be boosted to Lv. 5.\nIn the investigation team, Awakeners with \"Frenzy Omen\" below Lv. 6 will be boosted to Lv. 6.\nIn the investigation team, Awakeners with \"Plasticity Adaptation\" below Lv. 5 will be boosted to Lv. 5.\nIf the Keeper's level is below 60, it will be boosted to 60 for this challenge.\n\n<Title:Phases>\n1. A single challenge is divided into three phases, with themed enemies and Resonance effects randomized within a specific range:\nPhase 1: Corresponds to Chapters 1–4 of \"Faded Legacy.\"\nPhase 2: Corresponds to Chapters 5–8 of \"Faded Legacy.\"\nPhase 3: Corresponds to Chapters 1–4 of \"Astral Reign.\"\n2. After defeating a Phase Boss, you can choose 1 of 3 random \"Chrono Pendulums.\"\n<Title:Difficulty and Initial Relics>\nThere are three difficulties, each with different stage rewards and initial Relics. Keepers can check details before selecting.\n\n<Title:Stage Rewards>\n1. Defeat Elites and Bosses to earn \"VIP Points,\" used to increase \"Lounge Specification\" levels for rewards.\nPhase 1: Elite/Boss victory grants 25/75 VIP Points.\nPhase 2: Elite/Boss victory grants 50/150 VIP Points.\nPhase 3: Elite/Boss victory grants 75/225 VIP Points.\n2. Higher difficulties provide more VIP Points.\n[Hard]: VIP Points earned +150% upon clearing all three phases.\n[Madness]: VIP Points earned +400% upon clearing all three phases.\n\n<Title:VIP Directory>\n1. The \"VIP List\" records Keepers with outstanding performance. Keepers who challenge once during the seacon and successfully earn VIP Points will enter the \"VIP List.\"\n2. Ranking is based on the highest VIP Points obtained in a single challenge and the lowest number of rounds used. You may challenge repeatedly to improve your rank.\n3. After the season ends, ranking rewards for this season's \"VIP List\" will be settled via mail.\n4. Each season features Season Missions that grant generous rewards upon completion. Season Missions reset with each season update.\n5. When seasons switch, stages still in combat can directly complete the latest Season Missions after the challenge ends, but cannot enter the latest \"VIP List.\""
  },
  LanguageConfig_RailWayRulesTitle_CN = {
    Text = "Hectic Skybound Rail"
  },
  LanguageConfig_RailWaySaveAndExit_CN = {
    Text = "Save and Exit"
  },
  LanguageConfig_RailWaySettlementDetails1_CN = {
    Text = "Base Reward"
  },
  LanguageConfig_RailWaySettlementDetails2_CN = {
    Text = "Using Emergency Gnosis to decrease"
  },
  LanguageConfig_RailWayStageCrazyMileExpGetDescV2_CN = {
    Text = "Up to {s1} VIP Points can be earned in this Investigation.\n{s3} Emergency Gnosis have been used; {s2} VIP Points have been earned so far.\n  ·Phase 1: Defeat Elite/Boss to earn VIP Points ×25/75\n  ·Phase 2: Defeat Elite/Boss to earn VIP Points ×50/150\n  ·Phase 3: Defeat Elite/Boss to earn VIP Points ×75/225\n  ·VIP Points earned on Hard/Madness Difficulty are increased by 150%/400%.\n  ·Defeating the Phase 4 Boss on Madness Difficulty grants an additional VIP Points × 1500.\n  ·Each Emergency Gnosis used reduces VIP Points by 20%."
  },
  LanguageConfig_RailWayStageCrazyMileExpGetDesc_CN = {
    Text = [[
Max VIP Points available for this investigation: {s1}. 
Emergency Gnosis used: {s3}. Currently earned: {s2} VIP Points.
Phase 1: Elite/Boss victory grants 25/75 VIP Points.
Phase 2: Elite/Boss victory grants 50/150 VIP Points.
Phase 3: Elite/Boss victory grants 75/225 VIP Points.
Hard/Madness difficulty increases VIP Points earned by 150%/400%.
Each use of Emergency Gnosis reduces VIP Points by 20%.]]
  },
  LanguageConfig_RailWayStageCrazyNowDescV2_CN = {
    Text = [[
Madness Difficulty has 4 phases. The first 3 phases each contain 6 battles. The 4th phase directly challenges the final Boss.
Currently at Phase {s1} - Battle {s2}.]]
  },
  LanguageConfig_RailWayStageCrazyNowDesc_CN = {
    Text = [[
Each challenge includes 3 Phases, with 6 Battles in each phase.
You are currently at Phase {s1} - Battle {s2}.]]
  },
  LanguageConfig_RailWayStageDifficultyBuffContent1_CN = {
    Text = "<Title:Phase Rewards>\nFirst Phase: Defeat Elite/Boss to earn \"VIP Points\" ×25/75 \nSecond Phase: Defeat Elite/Boss to earn \"VIP Points\" ×50/150 \nThird Phase: Defeat Elite/Boss to earn \"VIP Points\" ×75/225\n<Title:Starting Relics>\nGain \"Little N's Pristine Camera\" at start.\n<OrangeQuality:Golden Harmony>: \"Arithmetica Harmony\" now only increases Arithmetica Cost by 1. Each 1% DMG Amplification increases Occult Research Depth by 1%.\n<RedQuality:Transit Fatigue>: HP Recovery effects -50% in battle."
  },
  LanguageConfig_RailWayStageDifficultyBuffContent2_CN = {
    Text = [[
<Title:Special Rules>
The higher the difficulty, the more VIP Points you will earn. If you finished all three Phases, VIP Points +150%.
<Title:Starting Relics>
Gain "Little N's Worn Camera" at start.
<OrangeQuality:Golden Harmony>: "Arithmetica Harmony" now only increases Arithmetica Cost by 1. Each 1% DMG Amplification increases Occult Research Depth by 1%.
<OrangeQuality:Dimensional Gift>: Gain 1 random Dimensional Relic at start. Hand Limit +1.
<RedQuality:Transit Fatigue>: HP Recovery -50% in battle.
<RedQuality:Motion Vertigo>: Start battle with -50% Aliemus/Keyflare.]]
  },
  LanguageConfig_RailWayStageDifficultyBuffContent3V2_CN = {
    Text = "<Title:Special Challenge>\nUnder Madness Difficulty, after completing Phase 3, an additional Phase 4 final Boss \"Tawil\" challenge will be unlocked.\n<Title:Stage Rewards>\nThe higher the challenge difficulty, the more \"VIP Points\" you will earn. \"VIP Points\" earned from completing three phases increased by 400%.\nAfter defeating the final Boss \"Tawil\", you can additionally earn \"VIP Points\" × 1500.\n<Title:Initial Relics>\nAt the start of the Investigation, obtain the Relic \"Little \"N\"'s Chaotic Camera\"\n·<OrangeQuality:Golden Harmony>: The maximum Arithmetica increase effect from \"Arithmetica Harmony\" is 1 point. For every 1% DMG Amplification owned, the Occult Research effect increases by 1%.\n·<OrangeQuality:Dimensional Gift>: At the start of exploration, randomly obtain 1 Dimensional Image Relic, and the Maximum Hand Size increases by 2.\n·<OrangeQuality:Blessed Ritual>: The Boss rewards for Phase 1 and Phase 2 are changed to a choice of 1 from 3 random Blessed Relics.\n·<RedQuality:Transit Fatigue>: All HP HP Recovery effects in battle are reduced by 50%.\n·<RedQuality:Motion Vertigo>: At battle start, all Awakeners' current Aliemus and Keyflare are reduced by 50%.\n·<RedQuality:Evernight Rail>: At the start of exploration, all Awakeners' Base Aliemus and maximum Keyflare are increased by 50%."
  },
  LanguageConfig_RailWayStageDifficultyBuffContent3_CN = {
    Text = "<Title:Stage Rewards>\nThe higher the challenge difficulty, the more \"VIP Points\" you will earn. Completing all three stages increases \"VIP Points\" gained by 400%\n<Title:Starting Relic>\nAt the start of the investigation, obtain the Relic \"Little N's Chaotic Camera\"\n·<OrangeQuality:Golden Harmony>: The Arithmetica boost effect from \"Arithmetica Harmony\" is capped at 1, and every 1% of DMG Amplification increases the Occult Research effect by 1%.\n·<OrangeQuality:Dimensional Gift>: At the start of exploration, randomly obtain 1 Dimensional Image Relic, and Hand Limit increases by 2.\n·<OrangeQuality:Blessed Ritual>: The rewards for defeating the Stage 1 and Stage 2 Bosses are changed to a choice of 1 from 3 random Blessed Relics.\n·<RedQuality:Transit Fatigue>: All HP HP Recovery effects are reduced by 50% during combat.\n·<RedQuality:Motion Vertigo>: At the start of combat, all Awakeners' current Aliemus and Keyflare are reduced by 50%.\n·<RedQuality:Evernight Rail>: At the start of exploration, all Awakeners' Base Aliemus and Keyflare Limit are increased by 50%"
  },
  LanguageConfig_RailWayStageInformationTitle_CN = {
    Text = "Stage Rules"
  },
  LanguageConfig_RailWayStageMileExpGetDesc_CN = {
    Text = [[
Max VIP Points available for this investigation: {s1}. 
Emergency Gnosis used: {s3}. Currently earned: {s2} VIP Points.
Phase 1: Elite/Boss victory grants 25/75 VIP Points.
Phase 2: Elite/Boss victory grants 50/150 VIP Points.
Phase 3: Elite/Boss victory grants 75/225 VIP Points.
Hard/Madness difficulty increases VIP Points earned by 150%/400%.
Each use of Emergency Gnosis reduces VIP Points by 20%.]]
  },
  LanguageConfig_RailWayStageMileExpGetTitle_CN = {Text = "VIP Points"},
  LanguageConfig_RailWayStageNowDesc_CN = {
    Text = [[
Each challenge includes 3 Phases, with 6 Battles in each phase.
You are currently at Phase {s1} - Battle {s2}.]]
  },
  LanguageConfig_RailWayStageNowTitle_CN = {
    Text = "Investigation Progress"
  },
  LanguageConfig_RailWayTaskViewTitle_CN = {
    Text = "Wayfare Frames"
  },
  LanguageConfig_RandomChestTipConfirmBtnTxt_CN = {
    Text = "Randomly Obtain"
  },
  LanguageConfig_RandomSelectAward_CN = {
    Text = "Randomly Obtain"
  },
  LanguageConfig_RankDataFirstLoadTip_CN = {
    Text = "Requesting Data"
  },
  LanguageConfig_RankDataNull_CN = {Text = "No Records"},
  LanguageConfig_RankListAchievementCount_CN = {
    Text = "Achivements"
  },
  LanguageConfig_RankListAssistanceCount_CN = {Text = "Supports"},
  LanguageConfig_RankListCollectionNum_CN = {
    Text = "Collections"
  },
  LanguageConfig_RankListFollowerNum_CN = {Text = "Followers"},
  LanguageConfig_RankListGetlikeCount_CN = {
    Text = "Likes Received"
  },
  LanguageConfig_RankListHomologyRate_CN = {
    Text = "Total Affinity"
  },
  LanguageConfig_RankListLikeCount_CN = {Text = "Likes"},
  LanguageConfig_RankListLoginDays_CN = {Text = "Login Days"},
  LanguageConfig_RankListPlayerLevel_CN = {
    Text = "Keeper Level/EXP"
  },
  LanguageConfig_RateStrColored_CN = {
    Text = "Multiplier <color=#5EF2FF>×{s1}</color>"
  },
  LanguageConfig_RateStr_CN = {
    Text = "Multiplier ×{s1}"
  },
  LanguageConfig_RatingTipsDesc_CN = {
    Text = "Dear Keeper, we invite you to visit the app store and provide your valuable feedback and suggestions!"
  },
  LanguageConfig_RatingTipsTitle_CN = {
    Text = "Leave a Rating?"
  },
  LanguageConfig_ReConnect_1_CN = {
    Text = "Attempting to resync..."
  },
  LanguageConfig_ReConnect_6_CN = {
    Text = "Synchronizing..."
  },
  LanguageConfig_ReConnect_7_CN = {
    Text = "Desynchronized"
  },
  LanguageConfig_ReRoundNoReward_CN = {
    Text = "No quests available right now. Go participate in \"Traphase\"!"
  },
  LanguageConfig_ReRoundRewardTitle_CN = {
    Text = "Round Special"
  },
  LanguageConfig_ReRoundScoreStr_CN = {
    Text = "Current Magic Acorns: {s1}"
  },
  LanguageConfig_ReachLimitForCompose_CN = {
    Text = "Item maxed out. Cannot synthesize more."
  },
  LanguageConfig_ReadAllStr_CN = {
    Text = "Mark as Read"
  },
  LanguageConfig_RecClass_Description_Detail_CN = {
    Text = "If the team's activated Realms matches any recommended Realm, all Awakeners' CON, ATK, and DEF will be increased by a fixed percentage."
  },
  LanguageConfig_RecClass_Description_Title_CN = {
    Text = "Recommended Realm"
  },
  LanguageConfig_RecClass_tips_CN = {
    Text = "Team Attributes {s1}"
  },
  LanguageConfig_RecastButtonText_CN = {Text = "Reprint"},
  LanguageConfig_RecastConsumeTrinketTips_1_CN = {
    Text = "Reprinting will yield {s1} Covenant <plural value=\"{s1}\" singular=\"Coffer\" plural=\"Coffers\">."
  },
  LanguageConfig_RecastConsumeTrinketTips_2_CN = {
    Text = "Consume the selected Covenants to craft <color=#fea338>{s1} new <plural value=\"{s1}\" singular=\"Covenant\" plural=\"Covenants\">. (Next new Covenant: <color=#fea338>{s2}/{s3})"
  },
  LanguageConfig_RecastConsumeTrinketTips_CN = {
    Text = "Reprint any 3 SSR Covenants into a new Covenant."
  },
  LanguageConfig_RecastTimes_CN = {
    Text = "Reprint Count"
  },
  LanguageConfig_RecastTitle_CN = {
    Text = "Covenant Reprint"
  },
  LanguageConfig_RecommendAccountLevel_CN = {
    Text = "Rec. Lv: {s1}"
  },
  LanguageConfig_RecordShortcut_CN = {
    Text = "Press the key to be binded"
  },
  LanguageConfig_RecordsSortTypeTime_CN = {Text = "Clear Date"},
  LanguageConfig_RedEnchantConfigTypeName_CN = {
    Text = "<RedRelic:Cursed Orison>"
  },
  LanguageConfig_RedRelicTypeName_CN = {
    Text = "<RedRelic:Cursed Relic>"
  },
  LanguageConfig_RedemptionCodePanelTitle_CN = {
    Text = "Claim Rewards"
  },
  LanguageConfig_RedemptionTips_10026_CN = {
    Text = "You have already claimed a reward of the same type from this code."
  },
  LanguageConfig_RedemptionTips_10028_CN = {
    Text = "You have already claimed a conflicting reward from this code."
  },
  LanguageConfig_RedemptionTips_10029_CN = {
    Text = "This redemption code's rewards have expired."
  },
  LanguageConfig_RedemptionTips_10602_CN = {
    Text = "The redemption code is inactive, or you do not meet the eligibility requirements."
  },
  LanguageConfig_RedemptionTips_10603_CN = {
    Text = "The current redemption code has no configured rewards."
  },
  LanguageConfig_RedemptionTips_10604_CN = {
    Text = "You have reached the usage limit for this type of redemption code."
  },
  LanguageConfig_RedemptionTips_10607_CN = {
    Text = "System busy. Please try again later."
  },
  LanguageConfig_RedemptionTips_10608_CN = {
    Text = "The character ID or name you entered is incorrect. Please try again."
  },
  LanguageConfig_RedemptionTips_10610_CN = {
    Text = "Conflicting code already redeemed."
  },
  LanguageConfig_RedemptionTips_10611_CN = {
    Text = "This redemption code has reached its claim limit."
  },
  LanguageConfig_RedemptionTips_10612_CN = {
    Text = "You have already redeemed this code."
  },
  LanguageConfig_RedemptionTips_15000_CN = {
    Text = "You do not meet the requirements to claim this reward."
  },
  LanguageConfig_RedemptionTips_200_CN = {
    Text = "Redemption successful! Please check your mailbox shortly."
  },
  LanguageConfig_RedemptionTips_419_CN = {
    Text = "The redemption code does not exist."
  },
  LanguageConfig_RedemptionTips_429_CN = {
    Text = "Action too frequent. Please try again later."
  },
  LanguageConfig_RedemptionTips_430_CN = {
    Text = "Redemption code rewards are unavailable."
  },
  LanguageConfig_RedemptionTips_Empty_CN = {
    Text = "No redemption code entered. Please enter a code."
  },
  LanguageConfig_RedemptionTips_other_CN = {
    Text = "This redemption code has reached its claim limit or does not exist."
  },
  LanguageConfig_ReducedDeathResistance_CN = {
    Text = "Death Resistance reduced!"
  },
  LanguageConfig_RefineReturn_CN = {
    Text = "Ascension Overflow Refund"
  },
  LanguageConfig_Refine_CN = {Text = "Ascension"},
  LanguageConfig_Refresh_CN = {Text = "Refresh"},
  LanguageConfig_RefusedText_CN = {Text = "Rejected"},
  LanguageConfig_RelicAwardButton_CN = {Text = "Confirm"},
  LanguageConfig_RelicAwardTitle_CN = {
    Text = "Select a Relic"
  },
  LanguageConfig_RelicAwardUncheck_CN = {
    Text = "Select a Relic"
  },
  LanguageConfig_RelicDeleteCardDesc_CN = {
    Text = "Choose {s1} <plural value=\"{s1}\" singular=\"card\" plural=\"cards\"> to delete"
  },
  LanguageConfig_RelicGroup_100_CN = {Text = "Caro"},
  LanguageConfig_RelicGroup_101_CN = {Text = "Ultra"},
  LanguageConfig_RelicGroup_10_CN = {Text = "Trick"},
  LanguageConfig_RelicGroup_11_CN = {Text = "Curse"},
  LanguageConfig_RelicGroup_12_CN = {Text = "Blessing"},
  LanguageConfig_RelicGroup_13_CN = {Text = "Twins"},
  LanguageConfig_RelicGroup_14_CN = {
    Text = "Proliferation"
  },
  LanguageConfig_RelicGroup_15_CN = {Text = "Legendary"},
  LanguageConfig_RelicGroup_16_CN = {Text = "Immediate"},
  LanguageConfig_RelicGroup_1_CN = {Text = "Origin"},
  LanguageConfig_RelicGroup_201_CN = {Text = "Origin"},
  LanguageConfig_RelicGroup_202_CN = {Text = "Dominion"},
  LanguageConfig_RelicGroup_203_CN = {Text = "Potential"},
  LanguageConfig_RelicGroup_204_CN = {Text = "Dominion"},
  LanguageConfig_RelicGroup_205_CN = {Text = "Execution"},
  LanguageConfig_RelicGroup_206_CN = {Text = "Corrosion"},
  LanguageConfig_RelicGroup_207_CN = {Text = "Insight"},
  LanguageConfig_RelicGroup_208_CN = {Text = "Apoptosis"},
  LanguageConfig_RelicGroup_209_CN = {
    Text = "Blood Sacrifice"
  },
  LanguageConfig_RelicGroup_210_CN = {Text = "Argent"},
  LanguageConfig_RelicGroup_251_CN = {Text = "Ultra"},
  LanguageConfig_RelicGroup_252_CN = {Text = "Caro"},
  LanguageConfig_RelicGroup_253_CN = {Text = "Aequor"},
  LanguageConfig_RelicGroup_290_CN = {
    Text = "Dimensional Image - Chaos"
  },
  LanguageConfig_RelicGroup_291_CN = {
    Text = "Dimensional Image - Aequor"
  },
  LanguageConfig_RelicGroup_292_CN = {
    Text = "Dimensional Image - Caro"
  },
  LanguageConfig_RelicGroup_293_CN = {
    Text = "Dimensional Image - Ultra"
  },
  LanguageConfig_RelicGroup_2_CN = {Text = "Sprout"},
  LanguageConfig_RelicGroup_3_CN = {Text = "Rhythm"},
  LanguageConfig_RelicGroup_4_CN = {Text = "Insatiable"},
  LanguageConfig_RelicGroup_5_CN = {
    Text = "Pus and Blood"
  },
  LanguageConfig_RelicGroup_6_CN = {Text = "Fantasia"},
  LanguageConfig_RelicGroup_7_CN = {
    Text = "Eerie Beauty"
  },
  LanguageConfig_RelicGroup_8_CN = {Text = "Aptitude"},
  LanguageConfig_RelicGroup_997_CN = {Text = "Blessed"},
  LanguageConfig_RelicGroup_998_CN = {Text = "Sinful"},
  LanguageConfig_RelicGroup_999_CN = {
    Text = "Relic Group Test 999"
  },
  LanguageConfig_RelicGroup_99_CN = {Text = "Aequor"},
  LanguageConfig_RelicGroup_9_CN = {Text = "Advance"},
  LanguageConfig_RelicLvUnlock_CN = {
    Text = "Unlock Relic"
  },
  LanguageConfig_RelicSelectedEnoughHint_CN = {
    Text = "Cannot select more Relics"
  },
  LanguageConfig_RelicSelectedNotEnoughHint_CN = {
    Text = "Please select {s1} Relics"
  },
  LanguageConfig_RelicStoreTitle_CN = {
    Text = "Relic D-Mark"
  },
  LanguageConfig_RelicStrengthShopTitle_CN = {
    Text = "Select {s1} Relics for strengthening"
  },
  LanguageConfig_Relic_Select_CN = {
    Text = "Choose {s1} Relics"
  },
  LanguageConfig_RemainValidTime_CN = {
    Text = "Remaining Valid Time:"
  },
  LanguageConfig_RemoveBuff_CN = {Text = "Dispel"},
  LanguageConfig_RemoveCardHint_CN = {
    Text = "Deleted cards will be permanently removed from this investigation. Please choose carefully."
  },
  LanguageConfig_RemoveDeBuff_CN = {Text = "Purify"},
  LanguageConfig_RenderChangeCDTips_CN = {
    Text = "Gender Switch function will be available again in {s1}"
  },
  LanguageConfig_RepairTipsContent_CN = {
    Text = [[
This will delete all downloaded game resources and re-download them after confirmation.
This function is recommended only when the game encounters issues such as crashes or failure to launch properly.
Confirm resource deletion?]]
  },
  LanguageConfig_RepairTipsTitle_CN = {
    Text = "Resource Repair"
  },
  LanguageConfig_Repeat_Get_Copy_Reward_CN = {
    Text = "Rose Scrip Efficiency Reward Obtained"
  },
  LanguageConfig_RepelBuff_CN = {Text = "Forceback"},
  LanguageConfig_RepetitiveAwakerConvert_CN = {
    Text = "Duplicate Converted"
  },
  LanguageConfig_ReplayLoadingTips_CN = {
    Text = "Connecting replay..."
  },
  LanguageConfig_ReplayLoadingTitle_CN = {Text = "Battle Log"},
  LanguageConfig_ReplayTabRule_CN = {
    Text = [[
<Title:"Investigation Mode">
 After completing investigations in Investigation actions, the lightless realm, and limited gameplay events, corresponding investigation records can be viewed here.
 Failed challenges in investigation mode will not be recorded.
 Currently, only the replay of the last battle in the level is supported.

<Title:"Replay">
 You can enter battle records in the input box below to view corresponding battle replays.
 Battle records can be copied and shared with others from the investigation mode "Investigation Data" and traphase "Battle Settlement" interfaces.
 "Investigation Actions" and "Traphase" can each save up to 100 records, and records are retained for a maximum of 30 days.]]
  },
  LanguageConfig_ReplayTabTitle_CN = {Text = "Battle Log"},
  LanguageConfig_ReplenishEnergy_Comfirm1_CN = {Text = "Confirm"},
  LanguageConfig_ReplenishEnergy_Comfirm2_CN = {Text = "Redeem"},
  LanguageConfig_ReplenishEnergy_ExchangeDesc1_CN = {
    Text = "After use, gain <Blue:{s1}> Menophin"
  },
  LanguageConfig_ReplenishEnergy_ExchangeDesc2_CN = {
    Text = "Consume <Blue:{s1}> Silver, gain <Blue:{s2}> Menophin."
  },
  LanguageConfig_ReplenishEnergy_ExchangeSubDesc2_CN = {
    Text = "Remaining attempts today: <Blue:{s3}>"
  },
  LanguageConfig_ReplenishEnergy_PayCountLimit_CN = {
    Text = "You have reached the daily purchase limit"
  },
  LanguageConfig_ReplenishEnergy_PayViewCountTip_CN = {
    Text = "Exchange Count"
  },
  LanguageConfig_ReplenishEnergy_PayViewTitle_CN = {
    Text = "Quick Exchange"
  },
  LanguageConfig_ReplenishEnergy_Supplement_CN = {
    Text = "Supplement Method"
  },
  LanguageConfig_ReplenishEnergy_Title_CN = {
    Text = "Replenish Menophin"
  },
  LanguageConfig_ReportTimeLimited_CN = {
    Text = "You've reached the daily report limit."
  },
  LanguageConfig_ResearchComplete_CN = {
    Text = "Case Closed"
  },
  LanguageConfig_ResetTaskTimeCountdown_CN = {
    Text = "Resets in {s1}h {s2}m"
  },
  LanguageConfig_ResonanceActiveDefault_CN = {
    Text = "Enabled by Default"
  },
  LanguageConfig_ResonanceActiveExtraItem_CN = {
    Text = "(Can Be Activated Using {s1})"
  },
  LanguageConfig_ResonanceActiveNoneEffectsText_CN = {
    Text = "No Resonance Activated"
  },
  LanguageConfig_ResonanceActiveText_CN = {Text = "Activate"},
  LanguageConfig_ResonanceArriveMaxLevelText_CN = {Text = "Level Max"},
  LanguageConfig_ResonanceParticleTypeName_CN = {
    Text = "Resonance Particle"
  },
  LanguageConfig_ResonanceRelateToEvent_CN = {
    Text = "Affected by the [Resonance] effect"
  },
  LanguageConfig_ResonanceResetCostConfirm_CN = {
    Text = "Consume <color=%s>%d</color> %s to reset the Resonance of the current chapter?"
  },
  LanguageConfig_ResonanceReset_CN = {
    Text = "Resonance Reset"
  },
  LanguageConfig_ResonanceRewardTagText_CN = {
    Text = "Resonance Bonus"
  },
  LanguageConfig_ResonanceRules_CN = {
    Text = [[
1. Each chapter's investigation event has a Resonance, which can provide powerful assistance during investigations.
2. Clearing a chapter for the first time will reward you with materials to Upgrade Resonance; Consumable Materials can be used to Activate the Resonance Effect.
3. Resonances will appear at nodes on the map. Moving to a Resonance node will grant you the Resonance for this exploration.]]
  },
  LanguageConfig_ResonanceSelectCard_CN = {
    Text = "Choose a Card to Duplicate"
  },
  LanguageConfig_ResonanceText_CN = {Text = "Resonance"},
  LanguageConfig_ResonanceTipsName_CN = {Text = "\"%s\""},
  LanguageConfig_ResonanceUnlockText_CN = {Text = "Locked"},
  LanguageConfig_ResonanceUnlockTips_CN = {
    Text = "Activate {s1}"
  },
  LanguageConfig_ResonanceUnlock_And_CN = {Text = "And"},
  LanguageConfig_ResonanceUnlock_Or_CN = {Text = "Or"},
  LanguageConfig_ResonanceUpgradeText_CN = {Text = "Upgrade"},
  LanguageConfig_Resonance_Group_Desc_1_CN = {
    Text = "At node [A Gift of Kindness], add 1 \"Innocent Return Gift\" to deck— 1 Arithmetica Cost, give 30 Aliemus to the Awakener with the least Aliemus, Exhaust."
  },
  LanguageConfig_Resonance_Group_Desc_24_CN = {
    Text = "In the \"Path of Madness\" Event, choose an Awakener to become schizofrenic, losing their initial 4 Command Cards. Afterward, the path forward will appear, allowing you to obtain a Golden Relic (3 choices, select 1). You can gradually recover the lost Command Cards in the next four \"Consciousness Fragment\" events. Recovered Command Cards will directly possess a unique <EnsembleKeywords:\"Ensemble\"> Orison."
  },
  LanguageConfig_Resonance_Group_Desc_2_CN = {
    Text = "At node [Unfinished Wax Sculpture], choose 1 card and reduce its Arithmetica Cost by 1."
  },
  LanguageConfig_Resonance_Group_Desc_3_CN = {
    Text = "At the node [Strange Pustule], add a \"Mutated Heart\" to the deck. Arithmetica Cost: 0. When played, discard all cards in hand and draw a number of cards equal to the discarded count +1. Exhaust."
  },
  LanguageConfig_Resonance_Group_Desc_4_CN = {
    Text = "At node [Honey Mead], add 1 \"Honey Mead\" to your deck— Arithmetica Cost 1, gain 1 stack of Temporary Barrier, Exhaust."
  },
  LanguageConfig_Resonance_Group_Desc_5_CN = {
    Text = "At the \"Proxy's Ceremony\" node in stages \"The Indulgent\" and beyond, gain the \"Divine Limb\" effect—deal damage equal to 10% of your team's Max HP to the front-row enemy at turn end.\nAdd one \"Emissary's Verdict\" to your deck—0 Arithmetica Cost, playing it consumes 10% of current HP, causing \"Divine Limb\" to deal 3× DMG to back-row enemies, or 10× DMG if in a Boss Battle. Exhaust."
  },
  LanguageConfig_Resonance_Group_Desc_6_CN = {
    Text = "At \"Pale Sails,\" add one \"Utopian Veil\" to your deck. 1 Arithmetica Cost. View 3 Posses different from the currently equipped ones, choose 1 to Unleash immediately, which does not trigger Posse cooldown. Can be used 1 additional time during Boss Battle. Exhaust."
  },
  LanguageConfig_Resonance_Group_Desc_7_CN = {
    Text = "Near the starting point of exploration, you will encounter a Special Resonance Event— Nourishing Mother. Select a Command Card to gain the special Birth Orison, but also gain 3 random Symptom Cards.\nBirth Orison: Grants the card Retain. At turn end, if still in hand, gain an additional Base Copy of this card with Exhaust and Retain."
  },
  LanguageConfig_Resonance_Group_Desc_8_CN = {
    Text = [[
A Special Resonance Event [Entrance Ceremony] can be found near the Starting Point, adding [Polar Dusklight] to your deck.
[Polar Dusklight]: Select 1 Command Card from your Draw Pile or Discard Pile, place it in your hand, and reduce its Arithmetica Cost to 0. (Single use, then Exhausted.)]]
  },
  LanguageConfig_Resonance_Group_Desc_9_CN = {
    Text = "Explore near the starting point to trigger the Special Resonance Event [Entrance Ceremony]. Add [Polar Dusklight] to your deck, inheriting all bonuses from Chapter 8."
  },
  LanguageConfig_Resonance_Group_Desc_D05EX_CN = {
    Text = [[
Gain the starting Relic "Expedition Team": Start with 30 Expedition Team members. At battle start, place 5 "Suspicion" cards into the deck. "Suspicion": When played, consume varying numbers of members to trigger different effects.
During the exploration, you will continuously face the dilemma of "Suspicion," resulting in losses among team members. Reaching a Contact Point provides a chance for rescue. Upon safe evacuation at the end, you will earn the "Medal of Rescue" based on the remaining number of Expedition Team members. The more people evacuated, the more powerful the "Medal of Rescue".]]
  },
  LanguageConfig_Resonance_Group_Desc_Horla_CN = {
    Text = [[
At the start of the exploration, gain the initial Relic "Horla's Pen and Ink": After the battle, gain 1 stack of "Pen and Ink." When "Pen and Ink" reaches 2 stacks, it is consumed to randomly place 1 "Imagery" card into your deck.
In the special Resonance event [The Gift of Spring], you may choose "Compose Verse": Select 3 "Imagery" cards and have Horla write a "Verse" for you.]]
  },
  LanguageConfig_Resonance_Group_Desc_Lily_CN = {
    Text = "At the Resonance Event \"Producer's Myth,\" selecting the option \"Ask Partner for Help\" grants a choice of 3 Advanced Orisons."
  },
  LanguageConfig_Resonance_Group_Desc_MLYM_CN = {
    Text = [[
At the start of exploration, add 3 buff cards to the deck: <DerivativeCardKeywords_57:"A Warm Family">, <DerivativeCardKeywords_58:"Sincere Friends">, <DerivativeCardKeywords_59:"A Peaceful Life">.
"A Warm Family": Gain 2 Arithmetica.
"Sincere Friends": Apply 1 stack of Weakness and Vulnerable to all enemies.
"A Peaceful Life": Draw 2 cards.]]
  },
  LanguageConfig_Resonance_Group_Desc_Railway_CN = {
    Text = "To Be Filled"
  },
  LanguageConfig_Resonance_Group_Desc_SEWD_CN = {
    Text = "\"Desire\" Event grants a random Sinful Relic or Golden Relic; \"Penance\" Event purifies a Sinful Relic into a Blessed Relic; \"Redemption\" Event allows deleting a Symptom Card to obtain rewards"
  },
  LanguageConfig_Resonance_Group_Desc_Wangda_CN = {
    Text = "At the Resonance Event \"Secret Order,\" selecting \"Acquire Funds\" grants 25 Black Sigils and a random Silver Relic."
  },
  LanguageConfig_Resonance_Group_Desc_x1_CN = {
    Text = "At the Resonance Event \"Lingering Consciousness,\" shuffle one \"Spare Brain Vat\" into your deck. \"Spare Brain Vat\" can temporarily store cards that have been used before, and you may decide whether to take them out and put them into hand depending on the situation."
  },
  LanguageConfig_Resonance_Group_Desc_x2_CN = {
    Text = [[
At the "Metempsychosis" Event, select one Awakener to transform into "Insectoid".
"Insectoid" gains 50% increased Aliemus Regen and Keyflare Regen, all Command Cards have -1 Arithmetica Cost, but are Exhausted when played.]]
  },
  LanguageConfig_Resonance_Group_Desc_x3_CN = {
    Text = [[
At a "Pre-Feast Ritual" event, place 1 "Soulsfeast Special Blend" into your deck.
"Soulsfeast Special Blend": Arithmetica Cost 1. Temporarily increases all Awakeners' Crit. Rate and Crit. DMG by 10%. After playing "Soulsfeast Special Blend," place 1 material into it to grant a permanent specific effect for this battle!]]
  },
  LanguageConfig_Resonance_Group_Desc_x4_CN = {
    Text = [[
At the "Murphy's Illusion" event, place 3 "Loop Reflections" into the deck.
When playing "Loop Reflection," discover a "Remembrance Effect" to unleash it, Exhaust. Aftershock: All Awakeners gain 5 Aliemus.]]
  },
  LanguageConfig_Resonance_Group_Desc_x5_CN = {
    Text = "Suggested Translation, Starfall Chapter 5 Resonance feature description."
  },
  LanguageConfig_Resonance_Group_Desc_x6_CN = {
    Text = "Placeholder Text, description for Chapter 6 Resonance feature."
  },
  LanguageConfig_Resonance_Group_Desc_x7_CN = {
    Text = "Temporary text, Astral Chapter 7 Resonance feature description."
  },
  LanguageConfig_Resonance_Group_Name_1_CN = {
    Text = "Children's Song"
  },
  LanguageConfig_Resonance_Group_Name_2_CN = {
    Text = "Wax Sculpture Journal"
  },
  LanguageConfig_Resonance_Group_Name_3_CN = {
    Text = "Murmurs of Meditation"
  },
  LanguageConfig_Resonance_Group_Name_4_CN = {
    Text = "Mad Scholar"
  },
  LanguageConfig_Resonance_Group_Name_5_CN = {
    Text = "Mariner's Log"
  },
  LanguageConfig_Resonance_Group_Name_6_CN = {
    Text = "Pure White Sails"
  },
  LanguageConfig_Resonance_Group_Name_7_CN = {
    Text = "Million Offsprings"
  },
  LanguageConfig_Resonance_Group_Name_8_CN = {
    Text = "Polar Dusklight"
  },
  LanguageConfig_Resonance_Group_Name_9_CN = {
    Text = "Supreme Will"
  },
  LanguageConfig_Resonance_Group_Name_Railway_CN = {
    Text = "Hectic Skybound Rail"
  },
  LanguageConfig_ResurrectionCoinPurchaseTips_CN = {
    Text = [[
(Consumed instantly upon purchase to Revive. If you retreat, the spent Emergency Gnosis will be refunded.
Weekly Purchase Limit: {s1}/3)]]
  },
  LanguageConfig_ResurrectionCoinSkillDescription_CN = {
    Text = "After death, activate to restore all HP, Aliemus, and Keyflare. Grants Immunity to all DMG for the turn."
  },
  LanguageConfig_Resurrection_CN = {Text = "Revival"},
  LanguageConfig_ReturnEventRewardButtonText_CN = {
    Text = "Restart Supply"
  },
  LanguageConfig_ReturnEventRewardSenderText_CN = {Text = "Doll"},
  LanguageConfig_ReturnEventRewardText_CN = {
    Text = "The mission of combating Dissolution is a one-way road into the unknown, riddled with traps and dangers.\n\"Saving the world\" is a cause too significant—and too easy to lose oneself in. Throughout the history of Mythag University, many young Investigators have been lured by their sense of mission, burning themselves out beyond reason.\nWe are all relieved that you chose to take a break. We cannot afford to lose another Keeper.\nEnough pleasantries. To help you get back into the investigation as quickly as possible, I have drawn up a reboot training plan for you. Follow it through, bring me the results, and I'll have rewards for you.\nAlso, Ramona has prepared some \"small gifts\" for you. She's missed you quite a bit."
  },
  LanguageConfig_ReturnEventRewardTitleText_CN = {
    Text = "Restart the Unknown Journey"
  },
  LanguageConfig_Revive_Tips_CN = {
    Text = [[
<RedQuality:Emergency Gnosis Unit> enabled 
The Awakener's battle abilities have been restored 
Seize this last chance]]
  },
  LanguageConfig_RewardItemAccelerateTag_CN = {Text = "Boost"},
  LanguageConfig_RoleDayExpLimit_CN = {
    Text = "Today's EXP Limit"
  },
  LanguageConfig_RoleDetailsAttributeLevelUp_Btn_LevelUpLimit_CN = {Text = "Level Max"},
  LanguageConfig_RoleDetailsAttributeLevelUp_Btn_LevelUp_CN = {Text = "Level +1"},
  LanguageConfig_RoleDetailsAttributeLevelUp_Str_LimitTip_CN = {
    Text = "Level Maxed"
  },
  LanguageConfig_RoleDetailsEquipDetails_Btn_Change_CN = {Text = "Replace"},
  LanguageConfig_RoleDetailsEquipDetails_Btn_LevelUp_CN = {Text = "Enhance"},
  LanguageConfig_RoleDetailsEquipDetails_Btn_PutOn_CN = {Text = "Equip"},
  LanguageConfig_RoleDetailsEquipDetails_Btn_Remove_CN = {Text = "Unequip"},
  LanguageConfig_RoleDetailsEquipDetails_Btn_Replace_CN = {Text = "Replace"},
  LanguageConfig_RoleDetailsSkillLevelUp_Btn_Determine_CN = {Text = "Upgrade"},
  LanguageConfig_RoleDetailsSkill_Str_AbilitySkill_CN = {Text = "Rouse"},
  LanguageConfig_RoleDetails_Str_DBG_CN = {
    Text = "Investigation Mode"
  },
  LanguageConfig_RoleDetails_Str_RPG_CN = {
    Text = "Curriculum Mode"
  },
  LanguageConfig_RoleInterfaceSort_Str_AtkType_CN = {Text = "Assault"},
  LanguageConfig_RoleInterfaceSort_Str_Atk_CN = {Text = "ATK {s1}"},
  LanguageConfig_RoleInterfaceSort_Str_DefType_CN = {Text = "Defense"},
  LanguageConfig_RoleInterfaceSort_Str_Def_CN = {Text = "DEF {s1}"},
  LanguageConfig_RoleInterfaceSort_Str_Favorability_CN = {
    Text = "Affinity {s1}"
  },
  LanguageConfig_RoleInterfaceSort_Str_Hp_CN = {Text = "CON {s1}"},
  LanguageConfig_RoleInterfaceSort_Str_Potency_CN = {
    Text = "Enlighten {s1}/{s2}"
  },
  LanguageConfig_RoleInterfaceSort_Str_Score_CN = {
    Text = "Combat Power {s1}"
  },
  LanguageConfig_RoleInterfaceSort_Str_SupType_CN = {Text = "Special"},
  LanguageConfig_RoleInterface_Btn_Determine_CN = {Text = "Close"},
  LanguageConfig_RoleInterface_SortTypeBtn_Atk_CN = {Text = "ATK"},
  LanguageConfig_RoleInterface_SortTypeBtn_Collection_CN = {
    Text = "Collections"
  },
  LanguageConfig_RoleInterface_SortTypeBtn_Def_CN = {Text = "DEF"},
  LanguageConfig_RoleInterface_SortTypeBtn_Favorability_CN = {Text = "Affinity"},
  LanguageConfig_RoleInterface_SortTypeBtn_Hp_CN = {Text = "CON"},
  LanguageConfig_RoleInterface_SortTypeBtn_Level_CN = {Text = "Level"},
  LanguageConfig_RoleInterface_SortTypeBtn_Potency_CN = {Text = "Enlighten"},
  LanguageConfig_RoleInterface_SortTypeBtn_Score_CN = {
    Text = "Combat Power"
  },
  LanguageConfig_RoleInterface_SortTypeBtn_Star_CN = {Text = "Rarity"},
  LanguageConfig_RoleInterface_SortTypeBtn_Type_CN = {Text = "Realm"},
  LanguageConfig_RoleInterface_Str_Tips_CN = {
    Text = "No Awakeners available for this Realm"
  },
  LanguageConfig_RoleInterface_Str_Title_CN = {Text = "All Realms"},
  LanguageConfig_RootSedimentShopRules_CN = {
    Text = [[
1. Keepers can redeem items by consuming a certain amount of "Radix Sediment".
2. When the Keeper Level increases, the Sediment Exchange Store will upgrade and unlock new content.
3. The Sedimentation Exchange Store automatically updates its stock at regular intervals.
4. Keepers can obtain "Radix Sediment" through Awakening.]]
  },
  LanguageConfig_RuleTipsTitle_CN = {Text = "Rules"},
  LanguageConfig_RulesOfPlay_CN = {
    Text = "Phantasmal Dive"
  },
  LanguageConfig_RuneGain_Title_CN = {
    Text = "Choose a card to Engrave"
  },
  LanguageConfig_SDKLogining_CN = {
    Text = "Logging into the User Center..."
  },
  LanguageConfig_SEWDResonance1_1_CN = {
    Text = "Gain a random Sinful Relic"
  },
  LanguageConfig_SEWDResonance1_2_CN = {
    Text = "Gain 1 out of 3 Sinful Relics"
  },
  LanguageConfig_SaleSuccessful_CN = {Text = "Sold"},
  LanguageConfig_SalvadorStageUnlockDesc_CN = {
    Text = "Complete the prerequisite levels to unlock Task Force Records"
  },
  LanguageConfig_SchoolNotAagreeWith_CN = {
    Text = "Realm Conflict"
  },
  LanguageConfig_SchoolRequired_CN = {
    Text = "Realm Requirements"
  },
  LanguageConfig_SchoolTaskLabel_CN = {
    Text = "Realm Mastery"
  },
  LanguageConfig_SchoolTowerChallengeLockTips_CN = {
    Text = "Unlock after Clearing the Previous Stage"
  },
  LanguageConfig_SchoolTowerChallengeNotReachLevelTips_CN = {
    Text = "Level Requirement Not Met"
  },
  LanguageConfig_SchoolTowerRuleTxt_CN = {
    Text = [[
<Title:Lightless Realm>
The Lightless Realm consists of high-difficulty stages. Clearing these stages grants rich rewards. Additionally, accumulating star ratings provides extra rewards.

<Title:Investigation Requirements>
Stages in the Lightless Realm may require specific realms and a set number of Awakeners for investigation. Keepers can check details and configure teams in the stage details and team setup interface.

<Title:Initial Relic>
Stages in the Lightless Realm feature unique Relics that are only effective in the current stage. Proper use of Relic effects will significantly aid investigations.]]
  },
  LanguageConfig_SchoolTowerTeamBuildFobiddenTips_CN = {
    Text = "The current selection does not meet the team requirements."
  },
  LanguageConfig_School_Activate_CN = {Text = "Activated"},
  LanguageConfig_School_Blood_Content_String_CN = {
    Text = "At turn start, <CardKeyWord:Embryo Fusion> +20 (increases with HP lost, up to 40). Upon reaching the limit, place 1 <CardKeyWord:\"Embryo\"> into hand.\nThe \"Exalt\" of the Caro Realm consumes <CardKeyWord:\"Embryo\"> to trigger the <CardKeyWord:Devour> Effect. After the first Devour each turn, gain a Shield equal to 2% of Max HP and Temporary STR equal to 1% of Max HP. (Increases with HP lost, up to 2×)"
  },
  LanguageConfig_School_Blood_Title_String_CN = {
    Text = "Scarlet Sacrifice"
  },
  LanguageConfig_School_Chaos_Content_String_CN = {
    Text = [[

Chaos Awakeners can break Realm limits to team up with other Realm Awakeners.
If there is a Chaos Awakener in any team lineup, they will additionally gain 100% Death Resistance.
At turn end and after releasing "Exalt," <CardKeyWord:Keyflare> +50.]]
  },
  LanguageConfig_School_Chaos_Title_String_CN = {
    Text = "Cosmic Kaleido"
  },
  LanguageConfig_School_Dimension_Content_String_CN = {
    Text = [[
The first Command Card played each turn is temporarily copied into <CardKeyWord:Ultra Realm> and triggers its Leap effect.
When the Ultra Realm reaches its limit, gain an extra Ultra Round. During this turn, no cards are drawn, but all cards from the Ultra Realm are added to your hand. The Ultra Round can trigger all Leap effects.]]
  },
  LanguageConfig_School_Dimension_Title_String_CN = {
    Text = "Dimensional Leap"
  },
  LanguageConfig_School_Ocean_Content_String_CN = {
    Text = [[
At battle start, generate 1 Tentacle, which attacks front-row enemies at turn end.
Each Exalt triggers an additional Tentacle attack at turn end.
Every 3 STR increase Tentacle DMG by 1; losing 3 STR decreases Tentacle DMG by 1.]]
  },
  LanguageConfig_School_Ocean_Title_String_CN = {
    Text = "Touch of the Abyss"
  },
  LanguageConfig_School_Tips_String_CN = {
    Text = [[
In investigation mode, activate Realm Legacy effects based on the realms included in the team.
Click to view details.]]
  },
  LanguageConfig_School_Title_String_CN = {
    Text = "Realm Legacy"
  },
  LanguageConfig_ScoreAchieveNum_CN = {
    Text = "Total Deepdive EXP: {s1}"
  },
  LanguageConfig_ScoreAchieveTitle_CN = {Text = "Records"},
  LanguageConfig_ScoreMaxTo_CN = {
    Text = "Total Deepdive EXP"
  },
  LanguageConfig_ScoreMultipleDesc_CN = {
    Text = "(=sum ×{s1})"
  },
  LanguageConfig_ScoreReachTile_CN = {
    Text = "Weekly Trial"
  },
  LanguageConfig_ScoreReachTo_CN = {
    Text = "Total Score:"
  },
  LanguageConfig_ScoreSumDesc_CN = {
    Text = "(The total score is the sum of the following.)"
  },
  LanguageConfig_SeasonDesc_0_CN = {
    Text = "Season 0 Description"
  },
  LanguageConfig_SeasonDesc_1_CN = {
    Text = "Season 1 Description"
  },
  LanguageConfig_SeasonDesc_2_CN = {
    Text = "Season 2 Description"
  },
  LanguageConfig_SeasonDesc_3_CN = {
    Text = "Season 3 Description"
  },
  LanguageConfig_SeasonDesc_4_CN = {
    Text = "Season 4 Description"
  },
  LanguageConfig_SeasonName_0_CN = {
    Text = "Season 0 Name"
  },
  LanguageConfig_SeasonName_1_CN = {
    Text = "Season 1 Name"
  },
  LanguageConfig_SeasonName_2_CN = {
    Text = "Season 2 Name"
  },
  LanguageConfig_SeasonName_3_CN = {
    Text = "Season 3 Name"
  },
  LanguageConfig_SeasonName_4_CN = {
    Text = "Season 4 Name"
  },
  LanguageConfig_SeasonRankListSettlementNotice1_CN = {
    Text = "This season's leaderboard rewards will be settled in {s1} days and {s2} hours"
  },
  LanguageConfig_SeasonRankListSettlementNotice2_CN = {
    Text = "This season's leaderboard rewards will be settled in {s1} <plural value=\"{s1}\" singular=\"hour\" plural=\"hours\"> and {s2} <plural value=\"{s2}\" singular=\"minute\" plural=\"minutes\">"
  },
  LanguageConfig_SecondAnniversaryDailyGainAbleTip_CN = {Text = "Available"},
  LanguageConfig_SecondAnniversaryDailyReward_CN = {
    Text = "Daily School Cat's Gift"
  },
  LanguageConfig_SecondAnniversaryDailyTimeAlert_CN = {
    Text = "Available after {s1}"
  },
  LanguageConfig_SecondAnniversarySevenDaySign_CN = {
    Text = "School Cat's 7-Day Rewards"
  },
  LanguageConfig_SecondAnniversaryShopName_CN = {
    Text = "School Cat's Little Shop"
  },
  LanguageConfig_Second_CN = {Text = "s"},
  LanguageConfig_SelectAllAwaker_CN = {Text = "Select All"},
  LanguageConfig_SelectItemToDecompose_CN = {
    Text = "Please select materials to dismantle from the left."
  },
  LanguageConfig_SelectKeeperSkillToUse_Title1_CN = {
    Text = "Choose a Posse to Activate"
  },
  LanguageConfig_SelectKeeperSkill_Title1_CN = {
    Text = "Choose a Posse"
  },
  LanguageConfig_SelectOneWheelEquipment_CN = {
    Text = "Select 1 WoD to equip"
  },
  LanguageConfig_SelectTrinketHave_CN = {Text = "With"},
  LanguageConfig_SelectTrinketMainAttr_CN = {
    Text = "Select Mainstat"
  },
  LanguageConfig_SelectTrinketNo_CN = {Text = "Without"},
  LanguageConfig_SelectTrinketSubAttr_CN = {
    Text = "Select Substat"
  },
  LanguageConfig_SelectTrinketSuit_CN = {Text = "Select Set"},
  LanguageConfig_Select_yixiangCard_CN = {
    Text = "Choose 3 Imageries to Compose a Verse"
  },
  LanguageConfig_SelectedSpecNumAwakers_CN = {
    Text = "Please select {s1} Awakeners"
  },
  LanguageConfig_ServerWideKilledMonstersCount_CN = {
    Text = "Total cats captured: <color=#5EF2FF> {s1} </color>"
  },
  LanguageConfig_Server_Closed_CN = {
    Text = "Campus maintenance in progress. Please wait for completion."
  },
  LanguageConfig_Server_Stop_Confirm_CN = {Text = "Confirm"},
  LanguageConfig_Server_Stop_Desc_CN = {
    Text = "Server connection interrupted. You will be returned to the login page shortly."
  },
  LanguageConfig_Server_Stop_Tittle_CN = {
    Text = "Connection Lost"
  },
  LanguageConfig_Server_Warn_10_CN = {
    Text = "Domain not found"
  },
  LanguageConfig_Server_Warn_11_CN = {
    Text = "Domain Event Completed"
  },
  LanguageConfig_Server_Warn_12_CN = {
    Text = "Incorrect Domain Event Configuration Type"
  },
  LanguageConfig_Server_Warn_13_CN = {
    Text = "Domain Event Does Not Exist"
  },
  LanguageConfig_Server_Warn_14_CN = {
    Text = "Not enough Black Sigils to purchase."
  },
  LanguageConfig_Server_Warn_15_CN = {
    Text = "This card cannot be enhanced."
  },
  LanguageConfig_Server_Warn_16_CN = {
    Text = "This card has reached the max enhance limit."
  },
  LanguageConfig_Server_Warn_17_CN = {
    Text = "Merchant does not sell this item."
  },
  LanguageConfig_Server_Warn_18_CN = {
    Text = "No Such Reward"
  },
  LanguageConfig_Server_Warn_19_CN = {
    Text = "Rewards Claimed"
  },
  LanguageConfig_Server_Warn_1_CN = {Text = "Success"},
  LanguageConfig_Server_Warn_20_CN = {
    Text = "Event data error"
  },
  LanguageConfig_Server_Warn_21_CN = {
    Text = "Already purchased"
  },
  LanguageConfig_Server_Warn_22_CN = {
    Text = "Topic Unit Data Not Found"
  },
  LanguageConfig_Server_Warn_23_CN = {
    Text = "Unit has been submitted. No need to resubmit."
  },
  LanguageConfig_Server_Warn_24_CN = {
    Text = "Not all tasks under the unit have been completed yet. Unable to submit."
  },
  LanguageConfig_Server_Warn_25_CN = {
    Text = "No Module For Topic"
  },
  LanguageConfig_Server_Warn_26_CN = {
    Text = "Stage Null Topic Data"
  },
  LanguageConfig_Server_Warn_2_CN = {
    Text = "Config data error"
  },
  LanguageConfig_Server_Warn_3_CN = {
    Text = "Client data input error"
  },
  LanguageConfig_Server_Warn_4_CN = {
    Text = "Service not started"
  },
  LanguageConfig_Server_Warn_5_CN = {
    Text = "Character data error"
  },
  LanguageConfig_Server_Warn_6_CN = {
    Text = "No character found. Please create one."
  },
  LanguageConfig_Server_Warn_7_CN = {
    Text = "Character already exists; no need to create again."
  },
  LanguageConfig_Server_Warn_8_CN = {
    Text = "Duplicate Character Name"
  },
  LanguageConfig_Server_Warn_9_CN = {
    Text = "Domain Error"
  },
  LanguageConfig_Service_Not_Errcode_CN = {
    Text = "Function hint: hint code not found"
  },
  LanguageConfig_Service_Tips_11859_CN = {
    Text = "Building unlock conditions not met."
  },
  LanguageConfig_Service_Tips_11860_CN = {
    Text = "Building upgrade requirements not met."
  },
  LanguageConfig_Service_Tips_11861_CN = {
    Text = "Insufficient materials to upgrade the building."
  },
  LanguageConfig_Service_Tips_71_CN = {
    Text = "Conditions Not Met"
  },
  LanguageConfig_SetLogInReward_MOBILE_Tips_CN = {
    Text = "Log in from Mobile"
  },
  LanguageConfig_SetLogInReward_PC_Tips_CN = {
    Text = "Log in from PC"
  },
  LanguageConfig_SetLogInReward_Tips_CN = {
    Text = "Log in on multiple platforms to earn exclusive rewards including limited avatars!"
  },
  LanguageConfig_SettingPanelTitle_CN = {Text = "Settings"},
  LanguageConfig_SettingToggleClose_CN = {Text = "Off"},
  LanguageConfig_SettingToggleOpen_CN = {Text = "On"},
  LanguageConfig_ShareFacebookText_CN = {
    Text = "I pulled {s1} in \"Morimens\". Come check it out!"
  },
  LanguageConfig_ShareLineText_CN = {
    Text = "I pulled {s1} in \"Morimens\". Come check it out!"
  },
  LanguageConfig_ShareTwitterText_CN = {
    Text = "I pulled {s1} in \"Morimens\". Come check it out!"
  },
  LanguageConfig_ShenGuoShangFu_01_CN = {
    Text = "Kill all sea monsters, and the final enemy will appear!"
  },
  LanguageConfig_Shield_Break_CN = {
    Text = "Shield Break"
  },
  LanguageConfig_ShopChargeDesc_CN = {
    Text = "{s1} drips of {s2}"
  },
  LanguageConfig_ShopConfirmExchange_CN = {Text = "Confirm"},
  LanguageConfig_ShopEnchantGiftText_CN = {Text = "A Gift"},
  LanguageConfig_ShopExchangeQuantity_CN = {Text = "Quantity:"},
  LanguageConfig_ShopItem_Str_Free_CN = {Text = "Free"},
  LanguageConfig_ShopLimitTimeActivity_CN = {Text = "LIMITED"},
  LanguageConfig_ShopNameDefault_CN = {
    Text = "Mythag Shop"
  },
  LanguageConfig_ShopName_ActivityShop10_CN = {Text = "Echo"},
  LanguageConfig_ShopName_ActivityShop11_CN = {
    Text = "Abyssborn Epiphany"
  },
  LanguageConfig_ShopName_ActivityShop12_CN = {
    Text = "Thirst for Knowledge"
  },
  LanguageConfig_ShopName_ActivityShop13_CN = {
    Text = "Offer Tribute"
  },
  LanguageConfig_ShopName_ActivityShop15_CN = {
    Text = "Student Union Building"
  },
  LanguageConfig_ShopName_ActivityShop16_CN = {
    Text = "A Hidden Base"
  },
  LanguageConfig_ShopName_ActivityShop17_CN = {
    Text = "Mouchette's Cottage"
  },
  LanguageConfig_ShopName_ActivityShop18_CN = {
    Text = "Hunting Grounds"
  },
  LanguageConfig_ShopName_ActivityShop19_CN = {
    Text = "Arena Altar"
  },
  LanguageConfig_ShopName_ActivityShop20_CN = {
    Text = "Peddler's Pack"
  },
  LanguageConfig_ShopName_ActivityShop21_CN = {
    Text = "Suggested Translation"
  },
  LanguageConfig_ShopName_ActivityShop2_CN = {
    Text = "Ego Dissection"
  },
  LanguageConfig_ShopName_ActivityShop3_CN = {
    Text = "Arcane Codex Emporium"
  },
  LanguageConfig_ShopName_ActivityShop4_CN = {
    Text = "Crimson Revel"
  },
  LanguageConfig_ShopName_ActivityShop5_CN = {
    Text = "Celestial Gestation"
  },
  LanguageConfig_ShopName_ActivityShop6_CN = {Text = "Lucky Club"},
  LanguageConfig_ShopName_ActivityShop7_CN = {
    Text = "Somnus Citadel"
  },
  LanguageConfig_ShopName_ActivityShop8_CN = {
    Text = "Ego Dissection"
  },
  LanguageConfig_ShopName_ActivityShop9_CN = {
    Text = "Wanda's Treasure Vault"
  },
  LanguageConfig_ShopName_ReturnCoinShop_CN = {
    Text = "Back-to-School Store"
  },
  LanguageConfig_Shop_Batch_Buy_Btn_CN = {
    Text = "Bulk Purchase {s1}"
  },
  LanguageConfig_Shop_Buy_Btn_CN = {Text = "Purchase"},
  LanguageConfig_Shop_Buy_Lack_Arena_Money_CN = {
    Text = "Insufficient Arena Coins"
  },
  LanguageConfig_Shop_Buy_Lack_Money_CN = {
    Text = "Insufficient {s1}"
  },
  LanguageConfig_Shop_Buy_Str_BuyLimit_CN = {
    Text = "Remaining: {s1}"
  },
  LanguageConfig_Shop_Confirm_Buy_Btn_Back_CN = {Text = "Cancel"},
  LanguageConfig_Shop_Confirm_Buy_Btn_Sure_CN = {Text = "Confirm"},
  LanguageConfig_Shop_Confirm_Buy_Str_Need_Arena_Money_CN = {
    Text = "Consumes Arena Coins ×{s1}"
  },
  LanguageConfig_Shop_Confirm_Buy_Str_Need_Money_CN = {
    Text = "Consumes {s1}"
  },
  LanguageConfig_Shop_Confirm_Buy_Str_Now_Arena_Money_CN = {
    Text = "Current Arena Coins: {s1}"
  },
  LanguageConfig_Shop_Confirm_Buy_Str_Now_Money_CN = {
    Text = "Current {s1}"
  },
  LanguageConfig_Shop_Confirm_Buy_Str_Tips_CN = {
    Text = "Spend {s1} to purchase the following items?"
  },
  LanguageConfig_Shop_Confirm_Buy_Str_Title_CN = {
    Text = "Confirmation"
  },
  LanguageConfig_Shop_Confirm_Revert_Str_Arena_Money_Tips_CN = {
    Text = "Insufficient Arena Coins"
  },
  LanguageConfig_Shop_Confirm_Revert_Str_Lack_Money_Tips_CN = {
    Text = "Insufficient Rose Scrip"
  },
  LanguageConfig_Shop_Confirm_Revert_Str_Money_Tips_CN = {Text = "Use"},
  LanguageConfig_Shop_Confirm_Revert_Str_Tips_CN = {
    Text = "Refresh now?"
  },
  LanguageConfig_Shop_Confirm_Revert_Str_Title_CN = {Text = "Confirm"},
  LanguageConfig_Shop_GiftBag_Exchange_CN = {Text = "Redeem"},
  LanguageConfig_Shop_Now_Num_Goods_Str_CN = {
    Text = "In Possession: {s1}"
  },
  LanguageConfig_Shop_Refresh_Cost_Text_CN = {
    Text = "Consumes {s1} Black Sigils"
  },
  LanguageConfig_Shop_Remove_Btn_Select_CN = {Text = "Deselect"},
  LanguageConfig_Shop_Revert_Btn_Price_CN = {
    Text = "Immediately reset with {s1}"
  },
  LanguageConfig_Shop_Revert_Button_Text_CN = {Text = "Reset Now"},
  LanguageConfig_Shop_Revert_Str_Next_Time_CN = {
    Text = "Reset Countdown: {s1}"
  },
  LanguageConfig_Shop_Sell_Out_Tips_CN = {Text = "Sold Out"},
  LanguageConfig_ShortDaysDisplay_CN = {Text = "{s1}d"},
  LanguageConfig_ShortHourDisplay_CN = {Text = "{s1}h"},
  LanguageConfig_SinRelicTypeName_CN = {
    Text = "<RedRelic:Sinful Relic>"
  },
  LanguageConfig_SkillActivated_CN = {Text = "Activated"},
  LanguageConfig_SkillDetailedInformation_CN = {Text = "Details"},
  LanguageConfig_SkillLevelExUpgrade_CN = {
    Text = "<AwakerSkill:Skill Level+{s1}>"
  },
  LanguageConfig_SkillLevelUp_NeedAwakerLevel_CN = {
    Text = "Awakener Level <Color4:{s1}> required"
  },
  LanguageConfig_SkillMaterialTypeName_CN = {
    Text = "Skill Materials"
  },
  LanguageConfig_SkillNotActivated_CN = {Text = "Inactive"},
  LanguageConfig_SkillStowInformation_CN = {Text = "Hide Info"},
  LanguageConfig_SkillUpgradeInsufficientMaterial_CN = {
    Text = "Insufficient materials"
  },
  LanguageConfig_Skill_LevelUp_Success_CN = {
    Text = "Skill Upgraded"
  },
  LanguageConfig_SkinTurntableActivityDesc1_CN = {
    Text = "Skin may drop in <color=#e3c96e>{s1}</color> more pulls"
  },
  LanguageConfig_SkinTurntableActivityDesc2_CN = {
    Text = "<color=#e3c96e>{s1}%</color> chance to obtain the 4-Star Skin"
  },
  LanguageConfig_SkinTurntableActivityDesc3_CN = {
    Text = "Skin claimed!"
  },
  LanguageConfig_SkinTurntableActivityOwnedTip_CN = {
    Text = "\"Candy Snatcher\" already owned. Duplicates will be converted into \"Soul Rewind Core\" ×1."
  },
  LanguageConfig_SmallPotencyDesc_CN = {
    Text = "Minor Enlighten (Deprecated)"
  },
  LanguageConfig_SmallPotencyTitle_CN = {Text = "Shared"},
  LanguageConfig_SmallSubplotTipsText_CN = {
    Text = [[
<Title:Psyche Deepdive>
1. Unlock requires:
Complete prerequisite investigations;
Consume a specified quantity of "Reality Verge" to unlock.
2. During certain events, Psyche Deepdive stages can be unlocked for free. Your investigation progress will be retained after the event ends.
3. Clear Psyche Deepdive stages to obtain the following rewards: Pure Cores, Keeper EXP, and Investigation Badges.]]
  },
  LanguageConfig_SmallSubplotTipsTitle_CN = {Text = "Rules"},
  LanguageConfig_SmallSubplotTitle_CN = {
    Text = "Psyche Deepdive"
  },
  LanguageConfig_SocialChangeAvatarFrameBtnTxt_CN = {
    Text = "Change Avatar Frame"
  },
  LanguageConfig_SocialOnlineTimeLabel_CN = {Text = "Login Time"},
  LanguageConfig_SocialSourcePanelAccelerateTips_CN = {
    Text = "EXP Boost {s1}%"
  },
  LanguageConfig_SocialSystemAccumulatedRatingThisWeek_CN = {
    Text = "Weekly Cumulative Score"
  },
  LanguageConfig_SocialSystemAddNewFans_CN = {
    Text = "New Followers"
  },
  LanguageConfig_SocialSystemBirthday_CN = {
    Text = "{s1} / {s2}"
  },
  LanguageConfig_SocialSystemCancelCommonUseBattleHelp_CN = {Text = "Unfavorite"},
  LanguageConfig_SocialSystemCancelFollow_CN = {Text = "Unfollow"},
  LanguageConfig_SocialSystemCannotSearchForOneself_CN = {
    Text = "Cannot search your own ID"
  },
  LanguageConfig_SocialSystemChangeAvatar_CN = {
    Text = "Change Avatar"
  },
  LanguageConfig_SocialSystemChangeBatch_CN = {Text = "Refresh"},
  LanguageConfig_SocialSystemCommonUseBattleHelp_CN = {
    Text = "Set Favorite"
  },
  LanguageConfig_SocialSystemCommunity_CN = {Text = "Community"},
  LanguageConfig_SocialSystemCoolDown_CN = {Text = "CD: {s1}s"},
  LanguageConfig_SocialSystemEnterNoteName_CN = {
    Text = "Enter a nickname"
  },
  LanguageConfig_SocialSystemEnterUID_CN = {Text = "Enter UID"},
  LanguageConfig_SocialSystemFansEmptyStatusDesc_CN = {
    Text = "Someone will discover and follow you one day..."
  },
  LanguageConfig_SocialSystemFansEmptyStatusTitle_CN = {
    Text = "No followers yet"
  },
  LanguageConfig_SocialSystemFans_CN = {Text = "Follower"},
  LanguageConfig_SocialSystemFollowEmptyStatusDesc_CN = {
    Text = "Go follow more fellow Keepers!"
  },
  LanguageConfig_SocialSystemFollowEmptyStatusTitle_CN = {
    Text = "No follows yet"
  },
  LanguageConfig_SocialSystemFollow_CN = {Text = "Follow"},
  LanguageConfig_SocialSystemFollowed_CN = {Text = "Followed"},
  LanguageConfig_SocialSystemHighestRecord_CN = {Text = "Record"},
  LanguageConfig_SocialSystemHighestTitle_CN = {Text = "Title"},
  LanguageConfig_SocialSystemInterrelated_CN = {Text = "Mutual"},
  LanguageConfig_SocialSystemIntroductionNone_CN = {
    Text = "No description"
  },
  LanguageConfig_SocialSystemIntroductionNotYetEdited_CN = {
    Text = "Enter description"
  },
  LanguageConfig_SocialSystemIntroduction_CN = {Text = "Edit Bio"},
  LanguageConfig_SocialSystemInvitation_CN = {
    Text = "The Invitation"
  },
  LanguageConfig_SocialSystemJustVisited_CN = {Text = "Recent"},
  LanguageConfig_SocialSystemLeaveNoteName_CN = {
    Text = "Nickname for [{s1}]. Clears on unfollow."
  },
  LanguageConfig_SocialSystemLikeEmptyStatusDesc_CN = {
    Text = "No liked Keepers yet? Go show some love to other Keepers!"
  },
  LanguageConfig_SocialSystemLikeHistory_CN = {Text = "Like"},
  LanguageConfig_SocialSystemLookupEmptyStatusDesc_CN = {
    Text = "Refresh to meet more Keepers."
  },
  LanguageConfig_SocialSystemLookupEmptyStatusTitle_CN = {
    Text = "No strangers yet"
  },
  LanguageConfig_SocialSystemLookup_CN = {Text = "Search"},
  LanguageConfig_SocialSystemMainLineMadness_CN = {Text = "Madness"},
  LanguageConfig_SocialSystemModifyRemarks_CN = {Text = "Edit Notes"},
  LanguageConfig_SocialSystemNewAddition_CN = {Text = "NEW"},
  LanguageConfig_SocialSystemNewFansTip_CN = {
    Text = "View the most recent {s1} new <plural value=\"{s1}\" singular=\"follower\" plural=\"followers\">."
  },
  LanguageConfig_SocialSystemNoFoundInTheSearch_CN = {
    Text = "No Keepers found"
  },
  LanguageConfig_SocialSystemRank_CN = {
    Text = "Leaderboard"
  },
  LanguageConfig_SocialSystemSchoolTowerGap_CN = {
    Text = "Lightless Realm"
  },
  LanguageConfig_SocialSystemSchoolTowerWheelGap_CN = {
    Text = "Lightless Realm: Rotation"
  },
  LanguageConfig_SocialSystemSearchPlayers_CN = {Text = "Enter UID"},
  LanguageConfig_SocialSystemSearchResult_CN = {
    Text = "Search Results"
  },
  LanguageConfig_SocialSystemSearch_CN = {Text = "Search"},
  LanguageConfig_SocialSystemSetBirthday_CN = {
    Text = "Set Birthday"
  },
  LanguageConfig_SocialSystemSetRemarks_CN = {Text = "Set Note"},
  LanguageConfig_SocialSystemSocialInteraction_CN = {Text = "Alumni"},
  LanguageConfig_SocialSystemStranger_CN = {Text = "Stranger"},
  LanguageConfig_SocialSystemStrollingAround_CN = {
    Text = "Wandering..."
  },
  LanguageConfig_SocialSystemSurveyProgress_CN = {
    Text = "Investigation"
  },
  LanguageConfig_SocialSystemVisitedDaysAgo_CN = {
    Text = "Visited {s1} days ago"
  },
  LanguageConfig_SocialSystemVisitedHoursAgo_CN = {
    Text = "Visited {s1} hours ago"
  },
  LanguageConfig_SocialSystemVisitedMinutesAgo_CN = {
    Text = "Visited {s1} minutes ago"
  },
  LanguageConfig_SocialSystemVisitorEmptyStatusDesc_CN = {
    Text = "Waiting for other Keepers to leave their footprints"
  },
  LanguageConfig_SocialSystemVisitorEmptyStatusTitle_CN = {
    Text = "No visitors yet"
  },
  LanguageConfig_SocialSystemVisitor_CN = {Text = "Visitors"},
  LanguageConfig_SocialUnfollowedFans_CN = {
    Text = "Not Followed"
  },
  LanguageConfig_SocializeAdmireReason_CN = {Text = "From {s1}"},
  LanguageConfig_SocializeAdmireTime_Day_CN = {
    Text = "Liked you {s1} days ago"
  },
  LanguageConfig_SocializeAdmireTime_Hour_CN = {
    Text = "Liked you {s1} hours ago"
  },
  LanguageConfig_SocializeAdmireTime_JustNow_CN = {
    Text = "Liked you just now"
  },
  LanguageConfig_SocializeAdmireTime_Minute_CN = {
    Text = "Liked you {s1} minutes ago"
  },
  LanguageConfig_SocializeAwakerLevel_CN = {
    Text = "Awakener Level"
  },
  LanguageConfig_SocializeBatchCancel_CN = {
    Text = "Bulk Unfollow"
  },
  LanguageConfig_SocializeExitCancel_CN = {Text = "Unfollow"},
  LanguageConfig_SocializeFinishCancel_CN = {Text = "Unfollowed"},
  LanguageConfig_SocializeOnLineState_Activity_CN = {
    Text = "Participating in an event..."
  },
  LanguageConfig_SocializeOnLineState_Alchemy_CN = {
    Text = "Synthesizing items..."
  },
  LanguageConfig_SocializeOnLineState_Awaker_CN = {
    Text = "Observing Awakeners..."
  },
  LanguageConfig_SocializeOnLineState_Bag_CN = {
    Text = "Counting Inventory..."
  },
  LanguageConfig_SocializeOnLineState_Battlepass_CN = {
    Text = "Researching Course Records..."
  },
  LanguageConfig_SocializeOnLineState_Challenge_CN = {
    Text = "Preparing for the Interludes..."
  },
  LanguageConfig_SocializeOnLineState_Copy_CN = {
    Text = "Compiling Verboten Covenant..."
  },
  LanguageConfig_SocializeOnLineState_DailyChallenge_CN = {
    Text = "Performing Phantasmal Dive..."
  },
  LanguageConfig_SocializeOnLineState_DailyCopy_CN = {
    Text = "In the Dissolution Ruins..."
  },
  LanguageConfig_SocializeOnLineState_Dispatch_CN = {
    Text = "Assigning Investigation Tasks..."
  },
  LanguageConfig_SocializeOnLineState_MainCopyInvestigate_CN = {
    Text = "Investigating..."
  },
  LanguageConfig_SocializeOnLineState_MainCopy_CN = {
    Text = "Getting ready for battle..."
  },
  LanguageConfig_SocializeOnLineState_Manual_CN = {
    Text = "Viewing Academic Progress..."
  },
  LanguageConfig_SocializeOnLineState_PVPDraft_CN = {
    Text = "Traphase Matching (Draft Pick)..."
  },
  LanguageConfig_SocializeOnLineState_PVPPreBuilt_CN = {
    Text = "Traphase Matching (All Pick)..."
  },
  LanguageConfig_SocializeOnLineState_PVP_CN = {
    Text = "Traphase Matching..."
  },
  LanguageConfig_SocializeOnLineState_PreparePVP_CN = {
    Text = "Preparing for Traphase..."
  },
  LanguageConfig_SocializeOnLineState_Shop_CN = {
    Text = "At the Mythag Shop..."
  },
  LanguageConfig_SocializeOnLineState_Summon_CN = {
    Text = "Awakening..."
  },
  LanguageConfig_SocializeOnLineState_WeekChallenge_CN = {
    Text = "In the Lightless Realm..."
  },
  LanguageConfig_SocializeOnLineState_WeeklyBoss_CN = {
    Text = "In the Arcane Dominion..."
  },
  LanguageConfig_SocializeOnLineTime_Day_CN = {
    Text = "Online {s1}d ago"
  },
  LanguageConfig_SocializeOnLineTime_Hour_CN = {
    Text = "Online {s1}h ago"
  },
  LanguageConfig_SocializeOnLineTime_Minute_CN = {
    Text = "Online {s1}m ago"
  },
  LanguageConfig_SocializeOnLineTime_Month_CN = {
    Text = "Online {s1} <plural value=\"{s1}\" singular=\"month\" plural=\"months\"> ago"
  },
  LanguageConfig_SocializeOnLineTime_YearMonth_CN = {
    Text = "Last login: {s1} /{s2}"
  },
  LanguageConfig_SocializeOnLineTime_Year_CN = {
    Text = "Online {s1} <plural value=\"{s1}\" singular=\"year\" plural=\"years\"> ago"
  },
  LanguageConfig_SocializeRoleLevel_CN = {
    Text = "Keeper Level"
  },
  LanguageConfig_Socialize_AllStrangersFollowed_CN = {
    Text = "All followed."
  },
  LanguageConfig_Socialize_AttentionPlayer_CN = {
    Text = "Support Follow Button"
  },
  LanguageConfig_Socialize_CancelAttention_CN = {
    Text = "Support Cancel Button"
  },
  LanguageConfig_Socialize_FollowTime_Day_CN = {
    Text = "Followed you {s1} days ago"
  },
  LanguageConfig_Socialize_FollowTime_Hour_CN = {
    Text = "Followed you {s1} hours ago"
  },
  LanguageConfig_Socialize_FollowTime_JustNow_CN = {
    Text = "Followed you just now"
  },
  LanguageConfig_Socialize_FollowTime_Minute_CN = {
    Text = "Followed you {s1} minutes ago"
  },
  LanguageConfig_SoulSynchronization_CN = {Text = "Sync Ended"},
  LanguageConfig_SpecialMaterialTypeName_CN = {
    Text = "Special Materials"
  },
  LanguageConfig_SpecialRating_CN = {
    Text = "Rating Items"
  },
  LanguageConfig_SpecialShopCustomSoldOutTips_CN = {
    Text = "\"Perception\" can only be used once in a single Ashen Ruins"
  },
  LanguageConfig_SpecialShopName_CN = {
    Text = "Ashen Ruins"
  },
  LanguageConfig_SpecialShopNoStrengthRelicTips_CN = {
    Text = "No Relic available for enhancing."
  },
  LanguageConfig_SpecialShopRefreshCostLabel_CN = {Text = "Cost"},
  LanguageConfig_SpecialSubplotTipsText_CN = {
    Text = [[
<Title:Dreamscape>
1. The following conditions must be met to proceed with the Dreamscape:
Complete the corresponding Investigation;
Consume 7 "Reality Verges" to unlock.
2. When the Dreamscape is within the limited-time event's welfare period, you can unlock it for free without consuming "Reality Verges". The investigation progress will be retained after the event ends.
3. Completing the Dreamscape investigation task for the first time grants a Pure Core.]]
  },
  LanguageConfig_SpecialSubplotTipsTitle_CN = {Text = "Rules"},
  LanguageConfig_SpecialSubplotTitle_CN = {Text = "Dreamscape"},
  LanguageConfig_SpecialTeamAssignTitle_CN = {
    Text = "Preset Team"
  },
  LanguageConfig_SpecialTeamBanTips_CN = {
    Text = "{s1} cannot participate in this investigation."
  },
  LanguageConfig_SpecialTeamPreset_CN = {Text = "Preset"},
  LanguageConfig_SpecialTeamTryOut_CN = {Text = "Trial"},
  LanguageConfig_Speicial_kuangre1_CN = {
    Text = "Entering the \"Command Frenzy\" state soon. Currently remaining: 3 Command Cards..."
  },
  LanguageConfig_Speicial_kuangre2_CN = {
    Text = "Entering the \"Command Frenzy\" state soon. Currently remaining: 2 Command Cards..."
  },
  LanguageConfig_Speicial_kuangre3_CN = {
    Text = "Entering the \"Command Frenzy\" state soon. Currently remaining: 1 Command Card..."
  },
  LanguageConfig_Speicial_kuangre4_CN = {
    Text = "Command Frenzy! Each Command Card played this turn costs +1 Arithmetica and generates +100 Aliemus."
  },
  LanguageConfig_SpiritualDeepenInsufficientMaterials_CN = {
    Text = "Insufficient Materials"
  },
  LanguageConfig_SpiritualDeepen_CN = {
    Text = "Gnostic Advance"
  },
  LanguageConfig_StageAchieveTaskGot_CN = {Text = "Achieved"},
  LanguageConfig_StageAchieveTaskNotGot_CN = {
    Text = "Not Achieved"
  },
  LanguageConfig_StageAchievementButton_CN = {
    Text = "Achievement ({s1}/{s2})"
  },
  LanguageConfig_StageChapterMorimens_CN = {
    Text = "Faded Legacy"
  },
  LanguageConfig_StageChapterMorimens_Full_CN = {
    Text = "Faded Legacy"
  },
  LanguageConfig_StageChapterStarsCameRight_CN = {
    Text = "Astral Reign"
  },
  LanguageConfig_StageChapterStarsCameRight_Full_CN = {
    Text = "Astral Reign"
  },
  LanguageConfig_StageCloseCountdownText_CN = {
    Text = "Closing in {s1}"
  },
  LanguageConfig_StageClosedText_CN = {
    Text = "Event Closed"
  },
  LanguageConfig_StageCopyUnlockDescFomat_CN = {
    Text = "To Unlock: {s1}"
  },
  LanguageConfig_StageHideRewardsButton_CN = {
    Text = "Hidden ({s1}/{s2})"
  },
  LanguageConfig_StageHighDifficultTipsContent_CN = {
    Text = [[
The road ahead is fraught with danger, hiding threats beyond human capability to overcome.
Prepare thoroughly and make every decision with care.
Pay tribute to those who dare to confront the darkness and the unknown.
May the Silver Key illuminate your path.]]
  },
  LanguageConfig_StageHighDifficultTipsTitle_CN = {Text = "Warning"},
  LanguageConfig_StageInitialStateContent_CN = {Text = "\"%s\": %s"},
  LanguageConfig_StageInitialStateTitle_1_CN = {Text = "Buffs"},
  LanguageConfig_StageInitialStateTitle_CN = {Text = "Debuffs"},
  LanguageConfig_StageMadnessDifficultTipsContent_CN = {
    Text = [[
The road ahead is fraught with danger, hiding threats beyond human capability to overcome.
Prepare thoroughly and make every decision with care.
Pay tribute to those who dare to confront the darkness and the unknown.
May the Silver Key illuminate your path.]]
  },
  LanguageConfig_StageMadnessDifficultTipsTitle_CN = {Text = "Warning"},
  LanguageConfig_StageOpenCountdownText_CN = {
    Text = "Unlocking after: {s1}"
  },
  LanguageConfig_StageRelicEmpty_CN = {
    Text = "No initial Relics for this stage"
  },
  LanguageConfig_StageRewardsTitle_CN = {
    Text = "Achievements"
  },
  LanguageConfig_StageUnlockCountdownText_CN = {
    Text = "Unlocking in {s1}d {s2}h"
  },
  LanguageConfig_StarRatingRules_CN = {
    Text = "Exploration in each stage is evaluated based on the number of turns in the boss battle, with a maximum of 3 stars per stage. Accumulating stars grants Silver Core rewards."
  },
  LanguageConfig_StateEffectDesc_CN = {
    Text = "State Description"
  },
  LanguageConfig_StateEffectDurationDesc_1_CN = {
    Text = "Effective this turn"
  },
  LanguageConfig_StateEffectDurationDesc_2_CN = {
    Text = "Effective this battle"
  },
  LanguageConfig_StateEffectDurationDesc_3_CN = {
    Text = "Effective this exploration"
  },
  LanguageConfig_StatusApplier1_CN = {
    Text = "Enemy<color=#bb646d> {s1} </color>"
  },
  LanguageConfig_StatusApplier2_CN = {
    Text = "Ally<color=#76aac8> {s1} </color>"
  },
  LanguageConfig_StatusApplier5_CN = {Text = ","},
  LanguageConfig_StoreAwakerAwake_CN = {
    Text = "Awakener Rouse"
  },
  LanguageConfig_StoreBuyCancel_CN = {Text = "Cancel"},
  LanguageConfig_StoreBuyConfirm_CN = {Text = "Confirm"},
  LanguageConfig_StoreEnchantmentCancel_CN = {Text = "Cancel"},
  LanguageConfig_StoreEnchantmentConfirmTitle_CN = {Text = "Engrave?"},
  LanguageConfig_StoreEnchantmentConfirm_CN = {Text = "Confirm"},
  LanguageConfig_StoreGiveBloodTitle_CN = {Text = "Perception"},
  LanguageConfig_StoreGiveBlood_CN = {
    Text = "Lose <color=#BB646D> {s1} </color> HP, gain {s2} Black Sigils."
  },
  LanguageConfig_StoreGoodsTypeEnchantment_CN = {Text = "Orison"},
  LanguageConfig_StoreGoodsTypeItem_CN = {Text = "Materials"},
  LanguageConfig_StoreGoodsTypeRelic_CN = {Text = "Relic"},
  LanguageConfig_StorePhiloStoneLack_CN = {
    Text = "Insufficient Black Sigils"
  },
  LanguageConfig_StoreReleaseNoAwaker_CN = {
    Text = "All Awakeners are Roused"
  },
  LanguageConfig_StoreReleaseTimesOut_CN = {
    Text = "Insufficient remaining attempts"
  },
  LanguageConfig_StoreRenewButton_CN = {
    Text = "Refreshes ({s1}/{s2})"
  },
  LanguageConfig_StoreRenewTimes_CN = {
    Text = "{s1} Attempts Left"
  },
  LanguageConfig_StoreRenewTitle_CN = {Text = "Refresh"},
  LanguageConfig_StoreSellCardCancel_CN = {Text = "Cancel"},
  LanguageConfig_StoreSellCardConfirm_CN = {Text = "Confirm"},
  LanguageConfig_StoreSellCardNoCard_CN = {
    Text = "No Command Cards available for sale"
  },
  LanguageConfig_StoreSellCardPrice_CN = {
    Text = "Gain Black Sigil ×{s1}"
  },
  LanguageConfig_StoreSellCardTimesOut_CN = {
    Text = "Insufficient remaining attempts"
  },
  LanguageConfig_StoreSellCardTitle_CN = {
    Text = "Sell a Command Card"
  },
  LanguageConfig_StoreSellCard_CN = {
    Text = "Sell a Command Card"
  },
  LanguageConfig_StoreSoldOut_CN = {
    Text = "This item is sold out"
  },
  LanguageConfig_StoreTitle_CN = {Text = "D-Mark"},
  LanguageConfig_StoreTitle_Sp_CN = {
    Text = "Special D-Mark"
  },
  LanguageConfig_StoryGuideTitle_CN = {
    Text = "Story Guide"
  },
  LanguageConfig_StoryItemTypeName_CN = {Text = "Story Item"},
  LanguageConfig_StoryLineTask_String_Available_CN = {Text = "Claim"},
  LanguageConfig_StoryLineTask_String_Received_CN = {Text = "Claimed"},
  LanguageConfig_StoryLine_EffectTip_CN = {
    Text = "View Terrain Effects and enemy information."
  },
  LanguageConfig_StoryLine_LockAdvance_CN = {
    Text = "Unlock {s3} when {s1} reaches {s2}"
  },
  LanguageConfig_StoryRole_Unlock_CN = {
    Text = "This storyline has not been unlocked yet."
  },
  LanguageConfig_StorylineGuide_0_CN = {
    Text = "We live to die."
  },
  LanguageConfig_StorylineGuide_10_CN = {
    Text = [[
Entropy is the ultimate conclusion. 
Nevertheless, there are those who refuse to abandon their defiance.]]
  },
  LanguageConfig_StorylineGuide_11_CN = {
    Text = [[
Dare not look upon the cosmos above. 
Dare not look upon the abyss within.]]
  },
  LanguageConfig_StorylineGuide_12_CN = {
    Text = "To dine is the first art we ever learn."
  },
  LanguageConfig_StorylineGuide_13_CN = {
    Text = "There are no answers in this boundless dream. It is time to wake up."
  },
  LanguageConfig_StorylineGuide_14_CN = {
    Text = "Upon the stage of fate, we never get to choose the roles we play."
  },
  LanguageConfig_StorylineGuide_15_CN = {
    Text = "O Travelers, pray walk gently into that snowy night. On the summit of voided wills, may you witness the end of a grand dream."
  },
  LanguageConfig_StorylineGuide_16_CN = {
    Text = "Suggested Translation"
  },
  LanguageConfig_StorylineGuide_17_CN = {
    Text = "Suggested Translation"
  },
  LanguageConfig_StorylineGuide_18_CN = {
    Text = "Suggested Translation"
  },
  LanguageConfig_StorylineGuide_19_CN = {
    Text = "Suggested Translation"
  },
  LanguageConfig_StorylineGuide_1_CN = {
    Text = [[
Step into Londinium's treacherous night mists, Keeper. 
Your journey begins here.]]
  },
  LanguageConfig_StorylineGuide_20_CN = {
    Text = "Suggested Translation"
  },
  LanguageConfig_StorylineGuide_2_CN = {
    Text = [[
Artists, madmen, ascetics, fools... This city is your gallery. 
Here, at the threshold of their tales, the waxen figures yearn for your arrival.]]
  },
  LanguageConfig_StorylineGuide_3_CN = {
    Text = "The snows of Rye loathe slaughter. \nShe waits for you, seeking only a trade. \nShe offers the secrets you crave most—for a price that is always cruel, yet always fair."
  },
  LanguageConfig_StorylineGuide_4_CN = {
    Text = [[
Remember. Fight for memory; die for memory. 
It is our gospel and our epitaph. 
Beyond memory, we possess nothing.]]
  },
  LanguageConfig_StorylineGuide_5_CN = {
    Text = [[
Before the stars fell, we prayed to the ocean: 
may the gentle tide carry us into slumber. 
May we return to our homeland's embrace, lost in a dream that never ends.]]
  },
  LanguageConfig_StorylineGuide_6_CN = {
    Text = "Chant now—the ancient King beholds His throne once more. \nHis sacred decree brings the Divine Realm \nto every soul of true faith."
  },
  LanguageConfig_StorylineGuide_7_CN = {
    Text = [[
Listen, pray, summon, proliferate. 
Submit to the loftiest ideals and the basest desires. 
As the All-Mother, She endures through chaos and fear.]]
  },
  LanguageConfig_StorylineGuide_8_CN = {
    Text = "The Eternal Lantern is lit. Its dim light illuminates the path to your final destination."
  },
  LanguageConfig_StorylineGuide_9_CN = {
    Text = "Give It your answer."
  },
  LanguageConfig_StrongerTitle_CN = {
    Text = "Complete \"Interludes\" to obtain materials and strengthen your Awakeners!"
  },
  LanguageConfig_StrongerWayTitle_CN = {
    Text = "Power-up Tips"
  },
  LanguageConfig_StrongerWay_CN = {
    Text = [[
Clear Chapter 1-2 Normal to unlock: "Dissolution Ruins," which provides Awakener development materials.
Clear Chapter 3-10 Normal to unlock: "Arcane Dominion," which provides Awakener skill upgrade materials.
Reach Keeper Level 15 to unlock Second Wheel of Destiny slot.
Reach Keeper Level 25 to unlock: "Verboten Covenant," which provides Covenant, enhancing Awakener abilities.]]
  },
  LanguageConfig_SubPlotAvgPreviewItemName_CN = {
    Text = "Story Recap: {s1}"
  },
  LanguageConfig_SubplotActivityRewardTimeTips_CN = {
    Text = [[

<GrayState:(Unlocking in {s1}d {s2}h)>]]
  },
  LanguageConfig_SubplotFreeTips_CN = {
    Text = "During the event, enjoy <WeaponEffect_Num:Free Access> to the following investigation content."
  },
  LanguageConfig_SubplotJumpButton_CN = {
    Text = "Investigate"
  },
  LanguageConfig_SuitPlanChoosenTitle_CN = {
    Text = "Select a Set"
  },
  LanguageConfig_SummonAutoDecomposeItem_CN = {
    Text = "Auto Converted"
  },
  LanguageConfig_SummonCountdown_CN = {
    Text = [[
Remaining:
{s1}]]
  },
  LanguageConfig_SummonDailyDiscount_CN = {
    Text = "1× Per Day"
  },
  LanguageConfig_SummonDailyRecommend_CN = {
    Text = "Today's Pick"
  },
  LanguageConfig_SummonExtraItem_CN = {Text = "Bonus"},
  LanguageConfig_SummonFirstDesc_CN = {
    Text = "Infinite Awakening Retries for Free!"
  },
  LanguageConfig_SummonFirstTitle_CN = {
    Text = "First-Time Limited"
  },
  LanguageConfig_SummonLimitDesc_CN = {Text = "Limited"},
  LanguageConfig_SummonNoCallbackTips_CN = {
    Text = "The previous awakening is still in progress. Please wait."
  },
  LanguageConfig_SummonOptionCountDesc_CN = {
    Text = "<space=0.2em><color=#e1e1e1>{s1}/{s2}</color> Selected"
  },
  LanguageConfig_SummonProbabilityUpDescFormat_CN = {
    Text = "<SummonOrange:\"{s1}\"> Rate-Up Banner!"
  },
  LanguageConfig_SummonRepetitiveAwaker_CN = {
    Text = "Duplicate Converted"
  },
  LanguageConfig_SummonRulesExtraTxt1_CN = {
    Text = "If you don't get enough rewards from regular attempts, the remaining will be compensated using bonus attempts."
  },
  LanguageConfig_SummonRulesExtraTxt2_CN = {
    Text = "Current additional compensations: {s1}"
  },
  LanguageConfig_SummonRulesTitle_CN = {
    Text = "Awakening Rules"
  },
  LanguageConfig_SummonSelectAwakeBtnTips_CN = {Text = "Select Now"},
  LanguageConfig_SummonSelectAwakePanelDesc_CN = {
    Text = [[
1. Chronos Mandate:
Select 1 Awakener from the available list for this Chronos Mandate Awakening Event.
2. Recommended Wheel of Destiny:
After selecting an Awakener, their recommended Wheel of Destiny is automatically chosen.
3. Awakening Rate-Up:
Each SSR obtained through Awakening has a 33.33% chance to be either the selected SSR Awakener or its recommended Wheel of Destiny (probability shared equally).
If the SSR obtained is not the selected Awakener or Wheel, the next SSR is guaranteed to be one of them.
If the same Rate-Up item (Awakener or Wheel) is obtained twice in a row, the next Rate-Up will be the other item.
4. Locked Selection:
Once an Awakener and Wheel are chosen, they cannot be changed for this event.]]
  },
  LanguageConfig_SummonSelectAwakerBtnUnClickTips_CN = {
    Text = "Please Select an Awakener First"
  },
  LanguageConfig_SummonSelectAwakerOwnedLabel_CN = {
    Text = "In Possession"
  },
  LanguageConfig_SummonTargetPoolNotSelectTips_CN = {
    Text = "Select a Wheel of Destiny to start Awakening"
  },
  LanguageConfig_SummonTrial_CN = {
    Text = "Awakener Trial"
  },
  LanguageConfig_SummonTripleLabel_CN = {Text = "×3"},
  LanguageConfig_SummonTypeText_0_CN = {
    Text = "Standard WoD Awakening"
  },
  LanguageConfig_SummonTypeText_10_CN = {
    Text = "Walks of All Life Awakening"
  },
  LanguageConfig_SummonTypeText_12_CN = {
    Text = "Fate-Defying Twins Awaken"
  },
  LanguageConfig_SummonTypeText_13_CN = {
    Text = "Realm Anchor Awakening"
  },
  LanguageConfig_SummonTypeText_14_CN = {
    Text = "Self-Select Character Awakening"
  },
  LanguageConfig_SummonTypeText_15_CN = {
    Text = "Fated Soiree: Triple Awakening"
  },
  LanguageConfig_SummonTypeText_16_CN = {
    Text = "Oathbound Oracle"
  },
  LanguageConfig_SummonTypeText_17_CN = {
    Text = "Myriad Self-Select Awakening"
  },
  LanguageConfig_SummonTypeText_1_CN = {
    Text = "WoD Event Awakening"
  },
  LanguageConfig_SummonTypeText_2_CN = {
    Text = "Character Event Awakening"
  },
  LanguageConfig_SummonTypeText_3_CN = {
    Text = "Reserved Awakening"
  },
  LanguageConfig_SummonTypeText_4_CN = {
    Text = "Reserved Awakening"
  },
  LanguageConfig_SummonTypeText_5_CN = {
    Text = "Standard Character Awakening"
  },
  LanguageConfig_SummonTypeText_6_CN = {
    Text = "Freshman Awakening Event"
  },
  LanguageConfig_SummonTypeText_7_CN = {
    Text = "Chronos Mandate Awakening"
  },
  LanguageConfig_SummonTypeText_8_CN = {
    Text = "Fated Soiree Awakening"
  },
  LanguageConfig_SummonTypeText_9_CN = {
    Text = "Novice Character Awakening"
  },
  LanguageConfig_SummonType_14SelectPanelDesc_CN = {
    Text = [[
1. Self-Select Character Awakening: Keepers can select 4 Awakeners from the available Awakener list in this period's Self-Select Character Awakening Event as the Rate-Up targets.
2. Awakening Rate-Up:
Each time an SSR is obtained through awakening, there is a 50% chance it will be one of the selected Rate-Up Awakeners for this period.
If the SSR obtained from this awakening is not one of the selected Rate-Up Awakeners for this period, the next SSR obtained through awakening will definitely be one of the selected Rate-Up Awakeners for this period.
3. Once the Rate-Up targets are selected, the targeted awakening targets cannot be changed for this period.]]
  },
  LanguageConfig_SummonType_14SelectTips_CN = {
    Text = "Select {s1} \"Faded Legacy\" Limited Awakeners"
  },
  LanguageConfig_SummonType_14SelectTitle_CN = {
    Text = "Select {s1} Designated Awakeners"
  },
  LanguageConfig_SummonType_14SelectUpTips_CN = {
    Text = "{s1} Rate-Up Awakeners Selected"
  },
  LanguageConfig_SummonType_14SummonDesc1_CN = {
    Text = "<SummonOrange:{s1} Awakeners of Choice> Rate-Up Banner"
  },
  LanguageConfig_SummonType_14SummonDesc2_CN = {
    Text = "Cannot be changed once selected"
  },
  LanguageConfig_SummonType_17FinishSelect_CN = {
    Text = "Confirm Selection"
  },
  LanguageConfig_SummonType_17SelectPanelDesc_CN = {
    Text = [[
1. Myriad Self-Select Awakening: Keepers can select 5 Awakeners from the list of available Awakeners in this period's Myriad Self-Select Awakening event. The selected Awakeners and their recommended Wheels of Destiny will serve as the SSR list for this Awakening Event.
2. Each time an SSR is obtained through Awakening, there is a 100% probability it will be one of the selected Awakeners or their recommended Wheels of Destiny for this period.
3. Once the Rate-Up targets are selected, the targeted Awakening objects cannot be changed for this period.]]
  },
  LanguageConfig_SummonType_17SelectTips_CN = {
    Text = "Select {s1} limited \"Astral Reign\" Awakeners"
  },
  LanguageConfig_SummonType_17SelectTitle_CN = {
    Text = "Select 1 {s1} Awakener"
  },
  LanguageConfig_SummonType_17SelectType_1_CN = {Text = "Assault"},
  LanguageConfig_SummonType_17SelectType_2_CN = {Text = "Warden"},
  LanguageConfig_SummonType_17SelectType_3_CN = {Text = "Chorus"},
  LanguageConfig_SummonType_17SelectType_4_CN = {Text = "Male"},
  LanguageConfig_SummonType_17SelectType_5_CN = {Text = "Female"},
  LanguageConfig_SummonType_17SelectedDesc_CN = {
    Text = "Awakeners & WoDs Selected"
  },
  LanguageConfig_SummonType_17SelectedTips_CN = {
    Text = "{s1} selected"
  },
  LanguageConfig_SummonType_17SelectionProgress_CN = {
    Text = "{s1}/{s2} selected"
  },
  LanguageConfig_SummonType_17SummonDesc1_CN = {
    Text = "<SummonOrange:Self-Select> the Awakening SSR List!"
  },
  LanguageConfig_SummonType_17SummonDesc2_CN = {
    Text = "Cannot be changed once selected"
  },
  LanguageConfig_Summon_Detail_Btn_CN = {Text = "View"},
  LanguageConfig_Summon_DrawOnce_Btn_CN = {Text = "Awaken ×1"},
  LanguageConfig_Summon_DrawTenTimes_Btn_CN = {Text = "Awaken ×5"},
  LanguageConfig_Summon_Free_CN = {Text = "Free"},
  LanguageConfig_Summon_History_Btn_CN = {Text = "History"},
  LanguageConfig_Summon_LongDesc_Text1_CN = {
    Text = "The following content has increased drop rates!"
  },
  LanguageConfig_Summon_LongDesc_Text2_CN = {
    Text = "The listed SSR items make up 50% of all SSR drop rates."
  },
  LanguageConfig_Summon_LongDesc_Text3_CN = {
    Text = "The listed SR items make up 50% of all SR drop rates."
  },
  LanguageConfig_Summon_RateDesc_Btn_CN = {Text = "Details"},
  LanguageConfig_Summon_RateDesc_Tab_ItemList_CN = {Text = "Inventory"},
  LanguageConfig_Summon_RateDesc_Tab_LongDesc_CN = {
    Text = "Probability Description"
  },
  LanguageConfig_Summon_RateDesc_Tab_UPItem_CN = {
    Text = "Rate-Up Item"
  },
  LanguageConfig_Summon_RateList_Text1_CN = {
    Text = "List of Items:"
  },
  LanguageConfig_Summon_RateList_Text2_CN = {
    Text = "(If neither Rate-Up nor Guarantee triggered, all Awakeners or WoD share the same base probability.)"
  },
  LanguageConfig_Summon_ReselectTimes_CN = {
    Text = "Rerolls: {s1}/{s2}"
  },
  LanguageConfig_Summon_Reselect_Btn_CN = {Text = "Reawaken"},
  LanguageConfig_Summon_SchoolSelected_CN = {
    Text = "Current Selection: {s1}"
  },
  LanguageConfig_Summon_School_DetailTitle_CN = {
    Text = "Realm Characteristics:"
  },
  LanguageConfig_Summon_School_Difficulty_CN = {Text = "Difficulty"},
  LanguageConfig_Summon_SelectSchoolTips_CN = {
    Text = "You must first select a Realm"
  },
  LanguageConfig_Summon_SelectSchool_CN = {Text = "Realms"},
  LanguageConfig_Summon_SelectSchool_Tips_CN = {
    Text = "Select a Realm here"
  },
  LanguageConfig_Summon_SelectWeapon_CN = {Text = "WoDs"},
  LanguageConfig_Summon_SelectWeapon_Tips_CN = {
    Text = "Select a WoD here"
  },
  LanguageConfig_Summon_Select_Btn_CN = {Text = "Select"},
  LanguageConfig_Summon_Shop_Btn_CN = {Text = "Redeem"},
  LanguageConfig_Summon_Str_Free_CN = {
    Text = "Free Try ×1"
  },
  LanguageConfig_Summon_Tab_Type0_CN = {
    Text = "Standard Awakening"
  },
  LanguageConfig_Summon_Tab_Type1_CN = {
    Text = [[
Standard
WoD Awakening]]
  },
  LanguageConfig_Summon_Tab_Type2_CN = {
    Text = [[
Standard
Character Awakening]]
  },
  LanguageConfig_Summon_Time_Remain1_CN = {Text = "{s1} days"},
  LanguageConfig_Summon_Times_Left_CN = {
    Text = "Closes after {s1} Awakenings"
  },
  LanguageConfig_SuperUltlSkillName_CN = {
    Text = "Over-Exaltation"
  },
  LanguageConfig_SweepRuleTxt_CN = {
    Text = [[
<Title:Reenact>
Reenacting allows you to instantly receive the task rewards for that stage.
Each reenactment requires consuming an amount of Menophin or reward attempts equivalent to what is needed for investigation.
<Title:Unlock Conditions>
The conditions to unlock reenactment vary for different stages. When locked, the Keeper can view hints for unlocking in the reenactment pop-up.]]
  },
  LanguageConfig_SweepTipsAllTasksNotClearTxt_CN = {
    Text = "After clearing, reach 100% completion of \"Achievement Rewards\" to unlock."
  },
  LanguageConfig_SweepTipsNotThreeStarTxt_CN = {
    Text = "Unlock upon achieving a three-star investigation rating."
  },
  LanguageConfig_SweepTipsUnopenTxt_CN = {
    Text = "Unlock Reenact after completing the challenge."
  },
  LanguageConfig_SystemPreset_CN = {
    Text = "Story Preset"
  },
  LanguageConfig_TDJMMainDia1_CN = {
    Text = "Darkness brings eternal sin, but the Lightbearer shall save us all."
  },
  LanguageConfig_TDJMMainDia2_CN = {
    Text = "Flock to the light, be judged, and fall."
  },
  LanguageConfig_TDJZMainDia1_CN = {
    Text = "The eternal night is approaching. Flock to the light for redemption."
  },
  LanguageConfig_TagRemaining_CN = {Text = "Remaining"},
  LanguageConfig_TalentActivationConditionPrompt_CN = {
    Text = "Activation Conditions Must Be Met"
  },
  LanguageConfig_TalentActivationConditions_CN = {
    Text = "Activation Conditions"
  },
  LanguageConfig_TalentExtraFavor_CN = {
    Text = "{s1} (+{s2})"
  },
  LanguageConfig_TalentTab_ALL_CN = {Text = "All"},
  LanguageConfig_TalentUpgradeConditionPrompt_CN = {
    Text = "Upgrade Conditions Must Be Met"
  },
  LanguageConfig_TalentUpgradeConditions_CN = {
    Text = "Upgrade Conditions"
  },
  LanguageConfig_TalentUpgradeInsufficientMaterial_CN = {
    Text = "Insufficient Materials"
  },
  LanguageConfig_TapToSummon_CN = {
    Text = "Insert the Silver Key"
  },
  LanguageConfig_TaskAvgUnlockStr_CN = {
    Text = "Story Unlocked"
  },
  LanguageConfig_TaskAward_Btn_Completed_CN = {Text = "Claim"},
  LanguageConfig_TaskModule_btn_reward_CN = {Text = "Claim"},
  LanguageConfig_TaskNpc_001_CN = {
    Text = "There are available mission rewards."
  },
  LanguageConfig_TaskType_Appoint_Battle_CN = {Text = "Battle"},
  LanguageConfig_TaskType_Appoint_Dispatch_CN = {Text = "Dispatch"},
  LanguageConfig_Task_AchievementLabel_CN = {
    Text = "Achievement Tags"
  },
  LanguageConfig_Task_Achievement_Finished_CN = {
    Text = "<color=#359bb1>{s1}</color> Achievements Completed"
  },
  LanguageConfig_Task_Appoint_AcountLvUpTips_CN = {
    Text = "Simultaneous Assignments: <TipsHighlightText_1:{s1} >."
  },
  LanguageConfig_Task_Appoint_AllFinished_CN = {
    Text = "All daily assignments have been complete!"
  },
  LanguageConfig_Task_Appoint_Battle_Award_CN = {
    Text = "Quest Rewards"
  },
  LanguageConfig_Task_Appoint_Battle_EnemyInfo_CN = {
    Text = "Battle Overview"
  },
  LanguageConfig_Task_Appoint_Battle_NeedTime_CN = {
    Text = "Immediately"
  },
  LanguageConfig_Task_Appoint_Battle_Select_CN = {
    Text = "Go to Battle"
  },
  LanguageConfig_Task_Appoint_Cannot_GetNewApppoint_CN = {
    Text = "Daily assignment limit reached"
  },
  LanguageConfig_Task_Appoint_Level_CN = {
    Text = "Assignment Level: {s1} (Deprecated)"
  },
  LanguageConfig_Task_Appoint_Newer_Tips_CN = {
    Text = "Refresh after completing all tasks."
  },
  LanguageConfig_Task_Appoint_NonExistent_CN = {
    Text = "Task Has Been Refreshed"
  },
  LanguageConfig_Task_Appoint_Refresh_CN = {
    Text = "Refresh (Deprecated)"
  },
  LanguageConfig_Task_Appoint_Refresh_Free_CN = {
    Text = "Free Refresh (Deprecated)"
  },
  LanguageConfig_Task_Appoint_Refresh_NoTaskToRefresh_CN = {
    Text = "No Tasks Available to Refresh (Deprecated)"
  },
  LanguageConfig_Task_Appoint_Refresh_NotAvailable_CN = {
    Text = "Daily assignment limit reached. Cannot refresh."
  },
  LanguageConfig_Task_Appoint_Refresh_NotEnoughItem_CN = {
    Text = "Insufficient Silver (Deprecated)"
  },
  LanguageConfig_Task_Appoint_Refresh_TimeLeft_CN = {
    Text = "Refresh after {s1}"
  },
  LanguageConfig_Task_Appoint_Rules_CN = {
    Text = [[
<Title:[Assignment Rules]>
Keepers can assign Awakeners to Investigation or Research tasks, earning corresponding rewards upon completion.
Dispatch is successful only when the total assignment level meets the task requirements. Each task allows up to 4 Awakeners to be assigned simultaneously.
For every 20 levels above the task requirement, an additional reward is granted.
Each Awakener can only undertake one assignment at a time. Canceling a task releases the Awakener quickly but forfeits the rewards for that task.
When a Keeper Level reaches 20/30/40/50/60, the number of assignable tasks +1.
Note: Awakeners in their Genesis form cannot be assigned.]]
  },
  LanguageConfig_Task_Appoint_TimesLeft_CN = {
    Text = "Assignment Limit: {s1}/{s2}"
  },
  LanguageConfig_Task_Appoint_Unclaimed_Toomuch_CN = {
    Text = "Too many unclaimed reward quests. Please claim some first."
  },
  LanguageConfig_Task_Career_Btn_Last_CN = {Text = "Previous"},
  LanguageConfig_Task_Career_Btn_Next_CN = {Text = "Next"},
  LanguageConfig_Task_Career_LastChapter_Tips_CN = {
    Text = "This is already the first group"
  },
  LanguageConfig_Task_Career_NextChapter_Tips_CN = {
    Text = "Complete all tasks to unlock the next group"
  },
  LanguageConfig_Task_Career_Parent_Pickup_Tips_CN = {
    Text = "Available after completing all tasks on the right."
  },
  LanguageConfig_Task_Career_Progress_CN = {
    Text = "Current Progress: {s1}/{s2}"
  },
  LanguageConfig_Task_Daily_Desc_CN = {
    Text = "Complete Daily Tasks to get Silvers and Keeper EXP."
  },
  LanguageConfig_Task_Daily_Name_CN = {
    Text = "Daily Tasks"
  },
  LanguageConfig_Task_Dispatch_AwakerState_CN = {Text = "On Duty..."},
  LanguageConfig_Task_Dispatch_Awakers_CN = {
    Text = "Deploy Awakener"
  },
  LanguageConfig_Task_Dispatch_Callback_CN = {Text = "Recall"},
  LanguageConfig_Task_Dispatch_Callback_CancelBtn_CN = {Text = "Cancel"},
  LanguageConfig_Task_Dispatch_Callback_ConfirmBtn_CN = {Text = "Confirm"},
  LanguageConfig_Task_Dispatch_Callback_Desc1_CN = {
    Text = "Recall the currently dispatched team?"
  },
  LanguageConfig_Task_Dispatch_Callback_Desc2_CN = {
    Text = "Deployed Awakeners"
  },
  LanguageConfig_Task_Dispatch_Callback_Desc3_CN = {
    Text = "Note: You'll get no rewards."
  },
  LanguageConfig_Task_Dispatch_Callback_Title_CN = {Text = "Recall"},
  LanguageConfig_Task_Dispatch_DispatchingTips_CN = {
    Text = "This Awakener is already performing another task."
  },
  LanguageConfig_Task_Dispatch_Essential_Cond_CN = {
    Text = "Prerequisites"
  },
  LanguageConfig_Task_Dispatch_Extra_Award_CN = {
    Text = "Extra Rewards (Deprecated)"
  },
  LanguageConfig_Task_Dispatch_Extra_Cond_CN = {
    Text = "Bonus Conditions (Deprecated)"
  },
  LanguageConfig_Task_Dispatch_FinishedTips_CN = {
    Text = "This task has been completed and cannot be recalled."
  },
  LanguageConfig_Task_Dispatch_Hour_CN = {
    Text = "{s1}h {s2}m"
  },
  LanguageConfig_Task_Dispatch_LeftTime_CN = {
    Text = "Remaining [to Be Deleted]"
  },
  LanguageConfig_Task_Dispatch_Level_Tips_CN = {
    Text = "Total Level: {s1}"
  },
  LanguageConfig_Task_Dispatch_Minute_CN = {
    Text = "{s1} Minutes"
  },
  LanguageConfig_Task_Dispatch_NeedTime_CN = {
    Text = "Requires {s1}h"
  },
  LanguageConfig_Task_Dispatch_NeedTime_Min_CN = {
    Text = "Takes {s1} Minutes"
  },
  LanguageConfig_Task_Dispatch_Second_CN = {Text = "{s1}s"},
  LanguageConfig_Task_Dispatch_SelectConfirm_CN = {Text = "Confirm"},
  LanguageConfig_Task_Dispatch_Select_CN = {Text = "Deploy"},
  LanguageConfig_Task_Dispatch_Select_Condition_NotMeet_CN = {
    Text = "To dispatch team, make sure it meets the required conditions first."
  },
  LanguageConfig_Task_Dispatch_Select_Null_CN = {
    Text = "You must assign at least 1 Awakener."
  },
  LanguageConfig_Task_Dispatch_SpeedUp_CN = {
    Text = "Speed Up (Deprecated)"
  },
  LanguageConfig_Task_Dispatch_SpeedUp_Free_CN = {
    Text = "Free (Deprecated)"
  },
  LanguageConfig_Task_Dispatch_SpeedUp_NotEnoughItem_CN = {
    Text = "Insufficient Speed-Up Vouchers (Deprecated)"
  },
  LanguageConfig_Task_Dispatch_TeamNum_CN = {
    Text = "Assigned teams: {s1}/{s2}"
  },
  LanguageConfig_Task_Dispatch_TeamNum_NotEnough_CN = {
    Text = "Insufficient available teams"
  },
  LanguageConfig_Task_GoldShop_Rules_CN = {
    Text = [[
<Title:[Golden Ticket Exchange Rules]>
The Golden Ticket Exchange Shop resets daily at 9:00 GMT+8.
The Keeper can spend a certain number of Rose Scrips to refresh the inventory of the Golden Ticket Exchange Shop.
Manual refresh is limited to a maximum of 5 times, with an increasing cost in Rose Scrips.
As the Keeper Level increases, items in the Exchange Shop will be upgraded and new content will be unlocked.]]
  },
  LanguageConfig_Task_Module_Btn_CN = {
    Text = "Mission Entry"
  },
  LanguageConfig_Task_State_Completed_CN = {Text = "Completed"},
  LanguageConfig_Task_State_Ongoing_CN = {
    Text = "In Progress"
  },
  LanguageConfig_Task_State_Received_CN = {
    Text = "Rewards Claimed"
  },
  LanguageConfig_Task_SubTab_Achievement_CN = {
    Text = "Achievements"
  },
  LanguageConfig_Task_Tab_Achievement_CN = {
    Text = "Achievements"
  },
  LanguageConfig_Task_Tab_Appoint_CN = {
    Text = "Assignments"
  },
  LanguageConfig_Task_Tab_Career_CN = {
    Text = "Mission Report"
  },
  LanguageConfig_Task_Tab_Daily_CN = {Text = "Schedule"},
  LanguageConfig_Task_Tips_ToReceive_CN = {Text = "Available"},
  LanguageConfig_TeamAssistAwakerStepDown_CN = {
    Text = "Support Awakener has been withdrawn."
  },
  LanguageConfig_TeamAverageLevel_CN = {
    Text = "Average Team Level"
  },
  LanguageConfig_TeamFormation_CN = {Text = "Lineup"},
  LanguageConfig_TeamNeedFightAwakerTips_CN = {
    Text = "{s1} must be deployed for this investigation."
  },
  LanguageConfig_TeamRecommendLevel_CN = {
    Text = "Rec. Lv: {s1}"
  },
  LanguageConfig_TeamSchoolRequired_CN = {Text = "Require:"},
  LanguageConfig_TeamSkillStrength_CN = {
    Text = "Skill Strength"
  },
  LanguageConfig_TeamTitleText_CN = {Text = "Lineup"},
  LanguageConfig_TeamTrinketStrength_CN = {
    Text = "Covenant Strength"
  },
  LanguageConfig_TeamTypeTips_Atk_CN = {
    Text = "The team is missing an Assault Awakener."
  },
  LanguageConfig_TeamTypeTips_Auxiliary_CN = {
    Text = "The team is missing a Chorus Awakener."
  },
  LanguageConfig_TeamTypeTips_Def_CN = {
    Text = "The team is missing a Warden Awakener."
  },
  LanguageConfig_TeamWeaponStrength_CN = {
    Text = "WoD Strength"
  },
  LanguageConfig_TeamWipe_CN = {
    Text = "Team Wipe!!!"
  },
  LanguageConfig_Team_CN = {Text = "Team"},
  LanguageConfig_Team_Card_Str_Nill_Overview_CN = {
    Text = "Please place a character into the lineup"
  },
  LanguageConfig_Team_Occupation_Tips_CN = {
    Text = "Realm Legacy"
  },
  LanguageConfig_Team_Str_Nill_Actor_CN = {
    Text = "No Awakeners"
  },
  LanguageConfig_TentacleModeSwitch1_CN = {
    Text = "\"Surging Tides\" is already in use. Please select other stances."
  },
  LanguageConfig_TentacleModeSwitch2_CN = {
    Text = "Current Permanent Tentacle count is insufficient. Cannot switch to \"Raging Waves\""
  },
  LanguageConfig_TentacleModeSwitch3_CN = {
    Text = "\"Tranquil Sea\" on cooldown. {s1} turns remaining"
  },
  LanguageConfig_TentacleModeSwitch4_CN = {
    Text = "\"Raging Waves\" on cooldown. {s1} turns remaining"
  },
  LanguageConfig_TentacleModeSwitchCondString_CN = {
    Text = "Cannot Select"
  },
  LanguageConfig_TentacleModeSwitchCondTips_CN = {
    Text = "Already switched Tentacle Stance this turn"
  },
  LanguageConfig_TentacleModeSwitchNew_CN = {
    Text = "Current Stance"
  },
  LanguageConfig_TentacleModeSwitchTips_CN = {
    Text = "Select Tentacle Stance"
  },
  LanguageConfig_TentacleOverflow_CN = {Text = "Overflow"},
  LanguageConfig_TentaclesTips_CN = {
    Text = "Tentacle DMG +{s1}"
  },
  LanguageConfig_TextActOpenTime_CN = {
    Text = "\"s1\" will be available after {s2}."
  },
  LanguageConfig_TextAlreadyReceivedAwaker_CN = {
    Text = "Awakened: {s1}"
  },
  LanguageConfig_TextAlreadyReceivedWeapon_CN = {
    Text = "Claimed: {s1}"
  },
  LanguageConfig_TextAlreadyReceived_CN = {Text = "Claimed"},
  LanguageConfig_TextBanTitle_CN = {Text = "Blacklist"},
  LanguageConfig_TextBan_CN = {Text = "Block"},
  LanguageConfig_TextBanned_CN = {Text = "Blocked"},
  LanguageConfig_TextBossProgress_CN = {
    Text = "Progress: {s1}<color=#A7B9C3>/{s2}</color>"
  },
  LanguageConfig_TextCancelBan_CN = {Text = "Unblock"},
  LanguageConfig_TextComma_CN = {Text = ","},
  LanguageConfig_TextEmptyBan_CN = {
    Text = "No Blacklist"
  },
  LanguageConfig_TextEventNotFinished_CN = {
    Text = "Clear \"{s1}\""
  },
  LanguageConfig_TextFightBoss_CN = {
    Text = "Stellar Requiem"
  },
  LanguageConfig_TextUnlockEvent_CN = {
    Text = "Clear \"{s1}\""
  },
  LanguageConfig_Text_Discount_Unlock_CN = {
    Text = "Limited-Time Offer"
  },
  LanguageConfig_Text_Enter_Plot_CN = {
    Text = "Enter Story Mode"
  },
  LanguageConfig_Text_Unlock_CN = {Text = "Unlock"},
  LanguageConfig_TheNth_CN = {Text = "Rank {s1}"},
  LanguageConfig_ThisWeek_CN = {Text = "This Week"},
  LanguageConfig_Ticket_Countdown_Str_CN = {
    Text = "Restore 1 Certificate after {s1}"
  },
  LanguageConfig_Ticket_Revert_Btn_Return_CN = {Text = "Cancel"},
  LanguageConfig_Ticket_Revert_Btn_Sure_CN = {Text = "Confirm"},
  LanguageConfig_Ticket_Revert_Time_Tips_CN = {
    Text = "Restores 1 per hour"
  },
  LanguageConfig_TimeFormatYMDHm2_CN = {
    Text = "{s1}/{s2}, {s3}:{s4}"
  },
  LanguageConfig_TimeFormatYMDHm_CN = {
    Text = "{s1}/{s2}/{s3}, {s4}hrs {s5}min"
  },
  LanguageConfig_TimeSettleStr_CN = {
    Text = "Settle after {s1}"
  },
  LanguageConfig_TimeoutText_CN = {Text = "Timed Out"},
  LanguageConfig_Tip_Ability_CN = {
    Text = [[
<CardTip:Ability>
Every Awakener possesses powerful abilities that can be unlocked in the Shop and Camp.]]
  },
  LanguageConfig_Tip_Rune_CN = {
    Text = [[
<CardTip:Orison>
Can be embedded in any card except Ability Cards, adding the Orison Effect. Each card can have up to 1 Orison.]]
  },
  LanguageConfig_Tip_TemporaryStrength_CN = {
    Text = [[
<CardTip:Temporary STR>
Increases DMG dealt. Lose Temporary STR at the end of your turn.]]
  },
  LanguageConfig_TipsAwakerEquip_CN = {
    Text = "{s1} Equipped"
  },
  LanguageConfig_TipsOriginTitle_CN = {Text = "Source"},
  LanguageConfig_TipsRefineLevel_CN = {
    Text = "Ascension {s1}"
  },
  LanguageConfig_TitleRate_CN = {
    Text = "Probability"
  },
  LanguageConfig_TitleRewardItems_CN = {
    Text = "Reward Item"
  },
  LanguageConfig_TitleReward_CN = {Text = "Rewards"},
  LanguageConfig_Today_CN = {Text = "This Week"},
  LanguageConfig_TopBarItemTypeName_CN = {
    Text = "Common Currency"
  },
  LanguageConfig_TotalNumWins_CN = {
    Text = "Total Victories"
  },
  LanguageConfig_TotallyNumb_CN = {
    Text = "Entirely Paralyzed!"
  },
  LanguageConfig_TrialActivityRewardTips_CN = {
    Text = "Trial Rewards"
  },
  LanguageConfig_TrinketApplyingToSuitPlan_CN = {Text = "Applied"},
  LanguageConfig_TrinketAutoRefineProgress_CN = {
    Text = "Auto-Transcription in progress, currently at {s1} time"
  },
  LanguageConfig_TrinketAutoRefineStopByGetTargetAttr_CN = {
    Text = [[
Covenant Auto-Transcription target achieved!
<size=40>Total transcribes: {s1}</size>]]
  },
  LanguageConfig_TrinketAutoRefineStopByMaterialNotEnough_CN = {
    Text = "{s1} Transcriptions complete."
  },
  LanguageConfig_TrinketAutoRefineStopByMaxTimeLimit_CN = {
    Text = "100 Transcriptions complete."
  },
  LanguageConfig_TrinketAutoRefine_CN = {
    Text = [[
<Title:Auto-Transcription>
Auto-Transcription can be performed up to 100 times if materials are sufficient.
During Auto-Transcription, if a transcription result contains 1 unlocked attribute with intensity 8, Auto-Transcription will stop.
Auto-Transcription will stop when materials are insufficient.
<Title:Skip>
During Auto-Transcription, each transcription result will be displayed, and you can choose to skip the transcription process. After skipping, the final result of Auto-Transcription will be displayed directly.]]
  },
  LanguageConfig_TrinketAutoSelectTips_CN = {
    Text = "Auto-Select: Prioritize lower-quality, lower-level Covenants as materials"
  },
  LanguageConfig_TrinketBatchUnbindComingSoon_CN = {
    Text = "Unbind All function coming soon"
  },
  LanguageConfig_TrinketBatchUnbindTitle_CN = {Text = "Unbind All"},
  LanguageConfig_TrinketBindBonusDesc_CN = {
    Text = "After binding, the Covenant's main attribute is increased by an additional {s1}!"
  },
  LanguageConfig_TrinketBindNoneSelectedTips_CN = {
    Text = "No Covenant available to Bind. Please select at least one."
  },
  LanguageConfig_TrinketBindRuleDesc_CN = {
    Text = [[
<Title:Covenant Binding>
Keepers can now bind Covenants to Awakeners.
Each Awakener has 6 binding slots (one Covenant per slot).
Once bound, the Covenant's primary attribute is increased by 50%.
Bound Covenants will not appear in your Inventory or the Alchemy system.
If an Awakener has no Covenant equipped in a lineup or Support slot, their bound Covenant will be automatically equipped.
Upgrading a bound Covenant will not unbind it; its boosted attributes will update automatically.

<Title:Covenant Unbind>
To change or remove a bind, use the unbind option on the Covenant Bind screen.
Unbinding a single slot costs 10 Covenants of the same type (any slot position can be used as cost).]]
  },
  LanguageConfig_TrinketBindSuccessTips_CN = {
    Text = "Covenant Bound Successfully"
  },
  LanguageConfig_TrinketBind_CN = {Text = "Bind"},
  LanguageConfig_TrinketChangeBindSuccessTips_CN = {
    Text = "Covenant Binding Modified Successfully"
  },
  LanguageConfig_TrinketChangeBind_CN = {Text = "Bind"},
  LanguageConfig_TrinketChooseForRecast_CN = {
    Text = "Choose a Covenant to reprint."
  },
  LanguageConfig_TrinketChooseLimited_CN = {
    Text = "Maximum number of Covenants selected."
  },
  LanguageConfig_TrinketChoosenPartTitle_CN = {Text = "Parts"},
  LanguageConfig_TrinketChoosenSuitTitle_CN = {Text = "Plan"},
  LanguageConfig_TrinketChoosenTitle_CN = {
    Text = "Select Covenant"
  },
  LanguageConfig_TrinketCompletionRate_CN = {Text = "Completion"},
  LanguageConfig_TrinketContrast_CN = {Text = "Compare"},
  LanguageConfig_TrinketConversionLockOneOption_CN = {
    Text = "Consume \"{s1}\" to make up for the remaining cost"
  },
  LanguageConfig_TrinketConversionNewEnries_CN = {
    Text = "New Substats"
  },
  LanguageConfig_TrinketConversionOriEnries_CN = {
    Text = "Original Substats"
  },
  LanguageConfig_TrinketConversionReplace_CN = {Text = "Replace"},
  LanguageConfig_TrinketConversionRuleTitle_CN = {Text = "Rules"},
  LanguageConfig_TrinketConversionRule_CN = {
    Text = [[
<Title:Transcription>
Transcription can change the type and value of Covenant Substats, with no effect on the type and value of the Mainstat.
During transcription, the types of Substats can overlap with the Mainstat, and the types of Substats can also overlap with each other.
During transcription, Substats will receive different strengths in their values.
After unlocking Covenant Transcription, any newly obtained Covenants by the Keeper will be automatically transcribed once free of charge.

<Title:Locking>
During transcription, if certain Substats need to be preserved, you can click the lock button next to the Substat to lock it; the types and values of locked Substats will be preserved during transcription.
Up to two Substats can be locked simultaneously.
Locking one Substat requires an additional cost of "Covenant Remnant"*20; locking two Substats requires an additional cost of "Remembrance Quill"*10.
When choosing to lock one attribute, you can check "Consume Remembrance Quills to Supplement Remnants"; if checked, if the current "Covenant Remnant" is insufficient, the corresponding number of Remembrance Quills will be consumed automatically to proceed with the transcription.]]
  },
  LanguageConfig_TrinketConversion_CN = {Text = "Transcribe"},
  LanguageConfig_TrinketCopyRules_CN = {
    Text = [[
1. You can obtain a Covenant after clearing the stages in the Verboten Covenant!
2. Stages with different recommended levels yield different amounts of Covenants.
 A stage with a recommended level of 25 grants 1 Covenant.
 A stage with a recommended level of 35 grants 2 Covenants.
 A stage with a recommended level of 45 grants 3 Covenants.
3. Unlock Reenact after completing the stage challenge, which allows you to immediately receive the task rewards for that stage. Each Reenact consumes an amount of Menophin equivalent to what is required for an Investigation.
4. For each chapter of the Investigation Event cleared, a Covenant stage is unlocked.
5. If you achieve a three-star clear on a high-difficulty stage, the progress for lower-difficulty stages will be automatically marked as a three-star clear.]]
  },
  LanguageConfig_TrinketDecomposeEmptyTips_CN = {
    Text = "No Covenants available to dismantle."
  },
  LanguageConfig_TrinketDecomposeTitle_CN = {
    Text = "Covenant Dismantle"
  },
  LanguageConfig_TrinketEmptyStateTips_CN = {
    Text = "No Covenant of the selected part"
  },
  LanguageConfig_TrinketEntriesNone_CN = {
    Text = "No attributes"
  },
  LanguageConfig_TrinketEquipped_CN = {Text = "Equipped"},
  LanguageConfig_TrinketFilterMainAttrTitle_CN = {Text = "Mainstat"},
  LanguageConfig_TrinketFilterPartTitle_CN = {Text = "Position"},
  LanguageConfig_TrinketFilterSubAttrTitle_CN = {Text = "Substat"},
  LanguageConfig_TrinketFilterSuitTitle_CN = {Text = "Set"},
  LanguageConfig_TrinketGetNewEntries_CN = {
    Text = "Transcribe to roll new Substats"
  },
  LanguageConfig_TrinketInvalidPrompt_CN = {
    Text = "<Block:{s1}><Damage:The 6-piece set bonus is a Team Unique effect and cannot be stacked. This effect is currently active on <Block:{s2}>, and therefore it is not active here.>"
  },
  LanguageConfig_TrinketIsLocked_CN = {
    Text = "Covenant is locked."
  },
  LanguageConfig_TrinketLevelUpTips_1_CN = {
    Text = "Add {s1} New Bonus <plural value=\"{s1}\" singular=\"Attribute\" plural=\"Attributes\">"
  },
  LanguageConfig_TrinketLevelUpTips_2_CN = {
    Text = "Randomly Enhance {s1} Bonus Stats"
  },
  LanguageConfig_TrinketLockedCannotSelectTips_CN = {
    Text = "Covenant is locked and cannot be selected"
  },
  LanguageConfig_TrinketMaterialNotEnough_CN = {
    Text = "Insufficient"
  },
  LanguageConfig_TrinketMaterialTypeName_CN = {
    Text = "Covenant Materials"
  },
  LanguageConfig_TrinketMustChooseThree_CN = {
    Text = "At least 3 Covenants are required to reprint."
  },
  LanguageConfig_TrinketPlsSelect_CN = {
    Text = "Select Covenant"
  },
  LanguageConfig_TrinketStow_CN = {Text = "Collapse"},
  LanguageConfig_TrinketStrengCostItemNotEnoughTips_CN = {
    Text = "Insufficient Thousand Faces Seal"
  },
  LanguageConfig_TrinketStrengthNeed_CN = {Text = "Requires"},
  LanguageConfig_TrinketStrengthTitle_CN = {
    Text = "Covenant Details"
  },
  LanguageConfig_TrinketStrengthenEmptyStateTips_1_CN = {
    Text = "No unequipped Covenants or Material items"
  },
  LanguageConfig_TrinketStrengthenEmptyStateTips_2_CN = {
    Text = "No unequipped Wheel of Destiny"
  },
  LanguageConfig_TrinketStrengthenItemNum_1_CN = {
    Text = "Covenant {s1}"
  },
  LanguageConfig_TrinketStrengthenItemNum_2_CN = {
    Text = "Wheel of Destiny {s1}"
  },
  LanguageConfig_TrinketStrengthenLockTips_1_CN = {
    Text = "The current Covenant is locked. Unlock it to use as material."
  },
  LanguageConfig_TrinketStrengthenLockTips_2_CN = {
    Text = "The current Wheel of Destiny is locked. Unlock it to use as material."
  },
  LanguageConfig_TrinketStrengthenSuccess_1_CN = {Text = "Enhanced"},
  LanguageConfig_TrinketStrengthenSuccess_2_CN = {
    Text = "Enhanced: ×2"
  },
  LanguageConfig_TrinketStrengthenSuccess_5_CN = {
    Text = "Enhanced: ×5"
  },
  LanguageConfig_TrinketStrengthentTips_CN = {
    Text = "Select a Covenant to enhance."
  },
  LanguageConfig_TrinketSuitEditTitle_CN = {Text = "Edit Set"},
  LanguageConfig_TrinketSuitEffect_CN = {
    Text = "{s1} set: {s2}"
  },
  LanguageConfig_TrinketSuitPlanNum_CN = {Text = "Saved Sets"},
  LanguageConfig_TrinketSuitSavedTips_CN = {
    Text = "Please enter a name..."
  },
  LanguageConfig_TrinketSuitSavedTitle_CN = {
    Text = "Save Covenant Plan"
  },
  LanguageConfig_TrinketTypeName_CN = {Text = "Covenant"},
  LanguageConfig_TrinketUnBindSuccessTips_CN = {
    Text = "Covenant Unbound Successfully"
  },
  LanguageConfig_TrinketUnbindMaterialTitle_CN = {
    Text = "Unbind Material Selection"
  },
  LanguageConfig_TrinketUnbind_CN = {Text = "Unbind"},
  LanguageConfig_TrinketUpgradeConsumeReturn_CN = {
    Text = "Overflow Materials"
  },
  LanguageConfig_TrinketUpgradeConsume_CN = {Text = "Materials"},
  LanguageConfig_TrinketUpgradeLevelSuccess_CN = {Text = "Enhanced"},
  LanguageConfig_TrinketUpgradeNoneMats_CN = {
    Text = "No Covenants with matching sets and positions"
  },
  LanguageConfig_TrinketUpgradeSelMats_CN = {
    Text = "Select Upgrade Materials"
  },
  LanguageConfig_TrinketUpgrade_CN = {Text = "Upgrade"},
  LanguageConfig_Trinket_Suggest_Btn_CN = {Text = "Rec."},
  LanguageConfig_TrinketsEquipedByAwakersTips_CN = {
    Text = "The following Covenant is currently being equipped. Do you wish to proceed?"
  },
  LanguageConfig_TrinketsUpgradeMaxLevel_CN = {
    Text = "Level Maxed"
  },
  LanguageConfig_TrinketsUpgradeMax_CN = {Text = "Level Max"},
  LanguageConfig_TrinketsUpgradeOne_CN = {Text = "Level +1"},
  LanguageConfig_TripleKill_CN = {
    Text = "Triple Kill!!"
  },
  LanguageConfig_TripleSummonReward_CN = {
    Text = "1 Awakening & Triple Rewards"
  },
  LanguageConfig_Tuluhuodong1_CN = {
    Text = "Choose \"Slumber\" or \"Awaken\"."
  },
  LanguageConfig_TurnLockCardTips_CN = {
    Text = "You still have Command Cards to play—don't hold back in an emergency!"
  },
  LanguageConfig_TurnLockExSkillTips_CN = {
    Text = "Exalt is ready! No need to hold back!"
  },
  LanguageConfig_TurnLockPosseTips_CN = {
    Text = "Your Posse is ready—don't hold back in an emergency!"
  },
  LanguageConfig_TurntableProbabilityDesc_CN = {
    Text = [[
1. The Awakener Skin will begin to appear after the 5th draw. For the 1st to 4th draws, the probability of Awakener Skin will be proportionally allocated to each unearned reward based on the initial probability of not receiving a reward. 
2. The rewards in the prize pool are fixed, and rewards that have been obtained will not appear again. The probability of unearned rewards will change, with the adjusted probability being "the initial probability of that reward / (100% - the total of the initial probabilities of obtained rewards)". 
3. Below are the specific probabilities for all rewards, displayed to four decimal places after rounding.]]
  },
  LanguageConfig_TutorialReward_CN = {
    Text = "Tutorial Learning Rewards"
  },
  LanguageConfig_TutorialSearchResult_CN = {
    Text = "<color=#5ef2ff>{s1}</color> results found in total."
  },
  LanguageConfig_TutorialTaskLabel_CN = {Text = "Tutorial"},
  LanguageConfig_TutorialTitle_CN = {Text = "Tutorial"},
  LanguageConfig_TwoAndAHalfAnniversaryRAIDActiviityEndTime_CN = {
    Text = "Ends {s1} days after total captures are reached"
  },
  LanguageConfig_UIBlockMaskTips_CN = {
    Text = "Loading resources. Please wait."
  },
  LanguageConfig_UIKeeperSkillChooseAll_CN = {Text = "All"},
  LanguageConfig_UIKeeperSkillChoose_CN = {Text = "Select"},
  LanguageConfig_UIKeeperSkillUsed_CN = {Text = "In Use"},
  LanguageConfig_UI_Recharge_Panel_DayShopItemRefresh_CN = {
    Text = "{s1}d {s2}h"
  },
  LanguageConfig_UI_Recharge_Panel_DayShopItemRefresh_Hour_CN = {
    Text = "{s1}h {s2}m"
  },
  LanguageConfig_UI_Recharge_Panel_Deadline_CN = {
    Text = "{s1}d {s2}h until removal"
  },
  LanguageConfig_UI_Recharge_Panel_Deadline_Hour_CN = {
    Text = "{s1}h {s2}m until removal"
  },
  LanguageConfig_UI_Recharge_Panel_HaveItemCondition_CN = {
    Text = "Unlock after Obtaining {s1}"
  },
  LanguageConfig_UI_Recharge_Panel_HourShopItemRefresh_CN = {Text = "0d {s1}h"},
  LanguageConfig_UI_Recharge_Panel_Main_Text_Toggle_Battle_Pass_CN = {
    Text = "Curriculum Honor"
  },
  LanguageConfig_UI_Recharge_Panel_Main_Text_Toggle_Diamond_Shop_CN = {
    Text = "Purchase Silver"
  },
  LanguageConfig_UI_Recharge_Panel_Main_Text_Toggle_Normal_AdvanceDC_CN = {
    Text = "Sediment Exchange"
  },
  LanguageConfig_UI_Recharge_Panel_Main_Text_Toggle_Normal_GiftBag_CN = {
    Text = "Selected Giftboxes"
  },
  LanguageConfig_UI_Recharge_Panel_Main_Text_Toggle_Normal_Month_CN = {
    Text = "Moonphase Vigil"
  },
  LanguageConfig_UI_Recharge_Panel_Main_Text_Toggle_Normal_Recharge_CN = {
    Text = "Prime Extraction"
  },
  LanguageConfig_UI_Recharge_Panel_Main_Text_Toggle_Normal_Root_CN = {
    Text = "Foam Exchange"
  },
  LanguageConfig_UI_Recharge_Panel_PlayerLevelCondition_CN = {
    Text = "Reach Keeper Level {s1}"
  },
  LanguageConfig_UI_Recharge_Panel_SpecialSaleDeadline_CN = {
    Text = "Ending in {s1}d {s2}h"
  },
  LanguageConfig_UI_Recharge_Panel_SpecialSaleDeadline_Hour_CN = {
    Text = "Ending in {s1}h {s2}m"
  },
  LanguageConfig_UI_WeekBoss_Refresh_CN = {
    Text = "Refresh in {s1}d {s2}h"
  },
  LanguageConfig_UWHXSideDia1_CN = {
    Text = "Heh... Is this really all you've got?"
  },
  LanguageConfig_UWHXSideDia2_CN = {
    Text = "Time's up! It's my turn to strike back!"
  },
  LanguageConfig_UWHXSideDia3_CN = {
    Text = "Pathetic. Did you really think it could control me forever?"
  },
  LanguageConfig_UWHXSideDia4_CN = {
    Text = "We who come from the stars... shall never be satisfied!"
  },
  LanguageConfig_UltlSkillNamePrefix_CN = {
    Text = "Over-Exaltation"
  },
  LanguageConfig_UltlSkillName_CN = {Text = "Exalt"},
  LanguageConfig_UltraPotencyCommingsoon_CN = {Text = "Stay Tuned"},
  LanguageConfig_UltraPotencyDesc_CN = {
    Text = "When the Psyche Surge of the Awakener reaches +12, the \"Absolute Axiom\" is activated, granting unique effects."
  },
  LanguageConfig_UltraPotencyKeywords_CN = {
    Text = "<UltraPotencyKeywords:Absolute Axiom>"
  },
  LanguageConfig_UltraPotencyLockedName_CN = {
    Text = "Absolute Axiom"
  },
  LanguageConfig_UnGotStr_CN = {
    Text = "Not Obtained"
  },
  LanguageConfig_Under_Investigation_Monster_CN = {
    Text = "Under Investigation"
  },
  LanguageConfig_UniversalAlertTitle_CN = {Text = "Hint"},
  LanguageConfig_UniversalCancelButton_CN = {Text = "Cancel"},
  LanguageConfig_UniversalConfirmButton_CN = {Text = "Confirm"},
  LanguageConfig_UniversalSettlementPhiloStone_CN = {
    Text = "{s1} Black Sigil"
  },
  LanguageConfig_UniversalUnlockButton_CN = {Text = "Unlock"},
  LanguageConfig_UnlockConditionExemption_CN = {
    Text = [[

<Gray:(Unlocks without Affinity requirement during the event!)>]]
  },
  LanguageConfig_Unlockable_CN = {Text = "Unlockable"},
  LanguageConfig_Unranked_CN = {Text = "Not Ranked"},
  LanguageConfig_VerificationAgeFormat1_CN = {
    Text = "{s1} years old and below"
  },
  LanguageConfig_VerificationAgeFormat2_CN = {
    Text = "{s1} years old - {s2} years old"
  },
  LanguageConfig_VerificationAgeLimit_CN = {
    Text = "Up to {s1} yen per month"
  },
  LanguageConfig_VictoryAward_CN = {Text = "Received"},
  LanguageConfig_VindicateTitle_CN = {
    Text = "Reproduction Frenzy"
  },
  LanguageConfig_VoiceActorTips_CN = {Text = "VA: {s1}"},
  LanguageConfig_WDZZMainDia1_CN = {
    Text = "#@...#?...#*"
  },
  LanguageConfig_WaitResponseTips_CN = {
    Text = "Queueing to enter the campus. Please wait."
  },
  LanguageConfig_WaitngTimeout2_CN = {
    Text = "Matching timed out..."
  },
  LanguageConfig_WaitngTimeout_CN = {
    Text = "Matching timed out..."
  },
  LanguageConfig_WakeFromSleep_CN = {
    Text = "Here it comes!"
  },
  LanguageConfig_WangdaResonance15_1_CN = {
    Text = "; Rouse 1 random Awakener"
  },
  LanguageConfig_WangdaResonance1_1_CN = {
    Text = "; Gain Arg3 Black Sigils"
  },
  LanguageConfig_WeaponBreakthroughPlayerLevelRequire_CN = {
    Text = "Requires Keeper Lv. {s1}"
  },
  LanguageConfig_WeaponBreakthroughSkillDesc_CN = {
    Text = "Special Ability"
  },
  LanguageConfig_WeaponBreakthroughTip_CN = {
    Text = "To Edify, upgrade the Wheel of Destiny to Lv. {s1}"
  },
  LanguageConfig_WeaponCurrRefineLevel_CN = {Text = "{s1} Tier"},
  LanguageConfig_WeaponDecomposeEmptyTips_CN = {
    Text = "No Wheels of Destiny available to dismantle."
  },
  LanguageConfig_WeaponDecompositionCraftLimitTips_CN = {
    Text = "Uses are drawn from your historical Wheel of Destiny decomposition record. Once spent, they cannot be restored."
  },
  LanguageConfig_WeaponEnhanceCost_CN = {
    Text = "Consumes ({s1}/{s2})"
  },
  LanguageConfig_WeaponEnhanceMtrlSortType_1_CN = {
    Text = "Enhancement Level"
  },
  LanguageConfig_WeaponEnhanceMtrlSortType_2_CN = {Text = "Rarity"},
  LanguageConfig_WeaponEnhanceMtrlType_1_CN = {Text = "Ether"},
  LanguageConfig_WeaponEnhanceMtrlType_2_CN = {
    Text = "R or below Wheels of Destiny"
  },
  LanguageConfig_WeaponEnhanced_CN = {Text = "Enhanced"},
  LanguageConfig_WeaponExclusiveTips_CN = {
    Text = "When the wielder is {s1}, all Cards of {s2} turn golden."
  },
  LanguageConfig_WeaponHigherQuality_CN = {
    Text = "High Rarity"
  },
  LanguageConfig_WeaponInvalidPrompt_CN = {
    Text = "<Damage:Identical Wheel of Destiny effects cannot stack. This effect is already active on <Block:{s1}>, so it does not activate here.>"
  },
  LanguageConfig_WeaponLevelMaxSelectTips_CN = {
    Text = "{s1} has reached the maximum Ascension level. Please select a different item."
  },
  LanguageConfig_WeaponListEmpty_CN = {
    Text = "No Wheel of Destiny available"
  },
  LanguageConfig_WeaponOverflowReturn_CN = {
    Text = "Overflow XP Refund"
  },
  LanguageConfig_WeaponPoolGroupBtnTip_2_CN = {
    Text = "Switch designated Wheel of Destiny"
  },
  LanguageConfig_WeaponPoolGroupTitle_2_CN = {
    Text = "Sylvan Omen"
  },
  LanguageConfig_WeaponPreviewTitle_CN = {
    Text = "Wheel of Destiny Preview"
  },
  LanguageConfig_WeaponRandomChestTipTitle_CN = {Text = "Random WoD"},
  LanguageConfig_WeaponRandomSelectTitle_CN = {Text = "Random WoD"},
  LanguageConfig_WeaponReachBreakthroughLimit_CN = {
    Text = "Level Maxed"
  },
  LanguageConfig_WeaponReachNewRefineLevel_CN = {
    Text = "Ascended to {s1}"
  },
  LanguageConfig_WeaponRefineLevel_CN = {
    Text = "Ascension {s1}"
  },
  LanguageConfig_WeaponRefined_02_CN = {Text = "Ascended"},
  LanguageConfig_WeaponRefined_03_CN = {
    Text = "Fully Ascended WoDs will be automatically converted"
  },
  LanguageConfig_WeaponRefined_04_CN = {Text = "Conversion"},
  LanguageConfig_WeaponRefined_CN = {Text = "Ascended"},
  LanguageConfig_WeaponSelectPreviewDetailTips_CN = {
    Text = "Click the WoD to view details"
  },
  LanguageConfig_WeaponSelectTitle_CN = {
    Text = "Select Wheel of Destiny"
  },
  LanguageConfig_WeaponSelectUseDetailTips_CN = {
    Text = "Long press the WoD to view details"
  },
  LanguageConfig_WeaponSortTypeName_1_CN = {Text = "Level"},
  LanguageConfig_WeaponSortTypeName_2_CN = {Text = "Rarity"},
  LanguageConfig_WeaponSortTypeName_3_CN = {Text = "Recent"},
  LanguageConfig_WeaponSortTypeName_4_CN = {Text = "Realm"},
  LanguageConfig_WeaponSortTypeName_5_CN = {Text = "Ascension"},
  LanguageConfig_WeaponTypeName_CN = {
    Text = "Wheel of Destiny"
  },
  LanguageConfig_WeaponUnequip_2_CN = {
    Text = "Wheel of Destiny not equipped"
  },
  LanguageConfig_WeaponUnequip_CN = {
    Text = "Not Equipped"
  },
  LanguageConfig_Weapon_Suggest_Btn_CN = {Text = "Rec."},
  LanguageConfig_WeekChallengeAwakerCannotChoose_CN = {
    Text = "Out of Attempts"
  },
  LanguageConfig_WeekChallengeInstructions_CN = {
    Text = [[
<Title:[Lightless Realm]>
The [Lightless Realm] consists of a series of high-difficulty Keeper Levels. Upon defeating the final boss and completing the investigation, Keepers will receive generous investigation rewards. Challenges in the [Lightless Realm] will not consume Menophin.

<Title:[Challenge Rules]>
After defeating the final boss in the Domain and completing the investigation, the Keeper can obtain a corresponding star rating for the investigation evaluation. As the star rating of the investigation score increases, different rewards can be obtained.
In different [Lightless Realm] levels, Keepers will receive unique initial Relic support that is only valid within the current [Lightless Realm] level.
Within the same [Lightless Realm] level, after successfully completing a specific Domain level, the current team lineup's Awakeners will be recorded. The same Awakener cannot appear in other Domains.
Keepers can reset progress for Domain levels that have been completed; upon resetting, the characters and star ratings used to complete that Domain will be cleared. Keepers can then readjust the team lineup and continue to challenge.]]
  },
  LanguageConfig_WeekChallengeNotReached_1_CN = {
    Text = "Requirements not met or all rewards already claimed."
  },
  LanguageConfig_WeekChallengeNotReached_CN = {
    Text = "Not Achieved"
  },
  LanguageConfig_WeekChallengeRewardHaveBeenObtained_CN = {
    Text = "All rewards claimed."
  },
  LanguageConfig_WeekChallengeRewardsPreview_CN = {
    Text = "Reward Preview"
  },
  LanguageConfig_WeekChallengeRulesOfPlay_CN = {
    Text = "Lightless Realm"
  },
  LanguageConfig_WeekChallengeStarNumReach_CN = {
    Text = "Challenge star goal reached."
  },
  LanguageConfig_WeeklyBossInstructions_CN = {
    Text = [[

<Title:Reward Attempts>
Reward attempts reset every Monday at 9 AM (GMT+8). Completing any "Arcane Dominion" stage will consume 1 reward attempt to receive mission reward. 
Unused reward attempts will not carry over to the next week. 

<Title:Reenact>
Reenact will be unlocked after completing the "Arcane Dominion" stage challenge for the first time. Reenact will consume 1 reward attempt and directly grant mission reward. 
If you clear a high-difficulty stage with three stars, the progress for lower difficulty stages will automatically be marked as cleared with three stars.]]
  },
  LanguageConfig_WeeklyBossRemainTimes_CN = {
    Text = "Weekly \"Arcane Dominion\" Attempts: <color={s1}>{s2}</color>/{s3}"
  },
  LanguageConfig_WeeklyBossTitle_CN = {Text = "Rules"},
  LanguageConfig_WeeklyBoss_LvLimit_CN = {
    Text = "Reach Keeper Level {s1}"
  },
  LanguageConfig_WeeklyRecordDesc_CN = {
    Text = "{s1} Wins in Phantasmal Dive & Traphase"
  },
  LanguageConfig_WeeklyRecord_CN = {
    Text = "Weekly Trial"
  },
  LanguageConfig_WeeklyTotalWinTaskDesc_CN = {
    Text = "Win {s1} <plural value=\"{s1}\" singular=\"time\" plural=\"times\"> in Event Stages, Phantasmal Dive, and Traphase. <color=#A3A6AB>({s2}/{s1})</color>"
  },
  LanguageConfig_WhiteEnchantConfigTypeName_CN = {
    Text = "<WhiteRelic:Common Orison>"
  },
  LanguageConfig_WhiteRelicTypeName_CN = {
    Text = "<WhiteRelic:Silver Relic>"
  },
  LanguageConfig_WordItemDesc_CN = {
    Text = "Affix Description"
  },
  LanguageConfig_Word_DiDi_CN = {
    Text = "Younger Brother"
  },
  LanguageConfig_Word_GeGe_CN = {Text = "Brother."},
  LanguageConfig_Word_He_CN = {Text = "He"},
  LanguageConfig_Word_JieJie_CN = {Text = "Sis!"},
  LanguageConfig_Word_LordLady_CN = {Text = "Miss"},
  LanguageConfig_Word_Lord_CN = {
    Text = "Young Master"
  },
  LanguageConfig_Word_Madam_CN = {Text = "Miss"},
  LanguageConfig_Word_MeiMei_CN = {
    Text = "Younger Sister"
  },
  LanguageConfig_Word_She_CN = {Text = "She"},
  LanguageConfig_Word_Sir_CN = {Text = "Sir"},
  LanguageConfig_WorldBossDoing_CN = {
    Text = [[
Fight side by side with other Keepers. 
Conquer the Doom and win rare rewards.]]
  },
  LanguageConfig_WorldBossDone_CN = {
    Text = "All avatars of the Primal Vision have been eliminated"
  },
  LanguageConfig_WorldstageShopRelicStrengthTitle_CN = {Text = "Ritual"},
  LanguageConfig_WorldstageShopRelicStrength_CN = {
    Text = "Upgrade Silver Relics to Golden with Black Sigils. Cost increases after each upgrade."
  },
  LanguageConfig_XLMainDia1_CN = {
    Text = "Hmph, you think you can?"
  },
  LanguageConfig_XLMainDia2_CN = {
    Text = "Don't even think about stopping me!"
  },
  LanguageConfig_XLMainDia3_CN = {
    Text = "Give Lily... back to me!"
  },
  LanguageConfig_XLMainDia4_CN = {
    Text = "Come On, Lotan!"
  },
  LanguageConfig_XLMainDia5_CN = {
    Text = "Let's settle this!"
  },
  LanguageConfig_XLMainDia6_CN = {
    Text = "I... haven't lost yet!"
  },
  LanguageConfig_XuanWoHuodong1_CN = {
    Text = "Coalsie II wanna play! Your choice is..."
  },
  LanguageConfig_chaotype2_pack_select_title_CN = {
    Text = "Choose a set of Posses to unleash in sequence"
  },
  LanguageConfig_chaotype2_teamskill_desc_CN = {
    Text = "{s1} triggers +1 time"
  },
  LanguageConfig_chaotype2_teamskill_name_CN = {Text = "Dual: {s1}"},
  LanguageConfig_laikegamblingsuccess_CN = {
    Text = "Stakes of Wisdom-Double Shot!"
  },
  LanguageConfig_risk_error_msg_freqControl_CN = {
    Text = "You have reached the maximum number of characters allowed."
  },
  LanguageConfig_risk_error_msg_maliciousAction_CN = {
    Text = "Violation detected. Please contact [Customer Service] to submit an appeal."
  },
  LanguageConfig_risk_error_msg_maliciousEnv_CN = {
    Text = "Device or network issue detected. Please try again later."
  },
  LanguageConfig_risk_error_msg_requestLimit_CN = {
    Text = "The system is busy. Please try again later."
  },
  LanguageConfig_setUp_CN = {Text = "Settings"},
  LanguageConfig_statistic_battle_filter_all_CN = {Text = "All"},
  LanguageConfig_statistic_battle_filter_boss_CN = {Text = "Boss"},
  LanguageConfig_statistic_battle_filter_common_CN = {Text = "Normal"},
  LanguageConfig_statistic_battle_filter_elite_CN = {Text = "Elite"},
  LanguageConfig_statistic_bout_filter_all_CN = {Text = "All Turns"},
  LanguageConfig_statistic_bout_filter_turn_CN = {Text = "Turn {s1}"},
  LanguageConfig_statistic_state_concept_FinalVerdict_CN = {
    Text = "Final Verdict"
  },
  LanguageConfig_statistic_state_concept_bleed_CN = {Text = "Bleed"},
  LanguageConfig_statistic_state_concept_corrosion_CN = {Text = "Corrosion"},
  LanguageConfig_statistic_state_concept_counterattack_CN = {Text = "Counter"},
  LanguageConfig_statistic_state_concept_poison_CN = {Text = "Poison"},
  LanguageConfig_statistic_state_concept_sacrifice_CN = {Text = "Sacrifice"},
  LanguageConfig_statistic_type_filter_block_CN = {Text = "Shield"},
  LanguageConfig_statistic_type_filter_damage_CN = {Text = "DMG"},
  LanguageConfig_statistic_type_filter_heal_CN = {Text = "Heal"},
  LanguageConfig_test_api_a1_CN = {
    Text = "Choose 1 group of Posses to unleash in sequence"
  },
  LanguageConfig_test_api_a2_CN = {
    Text = "Round 2: Must select 2 to assign a mark"
  },
  LanguageConfig_test_api_a3_CN = {
    Text = "Round 3: Optionally select 2 to assign a mark"
  },
  LanguageConfig_test_api_a4_CN = {
    Text = [[
Round 4: Filter those with {State@Empty State}
Must select 4 to assign a mark]]
  },
  LanguageConfig_yixiang10_1_CN = {Text = "Bouquet"},
  LanguageConfig_yixiang10_2_CN = {Text = "Bouquet"},
  LanguageConfig_yixiang10_3_CN = {Text = "Bouquet"},
  LanguageConfig_yixiang10_CN = {Text = "Bouquet"},
  LanguageConfig_yixiang11_1_CN = {Text = "Cat"},
  LanguageConfig_yixiang11_2_CN = {Text = "Cat"},
  LanguageConfig_yixiang11_3_CN = {Text = "Cat"},
  LanguageConfig_yixiang11_CN = {Text = "Cat"},
  LanguageConfig_yixiang12_1_CN = {Text = "Earth"},
  LanguageConfig_yixiang12_2_CN = {Text = "Earth"},
  LanguageConfig_yixiang12_3_CN = {Text = "Earth"},
  LanguageConfig_yixiang12_CN = {Text = "Earth"},
  LanguageConfig_yixiang13_1_CN = {
    Text = "Spring Water"
  },
  LanguageConfig_yixiang13_2_CN = {
    Text = "Spring Water"
  },
  LanguageConfig_yixiang13_3_CN = {
    Text = "Spring Water"
  },
  LanguageConfig_yixiang13_CN = {
    Text = "Spring Water"
  },
  LanguageConfig_yixiang14_1_CN = {Text = "Moon"},
  LanguageConfig_yixiang14_2_CN = {Text = "Moon"},
  LanguageConfig_yixiang14_3_CN = {Text = "Moon"},
  LanguageConfig_yixiang14_CN = {Text = "Moon"},
  LanguageConfig_yixiang1_1_CN = {Text = "Sun"},
  LanguageConfig_yixiang1_2_CN = {Text = "Sun"},
  LanguageConfig_yixiang1_3_CN = {Text = "Sun"},
  LanguageConfig_yixiang1_CN = {Text = "Sun"},
  LanguageConfig_yixiang2_1_CN = {Text = "Stars"},
  LanguageConfig_yixiang2_2_CN = {Text = "Stars"},
  LanguageConfig_yixiang2_3_CN = {Text = "Stars"},
  LanguageConfig_yixiang2_CN = {Text = "Stars"},
  LanguageConfig_yixiang3_1_CN = {Text = "Spring"},
  LanguageConfig_yixiang3_2_CN = {Text = "Spring"},
  LanguageConfig_yixiang3_3_CN = {Text = "Spring"},
  LanguageConfig_yixiang3_CN = {Text = "Spring"},
  LanguageConfig_yixiang4_1_CN = {Text = "Verse"},
  LanguageConfig_yixiang4_2_CN = {Text = "Verse"},
  LanguageConfig_yixiang4_3_CN = {Text = "Verse"},
  LanguageConfig_yixiang4_CN = {Text = "Verse"},
  LanguageConfig_yixiang5_1_CN = {Text = "Butterfly"},
  LanguageConfig_yixiang5_2_CN = {Text = "Butterfly"},
  LanguageConfig_yixiang5_3_CN = {Text = "Butterfly"},
  LanguageConfig_yixiang5_CN = {Text = "Butterfly"},
  LanguageConfig_yixiang6_1_CN = {Text = "Cloud"},
  LanguageConfig_yixiang6_2_CN = {Text = "Cloud"},
  LanguageConfig_yixiang6_3_CN = {Text = "Cloud"},
  LanguageConfig_yixiang6_CN = {Text = "Cloud"},
  LanguageConfig_yixiang7_1_CN = {Text = "Wind"},
  LanguageConfig_yixiang7_2_CN = {Text = "Wind"},
  LanguageConfig_yixiang7_3_CN = {Text = "Wind"},
  LanguageConfig_yixiang7_CN = {Text = "Wind"},
  LanguageConfig_yixiang8_1_CN = {Text = "Forest"},
  LanguageConfig_yixiang8_2_CN = {Text = "Forest"},
  LanguageConfig_yixiang8_3_CN = {Text = "Forest"},
  LanguageConfig_yixiang8_CN = {Text = "Forest"},
  LanguageConfig_yixiang9_1_CN = {Text = "Snow"},
  LanguageConfig_yixiang9_2_CN = {Text = "Snow"},
  LanguageConfig_yixiang9_3_CN = {Text = "Snow"},
  LanguageConfig_yixiang9_CN = {Text = "Snow"}
})
return Text_LanguageConfig
