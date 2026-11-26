using System.Collections.Generic;
using Lens.Framework.Managers;

namespace Azur.Gameplay.UI;

public class SubUISubModuleCfg
{
	public static readonly Dictionary<string, UISubModuleCfg> moduleCfg = new Dictionary<string, UISubModuleCfg>
	{
		{
			"moduleRealTimePetCatch",
			new UISubModuleCfg
			{
				uiName = "moduleRealTimePetCatch",
				pfPath = "UI/Pages/BattlePage/moduleRealTimeBattlePetCatch.prefab",
				scriptPath = "ui.pages.petCatch.page.moduleRealTimePetCatch",
				bNeedUpdate = false
			}
		},
		{
			"moduleMapInteractive",
			new UISubModuleCfg
			{
				uiName = "moduleMapInteractive",
				pfPath = "UI/Pages/map/bigMap/moduleMapInteractive.prefab",
				scriptPath = "ui.pages.map.bigMap.moduleMapInteractive",
				bNeedUpdate = true
			}
		},
		{
			"moduleMapWildBuffBuildInfo",
			new UISubModuleCfg
			{
				uiName = "moduleMapWildBuffBuildInfo",
				pfPath = "UI/Pages/map/bigMap/moduleMapWildBuffBuildInfo.prefab",
				scriptPath = "ui.pages.map.bigMap.moduleMapWildBuffBuildInfo",
				bNeedUpdate = true
			}
		},
		{
			"moduleMapExplorePanel",
			new UISubModuleCfg
			{
				uiName = "moduleMapExplorePanel",
				scriptPath = "ui.pages.map.bigMap.moduleMapExplorePanel",
				bNeedUpdate = true
			}
		},
		{
			"moduleMapEntrustTaskNpcInfo",
			new UISubModuleCfg
			{
				uiName = "moduleMapEntrustTaskNpcInfo",
				pfPath = "UI/Pages/map/bigMap/moduleMapEntrustTaskNpcInfo.prefab",
				scriptPath = "ui.pages.map.bigMap.moduleMapEntrustTaskNpcInfo",
				bNeedUpdate = true
			}
		},
		{
			"moduleMapHomeTraceInfo",
			new UISubModuleCfg
			{
				uiName = "moduleMapHomeTraceInfo",
				pfPath = "UI/Pages/map/bigMap/moduleMapHomeTraceInfo.prefab",
				scriptPath = "ui.pages.map.bigMap.moduleMapHomeTraceInfo",
				bNeedUpdate = true
			}
		},
		{
			"cellTutorialTab",
			new UISubModuleCfg
			{
				uiName = "cellTutorialTab",
				pfPath = "",
				scriptPath = "ui.pages.tutorial.cellTutorialTab"
			}
		},
		{
			"moduleMapSpecialPetInfo",
			new UISubModuleCfg
			{
				uiName = "moduleMapSpecialPetInfo",
				pfPath = "UI/Pages/map/bigMap/moduleMapSpecialPetInfo.prefab",
				scriptPath = "ui.pages.map.bigMap.moduleMapSpecialPetInfo",
				bNeedUpdate = true
			}
		},
		{
			"moduleMapKiBoDuelInfo",
			new UISubModuleCfg
			{
				uiName = "moduleMapKiBoDuelInfo",
				pfPath = "UI/Pages/map/bigMap/moduleMapKiBoDuelInfo.prefab",
				scriptPath = "ui.pages.map.bigMap.moduleMapKiBoDuelInfo",
				bNeedUpdate = true
			}
		},
		{
			"moduleMapCollectionInfo",
			new UISubModuleCfg
			{
				uiName = "moduleMapCollectionInfo",
				pfPath = "UI/Pages/map/bigMap/moduleMapCollectionInfo.prefab",
				scriptPath = "ui.pages.map.bigMap.moduleMapCollectionInfo",
				bNeedUpdate = true
			}
		},
		{
			"moduleMapKiboInfo",
			new UISubModuleCfg
			{
				uiName = "moduleMapKiboInfo",
				pfPath = "UI/Pages/map/bigMap/moduleMapKiboInfo.prefab",
				scriptPath = "ui.pages.map.bigMap.moduleMapKiboInfo",
				bNeedUpdate = true
			}
		},
		{
			"moduleMapBossInfo",
			new UISubModuleCfg
			{
				uiName = "moduleMapBossInfo",
				pfPath = "UI/Pages/map/bigMap/moduleMapBossInfo.prefab",
				scriptPath = "ui.pages.map.bigMap.moduleMapBossInfo",
				bNeedUpdate = true
			}
		},
		{
			"moduleMapDungeonInfo",
			new UISubModuleCfg
			{
				uiName = "moduleMapDungeonInfo",
				pfPath = "UI/Pages/map/bigMap/moduleMapDungeonInfo.prefab",
				scriptPath = "ui.pages.map.bigMap.moduleMapDungeonInfo",
				bNeedUpdate = true
			}
		},
		{
			"moduleMapFishInfo",
			new UISubModuleCfg
			{
				uiName = "moduleMapFishInfo",
				pfPath = "UI/Pages/map/bigMap/moduleMapFishInfo.prefab",
				scriptPath = "ui.pages.map.bigMap.moduleMapFishInfo",
				bNeedUpdate = true
			}
		},
		{
			"moduleMapTaskInfo",
			new UISubModuleCfg
			{
				uiName = "moduleMapTaskInfo",
				pfPath = "UI/Pages/map/bigMap/moduleMapTaskInfo.prefab",
				scriptPath = "ui.pages.map.bigMap.moduleMapTaskInfo",
				bNeedUpdate = true
			}
		},
		{
			"moduleMapPointPanel",
			new UISubModuleCfg
			{
				uiName = "moduleMapPointPanel",
				pfPath = "UI/Pages/map/bigMap/moduleMapPointPanel.prefab",
				scriptPath = "ui.pages.map.bigMap.moduleMapPointPanel",
				bNeedUpdate = true
			}
		},
		{
			"moduleMapAreaLevelInfo",
			new UISubModuleCfg
			{
				uiName = "moduleMapAreaLevelInfo",
				pfPath = "UI/Pages/map/bigMap/moduleMapAreaLevelInfo.prefab",
				scriptPath = "ui.pages.map.bigMap.moduleMapAreaLevelInfo",
				bNeedUpdate = true
			}
		},
		{
			"moduleRandomDungeonMap",
			new UISubModuleCfg
			{
				uiName = "moduleRandomDungeonMap",
				scriptPath = "ui.pages.dungeon.moduleRandomDungeonMap",
				bNeedUpdate = true
			}
		},
		{
			"moduleMapLv",
			new UISubModuleCfg
			{
				uiName = "moduleMapLv",
				scriptPath = "ui.pages.main.moduleMapLv",
				bNeedUpdate = true
			}
		},
		{
			"moduleMapExploreInfo",
			new UISubModuleCfg
			{
				uiName = "moduleMapExploreInfo",
				pfPath = "UI/Pages/map/bigMap/moduleMapCommonInfo.prefab",
				scriptPath = "ui.pages.map.bigMap.moduleMapExploreInfo",
				bNeedUpdate = true
			}
		},
		{
			"moduleMapCommonInfo",
			new UISubModuleCfg
			{
				uiName = "moduleMapCommonInfo",
				scriptPath = "ui.pages.map.bigMap.moduleMapCommonInfo",
				bNeedUpdate = true
			}
		},
		{
			"moduleMapPoint",
			new UISubModuleCfg
			{
				uiName = "moduleMapPoint",
				scriptPath = "ui.pages.map.bigMap.moduleMapPoint",
				bNeedUpdate = true
			}
		},
		{
			"cellParentTeleItem",
			new UISubModuleCfg
			{
				uiName = "cellParentTeleItem",
				scriptPath = "ui.pages.map.WorldMap.cellParentTeleItem",
				bNeedUpdate = true
			}
		},
		{
			"moduleMiniMap",
			new UISubModuleCfg
			{
				uiName = "moduleMiniMap",
				pfPath = "UI/Pages/Main/moduleMainMiniMap.prefab",
				scriptPath = "ui.pages.main.moduleMainMiniMap",
				bNeedUpdate = true
			}
		},
		{
			"moduleCommonTop",
			new UISubModuleCfg
			{
				uiName = "moduleCommonTop",
				pfPath = "UI/CommonModules/moduleCommonTop.prefab",
				scriptPath = "ui.modulePages.moduleCommonTop",
				bNeedUpdate = false
			}
		},
		{
			"moduleColorPick",
			new UISubModuleCfg
			{
				uiName = "moduleColorPick",
				pfPath = "UI/Pages/Photo/Module/moduleColorPick.prefab",
				scriptPath = "ui.pages.photo.submodule.moduleColorPick",
				bNeedUpdate = false
			}
		},
		{
			"moduleMainCityBtnFunc",
			new UISubModuleCfg
			{
				uiName = "moduleMainCityBtnFunc",
				pfPath = "UI/Pages/Main/moduleMainCityBtnFunc.prefab",
				scriptPath = "ui.pages.main.moduleMainCityBtnFunc",
				bNeedUpdate = false
			}
		},
		{
			"moduleMainCarrierPigeons",
			new UISubModuleCfg
			{
				uiName = "moduleMainCarrierPigeons",
				pfPath = "UI/Pages/Main/moduleMainCarrierPigeons.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleMainCityHome",
			new UISubModuleCfg
			{
				uiName = "moduleMainCityHome",
				pfPath = "UI/Pages/Home/moduleMainCityHome.prefab",
				scriptPath = "ui.pages.main.moduleMainCityHome",
				bNeedUpdate = true
			}
		},
		{
			"moduleHomeDorm",
			new UISubModuleCfg
			{
				uiName = "moduleHomeDorm",
				pfPath = "UI/Pages/Home/moduleHomeDorm.prefab",
				bNeedUpdate = true
			}
		},
		{
			"moduleHero",
			new UISubModuleCfg
			{
				uiName = "moduleHero",
				pfPath = "UI/Pages/Main/moduleMainPlayer.prefab",
				scriptPath = "ui.pages.main.moduleMainPlayer",
				bNeedUpdate = false
			}
		},
		{
			"moduleTask",
			new UISubModuleCfg
			{
				uiName = "moduleTask",
				pfPath = "UI/Pages/Task/moduleTask.prefab",
				scriptPath = "ui.pages.task.moduleTask",
				bNeedUpdate = false
			}
		},
		{
			"dungeonTask",
			new UISubModuleCfg
			{
				uiName = "dungeonTask",
				pfPath = "UI/Pages/Task/dungeonTask.prefab",
				scriptPath = "ui.pages.task.dungeonTask",
				bNeedUpdate = false
			}
		},
		{
			"moduleJourney",
			new UISubModuleCfg
			{
				uiName = "moduleJourney",
				pfPath = "UI/Pages/Journey/moduleJourney.prefab",
				scriptPath = "ui.pages.task.moduleJourney",
				bNeedUpdate = false
			}
		},
		{
			"moduleNewTask",
			new UISubModuleCfg
			{
				uiName = "moduleNewTask",
				pfPath = "UI/Pages/Task/moduleNewTask.prefab",
				scriptPath = "ui.pages.task.moduleNewTask",
				bNeedUpdate = false
			}
		},
		{
			"moduleBagTip",
			new UISubModuleCfg
			{
				uiName = "moduleBagTip",
				pfPath = "UI/Pages/Bag/moduleBagTip.prefab",
				scriptPath = "ui.pages.bag.moduleBagTip",
				bNeedUpdate = false
			}
		},
		{
			"cellSubmitItem",
			new UISubModuleCfg
			{
				uiName = "cellSubmitItem",
				pfPath = "UI/CommonModules/cellSubmitItem.prefab",
				scriptPath = "ui.modulePages.cellSubmitItem",
				bNeedUpdate = false
			}
		},
		{
			"moduleTransactionBag",
			new UISubModuleCfg
			{
				uiName = "moduleTransactionBag",
				pfPath = "UI/Pages/TransactionCenter/moduleTransactionBag.prefab",
				scriptPath = "ui.pages.transactionCenter.moduleTransactionBag",
				bNeedUpdate = false
			}
		},
		{
			"moduleMount",
			new UISubModuleCfg
			{
				uiName = "moduleMount",
				pfPath = "UI/Pages/Main/moduleMount.prefab",
				scriptPath = "ui.pages.main.moduleMount",
				bNeedUpdate = false
			}
		},
		{
			"moduleScreenGuide",
			new UISubModuleCfg
			{
				uiName = "moduleScreenGuide",
				pfPath = "UI/CommonModules/moduleScreenGuide.prefab",
				scriptPath = "ui.pages.main.moduleScreenGuide",
				bNeedUpdate = true
			}
		},
		{
			"moduleDungeonCountdown",
			new UISubModuleCfg
			{
				uiName = "moduleDungeonCountdown",
				pfPath = "UI/Pages/Main/moduleDungeonCountdown.prefab",
				scriptPath = "ui.pages.main.moduleDungeonCountdown",
				bNeedUpdate = false
			}
		},
		{
			"moduleManyKiboAppear",
			new UISubModuleCfg
			{
				uiName = "moduleManyKiboAppear",
				pfPath = "UI/Pages/Main/moduleManyKiboAppear.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleStarHealing",
			new UISubModuleCfg
			{
				uiName = "moduleStarHealing",
				pfPath = "UI/Pages/Main/moduleStarHealing.prefab",
				scriptPath = "ui.pages.main.moduleStarHealing",
				bNeedUpdate = false
			}
		},
		{
			"moduleTutorial",
			new UISubModuleCfg
			{
				uiName = "moduleTutorial",
				pfPath = "UI/Pages/Main/moduleTutorial.prefab",
				scriptPath = "ui.pages.Main.moduleTutorial",
				bNeedUpdate = false
			}
		},
		{
			"moduleBattleEnergy",
			new UISubModuleCfg
			{
				uiName = "moduleBattleEnergy",
				pfPath = "UI/Pages/BattlePage/moduleBattleEnergy.prefab",
				scriptPath = "ui.pages.battle.moduleBattleEnergy",
				bNeedUpdate = false
			}
		},
		{
			"moduleBattleAttackBtn",
			new UISubModuleCfg
			{
				uiName = "moduleBattleAttackBtn",
				pfPath = "",
				scriptPath = "ui.pages.battle.moduleBattleAttackBtn",
				bNeedUpdate = false
			}
		},
		{
			"modulePetCatchBtn",
			new UISubModuleCfg
			{
				uiName = "modulePetCatchBtn",
				pfPath = "",
				scriptPath = "ui.pages.battle.modulePetCatchBtn",
				bNeedUpdate = false
			}
		},
		{
			"moduleBattlePetSkill",
			new UISubModuleCfg
			{
				uiName = "moduleBattlePetSkill",
				pfPath = "",
				scriptPath = "ui.pages.battle.moduleBattlePetSkill",
				bNeedUpdate = false
			}
		},
		{
			"moduleBattleHeroSkillBtn",
			new UISubModuleCfg
			{
				uiName = "moduleBattleHeroSkillBtn",
				pfPath = "",
				scriptPath = "ui.pages.battle.moduleBattleHeroSkillBtn",
				bNeedUpdate = false
			}
		},
		{
			"moduleBattleHeroUltimateSkillBtn",
			new UISubModuleCfg
			{
				uiName = "moduleBattleHeroUltimateSkillBtn",
				pfPath = "",
				scriptPath = "ui.pages.battle.moduleBattleHeroUltimateSkillBtn",
				bNeedUpdate = false
			}
		},
		{
			"moduleBattleCountermeasuresSkillBtn",
			new UISubModuleCfg
			{
				uiName = "moduleBattleCountermeasuresSkillBtn",
				pfPath = "",
				scriptPath = "ui.pages.battle.skillBtn.moduleBattleCountermeasuresSkillBtn",
				bNeedUpdate = false
			}
		},
		{
			"moduleBattleDodgeSkillBtn",
			new UISubModuleCfg
			{
				uiName = "moduleBattleDodgeSkillBtn",
				pfPath = "",
				scriptPath = "ui.pages.battle.skillBtn.moduleBattleDodgeSkillBtn",
				bNeedUpdate = false
			}
		},
		{
			"moduleUIChargingSkill",
			new UISubModuleCfg
			{
				uiName = "moduleUIChargingSkill",
				pfPath = "",
				scriptPath = "ui.pages.battle.moduleUIChargingSkill",
				bNeedUpdate = false
			}
		},
		{
			"moduleCollectSkillBtn",
			new UISubModuleCfg
			{
				uiName = "moduleCollectSkillBtn",
				pfPath = "",
				scriptPath = "ui.pages.battle.moduleCollectSkillBtn",
				bNeedUpdate = false
			}
		},
		{
			"moduleBattleLimitTime",
			new UISubModuleCfg
			{
				uiName = "moduleBattleLimitTime",
				pfPath = "UI/Pages/BattlePage/moduleBattleLimitTime.prefab",
				scriptPath = "ui.pages.battle.moduleBattleLimitTime",
				bNeedUpdate = true
			}
		},
		{
			"moduleBossAreaEnter",
			new UISubModuleCfg
			{
				uiName = "moduleBossAreaEnter",
				pfPath = "UI/Pages/BattlePage/moduleBossAreaEnter.prefab",
				scriptPath = "ui.pages.battle.moduleBossAreaEnter",
				bNeedUpdate = false
			}
		},
		{
			"moduleLeaveWall",
			new UISubModuleCfg
			{
				uiName = "moduleLeaveWall",
				pfPath = "UI/Pages/BattlePage/moduleBattleLeaveWall.prefab",
				scriptPath = "ui.pages.main.moduleLeaveWall",
				bNeedUpdate = false
			}
		},
		{
			"moduleBattleCombo",
			new UISubModuleCfg
			{
				uiName = "moduleBattleCombo",
				pfPath = "UI/Pages/BattlePage/moduleBattleCombo.prefab",
				scriptPath = "ui.pages.battle.moduleBattleCombo",
				bNeedUpdate = false
			}
		},
		{
			"moduleBattleComboMobile",
			new UISubModuleCfg
			{
				uiName = "moduleBattleComboMobile",
				pfPath = "UI/Pages/BattlePage/moduleBattleComboMobile.prefab",
				scriptPath = "ui.pages.battle.moduleBattleComboMobile",
				bNeedUpdate = false
			}
		},
		{
			"moduleBattleTextInfo",
			new UISubModuleCfg
			{
				uiName = "moduleBattleTextInfo",
				pfPath = "UI/UIEffect/Battle/pre_CountermeasuresEft.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleBattleDialog",
			new UISubModuleCfg
			{
				uiName = "moduleBattleDialog",
				pfPath = "UI/Pages/BattlePage/moduleBattleDialog.prefab",
				scriptPath = "ui.pages.battle.moduleBattleDialog",
				bNeedUpdate = false
			}
		},
		{
			"moduleBattleEffect",
			new UISubModuleCfg
			{
				uiName = "moduleBattleEffect",
				pfPath = "UI/Pages/BattlePage/moduleBattleEffect.prefab",
				scriptPath = "ui.pages.battle.moduleBattleEffect",
				bNeedUpdate = false
			}
		},
		{
			"moduleBossHpList",
			new UISubModuleCfg
			{
				uiName = "moduleBossHpList",
				pfPath = "UI/Pages/BattlePage/moduleBossHpList.prefab",
				scriptPath = "ui.pages.battle.moduleBossHpList",
				bNeedUpdate = false
			}
		},
		{
			"moduleBattleChainHud",
			new UISubModuleCfg
			{
				uiName = "moduleBattleChainHud",
				pfPath = "UI/Pages/BattleChain/moduleBattleChainHud.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleBattleChain2PHud",
			new UISubModuleCfg
			{
				uiName = "moduleBattleChain2PHud",
				pfPath = "UI/Pages/BattleChain/ModuleBattleChain2PHud.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleBattleChainLeft",
			new UISubModuleCfg
			{
				uiName = "moduleBattleChainLeft",
				pfPath = "UI/Pages/BattleChain/moduleBattleChainLeft.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"modulePlayerHp",
			new UISubModuleCfg
			{
				uiName = "modulePlayerHp",
				pfPath = "UI/Pages/BattlePage/modulePlayerHp.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleBattleControl",
			new UISubModuleCfg
			{
				uiName = "moduleBattleControl",
				pfPath = "UI/CommonModules/moduleBattleControl.prefab",
				scriptPath = "ui.pages.main.moduleBattleControl",
				bNeedUpdate = false
			}
		},
		{
			"moduleSkillControlPc",
			new UISubModuleCfg
			{
				uiName = "moduleSkillControlPc",
				pfPath = "UI/Pages/BattlePage/moduleSkillControlPc.prefab",
				scriptPath = "ui.pages.battle.moduleBattleControlNew",
				bNeedUpdate = false
			}
		},
		{
			"moduleSkillControlMobile",
			new UISubModuleCfg
			{
				uiName = "moduleSkillControlMobile",
				pfPath = "UI/Pages/BattlePage/moduleSkillControlMobile.prefab",
				scriptPath = "ui.pages.battle.moduleSkillControlMobile",
				bNeedUpdate = false
			}
		},
		{
			"moduleSkillControlGamepad",
			new UISubModuleCfg
			{
				uiName = "moduleSkillControlGamepad",
				pfPath = "UI/Pages/BattlePage/moduleSkillControlGamePad.prefab",
				scriptPath = "ui.pages.battle.moduleBattleControlNew",
				bNeedUpdate = false
			}
		},
		{
			"moduleChallenge",
			new UISubModuleCfg
			{
				uiName = "moduleChallenge",
				pfPath = "UI/Pages/Main/moduleChallenge.prefab",
				scriptPath = "ui.pages.main.moduleChallenge",
				bNeedUpdate = false
			}
		},
		{
			"modulePetHideShow",
			new UISubModuleCfg
			{
				uiName = "modulePetHideShow",
				pfPath = "UI/Pages/BattlePage/modulePetHideShow.prefab",
				scriptPath = "ui.pages.battle.modulePetHideShow",
				bNeedUpdate = false
			}
		},
		{
			"moduleTransformationSystemSkill",
			new UISubModuleCfg
			{
				uiName = "moduleTransformationSystemSkill",
				pfPath = "UI/Pages/BattlePage/moduleTransformationSystemSkill.prefab",
				scriptPath = "ui.pages.battle.moduleTransformationSystemSkill",
				bNeedUpdate = false
			}
		},
		{
			"moduleScanning",
			new UISubModuleCfg
			{
				uiName = "moduleScanning",
				pfPath = "UI/Pages/Main/moduleScanning.prefab",
				scriptPath = "ui.pages.main.moduleScanning",
				bNeedUpdate = false
			}
		},
		{
			"moduleMainCityChat",
			new UISubModuleCfg
			{
				uiName = "moduleMainCityChat",
				pfPath = "UI/Pages/Main/moduleMainCityChat.prefab",
				scriptPath = "ui.pages.main.moduleMainCityChat",
				bNeedUpdate = false
			}
		},
		{
			"moduleMovementBlock",
			new UISubModuleCfg
			{
				uiName = "moduleMovementBlock",
				pfPath = "UI/CommonModules/moduleMovementBlock.prefab",
				scriptPath = "ui.modulePages.moduleMovementBlock",
				bNeedUpdate = false
			}
		},
		{
			"moduleIndicator",
			new UISubModuleCfg
			{
				uiName = "moduleIndicator",
				pfPath = "UI/Pages/BattlePage/moduleIndicator.prefab",
				scriptPath = "ui.pages.main.moduleIndicator",
				bNeedUpdate = false
			}
		},
		{
			"moduleEntrustMultiCoopTask",
			new UISubModuleCfg
			{
				uiName = "moduleEntrustMultiCoopTask",
				pfPath = "UI/Pages/EntrustTask/MultiCoopEntrust/moduleEntrustMultiCoopTask.prefab",
				scriptPath = "ui.pages.entrustTask.multiCoopTask.moduleEntrustMultiCoopTask",
				bNeedUpdate = false
			}
		},
		{
			"moduleEntrustTask",
			new UISubModuleCfg
			{
				uiName = "moduleEntrustTask",
				pfPath = "UI/Pages/EntrustTask/moduleEntrustTask.prefab",
				scriptPath = "ui.pages.entrustTask.moduleEntrustTask",
				bNeedUpdate = false
			}
		},
		{
			"moduleEntrustTrainTask",
			new UISubModuleCfg
			{
				uiName = "moduleEntrustTrainTask",
				pfPath = "UI/Pages/EntrustTask/moduleEntrustTrainTask.prefab",
				scriptPath = "ui.pages.entrustTask.moduleEntrustTrainTask",
				bNeedUpdate = false
			}
		},
		{
			"modulePlotDialog",
			new UISubModuleCfg
			{
				uiName = "modulePlotDialog",
				pfPath = "UI/Pages/Dialogue/modulePlotDialog.prefab",
				scriptPath = "ui.pages.dialogue.modulePlotDialog",
				bNeedUpdate = false
			}
		},
		{
			"moduleEntryTip",
			new UISubModuleCfg
			{
				uiName = "modulePlotDialog",
				pfPath = "UI/Pages/Dialogue/moduleEntryTip.prefab",
				scriptPath = "ui.pages.dialogue.moduleEntryTip",
				bNeedUpdate = false
			}
		},
		{
			"cellIconBag",
			new UISubModuleCfg
			{
				uiName = "cellIconBag",
				pfPath = "UI/CommonModules/cellIconBag.prefab",
				scriptPath = "ui.modulePages.cellIconBag",
				bNeedUpdate = false
			}
		},
		{
			"cellPetBox",
			new UISubModuleCfg
			{
				uiName = "cellPetBox",
				pfPath = "UI/Pages/Home/HomeCenter/PageHomeCenterPetStationedManage/cellPetBox.prefab",
				scriptPath = "ui.pages.home.homeCenter.pageHomeCenterPetStationedManage.cellHomeCenterPetStationedManageBox",
				bNeedUpdate = false
			}
		},
		{
			"modulePetFrameIcon",
			new UISubModuleCfg
			{
				uiName = "modulePetFrameIcon",
				pfPath = "UI/Pages/Pet/modulePetFrameIcon.prefab",
				scriptPath = "ui.pages.pet.modulePetFrameIcon",
				bNeedUpdate = false
			}
		},
		{
			"modulePetFlashEft",
			new UISubModuleCfg
			{
				uiName = "modulePetFlashEft",
				pfPath = "UI/Pages/Pet/modulePetFlashEft.prefab",
				scriptPath = "ui.pages.pet.modulePetFlashEft",
				bNeedUpdate = false
			}
		},
		{
			"modulePetNewSimpleTags",
			new UISubModuleCfg
			{
				uiName = "modulePetNewSimpleTags",
				pfPath = "UI/Pages/PetBox/modulePetNewSimpleTags.prefab",
				scriptPath = "ui.pages.pet.new.modulePetNewSimpleTags",
				bNeedUpdate = false
			}
		},
		{
			"cellPetStationedManage",
			new UISubModuleCfg
			{
				uiName = "cellPetStationedManage",
				pfPath = "UI/Pages/Home/HomeCenter/PageHomeCenterPetStationedManage/cellPetStationedManage.prefab",
				scriptPath = "ui.pages.home.homeCenter.pageHomeCenterPetStationedManage.cellPetStationedManage",
				bNeedUpdate = false
			}
		},
		{
			"cellIconItem",
			new UISubModuleCfg
			{
				uiName = "cellIconItem",
				pfPath = "UI/CommonModules/cellIconItem.prefab",
				scriptPath = "ui.modulePages.cellIconItem",
				bNeedUpdate = false
			}
		},
		{
			"cellPetExpItem",
			new UISubModuleCfg
			{
				uiName = "cellPetExpItem",
				pfPath = "UI/Pages/PetDuel/cellPetExpItem.prefab",
				scriptPath = "ui.pages.petDuel.cellPetExpItem",
				bNeedUpdate = false
			}
		},
		{
			"cellIconRole",
			new UISubModuleCfg
			{
				uiName = "cellIconRole",
				pfPath = "UI/CommonModules/cellIconRole.prefab",
				scriptPath = "ui.modulePages.cellIconRole",
				bNeedUpdate = false
			}
		},
		{
			"moduleMovementBlockNew",
			new UISubModuleCfg
			{
				uiName = "moduleMovementBlockNew",
				pfPath = "UI/CommonModules/moduleMovementBlockNew.prefab",
				scriptPath = "ui.modulePages.moduleMovementBlockNew",
				bNeedUpdate = false
			}
		},
		{
			"moduleMovementBlockMobile",
			new UISubModuleCfg
			{
				uiName = "moduleMovementBlockMobile",
				pfPath = "UI/CommonModules/moduleMovementBlockMobile.prefab",
				scriptPath = "ui.modulePages.moduleMovementBlockMobile",
				bNeedUpdate = false
			}
		},
		{
			"moduleActivityBanner",
			new UISubModuleCfg
			{
				uiName = "moduleActivityBanner",
				pfPath = "UI/Pages/Main/moduleActivityBanner.prefab",
				scriptPath = "ui.pages.main.moduleActivityBanner",
				bNeedUpdate = false
			}
		},
		{
			"moduleMovementBlockPc",
			new UISubModuleCfg
			{
				uiName = "moduleMovementBlockPc",
				pfPath = "UI/CommonModules/moduleMovementBlockPc.prefab",
				scriptPath = "ui.modulePages.moduleMovementBlockPc",
				bNeedUpdate = false
			}
		},
		{
			"moduleEntrustBattleTask",
			new UISubModuleCfg
			{
				uiName = "moduleEntrustBattleTask",
				pfPath = "UI/Pages/EntrustTask/moduleEntrustBattleTask.prefab",
				scriptPath = "ui.pages.entrustTask.moduleEntrustBattleTask",
				bNeedUpdate = false
			}
		},
		{
			"cellHeroHeadItemCircle",
			new UISubModuleCfg
			{
				uiName = "cellHeroHeadItemCircle",
				pfPath = "UI/Pages/HeroPanel/Cell/cellHeroHeadItemCircle",
				scriptPath = "ui.modulePages.cellHeroHeadItemCircle",
				bNeedUpdate = false
			}
		},
		{
			"moduleUISpecialSkill_108002",
			new UISubModuleCfg
			{
				uiName = "moduleUISpecialSkill_108002",
				pfPath = "UI/Pages/BattlePage/CharacterHUD/moduleUISpecialSkill_108002.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleUISpecialSkill_101010",
			new UISubModuleCfg
			{
				uiName = "moduleUISpecialSkill_101010",
				pfPath = "UI/Pages/BattlePage/CharacterHUD/moduleUISpecialSkill_101010.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleUISpecialSkill_103002",
			new UISubModuleCfg
			{
				uiName = "moduleUISpecialSkill_103002",
				pfPath = "UI/Pages/BattlePage/CharacterHUD/moduleUISpecialSkill_103002.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleUISpecialSkill_101004",
			new UISubModuleCfg
			{
				uiName = "moduleUISpecialSkill_101004",
				pfPath = "UI/Pages/BattlePage/CharacterHUD/moduleUISpecialSkill_101004.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleUISpecialSkill_101006",
			new UISubModuleCfg
			{
				uiName = "moduleUISpecialSkill_101006",
				pfPath = "UI/Pages/BattlePage/CharacterHUD/moduleUISpecialSkill_101006.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleUISpecialSkill_104001",
			new UISubModuleCfg
			{
				uiName = "moduleUISpecialSkill_104001",
				pfPath = "UI/Pages/BattlePage/CharacterHUD/moduleUISpecialSkill_104001.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleBattlePlayer",
			new UISubModuleCfg
			{
				uiName = "moduleBattlePlayer",
				pfPath = "UI/Pages/BattlePage/moduleBattlePlayer.prefab",
				scriptPath = "ui.pages.main.moduleBattlePlayer",
				bNeedUpdate = false
			}
		},
		{
			"cellScreenHudAlert",
			new UISubModuleCfg
			{
				uiName = "cellScreenHudAlert",
				pfPath = "UI/Pages/ScreenHud/cellScreenHudAlert.prefab",
				scriptPath = "ui.pages.screenHud.cellScreenHudAlert",
				bNeedUpdate = false
			}
		},
		{
			"cellPixelPet",
			new UISubModuleCfg
			{
				uiName = "cellPixelPet",
				pfPath = "UI/Pages/Pet/cellPixelPet.prefab",
				scriptPath = "ui.pages.pet.cellPixelPet",
				bNeedUpdate = false
			}
		},
		{
			"cellAttrItem",
			new UISubModuleCfg
			{
				uiName = "cellAttrItem",
				pfPath = "UI/Pages/Pet/cellAttrItem.prefab",
				scriptPath = "ui.pages.pet.cellAttrItem",
				bNeedUpdate = false
			}
		},
		{
			"cellBagTag",
			new UISubModuleCfg
			{
				uiName = "cellBagTag",
				pfPath = "",
				scriptPath = "ui.pages.bag.cellBagTag"
			}
		},
		{
			"moduleFormationPetProperty",
			new UISubModuleCfg
			{
				uiName = "moduleFormationPetProperty",
				pfPath = "UI/Pages/Formation/moduleFormationPetProperty.prefab",
				scriptPath = "ui.pages.formation.formationModule.moduleFormationPetProperty",
				bNeedUpdate = false
			}
		},
		{
			"moduleBtn",
			new UISubModuleCfg
			{
				uiName = "moduleBtn",
				pfPath = "UI/CommonModules/Buttons/moduleSolidBtnMiddle.prefab",
				scriptPath = "ui.modulePages.btn.moduleBtn",
				bNeedUpdate = false
			}
		},
		{
			"modulePetBoxFilter",
			new UISubModuleCfg
			{
				uiName = "modulePetBoxFilter",
				pfPath = "UI/CommonModules/SortFilter/modulePetBoxFilter.prefab",
				scriptPath = "ui.modulePages.sortFilter.modulePetBoxFilter",
				bNeedUpdate = false
			}
		},
		{
			"moduleHeroShow",
			new UISubModuleCfg
			{
				uiName = "moduleHeroShow",
				pfPath = "UI/Pages/HeroPanel/moduleHeroShow.prefab",
				scriptPath = "ui.pages.heroPanel.moduleHeroShow",
				bNeedUpdate = false
			}
		},
		{
			"ModuleMainCityTeam",
			new UISubModuleCfg
			{
				uiName = "ModuleMainCityTeam",
				pfPath = "UI/Pages/MultiTeam/ModuleMainCityTeam.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"ModuleMultiDamageStatistics",
			new UISubModuleCfg
			{
				uiName = "ModuleMultiDamageStatistics",
				pfPath = "UI/Pages/MultiTeam/ModuleMultiDamageStatistics.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"ModuleMultiMainEnter",
			new UISubModuleCfg
			{
				uiName = "ModuleMultiMainEnter",
				pfPath = "UI/Pages/MultiTeam/ModuleMultiMainEnter.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"ModuleMultiBack",
			new UISubModuleCfg
			{
				uiName = "ModuleMultiBack",
				pfPath = "UI/Pages/MultiTeam/ModuleMultiBack.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleAchieve",
			new UISubModuleCfg
			{
				uiName = "moduleAchieve",
				pfPath = "UI/Pages/Achievement/moduleAchieve.prefab",
				scriptPath = "ui.pages.achievement.moduleAchieve",
				bNeedUpdate = false
			}
		},
		{
			"moduleMainRogue",
			new UISubModuleCfg
			{
				uiName = "moduleMainRogue",
				pfPath = "UI/Pages/Rogue/Inside/moduleRogue.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleMainPlayableTimer",
			new UISubModuleCfg
			{
				uiName = "moduleMainPlayableTimer",
				pfPath = "UI/Pages/Playable/moduleMainPlayableTimer.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleMainPlayableCounter",
			new UISubModuleCfg
			{
				uiName = "moduleMainPlayableCounter",
				pfPath = "UI/Pages/Playable/moduleMainPlayableCounter.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"modulePlayablePopupText",
			new UISubModuleCfg
			{
				uiName = "modulePlayablePopupText",
				pfPath = "UI/Pages/Playable/modulePlayablePopupText.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleMainPlayableSkipTip",
			new UISubModuleCfg
			{
				uiName = "moduleMainPlayableSkipTip",
				pfPath = "UI/Pages/Playable/moduleMainPlayableSkipTip.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleMainPlayableScoreboard",
			new UISubModuleCfg
			{
				uiName = "moduleMainPlayableScoreboard",
				pfPath = "UI/Pages/Playable/moduleMainPlayableScoreboard.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleMainPlayableCommonSettle",
			new UISubModuleCfg
			{
				uiName = "moduleMainPlayableCommonSettle",
				pfPath = "UI/Pages/Playable/moduleMainPlayableCommonSettle.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"modulePlayableCommonSettleSuccess",
			new UISubModuleCfg
			{
				uiName = "modulePlayableCommonSettleSuccess",
				pfPath = "UI/Pages/MiniGame/CommonSettle/modulePlayableCommonSettleSuccess.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"modulePlayableCommonSettleFail",
			new UISubModuleCfg
			{
				uiName = "modulePlayableCommonSettleFail",
				pfPath = "UI/Pages/MiniGame/CommonSettle/modulePlayableCommonSettleFail.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"modulePlayableCountCloudSettleDetail",
			new UISubModuleCfg
			{
				uiName = "modulePlayableCountCloudSettleDetail",
				pfPath = "UI/Pages/MiniGame/CommonSettle/modulePlayableCountCloudSettleDetail.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleMainPlayableSegmentRewards",
			new UISubModuleCfg
			{
				uiName = "moduleMainPlayableSegmentRewards",
				pfPath = "UI/Pages/Playable/moduleMainPlayableSegmentRewards.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"modulePlayableEffect",
			new UISubModuleCfg
			{
				uiName = "modulePlayableEffect",
				pfPath = "UI/Pages/Playable/modulePlayableEffect.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleSocialRoulette",
			new UISubModuleCfg
			{
				uiName = "moduleSocialRoulette",
				pfPath = "UI/Pages/Main/moduleSocialRoulette.prefab",
				scriptPath = "ui.pages.main.moduleSocialRoulette",
				bNeedUpdate = false
			}
		},
		{
			"moduleMountRoulette",
			new UISubModuleCfg
			{
				uiName = "moduleMountRoulette",
				pfPath = "UI/Pages/Mount/moduleMountRoulette.prefab",
				scriptPath = "ui.pages.mount.moduleMountRoulette",
				bNeedUpdate = false
			}
		},
		{
			"moduleCommonTab",
			new UISubModuleCfg
			{
				uiName = "moduleCommonTab",
				pfPath = "UI/Pages/Common/Modules/moduleCommonTopTab.prefab",
				scriptPath = "ui.pages.common.modules.moduleCommonTab",
				bNeedUpdate = false
			}
		},
		{
			"moduleCollection",
			new UISubModuleCfg
			{
				uiName = "moduleCollection",
				pfPath = "UI/Pages/BattlePage/moduleCollection.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleSelectNumDarkGrey",
			new UISubModuleCfg
			{
				uiName = "moduleSelectNumDarkGrey",
				pfPath = "UI/CommonModules/moduleSelectNumDarkGrey.prefab",
				scriptPath = "ui.modulePages.moduleSelectNum",
				bNeedUpdate = false
			}
		},
		{
			"moduleProductQuick",
			new UISubModuleCfg
			{
				uiName = "moduleProductQuick",
				pfPath = "UI/Pages/Main/ModuleProductQuick.prefab",
				scriptPath = "ui.pages.main.moduleProductQuick",
				bNeedUpdate = false
			}
		},
		{
			"moduleWishTrace",
			new UISubModuleCfg
			{
				uiName = "moduleWishTrace",
				pfPath = "UI/Pages/Wishlist/moduleWishTrace.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleMountEditMobile",
			new UISubModuleCfg
			{
				uiName = "moduleMountEditMobile",
				pfPath = "UI/Pages/BattlePage/moduleMountEditMobile.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleMountRideMobile",
			new UISubModuleCfg
			{
				uiName = "moduleMountRideMobile",
				pfPath = "UI/Pages/BattlePage/moduleMountRideMobile.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleSocialMobile",
			new UISubModuleCfg
			{
				uiName = "moduleSocialMobile",
				pfPath = "UI/Pages/BattlePage/moduleSocialMobile.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"modulePetCatch",
			new UISubModuleCfg
			{
				uiName = "modulePetCatch",
				pfPath = "UI/Pages/BattlePage/modulePetCatch.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleQiboWheel",
			new UISubModuleCfg
			{
				uiName = "moduleQiboWheel",
				pfPath = "UI/Pages/BattlePage/moduleQiboWheel.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleSwitchToWalk",
			new UISubModuleCfg
			{
				uiName = "moduleSwitchToWalk",
				pfPath = "UI/Pages/BattlePage/moduleSwitchToWalk.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleBattlePetSkillMobile",
			new UISubModuleCfg
			{
				uiName = "moduleBattlePetSkillMobile",
				pfPath = "",
				scriptPath = "ui.pages.battle.moduleBattlePetSkillMobile",
				bNeedUpdate = false
			}
		},
		{
			"ModuleMountStamina",
			new UISubModuleCfg
			{
				uiName = "ModuleMountStamina",
				pfPath = "UI/Pages/MountRoulette/ModuleMountStamina.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleBossBuffBar",
			new UISubModuleCfg
			{
				uiName = "moduleBossBuffBar",
				pfPath = "UI/Pages/BattlePage/moduleBossBuffBar.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"cellHeadPic",
			new UISubModuleCfg
			{
				uiName = "cellHeadPic",
				pfPath = "UI/Pages/HeadPic/cellHeadPic.prefab",
				scriptPath = "ui.pages.headPic.cellHeadPic",
				bNeedUpdate = false
			}
		},
		{
			"cellSortFilterOption",
			new UISubModuleCfg
			{
				uiName = "cellSortFilterOption",
				pfPath = "UI/Pages/SortFilter/cellSortFilterOption.prefab",
				scriptPath = "ui.pages.sortFilter.cellSortFilterOption",
				bNeedUpdate = false
			}
		},
		{
			"moduleRecElement",
			new UISubModuleCfg
			{
				uiName = "moduleRecElement",
				pfPath = "UI/Pages/PetDuelOutside/moduleRecElement.prefab",
				scriptPath = "ui.pages.petDuelOutside.modulePetDuelRecElement",
				bNeedUpdate = false
			}
		},
		{
			"cellPetNewGene",
			new UISubModuleCfg
			{
				uiName = "cellPetNewGene",
				pfPath = "UI/Pages/PetBox/cellPetNewGene.prefab",
				scriptPath = "ui.pages.pet.new.cellPetNewGene",
				bNeedUpdate = false
			}
		},
		{
			"cellPetGetGene",
			new UISubModuleCfg
			{
				uiName = "cellPetGetGene",
				pfPath = "UI/Pages/Pet/cellPetGetGene.prefab",
				scriptPath = "ui.pages.pet.new.cellPetGetGene",
				bNeedUpdate = false
			}
		},
		{
			"modulePetGeneSkillsNestCoopTips",
			new UISubModuleCfg
			{
				uiName = "modulePetGeneSkillsNestCoopTips",
				pfPath = "UI/Pages/NestCoop/modulePetGeneSkillsNestCoopTips.prefab",
				scriptPath = "ui.pages.pet.new.modulePetGeneSkillsNestCoopTips",
				bNeedUpdate = false
			}
		},
		{
			"moduleKiboList",
			new UISubModuleCfg
			{
				uiName = "moduleKiboList",
				pfPath = "UI/Pages/PetDuel/moduleKiboList.prefab",
				scriptPath = "ui.pages.petDuel.moduleKiboList",
				bNeedUpdate = false
			}
		},
		{
			"moduleNestBlueTowerHp",
			new UISubModuleCfg
			{
				uiName = "moduleNestBlueTowerHp",
				pfPath = "UI/Pages/PetDuel/Nest/moduleNestBlueTowerHp.prefab",
				scriptPath = "ui.pages.petDuel.nestCoop.moduleNestBlueTowerHp",
				bNeedUpdate = false
			}
		},
		{
			"moduleNestCountdown",
			new UISubModuleCfg
			{
				uiName = "moduleNestCountdown",
				pfPath = "UI/Pages/PetDuel/Nest/moduleNestCountdown.prefab",
				scriptPath = "ui.pages.petDuel.nestCoop.moduleNestCountdown",
				bNeedUpdate = false
			}
		},
		{
			"moduleNestLoading",
			new UISubModuleCfg
			{
				uiName = "moduleNestLoading",
				pfPath = "UI/Pages/PetDuel/Nest/moduleNestLoading.prefab",
				scriptPath = "ui.pages.petDuel.nestCoop.moduleNestLoading",
				bNeedUpdate = false
			}
		},
		{
			"moduleNestPlayerPanel",
			new UISubModuleCfg
			{
				uiName = "moduleNestPlayerPanel",
				pfPath = "UI/Pages/PetDuel/Nest/moduleNestPlayerPanel.prefab",
				scriptPath = "ui.pages.petDuel.nestCoop.moduleNestPlayerPanel",
				bNeedUpdate = false
			}
		},
		{
			"moduleBattlePetCatchBonus",
			new UISubModuleCfg
			{
				uiName = "moduleBattlePetCatchBonus",
				pfPath = "",
				scriptPath = "ui.pages.battle.moduleBattlePetCatchBonus",
				bNeedUpdate = false
			}
		},
		{
			"moduleCatchUseBuffItem",
			new UISubModuleCfg
			{
				uiName = "moduleCatchUseBuffItem",
				pfPath = "",
				scriptPath = "ui.pages.battle.moduleCatchUseBuffItem",
				bNeedUpdate = false
			}
		},
		{
			"moduleNestSwapSummon",
			new UISubModuleCfg
			{
				uiName = "moduleNestSwapSummon",
				pfPath = "UI/Pages/PetDuel/Nest/moduleNestSwapSummon.prefab",
				scriptPath = "ui.pages.petDuel.nestCoop.moduleNestSwapSummon",
				bNeedUpdate = false
			}
		},
		{
			"moduleCapture",
			new UISubModuleCfg
			{
				uiName = "moduleCapture",
				pfPath = "",
				scriptPath = "ui.pages.battle.moduleCapture",
				bNeedUpdate = false
			}
		},
		{
			"cellCaptureCardInfo",
			new UISubModuleCfg
			{
				uiName = "cellCaptureCardInfo",
				pfPath = "UI/Pages/BattlePage/BattleCapture/cellCaptureCardInfo.prefab",
				scriptPath = "ui.pages.battle.cellCaptureCardInfo",
				bNeedUpdate = false
			}
		},
		{
			"ModuleTabListVertical",
			new UISubModuleCfg
			{
				uiName = "ModuleTabListVertical",
				pfPath = "UI/CommonModules/TabList/moduleNewCommonTabListVertical.prefab",
				scriptPath = "ui.modulePages.tabList.moduleNewCommonTabListVertical",
				bNeedUpdate = false
			}
		},
		{
			"ModuleSubTabList",
			new UISubModuleCfg
			{
				uiName = "ModuleSubTabList",
				pfPath = "UI/CommonModules/TabList/moduleNewCommonTabList.prefab",
				scriptPath = "ui.modulePages.tabList.moduleNewCommonTabList",
				bNeedUpdate = false
			}
		},
		{
			"ModuleSortFilter",
			new UISubModuleCfg
			{
				uiName = "ModuleSortFilter",
				pfPath = "UI/CommonModules/SortFilter/moduleSortFilterBlack.prefab",
				scriptPath = "ui.modulePages.sortFilter.moduleSortFilter",
				bNeedUpdate = false
			}
		},
		{
			"ModuleMapKiboDuelGroupInfo",
			new UISubModuleCfg
			{
				uiName = "ModuleMapKiboDuelGroupInfo",
				pfPath = "UI/Pages/map/bigMap/moduleMapKiBoDuelGroupInfo.prefab",
				bNeedUpdate = false
			}
		},
		{
			"moduleMainPlayableChallengeStart",
			new UISubModuleCfg
			{
				uiName = "moduleMainPlayableChallengeStart",
				pfPath = "UI/Pages/Playable/modulePlayableChallengeStart.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleMainPlayableChallengeResult",
			new UISubModuleCfg
			{
				uiName = "moduleMainPlayableChallengeResult",
				pfPath = "UI/Pages/Playable/modulePlayableChallengeResult.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"cellKiboLinkCard",
			new UISubModuleCfg
			{
				uiName = "cellKiboLinkCard",
				pfPath = "UI/Pages/MiniGame/KiboLinkPuzzle/CellKiboLinkCard.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleQuickItemBarEntrance",
			new UISubModuleCfg
			{
				uiName = "ModuleQuickItemBarEntrance",
				pfPath = "UI/Pages/Main/moduleQuickItemBarEntrance.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleQuickItemBar",
			new UISubModuleCfg
			{
				uiName = "ModuleQuickItemBar",
				pfPath = "UI/Pages/QuickItemBar/moduleQuickItemBar.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"cellItemAccess",
			new UISubModuleCfg
			{
				uiName = "cellItemAccess",
				pfPath = "UI/Pages/Bag/cellItemAccess.prefab",
				scriptPath = "ui.pages.bag.cellItemAccess",
				bNeedUpdate = false
			}
		},
		{
			"cellChatMessage",
			new UISubModuleCfg
			{
				uiName = "cellChatMessage",
				pfPath = "UI/Pages/Chat/cellMessage.prefab",
				scriptPath = "ui.pages.chat.cellChatMessage",
				bNeedUpdate = false
			}
		},
		{
			"cellIconUnit",
			new UISubModuleCfg
			{
				uiName = "cellIconUnit",
				pfPath = "UI/Pages/Abbys/Cell/cellIconUnit.prefab",
				scriptPath = "ui.modulePages.cellIconUnit",
				bNeedUpdate = false
			}
		},
		{
			"cellPixelPetFormation",
			new UISubModuleCfg
			{
				uiName = "cellPixelPetFormation",
				pfPath = "UI/CommonModules/Unit/cellPixelPetFormation.prefab",
				scriptPath = "ui.pages.formation.formationModule.cellPixelPetFormation",
				bNeedUpdate = false
			}
		},
		{
			"CellFormationPet",
			new UISubModuleCfg
			{
				uiName = "CellFormationPet",
				pfPath = "UI/Pages/Formation/CellFormationPet.prefab",
				scriptPath = "ui.pages.formation.formationModule.cellFormationPet",
				bNeedUpdate = false
			}
		},
		{
			"cellIconCircle",
			new UISubModuleCfg
			{
				uiName = "cellIconCircle",
				pfPath = "UI/CommonModules/cellIconCircle.prefab",
				scriptPath = "ui.modulePages.cellIconCircle",
				bNeedUpdate = false
			}
		},
		{
			"moduleKiboArenaCardList",
			new UISubModuleCfg
			{
				uiName = "moduleKiboArenaCardList",
				pfPath = "UI/Pages/PetDuel/Arena/moduleArenaCards.prefab",
				scriptPath = "ui.pages.petDuel.arena.moduleKiboArenaCardList",
				bNeedUpdate = false
			}
		},
		{
			"moduleKiboArenaSwapSummon",
			new UISubModuleCfg
			{
				uiName = "moduleKiboArenaSwapSummon",
				pfPath = "UI/Pages/PetDuel/Arena/moduleKiboArenaSwapSummon.prefab",
				scriptPath = "ui.pages.petDuel.arena.moduleKiboArenaSwapSummon",
				bNeedUpdate = false
			}
		},
		{
			"moduleKiboArenaSimulatorPoint",
			new UISubModuleCfg
			{
				uiName = "moduleKiboArenaSimulatorPoint",
				pfPath = "UI/Pages/PetDuel/Arena/moduleKiboArenaSimulatorPoint.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleKiboArenaScore",
			new UISubModuleCfg
			{
				uiName = "moduleKiboArenaScore",
				pfPath = "UI/Pages/PetDuel/Arena/moduleKiboArenaScore.prefab",
				scriptPath = "ui.pages.petDuel.arena.moduleKiboArenaScore",
				bNeedUpdate = false
			}
		},
		{
			"moduleKiboArenaPlayerPanel",
			new UISubModuleCfg
			{
				uiName = "moduleKiboArenaPlayerPanel",
				pfPath = "UI/Pages/PetDuel/Arena/moduleKiboArenaPlayerPanel.prefab",
				scriptPath = "ui.pages.petDuel.arena.moduleKiboArenaPlayerPanel",
				bNeedUpdate = false
			}
		},
		{
			"modulePixelIcon",
			new UISubModuleCfg
			{
				uiName = "modulePixelIcon",
				pfPath = "",
				scriptPath = "ui.pages.pet.modulePetPixelIcon",
				bNeedUpdate = false
			}
		},
		{
			"moduleKiboArenaTips",
			new UISubModuleCfg
			{
				uiName = "moduleKiboArenaTips",
				pfPath = "UI/Pages/PetDuel/Arena/moduleKiboArenaTips.prefab",
				scriptPath = "ui.pages.petDuel.arena.moduleKiboArenaTips",
				bNeedUpdate = false
			}
		},
		{
			"moduleCommonTipBase",
			new UISubModuleCfg
			{
				uiName = "moduleCommonTipBase",
				pfPath = "UI/CommonModules/CommonTip/moduleCommonTipLarge.prefab",
				scriptPath = "ui.modulePages.commonTip.moduleCommonTipBase",
				bNeedUpdate = false
			}
		},
		{
			"moduleSkyBattleControlPc",
			new UISubModuleCfg
			{
				uiName = "moduleSkyBattleControlPc",
				pfPath = "UI/Pages/SkyBattle/Battle/moduleSkyBattleControlPc.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleSkyBattleControlMobile",
			new UISubModuleCfg
			{
				uiName = "moduleSkyBattleControlMobile",
				pfPath = "UI/Pages/SkyBattle/Battle/moduleSkyBattleControlMobile.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"ModuleSkyBattleAttackBtn",
			new UISubModuleCfg
			{
				uiName = "ModuleSkyBattleAttackBtn",
				pfPath = "",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"ModuleSkyBattleDodgeSkillBtn",
			new UISubModuleCfg
			{
				uiName = "ModuleSkyBattleDodgeSkillBtn",
				pfPath = "",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"ModuleSkyBattleRushSkillBtn",
			new UISubModuleCfg
			{
				uiName = "ModuleSkyBattleRushSkillBtn",
				pfPath = "",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"ModuleSkyBattleStoreAttackBtn",
			new UISubModuleCfg
			{
				uiName = "ModuleSkyBattleStoreAttackBtn",
				pfPath = "",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleSkyBattlePlayerHp",
			new UISubModuleCfg
			{
				uiName = "moduleSkyBattlePlayerHp",
				pfPath = "UI/Pages/SkyBattle/Battle/moduleSkyBattlePlayerHp.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleSkyBattleBossHpList",
			new UISubModuleCfg
			{
				uiName = "moduleSkyBattleBossHpList",
				pfPath = "UI/Pages/SkyBattle/Battle/moduleSkyBattleBossHpList.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleCoolRunningControlPc",
			new UISubModuleCfg
			{
				uiName = "moduleCoolRunningControlPc",
				pfPath = "UI/Pages/CoolRunning/Battle/moduleCoolRunningControlPc.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleCoolRunningControlMobile",
			new UISubModuleCfg
			{
				uiName = "moduleCoolRunningControlMobile",
				pfPath = "UI/Pages/CoolRunning/Battle/moduleCoolRunningControlMobile.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"ModuleCoolRunningSkillBtnPC",
			new UISubModuleCfg
			{
				uiName = "ModuleCoolRunningSkillBtnPC",
				pfPath = "",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"ModuleCoolRunningSkillBtnMobile",
			new UISubModuleCfg
			{
				uiName = "ModuleCoolRunningSkillBtnMobile",
				pfPath = "",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"ModuleCoolRunningJumpBtnPC",
			new UISubModuleCfg
			{
				uiName = "ModuleCoolRunningJumpBtnPC",
				pfPath = "",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"ModuleCoolRunningJumpBtnMobile",
			new UISubModuleCfg
			{
				uiName = "ModuleCoolRunningJumpBtnMobile",
				pfPath = "",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"ModuleCoolRunningTaskListPanel",
			new UISubModuleCfg
			{
				uiName = "ModuleCoolRunningTaskListPanel",
				pfPath = "",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleMainMultiPlayerCity",
			new UISubModuleCfg
			{
				uiName = "moduleMainMultiPlayerCity",
				pfPath = "UI/Pages/Main/moduleMainMultiPlayerCity.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"achievement_flyMsg",
			new UISubModuleCfg
			{
				uiName = "achievement_flyMsg",
				pfPath = "UI/Pages/FlyMsg/flyMsgAchievement.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"exploreComplete_flyMsg",
			new UISubModuleCfg
			{
				uiName = "exploreComplete_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_homeContentUnlock.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"pageExplorationLevel",
			new UISubModuleCfg
			{
				uiName = "pageExplorationLevel",
				pfPath = "UI/Pages/Map/ExplorationMap/pageExplorationLevel.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"manyKiboUseTips",
			new UISubModuleCfg
			{
				uiName = "manyKiboUseTips",
				pfPath = "UI/Pages/Map/manyKiboUseTips.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"manyKiboAreaEndTips",
			new UISubModuleCfg
			{
				uiName = "manyKiboAreaEndTips",
				pfPath = "UI/Pages/Map/manyKiboUseTips.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"exploreLvUp_flyMsg",
			new UISubModuleCfg
			{
				uiName = "exploreLvUp_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_mapExploreLvUp.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"normalMsg_flyMsg",
			new UISubModuleCfg
			{
				uiName = "normalMsg_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_normalMsg.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"battleMsg_flyMsg",
			new UISubModuleCfg
			{
				uiName = "battleMsg_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_battleMsg.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"rewardMsg_flyMsg",
			new UISubModuleCfg
			{
				uiName = "rewardMsg_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_rewardMsg.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"activity_flyMsg",
			new UISubModuleCfg
			{
				uiName = "activity_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_activityTaskPopup.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"homeContentUnlock_flyMsg",
			new UISubModuleCfg
			{
				uiName = "homeContentUnlock_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_homeContentUnlock.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"homeLevelExpUp_flyMsg",
			new UISubModuleCfg
			{
				uiName = "homeLevelExpUp_flyMsg",
				pfPath = "UI/Pages/Home/HomeLevel/pageHomeLevelExpUp.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"journeyTaskComplete_flyMsg",
			new UISubModuleCfg
			{
				uiName = "journeyTaskComplete_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_journeyTaskComplete.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"journeyUnlock_flyMsg",
			new UISubModuleCfg
			{
				uiName = "journeyUnlock_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_journeyUnlockShow.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"libraryBook_flyMsg",
			new UISubModuleCfg
			{
				uiName = "libraryBook_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_librarybook.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"PageMultiSurprise",
			new UISubModuleCfg
			{
				uiName = "PageMultiSurprise",
				pfPath = "UI/Pages/MultiTeam/PageMultisurpriseDungeon.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"pageAcceptInvite",
			new UISubModuleCfg
			{
				uiName = "pageAcceptInvite",
				pfPath = "UI/Pages/MultiTeam/PageAcceptInvite.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"kiboDuelInvite_flyMsg",
			new UISubModuleCfg
			{
				uiName = "kiboDuelInvite_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_kiboDuelInviteMsg.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"teamMatchInvite_flyMsg",
			new UISubModuleCfg
			{
				uiName = "teamMatchInvite_flyMsg",
				pfPath = "UI/Pages/MultiTeam/PageAcceptInvite.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"kiboDuelArenaStart_flyMsg",
			new UISubModuleCfg
			{
				uiName = "kiboDuelArenaStart_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_kiboDuelInviteMsg.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"pageLeftMiddleReward",
			new UISubModuleCfg
			{
				uiName = "pageLeftMiddleReward",
				pfPath = "UI/Pages/Reward/pageLeftMiddleReward.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"area_flyMsg",
			new UISubModuleCfg
			{
				uiName = "area_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_areaMsg.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"mainCity_flyMsg",
			new UISubModuleCfg
			{
				uiName = "mainCity_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_mainCityMsg.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"favorability_flymsg",
			new UISubModuleCfg
			{
				uiName = "favorability_flymsg",
				pfPath = "UI/Pages/FlyMsg/pre_favorabilityMsg.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"managedBattle_flyMag",
			new UISubModuleCfg
			{
				uiName = "managedBattle_flyMag",
				pfPath = "UI/Pages/FlyMsg/pre_managedBattleMsg.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"exploreFlyUnLock_flyMsg",
			new UISubModuleCfg
			{
				uiName = "exploreFlyUnLock_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_flightRestrictions.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"getPet_flyMsg",
			new UISubModuleCfg
			{
				uiName = "getPet_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_getPet.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"mountRidingUnlock_flyMsg",
			new UISubModuleCfg
			{
				uiName = "mountRidingUnlock_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_mountRidingUnlock.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"multiTeamUrge_flyMsg",
			new UISubModuleCfg
			{
				uiName = "multiTeamUrge_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_NestCoopReadyInviteMsg.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"petCatalog_flyMsg",
			new UISubModuleCfg
			{
				uiName = "petCatalog_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_petCatalog.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"petEatFinishMsg_flyMsg",
			new UISubModuleCfg
			{
				uiName = "petEatFinishMsg_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_petEatFinishMsg.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"petFavorLevelUpMsg_flyMsg",
			new UISubModuleCfg
			{
				uiName = "petFavorLevelUpMsg_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_petFavorLevelUpMsg.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"petGeneMutation_flyMsg",
			new UISubModuleCfg
			{
				uiName = "petGeneMutation_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_petGeneMutation.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"petLaborGrade_flyMsg",
			new UISubModuleCfg
			{
				uiName = "petLaborGrade_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_PetLaborGrade.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"taskTip_flyMsg",
			new UISubModuleCfg
			{
				uiName = "taskTip_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_taskTip.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"playerExpUp_flyMsg",
			new UISubModuleCfg
			{
				uiName = "playerExpUp_flyMsg",
				pfPath = "UI/Pages/Player/pagePlayerExpUp.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"mapWorldLevelChange_flyMsg",
			new UISubModuleCfg
			{
				uiName = "mapWorldLevelChange_flyMsg",
				pfPath = "UI/Pages/Map/WorldLevel/pageMapWorldLevelChange.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"petEvolution_flyMsg",
			new UISubModuleCfg
			{
				uiName = "petEvolution_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_petEvolutionMsg.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"petlDuelResult_flyMsg",
			new UISubModuleCfg
			{
				uiName = "petlDuelResult_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_petlDuelKillResultList.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"mythicalPet_flyMsg",
			new UISubModuleCfg
			{
				uiName = "mythicalPet_flyMsg",
				pfPath = "UI/Pages/FlyMsg/flymsg_mythicalPet.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"autoSubQuality_flyMsg",
			new UISubModuleCfg
			{
				uiName = "autoSubQuality_flyMsg",
				pfPath = "UI/Pages/FlyMsg/pre_autoSubQualityMsg.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"cellCollectionPreview",
			new UISubModuleCfg
			{
				uiName = "cellCollectionPreview",
				pfPath = "UI/Pages/Collection/cellCollectionPreview.prefab",
				scriptPath = "ui.pages.collection.cellCollectionPreview",
				bNeedUpdate = false
			}
		},
		{
			"cellCollectionOutput",
			new UISubModuleCfg
			{
				uiName = "cellCollectionOutput",
				pfPath = "",
				scriptPath = "ui.pages.collection.cellCollectionOutput",
				bNeedUpdate = false
			}
		},
		{
			"moduleHomeProperty",
			new UISubModuleCfg
			{
				uiName = "moduleHomeProperty",
				pfPath = "UI/Pages/Home/HomeProperty/moduleHomeProperty.prefab",
				scriptPath = "ui.pages.home.homeProperty.moduleHomeProperty",
				bNeedUpdate = false
			}
		},
		{
			"moduleFrameTexture",
			new UISubModuleCfg
			{
				uiName = "moduleFrameTexture",
				pfPath = "UI/CommonModules/moduleFrameTexture.prefab",
				scriptPath = "ui.modulePages.moduleFrameTexture",
				bNeedUpdate = false
			}
		},
		{
			"moduleMainAbbys",
			new UISubModuleCfg
			{
				uiName = "moduleMainAbbys",
				pfPath = "UI/Pages/Abbys/Module/moduleAbbys.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"cellEntrustTaskCondition",
			new UISubModuleCfg
			{
				uiName = "cellEntrustTaskCondition",
				pfPath = "UI/Pages/DungeonEntrust/WeeklyBoss/cellEntrustTaskCondition.prefab",
				scriptPath = "ui.pages.entrustTask.cellEntrustTaskCondition",
				bNeedUpdate = false
			}
		},
		{
			"cellEntrustTaskReward",
			new UISubModuleCfg
			{
				uiName = "cellEntrustTaskReward",
				pfPath = "UI/Pages/EntrustTask/cellEntrustTaskReward.prefab",
				scriptPath = "ui.pages.entrustTask.cellEntrustTaskReward",
				bNeedUpdate = false
			}
		},
		{
			"moduleGameActivityMapDetail",
			new UISubModuleCfg
			{
				uiName = "moduleGameActivityMapDetail",
				pfPath = "UI/Pages/GameAct/Modules/moduleGameActivityMapDetail.prefab",
				scriptPath = "ui.pages.gameAct.moduleGameActivityMapDetail",
				bNeedUpdate = false
			}
		},
		{
			"cellActivityPoint",
			new UISubModuleCfg
			{
				uiName = "cellActivityPoint",
				pfPath = "",
				scriptPath = "ui.pages.main.cellActivityPoint",
				bNeedUpdate = false
			}
		},
		{
			"moduleHomeInfoTip",
			new UISubModuleCfg
			{
				uiName = "moduleHomeInfoTip",
				pfPath = "",
				scriptPath = "ui.pages.home.homeLevel.moduleHomeInfoTip",
				bNeedUpdate = false
			}
		},
		{
			"cellHomeRanchHarvestBag",
			new UISubModuleCfg
			{
				uiName = "cellHomeRanchHarvestBag",
				pfPath = "UI/Pages/Home/HomeRanch/cellHomeRanchHarvestBag.prefab",
				scriptPath = "ui.pages.home.homeRanch.cellHomeRanchHarvestBag",
				bNeedUpdate = false
			}
		},
		{
			"moduleScenarioFightMain",
			new UISubModuleCfg
			{
				uiName = "moduleScenarioFightMain",
				pfPath = "UI/Pages/Scenario/moduleScenarioFightMain.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"ModuleScenarioSelectAssistHead",
			new UISubModuleCfg
			{
				uiName = "ModuleScenarioSelectAssistHead",
				pfPath = "UI/Pages/Scenario/Select/ModuleScenarioSelectAssistHead.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"ModuleScenarioSelectAssistCell",
			new UISubModuleCfg
			{
				uiName = "ModuleScenarioSelectAssistCell",
				pfPath = "UI/Pages/Scenario/Select/ModuleScenarioSelectAssistCell.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"ModuleScenarioSelectCard",
			new UISubModuleCfg
			{
				uiName = "ModuleScenarioSelectCard",
				pfPath = "UI/Pages/Scenario/Select/ModuleScenarioSelectCard.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"ModuleScenarioSelectCell",
			new UISubModuleCfg
			{
				uiName = "ModuleScenarioSelectCell",
				pfPath = "UI/Pages/Scenario/Select/ModuleScenarioSelectCell.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"ModuleOutCultivationHeroHead",
			new UISubModuleCfg
			{
				uiName = "ModuleOutCultivationHeroHead",
				pfPath = "UI/Pages/Scenario/Select/ModuleOutCultivationHeroHead.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"ModuleManagedBattleSwitch",
			new UISubModuleCfg
			{
				uiName = "ModuleManagedBattleSwitch",
				pfPath = "UI/Pages/ManagedBattle/ManagedBattleSwitch.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"cellCatalogPet",
			new UISubModuleCfg
			{
				uiName = "cellCatalogPet",
				pfPath = "UI/Pages/PetCatalogue/cellCatalogPet",
				scriptPath = "ui.pages.petCatalogue.cellCatalogPet",
				bNeedUpdate = false
			}
		},
		{
			"modulePetCard",
			new UISubModuleCfg
			{
				uiName = "modulePetCard",
				pfPath = "UI/Pages/PetBox/modulePetCard.prefab",
				scriptPath = "ui.pages.pet.new.modulePetCard",
				bNeedUpdate = false
			}
		},
		{
			"moduleProductInfoDesc_accessory",
			new UISubModuleCfg
			{
				uiName = "moduleProductInfoDesc_accessory",
				pfPath = "UI/Pages/Product/moduleProductInfoDesc_accessory",
				scriptPath = "ui.pages.product.moduleProductInfoDesc_accessory",
				bNeedUpdate = false
			}
		},
		{
			"moduleAttendance",
			new UISubModuleCfg
			{
				uiName = "moduleAttendance",
				pfPath = "UI/Pages/GameAct/Modules/moduleAttendance",
				scriptPath = "ui.pages.gameAct.moduleAttendance",
				bNeedUpdate = false
			}
		},
		{
			"moduleActivityBondsMission",
			new UISubModuleCfg
			{
				uiName = "moduleActivityBondsMission",
				pfPath = "UI/Pages/GameAct/Modules/moduleActivityBondsMission",
				scriptPath = "ui.pages.gameAct.moduleActivityBondsMission",
				bNeedUpdate = false
			}
		},
		{
			"moduleActivityCommit",
			new UISubModuleCfg
			{
				uiName = "moduleActivityCommit",
				pfPath = "UI/Pages/GameAct/Modules/moduleActivityCommit",
				scriptPath = "ui.pages.gameAct.moduleActivityCommit",
				bNeedUpdate = false
			}
		},
		{
			"moduleGameActivityDoubleReward",
			new UISubModuleCfg
			{
				uiName = "moduleGameActivityDoubleReward",
				pfPath = "UI/Pages/GameAct/Modules/moduleGameActivityDoubleReward",
				scriptPath = "ui.pages.gameAct.doubleDrop.moduleGameActivityDoubleReward",
				bNeedUpdate = false
			}
		},
		{
			"moduleActivityHeroTrial",
			new UISubModuleCfg
			{
				uiName = "moduleActivityHeroTrial",
				pfPath = "UI/Pages/GameAct/Modules/moduleActivityHeroTrial",
				scriptPath = "ui.pages.gameAct.moduleActivityHeroTrial",
				bNeedUpdate = false
			}
		},
		{
			"moduleGameActivityKiboBattle",
			new UISubModuleCfg
			{
				uiName = "moduleGameActivityKiboBattle",
				pfPath = "UI/Pages/GameAct/Modules/moduleGameActivityKiboBattle",
				scriptPath = "ui.pages.gameAct.moduleGameActivityKiboBattle",
				bNeedUpdate = false
			}
		},
		{
			"moduleGameActivityKiboTravel",
			new UISubModuleCfg
			{
				uiName = "moduleGameActivityKiboTravel",
				pfPath = "UI/Pages/GameAct/Modules/moduleGameActivityKiboTravel",
				scriptPath = "ui.pages.gameAct.moduleGameActivityKiboTravel",
				bNeedUpdate = false
			}
		},
		{
			"moduleLimitedTimeActivity",
			new UISubModuleCfg
			{
				uiName = "moduleLimitedTimeActivity",
				pfPath = "UI/Pages/GameAct/Modules/moduleLimitedTimeActivity",
				scriptPath = "ui.pages.gameAct.limitedTimeActivity.moduleLimitedTimeActivity",
				bNeedUpdate = false
			}
		},
		{
			"moduleGameActivityMainTaskReward",
			new UISubModuleCfg
			{
				uiName = "moduleGameActivityMainTaskReward",
				pfPath = "UI/Pages/GameAct/Modules/moduleGameActivityMainTaskReward",
				scriptPath = "ui.pages.gameAct.mainTaskReward.moduleGameActivityMainTaskReward",
				bNeedUpdate = false
			}
		},
		{
			"moduleGameActivityStarLevel",
			new UISubModuleCfg
			{
				uiName = "moduleGameActivityStarLevel",
				pfPath = "UI/Pages/GameAct/Modules/moduleGameActivityStarLevel",
				scriptPath = "ui.pages.gameAct.ActivityStarLevel.moduleGameActivityStarLevel",
				bNeedUpdate = false
			}
		},
		{
			"moduleActivityParty",
			new UISubModuleCfg
			{
				uiName = "moduleActivityParty",
				pfPath = "UI/Pages/GameAct/Modules/moduleActivityParty",
				scriptPath = "ui.pages.gameAct.moduleActivityParty",
				bNeedUpdate = false
			}
		},
		{
			"moduleGameActivityRedungeon",
			new UISubModuleCfg
			{
				uiName = "moduleGameActivityRedungeon",
				pfPath = "UI/Pages/GameAct/Modules/moduleGameActivityRedungeon",
				scriptPath = "ui.pages.gameAct.moduleGameActivityRedungeon",
				bNeedUpdate = false
			}
		},
		{
			"moduleGameActivitySpecialProbabilityBoost",
			new UISubModuleCfg
			{
				uiName = "moduleGameActivitySpecialProbabilityBoost",
				pfPath = "UI/Pages/GameAct/Modules/moduleGameActivitySpecialProbabilityBoost",
				scriptPath = "ui.pages.gameAct.moduleGameActivitySpecialProbabilityBoost",
				bNeedUpdate = false
			}
		},
		{
			"moduleNDaysActivity",
			new UISubModuleCfg
			{
				uiName = "moduleNDaysActivity",
				pfPath = "UI/Pages/GameAct/Modules/moduleNDaysActivity",
				scriptPath = "ui.pages.gameAct.nDaysActivity.moduleNDaysActivity",
				bNeedUpdate = false
			}
		},
		{
			"moduleActivitySurvey",
			new UISubModuleCfg
			{
				uiName = "moduleActivitySurvey",
				pfPath = "UI/Pages/GameAct/Modules/moduleActivitySurvey",
				scriptPath = "ui.pages.gameAct.moduleActivitySurvey",
				bNeedUpdate = false
			}
		},
		{
			"moduleGameActivityTask",
			new UISubModuleCfg
			{
				uiName = "moduleGameActivityTask",
				pfPath = "UI/Pages/GameAct/Modules/moduleGameActivityTask",
				scriptPath = "ui.pages.gameAct.moduleGameActivityTask",
				bNeedUpdate = false
			}
		},
		{
			"moduleActivityTravelLog",
			new UISubModuleCfg
			{
				uiName = "moduleActivityTravelLog",
				pfPath = "UI/Pages/GameAct/Modules/moduleActivityTravelLog",
				scriptPath = "ui.pages.gameAct.moduleActivityTravelLog",
				bNeedUpdate = false
			}
		},
		{
			"moduleActivitySunSet",
			new UISubModuleCfg
			{
				uiName = "moduleActivitySunSet",
				pfPath = "UI/Pages/GameAct/Modules/moduleActivitySunSet",
				scriptPath = "ui.pages.gameAct.moduleActivitySunSet",
				bNeedUpdate = false
			}
		},
		{
			"moduleRealTimeCatchSkillControlPc",
			new UISubModuleCfg
			{
				uiName = "moduleRealTimeCatchSkillControlPc",
				pfPath = "UI/Pages/BattlePage/moduleRealTimeCatchSkillContrlPC.prefab",
				scriptPath = "ui.pages.battle.moduleBattleControlNew",
				bNeedUpdate = false
			}
		},
		{
			"moduleRealTimeCatchSkillControlMobile",
			new UISubModuleCfg
			{
				uiName = "moduleRealTimeCatchSkillControlMobile",
				pfPath = "UI/Pages/BattlePage/moduleRealTimeCatchSkillControlMobile.prefab",
				scriptPath = "ui.pages.battle.moduleSkillControlMobile",
				bNeedUpdate = false
			}
		},
		{
			"cellSortFilterDropdown",
			new UISubModuleCfg
			{
				uiName = "cellSortFilterDropdown",
				pfPath = "UI/Pages/SortFilter/cellSortFilterDropdown.prefab",
				scriptPath = "ui.modulePages.sortFilter.cellSortFilterDropdown",
				bNeedUpdate = false
			}
		},
		{
			"modulePetBoxAttrInfo",
			new UISubModuleCfg
			{
				uiName = "modulePetBoxAttrInfo",
				pfPath = "UI/Pages/Pet/modulePetBoxAttrInfo.prefab",
				scriptPath = "ui.pages.pet.new.modulePetBoxAttrInfo",
				bNeedUpdate = false
			}
		},
		{
			"modulePetPixelIcon",
			new UISubModuleCfg
			{
				uiName = "modulePetPixelIcon",
				pfPath = "",
				scriptPath = "ui.pages.pet.modulePetPixelIcon",
				bNeedUpdate = false
			}
		},
		{
			"moduleTripleFolderEffect",
			new UISubModuleCfg
			{
				uiName = "moduleTripleFolderEffect",
				pfPath = "UI/Pages/Journey/soulessenceModule.prefab",
				scriptPath = "ui.pages.gameAct.moduleTripleFolderEffect",
				bNeedUpdate = false
			}
		},
		{
			"moduleJiyiBattleControlMobile",
			new UISubModuleCfg
			{
				uiName = "moduleJiyiBattleControlMobile",
				pfPath = "UI/Pages/JiyiPavillion/Module/ModuleJiyiBattle/moduleJiyiBattleControlMobile.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleJiyiBattleControlPc",
			new UISubModuleCfg
			{
				uiName = "moduleJiyiBattleControlPc",
				pfPath = "UI/Pages/JiyiPavillion/Module/ModuleJiyiBattle/moduleJiyiBattleControlPc.prefab",
				scriptPath = "",
				bNeedUpdate = false
			}
		},
		{
			"moduleStandby",
			new UISubModuleCfg
			{
				uiName = "moduleStandby",
				pfPath = "UI/Pages/Main/moduleStandby.prefab",
				scriptPath = "ui.pages.Main.moduleStandby",
				bNeedUpdate = false
			}
		}
	};

	public static readonly Dictionary<string, ShortCutInputMapUnit> inputMap = new Dictionary<string, ShortCutInputMapUnit>
	{
		["pageAttendance"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.BlanketInputMap,
			enableUI = true
		},
		["pageTimeline"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.BlanketInputMap,
			enableUI = true
		},
		["dialogWindow"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.BlanketInputMap,
			enableUI = true
		},
		["pageVideo"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.BlanketInputMap,
			enableUI = true
		},
		["pageReward"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.BlanketInputMap,
			enableUI = true
		},
		["pageGetPetEgg"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.BlanketInputMap,
			enableUI = true
		},
		["pagePetFinishDuel"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.BlanketInputMap,
			enableUI = true
		},
		["pageProduct"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.BlanketInputMap,
			enableUI = true
		},
		["pageBuildingUpgrade"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.BlanketInputMap,
			enableUI = true
		},
		["pageStation"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.BlanketInputMap,
			enableUI = true
		},
		["pageMainCity"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.MainInputMap,
			enableUI = true
		},
		["pageOtaku"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.MainInputMap,
			enableUI = true
		},
		["pageOtakuEdit"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.MainInputMap,
			enableUI = true
		},
		["pageOtakuPut"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.MainInputMap,
			enableUI = true
		},
		["pageFishing"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.FishingInputMap,
			enableUI = true
		},
		["pageMask"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.MainInputMap,
			enableUI = true
		},
		["pageBigMap"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageBigMapMap,
			enableUI = true
		},
		["pageMapCollection"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageMapCollection,
			enableUI = true
		},
		["pageChat"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageChatInputMap,
			enableUI = true
		},
		["PageSimulatorMain"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.MainInputMap,
			enableUI = true
		},
		["pageMainKiboDuelSimulator"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.MainInputMap,
			enableUI = true
		},
		["pageLevelSimulator"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.MainInputMap,
			enableUI = true
		},
		["PagePurifySimulator"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.MainInputMap,
			enableUI = true
		},
		["pageWorldBattleLocal"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.MainInputMap,
			enableUI = true
		},
		["pageWorldBattleLocalPC"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.MainInputMap,
			enableUI = true
		},
		["pageSimulatorBattle"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.MainInputMap,
			enableUI = true
		},
		["pageSimulatorBattlePC"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.MainInputMap,
			enableUI = true
		},
		["gmHeroView"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.MainInputMap,
			enableUI = true
		},
		["pageWorldBattle"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.MainInputMap,
			enableUI = true
		},
		["pageWorldBattlePC"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.MainInputMap,
			enableUI = true
		},
		["pageFaceIn"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.MainInputMap,
			enableUI = true
		},
		["pageHomePlayerEditNew"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PagePlayerEditInputMap,
			enableUI = true
		},
		["pageHomePlayerEditCS"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PagePlayerEditInputMap,
			enableUI = true
		},
		["pageHomePlayerEditMobile"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PagePlayerEditInputMap,
			enableUI = true
		},
		["PageHomeCropEditor"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageHomeCropEditor,
			enableUI = true
		},
		["pageMOD"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageMODMap,
			enableUI = true
		},
		["pagePhotographScene"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PagePhotoMap,
			enableUI = true
		},
		["pagePhotographPoint"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PagePhotographPoint,
			enableUI = true
		},
		["pagePhotographPlayable"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PagePhotographPoint,
			enableUI = true
		},
		["pagePhoto"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PagePhotoMap,
			enableUI = true
		},
		["pageWorldLevelChange"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.MainInputMap,
			enableUI = true
		},
		["pageBattlePetCatch"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PetCatch,
			enableUI = true
		},
		["pageBag"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageBag,
			enableUI = true
		},
		["pageHomeBag"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageHomeBag,
			enableUI = true
		},
		["pagePetDuel"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.IgnoreInputMap,
			enableUI = true
		},
		["pagePetBox"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PagePetBox,
			enableUI = true
		},
		["pagePetDuelFormationNew"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PagePetDuelFormationNew,
			enableUI = true
		},
		["pagePetDuelMain"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PagePetDuelMain,
			enableUI = true
		},
		["dialogBranchWindow_NewStory"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageDialogueBranch,
			enableUI = true
		},
		["dialogWindow_NewStory"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageDialogue,
			enableUI = true
		},
		["dialogNpcWindow_NewStory"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageDialogue,
			enableUI = true
		},
		["pagePlayerExpUp"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.MainInputMap,
			enableUI = true
		},
		["pagePlayerLevelUp"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.MainInputMap,
			enableUI = true
		},
		["pageQTELine"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageQTE,
			enableUI = true
		},
		["pageQTECircle"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageQTE,
			enableUI = true
		},
		["pageSituation"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageSituation,
			enableUI = true
		},
		["pageWearPet"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageWearPet,
			enableUI = true
		},
		["pageMultiTeam"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageMultiTeam,
			enableUI = true
		},
		["pageHomeCropBox"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageHomeCropBox,
			enableUI = true
		},
		["pageNestTeam"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageNestTeam,
			enableUI = true
		},
		["PagePopperPartyCity"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PagePopperParty,
			enableUI = true
		},
		["pageGuideInfoWindow"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageGuideInfoWindowMap,
			enableUI = true
		},
		["PageQuickItemBar"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageQuickItemBar,
			enableUI = true
		},
		["PageSkyBattle"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageSkyBattle,
			enableUI = true
		},
		["PageCoolRunning"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageCoolRunning,
			enableUI = true
		},
		["pageGuideBossInfo"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageGuideBossInfo,
			enableUI = true
		},
		["pageMainMenu"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageMainMenu,
			enableUI = true
		},
		["pageRepairJadeGame"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageRepairJadeGame,
			enableUI = true
		},
		["pageMidiShoot"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageMidiShoot,
			enableUI = true
		},
		["pageHomeCenterNew"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageHomeCenter,
			enableUI = true
		},
		["PageHomeExchangeSell"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageHomeExchangeSell,
			enableUI = true
		},
		["PageMultipleTeam"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageMultipleTeam,
			enableUI = true
		},
		["PageWorldMapLv"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageWorldMapLv,
			enableUI = true
		},
		["pageMusicGame"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageMusicGame,
			enableUI = true
		},
		["pageGachaGift"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageGachaGiftMap,
			enableUI = true
		},
		["pagePlayablePause"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.MainPlayableInputMap,
			enableUI = true
		},
		["PageBowling"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageBowling,
			enableUI = true
		},
		["PageHomeDormQte"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.PageHomeDormQte,
			enableUI = true
		},
		["pageTipBubbleNew"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.IgnoreInputMap,
			enableUI = true
		},
		["pageTipBubble"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.IgnoreInputMap,
			enableUI = true
		},
		["pagePlayableMain"] = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.IgnoreInputMap,
			enableUI = true
		}
	};
}
