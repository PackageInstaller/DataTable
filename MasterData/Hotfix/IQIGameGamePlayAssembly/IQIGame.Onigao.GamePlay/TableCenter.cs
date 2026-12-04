using System;
using System.IO;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class TableCenter
{
	private static ResLoader _resloader;

	public const string TableResPath = "Res/11_Tables/";

	private static bool isEditorMode => false;

	public static TbCfgI18N i18n { get; private set; }

	public static TbCfgGlobal global { get; private set; }

	public static TbCfgText text { get; private set; }

	public static TbCfgErrorCode errorCode { get; private set; }

	public static TbCfgNotice notice { get; private set; }

	public static TbCfgResource resource { get; private set; }

	public static TbCfgAudio audio { get; private set; }

	public static TbCfgEntityBindPoint entityBindPoint { get; private set; }

	public static TbCfgCondition condition { get; private set; }

	public static TbCfgGmCmd gmCmd { get; private set; }

	public static TbCfgGmBatchCmd gmBatchCmd { get; private set; }

	public static TbCfgDevelopSetting developSetting { get; private set; }

	public static TbCfgTailingBubble tailingBubble { get; private set; }

	public static TbCfgRedDot redDot { get; private set; }

	public static TbCfgPlayerParam playerParam { get; private set; }

	public static TbCfgAutoTextI18N autoTextI18N { get; private set; }

	public static TbCfgLandmark landmark { get; private set; }

	public static TbCfgRoleRandomName roleRandomName { get; private set; }

	public static TbCfgRole role { get; private set; }

	public static TbCfgItem item { get; private set; }

	public static TbCfgFunctionType functionType { get; private set; }

	public static TbCfgSystemEffect systemEffect { get; private set; }

	public static TbCfgJump jump { get; private set; }

	public static TbCfgSoul soul { get; private set; }

	public static TbCfgHero hero { get; private set; }

	public static TbCfgHeroLevel heroLevel { get; private set; }

	public static TbCfgHeroStar heroStar { get; private set; }

	public static TbCfgHeroAwaken heroAwaken { get; private set; }

	public static TbCfgHeroFateTrajectory heroFateTrajectory { get; private set; }

	public static TbCfgEquipLevel equipLevel { get; private set; }

	public static TbCfgEquipStar equipStar { get; private set; }

	public static TbCfgEquipSkin equipSkin { get; private set; }

	public static TbCfgSkin skin { get; private set; }

	public static TbCfgStoryDialog storyDialog { get; private set; }

	public static TbCfgQuest quest { get; private set; }

	public static TbCfgQuestChapter questChapter { get; private set; }

	public static TbCfgMail mail { get; private set; }

	public static TbCfgQuestPhase questPhase { get; private set; }

	public static TbCfgMallType mallType { get; private set; }

	public static TbCfgMallItem mallItem { get; private set; }

	public static TbCfgMonthCard monthCard { get; private set; }

	public static TbCfgPet pet { get; private set; }

	public static TbCfgPetLevel petLevel { get; private set; }

	public static TbCfgPetRandomAttrPool petRandomAttrPool { get; private set; }

	public static TbCfgPetIncubateRandomPool petIncubateRandomPool { get; private set; }

	public static TbCfgPlayerAvatar playerAvatar { get; private set; }

	public static TbCfgPlayerAvatarFrame playerAvatarFrame { get; private set; }

	public static TbCfgPlayerCoatOfArms playerCoatOfArms { get; private set; }

	public static TbCfgStoryNpc storyNpc { get; private set; }

	public static TbCfgNonLevelServiceUnit nonLevelServiceUnit { get; private set; }

	public static TbCfgNonLevelExecution nonLevelExecution { get; private set; }

	public static TbCfgGuide guide { get; private set; }

	public static TbCfgGuideStep guideStep { get; private set; }

	public static TbCfgCV cv { get; private set; }

	public static TbCfgUniAnimResource uniAnimResource { get; private set; }

	public static TbCfgUniAnimAction uniAnimAction { get; private set; }

	public static TbCfgUniAnimForm uniAnimForm { get; private set; }

	public static TbCfgSoulFavor soulFavor { get; private set; }

	public static TbCfgGift gift { get; private set; }

	public static TbCfgPlayerLevel playerLevel { get; private set; }

	public static TbCfgPlayerProfileCard playerProfileCard { get; private set; }

	public static TbCfgSoulMemoryChapter soulMemoryChapter { get; private set; }

	public static TbCfgSoulPlotGroup soulPlotGroup { get; private set; }

	public static TbCfgSoulPlotChapter soulPlotChapter { get; private set; }

	public static TbCfgMusic music { get; private set; }

	public static TbCfgCustomUIBG customUIBG { get; private set; }

	public static TbCfgLottery lottery { get; private set; }

	public static TbCfgLotteryCard lotteryCard { get; private set; }

	public static TbCfgLotteryPool lotteryPool { get; private set; }

	public static TbCfgPuzzleAdv puzzleAdv { get; private set; }

	public static TbCfgPuzzleAdvClue puzzleAdvClue { get; private set; }

	public static TbCfgPuzzleAdvParts puzzleAdvParts { get; private set; }

	public static TbCfgPuzzleAdvRoom puzzleAdvRoom { get; private set; }

	public static TbCfgPuzzleAdvTalk puzzleAdvTalk { get; private set; }

	public static TbCfgPuzzleAdvTip puzzleAdvTip { get; private set; }

	public static TbCfgPuzzleAdvTargetTips puzzleAdvTargetTips { get; private set; }

	public static TbCfgSmallTheater smallTheater { get; private set; }

	public static TbCfgSmallTheaterDialog smallTheaterDialog { get; private set; }

	public static TbCfgChatEmoji chatEmoji { get; private set; }

	public static TbCfgChatFrame chatFrame { get; private set; }

	public static TbCfgChallenge challenge { get; private set; }

	public static TbCfgChallengeLevel challengeLevel { get; private set; }

	public static TbCfgChatEmojiLabel chatEmojiLabel { get; private set; }

	public static TbCfgHolidayTime holidayTime { get; private set; }

	public static TbCfgSkinAccessory skinAccessory { get; private set; }

	public static TbCfgOperateEvents operateEvents { get; private set; }

	public static TbCfgGachaPoolEvent gachaPoolEvent { get; private set; }

	public static TbCfgGachaPoolReward gachaPoolReward { get; private set; }

	public static TbCfgSignIn signIn { get; private set; }

	public static TbCfgExchange exchange { get; private set; }

	public static TbCfgTowerFloor towerFloor { get; private set; }

	public static TbCfgTower tower { get; private set; }

	public static TbCfgDailySignInEvent dailySignInEvent { get; private set; }

	public static TbCfgPetEggChallenge petEggChallenge { get; private set; }

	public static TbCfgPetEggChallengeLevel petEggChallengeLevel { get; private set; }

	public static TbCfgEntityDescription entityDescription { get; private set; }

	public static TbCfgWorldBossEvent worldBossEvent { get; private set; }

	public static TbCfgWorldBossEventAffixGroup worldBossEventAffixGroup { get; private set; }

	public static TbCfgRank rank { get; set; }

	public static TbCfgRankRewards rankRewards { get; private set; }

	public static TbCfgSMS sms { get; private set; }

	public static TbCfgSMSDialog smsDialog { get; private set; }

	public static TbCfgSMSNpc smsNpc { get; private set; }

	public static TbCfgDatingPlace datingPlace { get; private set; }

	public static TbCfgDatingEvents datingEvents { get; private set; }

	public static TbCfgTerminology terminology { get; set; }

	public static TbCfgMainCityNpc mainCityNpc { get; private set; }

	public static TbCfgMainCityFoodBuff mainCityFoodBuff { get; private set; }

	public static TbCfgSerialBubbleStory serialBubbleStory { get; private set; }

	public static TbCfgLevel level { get; private set; }

	public static TbCfgPhysicalEntity physicalEntity { get; private set; }

	public static TbCfgRegionInstance regionInstance { get; private set; }

	public static TbCfgWorld world { get; private set; }

	public static TbCfgRegionCategory regionCategory { get; private set; }

	public static TbCfgScene scene { get; private set; }

	public static TbCfgLevelParam levelParam { get; private set; }

	public static TbCfgEntityBubble entityBubble { get; private set; }

	public static TbCfgEntityBubbleGroup entityBubbleGroup { get; private set; }

	public static TbCfgLevelScreenSwitch levelScreenSwitch { get; private set; }

	public static TbCfgEntityAnimAction entityAnimAction { get; private set; }

	public static TbCfgLevelEntityState levelEntityState { get; private set; }

	public static TbCfgLevelEntityInfo levelEntityInfo { get; private set; }

	public static TbCfgLevelCamera levelCamera { get; private set; }

	public static TbCfgLevelSceneEffect levelSceneEffect { get; private set; }

	public static TbCfgLevelBuff levelBuff { get; private set; }

	public static TbCfgEntityInteractType entityInteractType { get; private set; }

	public static TbCfgSceneGround sceneGround { get; private set; }

	public static TbCfgLevelEntityViewTriggerAction levelEntityViewTriggerAction { get; private set; }

	public static TbCfgMonsterTeamGroup monsterTeamGroup { get; private set; }

	public static TbCfgDropLib dropLib { get; private set; }

	public static TbCfgDropLibControl dropLibControl { get; private set; }

	public static TbCfgLevelItemSubmit levelItemSubmit { get; private set; }

	public static TbCfgLevelItemJudge levelItemJudge { get; private set; }

	public static TbCfgQuickBarItem quickBarItem { get; private set; }

	public static TbCfgPortablePart portablePart { get; private set; }

	public static TbCfgLevelDynamicKey levelDynamicKey { get; private set; }

	public static TbCfgMapUiEntity mapUiEntity { get; private set; }

	public static TbCfgLevelCustomTriggerKey levelCustomTriggerKey { get; private set; }

	public static TbCfgLevelPlayTailAfter levelPlayTailAfter { get; private set; }

	public static TbCfgBuff buff { get; private set; }

	public static TbCfgBuffEffect buffeffect { get; private set; }

	public static TbCfgFormula formula { get; private set; }

	public static TbCfgAttribute attribute { get; private set; }

	public static TbCfgPabilityAttribute pabilityAttribute { get; private set; }

	public static TbCfgSkill skill { get; private set; }

	public static TbCfgSkillLevel skillLevel { get; private set; }

	public static TbCfgMonster monster { get; private set; }

	public static TbCfgMonsterTeam monsterTeam { get; private set; }

	public static TbCfgMonsterAttrCorrect monsterAttrCorrect { get; private set; }

	public static TbCfgMonsterPowerType monsterPowerType { get; private set; }

	public static TbCfgBattleScene battleScene { get; private set; }

	public static TbCfgBattleMorphs battleMorphs { get; private set; }

	public static TbCfgBattleAIMove battleAIMove { get; private set; }

	public static TbCfgLocalBattle localBattle { get; private set; }

	public static TbCfgBattleCondition battleCondition { get; private set; }

	public static TbCfgBattleTransition battleTransition { get; private set; }

	public static TbCfgBattleBubble battleBubble { get; private set; }

	public static TbCfgGuideBattle guideBattle { get; private set; }

	public static TbCfgSkillDesc skillDesc { get; private set; }

	public static TbCfgSkillTag skillTag { get; private set; }

	public static async UniTask LoadTables()
	{
		_resloader = ResLoader.Create();
		_resloader.LoadAssetBundle("Res/11_Tables/".Remove("Res/11_Tables/".Length - 1) + ".ab");
		Func<string, ByteBuf> loadFunc = LoadTableInternal;
		try
		{
			i18n = TbCfgI18N.LoadFromFunc(loadFunc);
			global = TbCfgGlobal.LoadFromFunc(loadFunc);
			text = TbCfgText.LoadFromFunc(loadFunc);
			errorCode = TbCfgErrorCode.LoadFromFunc(loadFunc);
			notice = TbCfgNotice.LoadFromFunc(loadFunc);
			resource = TbCfgResource.LoadFromFunc(loadFunc);
			audio = TbCfgAudio.LoadFromFunc(loadFunc);
			entityBindPoint = TbCfgEntityBindPoint.LoadFromFunc(loadFunc);
			gmCmd = TbCfgGmCmd.LoadFromFunc(loadFunc);
			gmBatchCmd = TbCfgGmBatchCmd.LoadFromFunc(loadFunc);
			developSetting = TbCfgDevelopSetting.LoadFromFunc(loadFunc);
			playerAvatar = TbCfgPlayerAvatar.LoadFromFunc(loadFunc);
			playerAvatarFrame = TbCfgPlayerAvatarFrame.LoadFromFunc(loadFunc);
			playerCoatOfArms = TbCfgPlayerCoatOfArms.LoadFromFunc(loadFunc);
			tailingBubble = TbCfgTailingBubble.LoadFromFunc(loadFunc);
			redDot = TbCfgRedDot.LoadFromFunc(loadFunc);
			playerParam = TbCfgPlayerParam.LoadFromFunc(loadFunc);
			autoTextI18N = TbCfgAutoTextI18N.LoadFromFunc(loadFunc);
			landmark = TbCfgLandmark.LoadFromFunc(loadFunc);
			await UniTask.Yield();
			roleRandomName = TbCfgRoleRandomName.LoadFromFunc(loadFunc);
			role = TbCfgRole.LoadFromFunc(loadFunc);
			item = TbCfgItem.LoadFromFunc(loadFunc);
			functionType = TbCfgFunctionType.LoadFromFunc(loadFunc);
			systemEffect = TbCfgSystemEffect.LoadFromFunc(loadFunc);
			jump = TbCfgJump.LoadFromFunc(loadFunc);
			hero = TbCfgHero.LoadFromFunc(loadFunc);
			heroLevel = TbCfgHeroLevel.LoadFromFunc(loadFunc);
			heroStar = TbCfgHeroStar.LoadFromFunc(loadFunc);
			heroAwaken = TbCfgHeroAwaken.LoadFromFunc(loadFunc);
			heroFateTrajectory = TbCfgHeroFateTrajectory.LoadFromFunc(loadFunc);
			equipLevel = TbCfgEquipLevel.LoadFromFunc(loadFunc);
			equipStar = TbCfgEquipStar.LoadFromFunc(loadFunc);
			equipSkin = TbCfgEquipSkin.LoadFromFunc(loadFunc);
			soul = TbCfgSoul.LoadFromFunc(loadFunc);
			skin = TbCfgSkin.LoadFromFunc(loadFunc);
			storyDialog = TbCfgStoryDialog.LoadFromFunc(loadFunc);
			quest = TbCfgQuest.LoadFromFunc(loadFunc);
			questChapter = TbCfgQuestChapter.LoadFromFunc(loadFunc);
			mail = TbCfgMail.LoadFromFunc(loadFunc);
			questPhase = TbCfgQuestPhase.LoadFromFunc(loadFunc);
			mallItem = TbCfgMallItem.LoadFromFunc(loadFunc);
			mallType = TbCfgMallType.LoadFromFunc(loadFunc);
			monthCard = TbCfgMonthCard.LoadFromFunc(loadFunc);
			pet = TbCfgPet.LoadFromFunc(loadFunc);
			petLevel = TbCfgPetLevel.LoadFromFunc(loadFunc);
			petRandomAttrPool = TbCfgPetRandomAttrPool.LoadFromFunc(loadFunc);
			petIncubateRandomPool = TbCfgPetIncubateRandomPool.LoadFromFunc(loadFunc);
			storyNpc = TbCfgStoryNpc.LoadFromFunc(loadFunc);
			nonLevelServiceUnit = TbCfgNonLevelServiceUnit.LoadFromFunc(loadFunc);
			nonLevelExecution = TbCfgNonLevelExecution.LoadFromFunc(loadFunc);
			guide = TbCfgGuide.LoadFromFunc(loadFunc);
			guideStep = TbCfgGuideStep.LoadFromFunc(loadFunc);
			cv = TbCfgCV.LoadFromFunc(loadFunc);
			uniAnimResource = TbCfgUniAnimResource.LoadFromFunc(loadFunc);
			uniAnimAction = TbCfgUniAnimAction.LoadFromFunc(loadFunc);
			uniAnimForm = TbCfgUniAnimForm.LoadFromFunc(loadFunc);
			soulFavor = TbCfgSoulFavor.LoadFromFunc(loadFunc);
			gift = TbCfgGift.LoadFromFunc(loadFunc);
			playerLevel = TbCfgPlayerLevel.LoadFromFunc(loadFunc);
			playerProfileCard = TbCfgPlayerProfileCard.LoadFromFunc(loadFunc);
			soulMemoryChapter = TbCfgSoulMemoryChapter.LoadFromFunc(loadFunc);
			music = TbCfgMusic.LoadFromFunc(loadFunc);
			customUIBG = TbCfgCustomUIBG.LoadFromFunc(loadFunc);
			lottery = TbCfgLottery.LoadFromFunc(loadFunc);
			lotteryCard = TbCfgLotteryCard.LoadFromFunc(loadFunc);
			lotteryPool = TbCfgLotteryPool.LoadFromFunc(loadFunc);
			soulPlotGroup = TbCfgSoulPlotGroup.LoadFromFunc(loadFunc);
			soulPlotChapter = TbCfgSoulPlotChapter.LoadFromFunc(loadFunc);
			challenge = TbCfgChallenge.LoadFromFunc(loadFunc);
			challengeLevel = TbCfgChallengeLevel.LoadFromFunc(loadFunc);
			puzzleAdv = TbCfgPuzzleAdv.LoadFromFunc(loadFunc);
			puzzleAdvClue = TbCfgPuzzleAdvClue.LoadFromFunc(loadFunc);
			puzzleAdvParts = TbCfgPuzzleAdvParts.LoadFromFunc(loadFunc);
			puzzleAdvRoom = TbCfgPuzzleAdvRoom.LoadFromFunc(loadFunc);
			puzzleAdvTalk = TbCfgPuzzleAdvTalk.LoadFromFunc(loadFunc);
			puzzleAdvTip = TbCfgPuzzleAdvTip.LoadFromFunc(loadFunc);
			puzzleAdvTargetTips = TbCfgPuzzleAdvTargetTips.LoadFromFunc(loadFunc);
			smallTheater = TbCfgSmallTheater.LoadFromFunc(loadFunc);
			smallTheaterDialog = TbCfgSmallTheaterDialog.LoadFromFunc(loadFunc);
			chatEmoji = TbCfgChatEmoji.LoadFromFunc(loadFunc);
			chatFrame = TbCfgChatFrame.LoadFromFunc(loadFunc);
			chatEmojiLabel = TbCfgChatEmojiLabel.LoadFromFunc(loadFunc);
			holidayTime = TbCfgHolidayTime.LoadFromFunc(loadFunc);
			skinAccessory = TbCfgSkinAccessory.LoadFromFunc(loadFunc);
			operateEvents = TbCfgOperateEvents.LoadFromFunc(loadFunc);
			gachaPoolEvent = TbCfgGachaPoolEvent.LoadFromFunc(loadFunc);
			gachaPoolReward = TbCfgGachaPoolReward.LoadFromFunc(loadFunc);
			signIn = TbCfgSignIn.LoadFromFunc(loadFunc);
			exchange = TbCfgExchange.LoadFromFunc(loadFunc);
			towerFloor = TbCfgTowerFloor.LoadFromFunc(loadFunc);
			tower = TbCfgTower.LoadFromFunc(loadFunc);
			dailySignInEvent = TbCfgDailySignInEvent.LoadFromFunc(loadFunc);
			petEggChallenge = TbCfgPetEggChallenge.LoadFromFunc(loadFunc);
			petEggChallengeLevel = TbCfgPetEggChallengeLevel.LoadFromFunc(loadFunc);
			entityDescription = TbCfgEntityDescription.LoadFromFunc(loadFunc);
			worldBossEvent = TbCfgWorldBossEvent.LoadFromFunc(loadFunc);
			worldBossEventAffixGroup = TbCfgWorldBossEventAffixGroup.LoadFromFunc(loadFunc);
			rank = TbCfgRank.LoadFromFunc(loadFunc);
			rankRewards = TbCfgRankRewards.LoadFromFunc(loadFunc);
			sms = TbCfgSMS.LoadFromFunc(loadFunc);
			smsDialog = TbCfgSMSDialog.LoadFromFunc(loadFunc);
			smsNpc = TbCfgSMSNpc.LoadFromFunc(loadFunc);
			datingPlace = TbCfgDatingPlace.LoadFromFunc(loadFunc);
			datingEvents = TbCfgDatingEvents.LoadFromFunc(loadFunc);
			terminology = TbCfgTerminology.LoadFromFunc(loadFunc);
			await UniTask.Yield();
			mainCityNpc = TbCfgMainCityNpc.LoadFromFunc(loadFunc);
			mainCityFoodBuff = TbCfgMainCityFoodBuff.LoadFromFunc(loadFunc);
			serialBubbleStory = TbCfgSerialBubbleStory.LoadFromFunc(loadFunc);
			await UniTask.Yield();
			level = TbCfgLevel.LoadFromFunc(loadFunc);
			physicalEntity = TbCfgPhysicalEntity.LoadFromFunc(loadFunc);
			regionInstance = TbCfgRegionInstance.LoadFromFunc(loadFunc);
			world = TbCfgWorld.LoadFromFunc(loadFunc);
			regionCategory = TbCfgRegionCategory.LoadFromFunc(loadFunc);
			scene = TbCfgScene.LoadFromFunc(loadFunc);
			levelParam = TbCfgLevelParam.LoadFromFunc(loadFunc);
			condition = TbCfgCondition.LoadFromFunc(loadFunc);
			entityBubble = TbCfgEntityBubble.LoadFromFunc(loadFunc);
			entityBubbleGroup = TbCfgEntityBubbleGroup.LoadFromFunc(loadFunc);
			levelScreenSwitch = TbCfgLevelScreenSwitch.LoadFromFunc(loadFunc);
			entityAnimAction = TbCfgEntityAnimAction.LoadFromFunc(loadFunc);
			levelEntityState = TbCfgLevelEntityState.LoadFromFunc(loadFunc);
			levelEntityInfo = TbCfgLevelEntityInfo.LoadFromFunc(loadFunc);
			levelCamera = TbCfgLevelCamera.LoadFromFunc(loadFunc);
			levelSceneEffect = TbCfgLevelSceneEffect.LoadFromFunc(loadFunc);
			levelBuff = TbCfgLevelBuff.LoadFromFunc(loadFunc);
			entityInteractType = TbCfgEntityInteractType.LoadFromFunc(loadFunc);
			sceneGround = TbCfgSceneGround.LoadFromFunc(loadFunc);
			levelEntityViewTriggerAction = TbCfgLevelEntityViewTriggerAction.LoadFromFunc(loadFunc);
			monsterTeamGroup = TbCfgMonsterTeamGroup.LoadFromFunc(loadFunc);
			dropLib = TbCfgDropLib.LoadFromFunc(loadFunc);
			dropLibControl = TbCfgDropLibControl.LoadFromFunc(loadFunc);
			levelItemSubmit = TbCfgLevelItemSubmit.LoadFromFunc(loadFunc);
			levelItemJudge = TbCfgLevelItemJudge.LoadFromFunc(loadFunc);
			quickBarItem = TbCfgQuickBarItem.LoadFromFunc(loadFunc);
			portablePart = TbCfgPortablePart.LoadFromFunc(loadFunc);
			levelDynamicKey = TbCfgLevelDynamicKey.LoadFromFunc(loadFunc);
			mapUiEntity = TbCfgMapUiEntity.LoadFromFunc(loadFunc);
			levelCustomTriggerKey = TbCfgLevelCustomTriggerKey.LoadFromFunc(loadFunc);
			levelPlayTailAfter = TbCfgLevelPlayTailAfter.LoadFromFunc(loadFunc);
			await UniTask.Yield();
			buff = TbCfgBuff.LoadFromFunc(loadFunc);
			buffeffect = TbCfgBuffEffect.LoadFromFunc(loadFunc);
			formula = TbCfgFormula.LoadFromFunc(loadFunc);
			attribute = TbCfgAttribute.LoadFromFunc(loadFunc);
			pabilityAttribute = TbCfgPabilityAttribute.LoadFromFunc(loadFunc);
			skill = TbCfgSkill.LoadFromFunc(loadFunc);
			skillLevel = TbCfgSkillLevel.LoadFromFunc(loadFunc);
			monster = TbCfgMonster.LoadFromFunc(loadFunc);
			monsterTeam = TbCfgMonsterTeam.LoadFromFunc(loadFunc);
			monsterAttrCorrect = TbCfgMonsterAttrCorrect.LoadFromFunc(loadFunc);
			monsterPowerType = TbCfgMonsterPowerType.LoadFromFunc(loadFunc);
			battleScene = TbCfgBattleScene.LoadFromFunc(loadFunc);
			battleMorphs = TbCfgBattleMorphs.LoadFromFunc(loadFunc);
			battleAIMove = TbCfgBattleAIMove.LoadFromFunc(loadFunc);
			localBattle = TbCfgLocalBattle.LoadFromFunc(loadFunc);
			battleCondition = TbCfgBattleCondition.LoadFromFunc(loadFunc);
			battleTransition = TbCfgBattleTransition.LoadFromFunc(loadFunc);
			battleBubble = TbCfgBattleBubble.LoadFromFunc(loadFunc);
			guideBattle = TbCfgGuideBattle.LoadFromFunc(loadFunc);
			skillDesc = TbCfgSkillDesc.LoadFromFunc(loadFunc);
			skillTag = TbCfgSkillTag.LoadFromFunc(loadFunc);
			await UniTask.Yield();
			CfgQuestCache.Init();
		}
		catch (Exception ex)
		{
			throw new Exception("读取配置表异常，请重新导表。exception:" + ex.ToString());
		}
		_resloader?.Put2Pool();
		_resloader = null;
		InjectTableVisitor2Framework();
	}

	private static void InjectTableVisitor2Framework()
	{
		AudioManager.TableVisitorAudio = delegate(int id, out string cueName, out string sheetName, out AudioSourceType audioSourceType, out string selector, out string label, out int block)
		{
			CfgAudio withoutError = audio.GetWithoutError(id);
			if (withoutError == null)
			{
				cueName = null;
				sheetName = null;
				audioSourceType = AudioSourceType.None;
				selector = null;
				label = null;
				block = 0;
				return false;
			}
			cueName = withoutError.Cue;
			sheetName = withoutError.Sheet;
			audioSourceType = (AudioSourceType)withoutError.Type;
			selector = withoutError.Selector;
			label = withoutError.Label;
			block = withoutError.Block;
			return true;
		};
	}

	private static ByteBuf LoadTableInternal(string tableName)
	{
		ResLoader resLoader = ResLoader.Create();
		ByteBuf result = new ByteBuf(resLoader.LoadABAsset<TextAsset>("Res/11_Tables/" + tableName + ".bytes").bytes);
		resLoader.Put2Pool();
		return result;
	}

	private static ByteBuf LoadTableFormFile(string tableName)
	{
		return new ByteBuf(File.ReadAllBytes("Res/11_Tables/" + tableName + ".bytes"));
	}

	public static string GetI18NText(int id)
	{
		CfgI18N withoutError = i18n.GetWithoutError(id);
		if (withoutError == null)
		{
			return string.Empty;
		}
		if (withoutError.RefId > 0)
		{
			return GetI18NText(withoutError.RefId);
		}
		return withoutError.Str;
	}
}
