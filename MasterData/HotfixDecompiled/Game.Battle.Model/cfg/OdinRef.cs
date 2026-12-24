namespace cfg
{
	public static class OdinRef
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CChangeAtk, ValueDropdownItem> <>9__18_0;

			public static Func<CChangeAtk, bool> <>9__18_1;

			public static Func<CChangeAtk, ValueDropdownItem> <>9__18_2;

			public static Func<CAttackCombo, ValueDropdownItem> <>9__19_0;

			public static Func<CAttackCombo, bool> <>9__19_1;

			public static Func<CAttackCombo, ValueDropdownItem> <>9__19_2;

			public static Func<cfg.skill.CDamageDefine, ValueDropdownItem> <>9__20_0;

			public static Func<cfg.skill.CDamageDefine, bool> <>9__20_1;

			public static Func<cfg.skill.CDamageDefine, ValueDropdownItem> <>9__20_2;

			public static Func<CChangeDef, ValueDropdownItem> <>9__21_0;

			public static Func<cfg.unit.CUnit, ValueDropdownItem> <>9__22_0;

			public static Func<cfg.passiveSkill.PassiveSkill, bool> <>9__23_0;

			public static Func<cfg.passiveSkill.PassiveSkill, ValueDropdownItem> <>9__23_1;

			public static Func<cfg.ip_character.CIPCharacter, ValueDropdownItem> <>9__24_1;

			public static Func<cfg.Board.CMercenary, ValueDropdownItem> <>9__24_2;

			public static Func<cfg.passiveSkill.CFeature, ValueDropdownItem> <>9__24_0;

			public static Func<Icon, ValueDropdownItem> <>9__25_0;

			internal ValueDropdownItem <ChangeAttackTypeWithContext>b__18_0(CChangeAtk x)
			{
				return new ValueDropdownItem(ZString.Concat((((CChangeSkill)(x)).Id), (string)(" "), (string)(((CChangeAtk)(x)).DisplayName())), ((CChangeSkill)(x)).Id);
			}

			internal bool <ChangeAttackTypeWithContext>b__18_1(CChangeAtk x)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((CChangeAtk)(x)).OwnerId == ExprUtility.Multiply((-1691519837), (0));
					case 0:
						return (byte)(1) != 0;
					}
					num = ((((CChangeAtk)(x)).OwnerId == AttackComboCharacterContextId) ? 0 : 2);
				}
			}

			internal ValueDropdownItem <ChangeAttackTypeWithContext>b__18_2(CChangeAtk x)
			{
				return new ValueDropdownItem(ZString.Concat((((CChangeSkill)(x)).Id), (string)(" "), (string)(((CChangeAtk)(x)).DisplayName())), ((CChangeSkill)(x)).Id);
			}

			internal ValueDropdownItem <AttackComboTypeWithContext>b__19_0(CAttackCombo x)
			{
				return new ValueDropdownItem(ZString.Concat((((CAttackCombo)(x)).Id), (string)(" "), (string)(((CAttackCombo)(x)).DisplayName())), ((CAttackCombo)(x)).Id);
			}

			internal bool <AttackComboTypeWithContext>b__19_1(CAttackCombo x)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((CAttackCombo)(x)).OwnerId == ExprUtility.Multiply((-1691519837), (0));
					case 0:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					num = ((((CAttackCombo)(x)).OwnerId == AttackComboCharacterContextId) ? 0 : 1);
				}
			}

			internal ValueDropdownItem <AttackComboTypeWithContext>b__19_2(CAttackCombo x)
			{
				return new ValueDropdownItem(ZString.Concat((((CAttackCombo)(x)).Id), (string)(" "), (string)(((CAttackCombo)(x)).DisplayName())), ((CAttackCombo)(x)).Id);
			}

			internal ValueDropdownItem <DamageTypeWithContext>b__20_0(cfg.skill.CDamageDefine x)
			{
				return new ValueDropdownItem(ZString.Concat((((cfg.skill.CDamageDefine)(x)).Id), (string)(" "), (string)(((cfg.skill.CDamageDefine)(x)).DisplayName())), ((cfg.skill.CDamageDefine)(x)).Id);
			}

			internal bool <DamageTypeWithContext>b__20_1(cfg.skill.CDamageDefine x)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((cfg.skill.CDamageDefine)(x)).Character == ExprUtility.Multiply((-1691519837), (0));
					case 2:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					num = ((((cfg.skill.CDamageDefine)(x)).Character != CharacterContextId) ? 1 : 2);
				}
			}

			internal ValueDropdownItem <DamageTypeWithContext>b__20_2(cfg.skill.CDamageDefine x)
			{
				return new ValueDropdownItem(ZString.Concat((((cfg.skill.CDamageDefine)(x)).Id), (string)(" "), (string)(((cfg.skill.CDamageDefine)(x)).DisplayName())), ((cfg.skill.CDamageDefine)(x)).Id);
			}

			internal ValueDropdownItem <ChangeDefId>b__21_0(CChangeDef x)
			{
				return new ValueDropdownItem(ZString.Concat((string)(((CChangeSkill)(x)).Id.ToString()), (string)(" "), (string)(((CChangeDef)(x)).DisplayName())), ((CChangeSkill)(x)).Id);
			}

			internal ValueDropdownItem <BattleCharacterId>b__22_0(cfg.unit.CUnit x)
			{
				return new ValueDropdownItem(ZString.Concat((string)(((cfg.unit.CUnit)(x)).Id.ToString()), (string)(" "), (string)(((cfg.unit.CUnit)(x)).DisplayName())), ((cfg.unit.CUnit)(x)).Id);
			}

			internal bool <PassiveSkillId>b__23_0(cfg.passiveSkill.PassiveSkill x)
			{
				return ((cfg.passiveSkill.PassiveSkill)(x)).Level == (1);
			}

			internal ValueDropdownItem <PassiveSkillId>b__23_1(cfg.passiveSkill.PassiveSkill x)
			{
				return new ValueDropdownItem(((cfg.passiveSkill.PassiveSkill)(x)).Name, ((cfg.passiveSkill.PassiveSkill)(x)).Id);
			}

			internal ValueDropdownItem <AllFeature>b__24_1(cfg.ip_character.CIPCharacter x)
			{
				return new ValueDropdownItem(ZString.Concat((string)("角色 - "), (string)(((cfg.ip_character.CIPCharacter)(x)).Name)), (int)((cfg.ip_character.CIPCharacter)(x)).Id);
			}

			internal ValueDropdownItem <AllFeature>b__24_2(cfg.Board.CMercenary x)
			{
				return new ValueDropdownItem(ZString.Concat((string)("雇佣兵 - "), (string)(((cfg.Board.CMercenary)(x)).Name)), ((cfg.Board.CMercenary)(x)).Id);
			}

			internal ValueDropdownItem <AllFeature>b__24_0(cfg.passiveSkill.CFeature x)
			{
				return new ValueDropdownItem(ZString.Concat((string)("特性 - "), (string)(((cfg.passiveSkill.CFeature)(x)).Name)), ((cfg.passiveSkill.CFeature)(x)).Id);
			}

			internal ValueDropdownItem <IconNameSelect>b__25_0(Icon x)
			{
				return new ValueDropdownItem(ZString.Concat((string)(((Icon)(x)).Name), (string)("-"), (string)(((Icon)(x)).Comment)), ((Icon)(x)).Name);
			}
		}

		public const string ChangeDef = "@cfg.OdinRef.ChangeDefId()";

		public const string BattleCharacter = "@cfg.OdinRef.BattleCharacterId()";

		public const string PassiveSkill = "@cfg.OdinRef.PassiveSkillId()";

		public const string Feature = "@cfg.OdinRef.AllFeature()";

		public const string Icon = "@cfg.OdinRef.IconNameSelect()";

		public const string Damage = "@cfg.OdinRef.DamageTypeWithContext()";

		public const string AttackCombo = "@cfg.OdinRef.AttackComboTypeWithContext()";

		public const string ChangeAttack = "@cfg.OdinRef.ChangeAttackTypeWithContext()";

		public const string PointEvent = "@cfg.OdinRef.GetPointEvents()";

		private static int CharacterContextId = ExprUtility.Multiply((-1691519837), (0));

		private static int AttackComboCharacterContextId = 0;

		private static cfg.Board.ECellType ChessTypeInEditor = (cfg.Board.ECellType)ExprUtility.Add((2018297415), (-2018297411));

		private static ValueDropdownList<int> s_eventIDs;

		private static HashSet<int> s_eventIDSet;

		public const string TbAchievement = "@CfgManager.tables.TbAchievement.RefTbDropDown()";

		public const string TbAchievementCategory = "@CfgManager.tables.TbAchievementCategory.RefTbDropDown()";

		public const string TbAchievementProgress = "@CfgManager.tables.TbAchievementProgress.RefTbDropDown()";

		public const string TbAchievementTest = "@CfgManager.tables.TbAchievementTest.RefTbDropDown()";

		public const string TbVtuberBlessCharacterIcon = "@CfgManager.tables.TbVtuberBlessCharacterIcon.RefTbDropDown()";

		public const string TbAction = "@CfgManager.tables.TbAction.RefTbDropDown()";

		public const string TbAnimationCutscene = "@CfgManager.tables.TbAnimationCutscene.RefTbDropDown()";

		public const string TbAnimationState = "@CfgManager.tables.TbAnimationState.RefTbDropDown()";

		public const string TbAttackCombo = "@CfgManager.tables.TbAttackCombo.RefTbDropDown()";

		public const string TbBonusScene = "@CfgManager.tables.TbBonusScene.RefTbDropDown()";

		public const string TbCameraShake = "@CfgManager.tables.TbCameraShake.RefTbDropDown()";

		public const string TbChangeAtk = "@CfgManager.tables.TbChangeAtk.RefTbDropDown()";

		public const string TbChangeAtkSkillInfo = "@CfgManager.tables.TbChangeAtkSkillInfo.RefTbDropDown()";

		public const string TbChangeDef = "@CfgManager.tables.TbChangeDef.RefTbDropDown()";

		public const string TbChapter = "@CfgManager.tables.TbChapter.RefTbDropDown()";

		public const string TbComboSelector = "@CfgManager.tables.TbComboSelector.RefTbDropDown()";

		public const string TbDirectorSkill = "@CfgManager.tables.TbDirectorSkill.RefTbDropDown()";

		public const string TbFace = "@CfgManager.tables.TbFace.RefTbDropDown()";

		public const string TbFakeAttack = "@CfgManager.tables.TbFakeAttack.RefTbDropDown()";

		public const string TbFakeSpt = "@CfgManager.tables.TbFakeSpt.RefTbDropDown()";

		public const string TbFbxImport = "@CfgManager.tables.TbFbxImport.RefTbDropDown()";

		public const string TbFbxImportParam = "@CfgManager.tables.TbFbxImportParam.RefTbDropDown()";

		public const string TbGMTestFakeSpt = "@CfgManager.tables.TbGMTestFakeSpt.RefTbDropDown()";

		public const string TbMoveSkill = "@CfgManager.tables.TbMoveSkill.RefTbDropDown()";

		public const string TbPerform = "@CfgManager.tables.TbPerform.RefTbDropDown()";

		public const string TbPerformAction = "@CfgManager.tables.TbPerformAction.RefTbDropDown()";

		public const string TbPerformActionPriority = "@CfgManager.tables.TbPerformActionPriority.RefTbDropDown()";

		public const string TbPerformsTemplate = "@CfgManager.tables.TbPerformsTemplate.RefTbDropDown()";

		public const string TbRoundEffect = "@CfgManager.tables.TbRoundEffect.RefTbDropDown()";

		public const string TbRoundScoreEffect = "@CfgManager.tables.TbRoundScoreEffect.RefTbDropDown()";

		public const string TbSkillPhoto = "@CfgManager.tables.TbSkillPhoto.RefTbDropDown()";

		public const string TbSpChapter = "@CfgManager.tables.TbSpChapter.RefTbDropDown()";

		public const string TbAIWeight = "@CfgManager.tables.TbAIWeight.RefTbDropDown()";

		public const string TbAnimation = "@CfgManager.tables.TbAnimation.RefTbDropDown()";

		public const string TbAnimationOverride = "@CfgManager.tables.TbAnimationOverride.RefTbDropDown()";

		public const string TbAnimationPrefix = "@CfgManager.tables.TbAnimationPrefix.RefTbDropDown()";

		public const string TbAssistConf = "@CfgManager.tables.TbAssistConf.RefTbDropDown()";

		public const string TbAssistEffectConf = "@CfgManager.tables.TbAssistEffectConf.RefTbDropDown()";

		public const string TbAssistItemExp = "@CfgManager.tables.TbAssistItemExp.RefTbDropDown()";

		public const string TbAssistUpgrade = "@CfgManager.tables.TbAssistUpgrade.RefTbDropDown()";

		public const string TbEffectDescByType = "@CfgManager.tables.TbEffectDescByType.RefTbDropDown()";

		public const string TbAudioMusic = "@CfgManager.tables.TbAudioMusic.RefTbDropDown()";

		public const string TbBattleAudioSignal = "@CfgManager.tables.TbBattleAudioSignal.RefTbDropDown()";

		public const string TbBattleSignalMapping = "@CfgManager.tables.TbBattleSignalMapping.RefTbDropDown()";

		public const string TbCommonAudioSignal = "@CfgManager.tables.TbCommonAudioSignal.RefTbDropDown()";

		public const string TbCutsceneMusicClip = "@CfgManager.tables.TbCutsceneMusicClip.RefTbDropDown()";

		public const string TbDefaultAudioMusic = "@CfgManager.tables.TbDefaultAudioMusic.RefTbDropDown()";

		public const string TbPhoneStoryMusic = "@CfgManager.tables.TbPhoneStoryMusic.RefTbDropDown()";

		public const string TbStoryAudioSignal = "@CfgManager.tables.TbStoryAudioSignal.RefTbDropDown()";

		public const string TbStoryAudioSignalTrigger = "@CfgManager.tables.TbStoryAudioSignalTrigger.RefTbDropDown()";

		public const string TbStoryMusicClip = "@CfgManager.tables.TbStoryMusicClip.RefTbDropDown()";

		public const string TbStorySignalClip = "@CfgManager.tables.TbStorySignalClip.RefTbDropDown()";

		public const string TbSystemDomainAudioMusic = "@CfgManager.tables.TbSystemDomainAudioMusic.RefTbDropDown()";

		public const string TbTriggerStateGroup = "@CfgManager.tables.TbTriggerStateGroup.RefTbDropDown()";

		public const string TbVideoMusic = "@CfgManager.tables.TbVideoMusic.RefTbDropDown()";

		public const string TbVideoSignalTrigger = "@CfgManager.tables.TbVideoSignalTrigger.RefTbDropDown()";

		public const string TbBannerCONST = "@CfgManager.tables.TbBannerCONST.RefTbDropDown()";

		public const string TbBattleSettle = "@CfgManager.tables.TbBattleSettle.RefTbDropDown()";

		public const string TbBattlePoint = "@CfgManager.tables.TbBattlePoint.RefTbDropDown()";

		public const string TbBattlePointEvent = "@CfgManager.tables.TbBattlePointEvent.RefTbDropDown()";

		public const string TbCommonBattlePointEvent = "@CfgManager.tables.TbCommonBattlePointEvent.RefTbDropDown()";

		public const string TbBoard = "@CfgManager.tables.TbBoard.RefTbDropDown()";

		public const string TbBoardRarityConf = "@CfgManager.tables.TbBoardRarityConf.RefTbDropDown()";

		public const string TbBoardUnlock = "@CfgManager.tables.TbBoardUnlock.RefTbDropDown()";

		public const string TbBondConf = "@CfgManager.tables.TbBondConf.RefTbDropDown()";

		public const string TbCellBuff = "@CfgManager.tables.TbCellBuff.RefTbDropDown()";

		public const string TbCharacterAttrShowConf = "@CfgManager.tables.TbCharacterAttrShowConf.RefTbDropDown()";

		public const string TbCharacterChessShow = "@CfgManager.tables.TbCharacterChessShow.RefTbDropDown()";

		public const string TbChess = "@CfgManager.tables.TbChess.RefTbDropDown()";

		public const string TbChessCell = "@CfgManager.tables.TbChessCell.RefTbDropDown()";

		public const string TbChessNumericConf = "@CfgManager.tables.TbChessNumericConf.RefTbDropDown()";

		public const string TbChessTagColorConf = "@CfgManager.tables.TbChessTagColorConf.RefTbDropDown()";

		public const string TbChessTagConf = "@CfgManager.tables.TbChessTagConf.RefTbDropDown()";

		public const string TbMercenary = "@CfgManager.tables.TbMercenary.RefTbDropDown()";

		public const string TbRarityColor = "@CfgManager.tables.TbRarityColor.RefTbDropDown()";

		public const string TbSlotCell = "@CfgManager.tables.TbSlotCell.RefTbDropDown()";

		public const string TbBuff = "@CfgManager.tables.TbBuff.RefTbDropDown()";

		public const string TbBuffGraphOverride = "@CfgManager.tables.TbBuffGraphOverride.RefTbDropDown()";

		public const string TbBuffIDRule = "@CfgManager.tables.TbBuffIDRule.RefTbDropDown()";

		public const string TbBuffRule = "@CfgManager.tables.TbBuffRule.RefTbDropDown()";

		public const string TbBuffView = "@CfgManager.tables.TbBuffView.RefTbDropDown()";

		public const string TbBuffUIView = "@CfgManager.tables.TbBuffUIView.RefTbDropDown()";

		public const string TbCameraPosition = "@CfgManager.tables.TbCameraPosition.RefTbDropDown()";

		public const string TBCameraReplaceConf = "@CfgManager.tables.TBCameraReplaceConf.RefTbDropDown()";

		public const string TbCameraSequence = "@CfgManager.tables.TbCameraSequence.RefTbDropDown()";

		public const string TbCameraSequenceSet = "@CfgManager.tables.TbCameraSequenceSet.RefTbDropDown()";

		public const string TbBattleItem = "@CfgManager.tables.TbBattleItem.RefTbDropDown()";

		public const string TbCharacter = "@CfgManager.tables.TbCharacter.RefTbDropDown()";

		public const string TbCharacterHitEffect = "@CfgManager.tables.TbCharacterHitEffect.RefTbDropDown()";

		public const string TbPuppet = "@CfgManager.tables.TbPuppet.RefTbDropDown()";

		public const string TbPuppetFollowInfo = "@CfgManager.tables.TbPuppetFollowInfo.RefTbDropDown()";

		public const string TbRelation = "@CfgManager.tables.TbRelation.RefTbDropDown()";

		public const string TbSkillBind = "@CfgManager.tables.TbSkillBind.RefTbDropDown()";

		public const string TbVKeySkill = "@CfgManager.tables.TbVKeySkill.RefTbDropDown()";

		public const string TbCharacterDetailAudio = "@CfgManager.tables.TbCharacterDetailAudio.RefTbDropDown()";

		public const string TbColl = "@CfgManager.tables.TbColl.RefTbDropDown()";

		public const string TbChessBagConf = "@CfgManager.tables.TbChessBagConf.RefTbDropDown()";

		public const string TbCultivationShopRule = "@CfgManager.tables.TbCultivationShopRule.RefTbDropDown()";

		public const string TbCoachLevel = "@CfgManager.tables.TbCoachLevel.RefTbDropDown()";

		public const string TbCoachPrivilege = "@CfgManager.tables.TbCoachPrivilege.RefTbDropDown()";

		public const string TbCommentaryVoice = "@CfgManager.tables.TbCommentaryVoice.RefTbDropDown()";

		public const string TbIcon = "@CfgManager.tables.TbIcon.RefTbDropDown()";

		public const string TbParam = "@CfgManager.tables.TbParam.RefTbDropDown()";

		public const string TbPhoneText = "@CfgManager.tables.TbPhoneText.RefTbDropDown()";

		public const string TbRichTextFont = "@CfgManager.tables.TbRichTextFont.RefTbDropDown()";

		public const string TbText = "@CfgManager.tables.TbText.RefTbDropDown()";

		public const string TbTextStyle = "@CfgManager.tables.TbTextStyle.RefTbDropDown()";

		public const string TbTexture = "@CfgManager.tables.TbTexture.RefTbDropDown()";

		public const string TbConditionDescByType = "@CfgManager.tables.TbConditionDescByType.RefTbDropDown()";

		public const string TbCultivationEffectInfo = "@CfgManager.tables.TbCultivationEffectInfo.RefTbDropDown()";

		public const string TbConstant = "@CfgManager.tables.TbConstant.RefTbDropDown()";

		public const string TbAttributeGradeStyle = "@CfgManager.tables.TbAttributeGradeStyle.RefTbDropDown()";

		public const string TbCharacterFavourSchedule = "@CfgManager.tables.TbCharacterFavourSchedule.RefTbDropDown()";

		public const string TbCultivationActionGroup = "@CfgManager.tables.TbCultivationActionGroup.RefTbDropDown()";

		public const string TbCultivationActionRule = "@CfgManager.tables.TbCultivationActionRule.RefTbDropDown()";

		public const string TbCultivationAttributeGrade = "@CfgManager.tables.TbCultivationAttributeGrade.RefTbDropDown()";

		public const string TbCultivationBubbleStory = "@CfgManager.tables.TbCultivationBubbleStory.RefTbDropDown()";

		public const string TbCultivationChapter = "@CfgManager.tables.TbCultivationChapter.RefTbDropDown()";

		public const string TbCultivationCommissionOutput = "@CfgManager.tables.TbCultivationCommissionOutput.RefTbDropDown()";

		public const string TbCultivationCONST = "@CfgManager.tables.TbCultivationCONST.RefTbDropDown()";

		public const string TbCultivationPressureGrade = "@CfgManager.tables.TbCultivationPressureGrade.RefTbDropDown()";

		public const string TbCultivationRating = "@CfgManager.tables.TbCultivationRating.RefTbDropDown()";

		public const string TbCultivationRatingStyle = "@CfgManager.tables.TbCultivationRatingStyle.RefTbDropDown()";

		public const string TbCultivationRelationGrade = "@CfgManager.tables.TbCultivationRelationGrade.RefTbDropDown()";

		public const string TbCultivationSchedule = "@CfgManager.tables.TbCultivationSchedule.RefTbDropDown()";

		public const string TbCultivationScheduleDifficulty = "@CfgManager.tables.TbCultivationScheduleDifficulty.RefTbDropDown()";

		public const string TbCultivationScheduleTypeCategory = "@CfgManager.tables.TbCultivationScheduleTypeCategory.RefTbDropDown()";

		public const string TbCultivationScript = "@CfgManager.tables.TbCultivationScript.RefTbDropDown()";

		public const string TbCultivationScriptDifficulty = "@CfgManager.tables.TbCultivationScriptDifficulty.RefTbDropDown()";

		public const string TbCultivationStandby = "@CfgManager.tables.TbCultivationStandby.RefTbDropDown()";

		public const string TbCultivationStatus = "@CfgManager.tables.TbCultivationStatus.RefTbDropDown()";

		public const string TbCultivationStatusTypeName = "@CfgManager.tables.TbCultivationStatusTypeName.RefTbDropDown()";

		public const string TBDanceSotry = "@CfgManager.tables.TBDanceSotry.RefTbDropDown()";

		public const string TbFestival = "@CfgManager.tables.TbFestival.RefTbDropDown()";

		public const string TbInquiryStory = "@CfgManager.tables.TbInquiryStory.RefTbDropDown()";

		public const string TbInquiryTask = "@CfgManager.tables.TbInquiryTask.RefTbDropDown()";

		public const string TbScriptRewardPreview = "@CfgManager.tables.TbScriptRewardPreview.RefTbDropDown()";

		public const string TBSignBoardCharacterInfo = "@CfgManager.tables.TBSignBoardCharacterInfo.RefTbDropDown()";

		public const string TBSignBoardInfo = "@CfgManager.tables.TBSignBoardInfo.RefTbDropDown()";

		public const string TbWeather = "@CfgManager.tables.TbWeather.RefTbDropDown()";

		public const string TbCurrency = "@CfgManager.tables.TbCurrency.RefTbDropDown()";

		public const string TbDanmaku = "@CfgManager.tables.TbDanmaku.RefTbDropDown()";

		public const string TbDirUrlInfo = "@CfgManager.tables.TbDirUrlInfo.RefTbDropDown()";

		public const string TbDungeonConf = "@CfgManager.tables.TbDungeonConf.RefTbDropDown()";

		public const string TbEditorUIName = "@CfgManager.tables.TbEditorUIName.RefTbDropDown()";

		public const string TbBodyTypeEffect = "@CfgManager.tables.TbBodyTypeEffect.RefTbDropDown()";

		public const string TbCommonEffect = "@CfgManager.tables.TbCommonEffect.RefTbDropDown()";

		public const string TbEffect = "@CfgManager.tables.TbEffect.RefTbDropDown()";

		public const string TbEffectTemplate = "@CfgManager.tables.TbEffectTemplate.RefTbDropDown()";

		public const string TBEnemyTeamChangeCondition = "@CfgManager.tables.TBEnemyTeamChangeCondition.RefTbDropDown()";

		public const string TBEnemyTeamChangeConf = "@CfgManager.tables.TBEnemyTeamChangeConf.RefTbDropDown()";

		public const string TbEnergyConst = "@CfgManager.tables.TbEnergyConst.RefTbDropDown()";

		public const string TbEnergyOption = "@CfgManager.tables.TbEnergyOption.RefTbDropDown()";

		public const string TbErrorInfo = "@CfgManager.tables.TbErrorInfo.RefTbDropDown()";

		public const string TbFunc = "@CfgManager.tables.TbFunc.RefTbDropDown()";

		public const string TbGloryMemoryBadge = "@CfgManager.tables.TbGloryMemoryBadge.RefTbDropDown()";

		public const string TbGloryMemoryStory = "@CfgManager.tables.TbGloryMemoryStory.RefTbDropDown()";

		public const string TbBatchCmd = "@CfgManager.tables.TbBatchCmd.RefTbDropDown()";

		public const string TbCharacterDetail = "@CfgManager.tables.TbCharacterDetail.RefTbDropDown()";

		public const string TbCharacterFavorLevel = "@CfgManager.tables.TbCharacterFavorLevel.RefTbDropDown()";

		public const string TbCharacterFavorRewardList = "@CfgManager.tables.TbCharacterFavorRewardList.RefTbDropDown()";

		public const string TbCharacterPersonalStory = "@CfgManager.tables.TbCharacterPersonalStory.RefTbDropDown()";

		public const string TbCharacterRoom = "@CfgManager.tables.TbCharacterRoom.RefTbDropDown()";

		public const string TbCharacterStageAnim = "@CfgManager.tables.TbCharacterStageAnim.RefTbDropDown()";

		public const string TbCharacterStory = "@CfgManager.tables.TbCharacterStory.RefTbDropDown()";

		public const string TbIPCharacter = "@CfgManager.tables.TbIPCharacter.RefTbDropDown()";

		public const string TbIPCharacterCONST = "@CfgManager.tables.TbIPCharacterCONST.RefTbDropDown()";

		public const string TBIPCharacterCycle = "@CfgManager.tables.TBIPCharacterCycle.RefTbDropDown()";

		public const string TbUpgradeIPCharacter = "@CfgManager.tables.TbUpgradeIPCharacter.RefTbDropDown()";

		public const string TbItemConf = "@CfgManager.tables.TbItemConf.RefTbDropDown()";

		public const string TbItemConst = "@CfgManager.tables.TbItemConst.RefTbDropDown()";

		public const string TbItemFuncConf = "@CfgManager.tables.TbItemFuncConf.RefTbDropDown()";

		public const string TbItemPrefix = "@CfgManager.tables.TbItemPrefix.RefTbDropDown()";

		public const string TbItemTypeName = "@CfgManager.tables.TbItemTypeName.RefTbDropDown()";

		public const string TBCultivateLoading = "@CfgManager.tables.TBCultivateLoading.RefTbDropDown()";

		public const string TbLoadingCONST = "@CfgManager.tables.TbLoadingCONST.RefTbDropDown()";

		public const string TBLoadingPanelSetting = "@CfgManager.tables.TBLoadingPanelSetting.RefTbDropDown()";

		public const string TBMiniStoryLoading = "@CfgManager.tables.TBMiniStoryLoading.RefTbDropDown()";

		public const string TBSceneLoading = "@CfgManager.tables.TBSceneLoading.RefTbDropDown()";

		public const string TBSsytemLoading = "@CfgManager.tables.TBSsytemLoading.RefTbDropDown()";

		public const string TBStoryLoading = "@CfgManager.tables.TBStoryLoading.RefTbDropDown()";

		public const string TbCharacterIDToPerformance = "@CfgManager.tables.TbCharacterIDToPerformance.RefTbDropDown()";

		public const string TbLobbyLivePerformance = "@CfgManager.tables.TbLobbyLivePerformance.RefTbDropDown()";

		public const string TbMainActivityPerformance = "@CfgManager.tables.TbMainActivityPerformance.RefTbDropDown()";

		public const string TbMainInterfaceCONST = "@CfgManager.tables.TbMainInterfaceCONST.RefTbDropDown()";

		public const string TbMomentPeriod = "@CfgManager.tables.TbMomentPeriod.RefTbDropDown()";

		public const string TbPerformance = "@CfgManager.tables.TbPerformance.RefTbDropDown()";

		public const string TbSceneTimePeriod = "@CfgManager.tables.TbSceneTimePeriod.RefTbDropDown()";

		public const string TbSpot = "@CfgManager.tables.TbSpot.RefTbDropDown()";

		public const string TbStoryAvatarPerformance = "@CfgManager.tables.TbStoryAvatarPerformance.RefTbDropDown()";

		public const string TbMemoryCard = "@CfgManager.tables.TbMemoryCard.RefTbDropDown()";

		public const string TbMemoryCardEffect = "@CfgManager.tables.TbMemoryCardEffect.RefTbDropDown()";

		public const string TbMusic = "@CfgManager.tables.TbMusic.RefTbDropDown()";

		public const string TbMyIdolConst = "@CfgManager.tables.TbMyIdolConst.RefTbDropDown()";

		public const string TbStreamerInfo = "@CfgManager.tables.TbStreamerInfo.RefTbDropDown()";

		public const string TbStreamerLetterTag = "@CfgManager.tables.TbStreamerLetterTag.RefTbDropDown()";

		public const string TbStreamerLetterTagID = "@CfgManager.tables.TbStreamerLetterTagID.RefTbDropDown()";

		public const string TbGuideCONST = "@CfgManager.tables.TbGuideCONST.RefTbDropDown()";

		public const string TbNewbieGuideConf = "@CfgManager.tables.TbNewbieGuideConf.RefTbDropDown()";

		public const string TbTutorialTipsConf = "@CfgManager.tables.TbTutorialTipsConf.RefTbDropDown()";

		public const string TbNews = "@CfgManager.tables.TbNews.RefTbDropDown()";

		public const string TbNewsGroup = "@CfgManager.tables.TbNewsGroup.RefTbDropDown()";

		public const string TbCharacterNumeric = "@CfgManager.tables.TbCharacterNumeric.RefTbDropDown()";

		public const string TbExpression = "@CfgManager.tables.TbExpression.RefTbDropDown()";

		public const string TbNumeric = "@CfgManager.tables.TbNumeric.RefTbDropDown()";

		public const string TbNumericCodeMap = "@CfgManager.tables.TbNumericCodeMap.RefTbDropDown()";

		public const string TBDungeonSkill = "@CfgManager.tables.TBDungeonSkill.RefTbDropDown()";

		public const string TBFeature = "@CfgManager.tables.TBFeature.RefTbDropDown()";

		public const string TBGloryNumericSkill = "@CfgManager.tables.TBGloryNumericSkill.RefTbDropDown()";

		public const string TBInsightCardLogicCurve = "@CfgManager.tables.TBInsightCardLogicCurve.RefTbDropDown()";

		public const string TBNumericSkill = "@CfgManager.tables.TBNumericSkill.RefTbDropDown()";

		public const string TBPassiveSkill = "@CfgManager.tables.TBPassiveSkill.RefTbDropDown()";

		public const string TBPsDefaultParam = "@CfgManager.tables.TBPsDefaultParam.RefTbDropDown()";

		public const string TBPSkillEvent = "@CfgManager.tables.TBPSkillEvent.RefTbDropDown()";

		public const string TBPSkillShowTips = "@CfgManager.tables.TBPSkillShowTips.RefTbDropDown()";

		public const string TbTactic = "@CfgManager.tables.TbTactic.RefTbDropDown()";

		public const string TbEmoji = "@CfgManager.tables.TbEmoji.RefTbDropDown()";

		public const string TbMessageGroup = "@CfgManager.tables.TbMessageGroup.RefTbDropDown()";

		public const string TbPhoneDirectory = "@CfgManager.tables.TbPhoneDirectory.RefTbDropDown()";

		public const string TbPhoneMessage = "@CfgManager.tables.TbPhoneMessage.RefTbDropDown()";

		public const string TbPlayerLevel = "@CfgManager.tables.TbPlayerLevel.RefTbDropDown()";

		public const string TbFacePhoto = "@CfgManager.tables.TbFacePhoto.RefTbDropDown()";

		public const string TBChallengeTeamConf = "@CfgManager.tables.TBChallengeTeamConf.RefTbDropDown()";

		public const string TBPlayerTeamConf = "@CfgManager.tables.TBPlayerTeamConf.RefTbDropDown()";

		public const string TBSceneFeatureRandomGroup = "@CfgManager.tables.TBSceneFeatureRandomGroup.RefTbDropDown()";

		public const string TBTeamsNameConf = "@CfgManager.tables.TBTeamsNameConf.RefTbDropDown()";

		public const string TbPreWarStoryLogic = "@CfgManager.tables.TbPreWarStoryLogic.RefTbDropDown()";

		public const string TbAndroidCpuDevices = "@CfgManager.tables.TbAndroidCpuDevices.RefTbDropDown()";

		public const string TbAndroidCpuIds = "@CfgManager.tables.TbAndroidCpuIds.RefTbDropDown()";

		public const string TbDeviceProfile = "@CfgManager.tables.TbDeviceProfile.RefTbDropDown()";

		public const string TbIOSDevicesId = "@CfgManager.tables.TbIOSDevicesId.RefTbDropDown()";

		public const string TbPCCpuDevices = "@CfgManager.tables.TbPCCpuDevices.RefTbDropDown()";

		public const string TbPCCpuGenerationRules = "@CfgManager.tables.TbPCCpuGenerationRules.RefTbDropDown()";

		public const string TbPCCpuHedtRules = "@CfgManager.tables.TbPCCpuHedtRules.RefTbDropDown()";

		public const string TbPCGpuDevices = "@CfgManager.tables.TbPCGpuDevices.RefTbDropDown()";

		public const string TbSpecialDevices = "@CfgManager.tables.TbSpecialDevices.RefTbDropDown()";

		public const string TbCommon = "@CfgManager.tables.TbCommon.RefTbDropDown()";

		public const string TbRandomCellBox = "@CfgManager.tables.TbRandomCellBox.RefTbDropDown()";

		public const string TbRoundAward = "@CfgManager.tables.TbRoundAward.RefTbDropDown()";

		public const string TbRedDot = "@CfgManager.tables.TbRedDot.RefTbDropDown()";

		public const string TbGameScene = "@CfgManager.tables.TbGameScene.RefTbDropDown()";

		public const string TbScene = "@CfgManager.tables.TbScene.RefTbDropDown()";

		public const string TbSceneLightInfo = "@CfgManager.tables.TbSceneLightInfo.RefTbDropDown()";

		public const string TbStoryScene = "@CfgManager.tables.TbStoryScene.RefTbDropDown()";

		public const string TbSystemScene = "@CfgManager.tables.TbSystemScene.RefTbDropDown()";

		public const string TbConditionConf = "@CfgManager.tables.TbConditionConf.RefTbDropDown()";

		public const string TbAuditServerInfo = "@CfgManager.tables.TbAuditServerInfo.RefTbDropDown()";

		public const string TbPubQQServerInfo = "@CfgManager.tables.TbPubQQServerInfo.RefTbDropDown()";

		public const string TbPubServerInfo = "@CfgManager.tables.TbPubServerInfo.RefTbDropDown()";

		public const string TbServerInfo = "@CfgManager.tables.TbServerInfo.RefTbDropDown()";

		public const string TbClientSetting = "@CfgManager.tables.TbClientSetting.RefTbDropDown()";

		public const string TbCommonSkill = "@CfgManager.tables.TbCommonSkill.RefTbDropDown()";

		public const string TbDamageDefine = "@CfgManager.tables.TbDamageDefine.RefTbDropDown()";

		public const string TbSkillConst = "@CfgManager.tables.TbSkillConst.RefTbDropDown()";

		public const string TbCharacterSound = "@CfgManager.tables.TbCharacterSound.RefTbDropDown()";

		public const string TbSound = "@CfgManager.tables.TbSound.RefTbDropDown()";

		public const string TbSoundEvent = "@CfgManager.tables.TbSoundEvent.RefTbDropDown()";

		public const string TbVTypeHitSound = "@CfgManager.tables.TbVTypeHitSound.RefTbDropDown()";

		public const string TbVTypeSound = "@CfgManager.tables.TbVTypeSound.RefTbDropDown()";

		public const string TbAutoGenerateDialogue = "@CfgManager.tables.TbAutoGenerateDialogue.RefTbDropDown()";

		public const string TbBattleBubbleDialogue = "@CfgManager.tables.TbBattleBubbleDialogue.RefTbDropDown()";

		public const string TbBEditorStoryConfigTable = "@CfgManager.tables.TbBEditorStoryConfigTable.RefTbDropDown()";

		public const string TbBubbleDialogue = "@CfgManager.tables.TbBubbleDialogue.RefTbDropDown()";

		public const string TbCEditorBodyAssets = "@CfgManager.tables.TbCEditorBodyAssets.RefTbDropDown()";

		public const string TbCEditorBodyEmote = "@CfgManager.tables.TbCEditorBodyEmote.RefTbDropDown()";

		public const string TbCEditorBodyHandheldMapping = "@CfgManager.tables.TbCEditorBodyHandheldMapping.RefTbDropDown()";

		public const string TbCEditorBreathAssets = "@CfgManager.tables.TbCEditorBreathAssets.RefTbDropDown()";

		public const string TbCEditorBreathMaskAssets = "@CfgManager.tables.TbCEditorBreathMaskAssets.RefTbDropDown()";

		public const string TbCEditorCameraAnimTable = "@CfgManager.tables.TbCEditorCameraAnimTable.RefTbDropDown()";

		public const string TbCEditorCameraAsset = "@CfgManager.tables.TbCEditorCameraAsset.RefTbDropDown()";

		public const string TbCEditorEyeAndBrowAssets = "@CfgManager.tables.TbCEditorEyeAndBrowAssets.RefTbDropDown()";

		public const string TbCEditorFaceCombinAssetsTable = "@CfgManager.tables.TbCEditorFaceCombinAssetsTable.RefTbDropDown()";

		public const string TbCEditorFaceEmote = "@CfgManager.tables.TbCEditorFaceEmote.RefTbDropDown()";

		public const string TbCEditorFaceExpression = "@CfgManager.tables.TbCEditorFaceExpression.RefTbDropDown()";

		public const string TbCEditorHandheldTable = "@CfgManager.tables.TbCEditorHandheldTable.RefTbDropDown()";

		public const string TbCEditorHangingBoneName = "@CfgManager.tables.TbCEditorHangingBoneName.RefTbDropDown()";

		public const string TbCEditorLightTemplateTable = "@CfgManager.tables.TbCEditorLightTemplateTable.RefTbDropDown()";

		public const string TbCEditorMouthAssets = "@CfgManager.tables.TbCEditorMouthAssets.RefTbDropDown()";

		public const string TbCEditorNewEyeAndBrowAssets = "@CfgManager.tables.TbCEditorNewEyeAndBrowAssets.RefTbDropDown()";

		public const string TbCEditorNewMouthAssets = "@CfgManager.tables.TbCEditorNewMouthAssets.RefTbDropDown()";

		public const string TbCEditorPersonality = "@CfgManager.tables.TbCEditorPersonality.RefTbDropDown()";

		public const string TbCEditorPostprocessTemplateTable = "@CfgManager.tables.TbCEditorPostprocessTemplateTable.RefTbDropDown()";

		public const string TbCEditorSentiment = "@CfgManager.tables.TbCEditorSentiment.RefTbDropDown()";

		public const string TbCEditorStationTemplate = "@CfgManager.tables.TbCEditorStationTemplate.RefTbDropDown()";

		public const string TbCrossStagePreloadStory = "@CfgManager.tables.TbCrossStagePreloadStory.RefTbDropDown()";

		public const string TbDialogue = "@CfgManager.tables.TbDialogue.RefTbDropDown()";

		public const string TbDialogueModelOffset = "@CfgManager.tables.TbDialogueModelOffset.RefTbDropDown()";

		public const string TbGlobalStoryField = "@CfgManager.tables.TbGlobalStoryField.RefTbDropDown()";

		public const string TbInBattleStory = "@CfgManager.tables.TbInBattleStory.RefTbDropDown()";

		public const string TbOptionRandomPool = "@CfgManager.tables.TbOptionRandomPool.RefTbDropDown()";

		public const string TbStoryFlowPlacementPreset = "@CfgManager.tables.TbStoryFlowPlacementPreset.RefTbDropDown()";

		public const string TbStoryLogic = "@CfgManager.tables.TbStoryLogic.RefTbDropDown()";

		public const string TbStorySkip = "@CfgManager.tables.TbStorySkip.RefTbDropDown()";

		public const string TBBasic = "@CfgManager.tables.TBBasic.RefTbDropDown()";

		public const string TBBranch = "@CfgManager.tables.TBBranch.RefTbDropDown()";

		public const string TBPlotProgress = "@CfgManager.tables.TBPlotProgress.RefTbDropDown()";

		public const string TBSpecialSkipPort = "@CfgManager.tables.TBSpecialSkipPort.RefTbDropDown()";

		public const string TbTransitionCloseUI = "@CfgManager.tables.TbTransitionCloseUI.RefTbDropDown()";

		public const string TbTransitionUI = "@CfgManager.tables.TbTransitionUI.RefTbDropDown()";

		public const string TbStoryVar = "@CfgManager.tables.TbStoryVar.RefTbDropDown()";

		public const string TBCharacterSkill = "@CfgManager.tables.TBCharacterSkill.RefTbDropDown()";

		public const string TBCharacterSkillDetail = "@CfgManager.tables.TBCharacterSkillDetail.RefTbDropDown()";

		public const string TBCharacterStyle = "@CfgManager.tables.TBCharacterStyle.RefTbDropDown()";

		public const string TBCharacterStyleDetail = "@CfgManager.tables.TBCharacterStyleDetail.RefTbDropDown()";

		public const string TbSurvey = "@CfgManager.tables.TbSurvey.RefTbDropDown()";

		public const string TbMainSystemMenu = "@CfgManager.tables.TbMainSystemMenu.RefTbDropDown()";

		public const string TbNavigationMenu = "@CfgManager.tables.TbNavigationMenu.RefTbDropDown()";

		public const string TbSystemOpenConf = "@CfgManager.tables.TbSystemOpenConf.RefTbDropDown()";

		public const string TbSystemUnlockConf = "@CfgManager.tables.TbSystemUnlockConf.RefTbDropDown()";

		public const string TbSystemJump = "@CfgManager.tables.TbSystemJump.RefTbDropDown()";

		public const string TbTag = "@CfgManager.tables.TbTag.RefTbDropDown()";

		public const string TbTagConst = "@CfgManager.tables.TbTagConst.RefTbDropDown()";

		public const string TbBehaviourTalk = "@CfgManager.tables.TbBehaviourTalk.RefTbDropDown()";

		public const string TbBuffTalk = "@CfgManager.tables.TbBuffTalk.RefTbDropDown()";

		public const string TbTaskData = "@CfgManager.tables.TbTaskData.RefTbDropDown()";

		public const string TbTaskDataTest = "@CfgManager.tables.TbTaskDataTest.RefTbDropDown()";

		public const string TbToken = "@CfgManager.tables.TbToken.RefTbDropDown()";

		public const string TbTokenTemplete = "@CfgManager.tables.TbTokenTemplete.RefTbDropDown()";

		public const string TbUnLoadBankInbattleLoading = "@CfgManager.tables.TbUnLoadBankInbattleLoading.RefTbDropDown()";

		public const string TbUnLoadBankInLobby = "@CfgManager.tables.TbUnLoadBankInLobby.RefTbDropDown()";

		public const string TbVideoAudio = "@CfgManager.tables.TbVideoAudio.RefTbDropDown()";

		public const string TbVideoID2Url = "@CfgManager.tables.TbVideoID2Url.RefTbDropDown()";

		public const string TbVideoUrl2ID = "@CfgManager.tables.TbVideoUrl2ID.RefTbDropDown()";

		public const string TbCharacterAtkVP = "@CfgManager.tables.TbCharacterAtkVP.RefTbDropDown()";

		public const string TbCharacterEffectVP = "@CfgManager.tables.TbCharacterEffectVP.RefTbDropDown()";

		public const string TbCharacterHurtVP = "@CfgManager.tables.TbCharacterHurtVP.RefTbDropDown()";

		public const string TbSceneEffectVP = "@CfgManager.tables.TbSceneEffectVP.RefTbDropDown()";

		public const string TbPoseVkeyMap = "@CfgManager.tables.TbPoseVkeyMap.RefTbDropDown()";

		public const string TbVKey = "@CfgManager.tables.TbVKey.RefTbDropDown()";

		public const string TbVKeyTemplate = "@CfgManager.tables.TbVKeyTemplate.RefTbDropDown()";

		public const string TbVoiceCh = "@CfgManager.tables.TbVoiceCh.RefTbDropDown()";

		public const string QHVoiceBattle = "@CfgManager.tables.QHVoiceBattle.RefTbDropDown()";

		public const string SBVoiceBattle = "@CfgManager.tables.SBVoiceBattle.RefTbDropDown()";

		public const string TbVoiceBattle = "@CfgManager.tables.TbVoiceBattle.RefTbDropDown()";

		public const string TbVoiceBattleCommon = "@CfgManager.tables.TbVoiceBattleCommon.RefTbDropDown()";

		public const string TDVoiceBattle = "@CfgManager.tables.TDVoiceBattle.RefTbDropDown()";

		public const string TbVoiceSys = "@CfgManager.tables.TbVoiceSys.RefTbDropDown()";

		public const string TbChessBoard = "@CfgManager.tables.TbChessBoard.RefTbDropDown()";

		public const string TbEntryAndBuff = "@CfgManager.tables.TbEntryAndBuff.RefTbDropDown()";

		public const string TbVtuberIllustrationPos = "@CfgManager.tables.TbVtuberIllustrationPos.RefTbDropDown()";

		public const string TbBankWhiteList = "@CfgManager.tables.TbBankWhiteList.RefTbDropDown()";

		public static void SetCharacterContext(int id)
		{
			CharacterContextId = id;
		}

		public static void SetAttackComboCharacterContext(object currentData)
		{
			CChangeDef cChangeDef = default;
			CAttackCombo cAttackCombo = default;
			CPerformAction cPerformAction = default;
			CChangeAtk cChangeAtk = default;
						goto __obf_state_1479_default;
			__obf_state_1479_3:
				AttackComboCharacterContextId = ((CChangeDef)(cChangeDef)).OwnerId;
				return;
			__obf_state_1479_1:
				AttackComboCharacterContextId = ((CAttackCombo)(cAttackCombo)).OwnerId;
				goto IL_004e;
			__obf_state_1479_7:
				AttackComboCharacterContextId = ((CPerformAction)(cPerformAction)).OwnerId;
				goto IL_0045;
			__obf_state_1479_5:
				cPerformAction = currentData as CPerformAction;
				if (cPerformAction != null)
				{
					goto __obf_state_1479_7;
				}
				goto IL_0045;
			__obf_state_1479_default:
				cAttackCombo = currentData as CAttackCombo;
				if (cAttackCombo != null)
				{
					goto __obf_state_1479_1;
				}
				goto IL_004e;
			__obf_state_1479_0:
				AttackComboCharacterContextId = ((CChangeAtk)(cChangeAtk)).OwnerId;
				goto IL_00ea;
			__obf_state_1479_6:
				cChangeAtk = currentData as CChangeAtk;
				if (cChangeAtk != null)
				{
					goto __obf_state_1479_0;
				}
				goto IL_00ea;
			__obf_state_1479_2:
				{
					cChangeDef = currentData as CChangeDef;
					if (cChangeDef != null)
					{
						goto __obf_state_1479_3;
					}
					return;
				}
			IL_0045:
				goto __obf_state_1479_6;
			IL_00ea:
				goto __obf_state_1479_2;
			IL_004e:
				goto __obf_state_1479_5;


		}

		public static void SetChessContext(cfg.Board.CChess chess)
		{
			ChessTypeInEditor = ((cfg.Board.CChess)(chess)).Type;
		}

		public static IEnumerable GetPointEvents()
		{
			if (s_eventIDs == null)
			{
				s_eventIDs = new ValueDropdownList<int>();
			}
			if (s_eventIDSet == null)
			{
				s_eventIDSet = new HashSet<int>();
			}
			int num2 = default;
			CBattlePoint cBattlePoint = default;
						goto __obf_state_1480_default;
			__obf_state_1480_default:
				num2 = 0;
				goto IL_0027;
			__obf_state_1480_4:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0027;
			__obf_state_1480_1:
				if (num2 < ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).DataList.Count)
				{
					goto __obf_state_1480_3;
				}
				return s_eventIDs;
			__obf_state_1480_3:
				cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).DataList[num2];
				if (!((HashSet<int>)(s_eventIDSet)).Contains((((CBattlePoint)(cBattlePoint)).EvtId)))
				{
					goto __obf_state_1480_2;
				}
				goto IL_003d;
			__obf_state_1480_2:
				{
					((HashSet<int>)(s_eventIDSet)).Add((((CBattlePoint)(cBattlePoint)).EvtId));
					string text = ((CBattlePoint)(cBattlePoint)).Name;
					((ValueDropdownList<int>)(s_eventIDs)).Add((string)(text), (((CBattlePoint)(cBattlePoint)).EvtId));
					goto IL_003d;
				}
			IL_003d:
				goto __obf_state_1480_4;
			IL_0027:
				goto __obf_state_1480_1;


		}

		public static IEnumerable ChangeAttackTypeWithContext()
		{
			int num = ((AttackComboCharacterContextId == 0) ? 6 : 7);
			Func<CChangeAtk, ValueDropdownItem> func2 = default;
			List<CChangeAtk> list = default;
			Func<CChangeAtk, bool> func4 = default;
			List<CChangeAtk> list3 = default;
			IEnumerable<CChangeAtk> enumerable = default;
			Func<CChangeAtk, ValueDropdownItem> func = default;
			while (true)
			{
				List<CChangeAtk> list4;
				Func<CChangeAtk, ValueDropdownItem> func6;
				List<CChangeAtk> list2;
				Func<CChangeAtk, bool> func3;
				IEnumerable<CChangeAtk> enumerable2;
				Func<CChangeAtk, ValueDropdownItem> func5;
				switch (num)
				{
				default:
					list4 = ((TbChangeAtk)(((Tables)(CfgManager.tables)).TbChangeAtk)).DataList;
					func6 = <>c.<>9__18_0;
					if (func6 == null)
					{
						func2 = func6;
						list = list4;
						num = 1;
						break;
					}
					goto IL_013c;
				case 7:
					list2 = ((TbChangeAtk)(((Tables)(CfgManager.tables)).TbChangeAtk)).DataList;
					func3 = <>c.<>9__18_1;
					if (func3 == null)
					{
						func4 = func3;
						list3 = list2;
						num = 5;
						break;
					}
					goto IL_0157;
				case 1:
					list4 = list;
					func6 = (<>c.<>9__18_0 = (CChangeAtk x) => new ValueDropdownItem(ZString.Concat((((CChangeSkill)(x)).Id), (string)(" "), (string)(((CChangeAtk)(x)).DisplayName())), ((CChangeSkill)(x)).Id));
					goto IL_013c;
				case 4:
					enumerable2 = enumerable;
					func5 = (<>c.<>9__18_2 = (CChangeAtk x) => new ValueDropdownItem(ZString.Concat((((CChangeSkill)(x)).Id), (string)(" "), (string)(((CChangeAtk)(x)).DisplayName())), ((CChangeSkill)(x)).Id));
					goto IL_0174;
				case 2:
					enumerable2 = ((IEnumerable<CChangeAtk>)(list3)).Where((Func<CChangeAtk, bool>)(func4));
					func5 = <>c.<>9__18_2;
					if (func5 == null)
					{
						func = func5;
						enumerable = enumerable2;
						num = 4;
						break;
					}
					goto IL_0174;
				case 5:
					list2 = list3;
					func3 = (<>c.<>9__18_1 = (CChangeAtk x) =>
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 2:
								return ((CChangeAtk)(x)).OwnerId == ExprUtility.Multiply((-1691519837), (0));
							default:
								num2 = ((((CChangeAtk)(x)).OwnerId == AttackComboCharacterContextId) ? 0 : 2);
								break;
							case 0:
								return (byte)(1) != 0;
							}
						}
					});
					goto IL_0157;
				case 0:
					return ((IEnumerable<CChangeAtk>)(list)).Select((Func<CChangeAtk, ValueDropdownItem>)(func2));
				case 3:
					{
						return ((IEnumerable<CChangeAtk>)(enumerable)).Select((Func<CChangeAtk, ValueDropdownItem>)(func));
					}
					IL_0174:
					func = func5;
					enumerable = enumerable2;
					num = 3;
					break;
					IL_013c:
					func2 = func6;
					list = list4;
					num = 0;
					break;
					IL_0157:
					func4 = func3;
					list3 = list2;
					num = 2;
					break;
				}
			}
		}

		public static IEnumerable AttackComboTypeWithContext()
		{
			int num = ((AttackComboCharacterContextId == 0) ? 4 : 2);
			List<CAttackCombo> list3 = default;
			Func<CAttackCombo, bool> func4 = default;
			Func<CAttackCombo, ValueDropdownItem> func = default;
			IEnumerable<CAttackCombo> enumerable = default;
			List<CAttackCombo> list2 = default;
			Func<CAttackCombo, ValueDropdownItem> func3 = default;
			while (true)
			{
				IEnumerable<CAttackCombo> enumerable2;
				Func<CAttackCombo, ValueDropdownItem> func5;
				List<CAttackCombo> list;
				Func<CAttackCombo, ValueDropdownItem> func2;
				List<CAttackCombo> list4;
				Func<CAttackCombo, bool> func6;
				switch (num)
				{
				case 0:
					enumerable2 = ((IEnumerable<CAttackCombo>)(list3)).Where((Func<CAttackCombo, bool>)(func4));
					func5 = <>c.<>9__19_2;
					if (func5 == null)
					{
						func = func5;
						enumerable = enumerable2;
						num = 1;
						break;
					}
					goto IL_0189;
				case 6:
					return ((IEnumerable<ValueDropdownItem>)(((IEnumerable<CAttackCombo>)(list2)).Select((Func<CAttackCombo, ValueDropdownItem>)(func3)))).Append((new ValueDropdownItem("-1 : 任意", -1)));
				case 7:
					list = list2;
					func2 = (<>c.<>9__19_0 = (CAttackCombo x) => new ValueDropdownItem(ZString.Concat((((CAttackCombo)(x)).Id), (string)(" "), (string)(((CAttackCombo)(x)).DisplayName())), ((CAttackCombo)(x)).Id));
					goto IL_0151;
				case 1:
					enumerable2 = enumerable;
					func5 = (<>c.<>9__19_2 = (CAttackCombo x) => new ValueDropdownItem(ZString.Concat((((CAttackCombo)(x)).Id), (string)(" "), (string)(((CAttackCombo)(x)).DisplayName())), ((CAttackCombo)(x)).Id));
					goto IL_0189;
				case 2:
					list4 = ((TbAttackCombo)(((Tables)(CfgManager.tables)).TbAttackCombo)).DataList;
					func6 = <>c.<>9__19_1;
					if (func6 == null)
					{
						func4 = func6;
						list3 = list4;
						num = 5;
						break;
					}
					goto IL_016c;
				case 5:
					list4 = list3;
					func6 = (<>c.<>9__19_1 = (CAttackCombo x) =>
					{
						int num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 1:
								return ((CAttackCombo)(x)).OwnerId == ExprUtility.Multiply((-1691519837), (0));
							default:
								num2 = ((((CAttackCombo)(x)).OwnerId == AttackComboCharacterContextId) ? 0 : 1);
								break;
							case 0:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							}
						}
					});
					goto IL_016c;
				default:
					list = ((TbAttackCombo)(((Tables)(CfgManager.tables)).TbAttackCombo)).DataList;
					func2 = <>c.<>9__19_0;
					if (func2 == null)
					{
						func3 = func2;
						list2 = list;
						num = 7;
						break;
					}
					goto IL_0151;
				case 3:
					{
						return ((IEnumerable<ValueDropdownItem>)(((IEnumerable<CAttackCombo>)(enumerable)).Select((Func<CAttackCombo, ValueDropdownItem>)(func)))).Append((new ValueDropdownItem("-1 : 任意", -1)));
					}
					IL_0189:
					func = func5;
					enumerable = enumerable2;
					num = 3;
					break;
					IL_016c:
					func4 = func6;
					list3 = list4;
					num = 0;
					break;
					IL_0151:
					func3 = func2;
					list2 = list;
					num = 6;
					break;
				}
			}
		}

		public static IEnumerable DamageTypeWithContext()
		{
			int num = ((CharacterContextId != 0) ? 1 : 2);
			List<cfg.skill.CDamageDefine> list3 = default;
			Func<cfg.skill.CDamageDefine, bool> func5 = default;
			Func<cfg.skill.CDamageDefine, ValueDropdownItem> func = default;
			IEnumerable<cfg.skill.CDamageDefine> enumerable = default;
			List<cfg.skill.CDamageDefine> list2 = default;
			Func<cfg.skill.CDamageDefine, ValueDropdownItem> func4 = default;
			while (true)
			{
				IEnumerable<cfg.skill.CDamageDefine> enumerable2;
				Func<cfg.skill.CDamageDefine, ValueDropdownItem> func2;
				List<cfg.skill.CDamageDefine> list4;
				Func<cfg.skill.CDamageDefine, bool> func6;
				List<cfg.skill.CDamageDefine> list;
				Func<cfg.skill.CDamageDefine, ValueDropdownItem> func3;
				switch (num)
				{
				case 5:
					enumerable2 = ((IEnumerable<cfg.skill.CDamageDefine>)(list3)).Where((Func<cfg.skill.CDamageDefine, bool>)(func5));
					func2 = <>c.<>9__20_2;
					if (func2 == null)
					{
						func = func2;
						enumerable = enumerable2;
						num = 7;
						break;
					}
					goto IL_016e;
				case 6:
					list4 = list3;
					func6 = (<>c.<>9__20_1 = (cfg.skill.CDamageDefine x) =>
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								num2 = ((((cfg.skill.CDamageDefine)(x)).Character != CharacterContextId) ? 1 : 2);
								break;
							case 1:
								return ((cfg.skill.CDamageDefine)(x)).Character == ExprUtility.Multiply((-1691519837), (0));
							case 2:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							}
						}
					});
					goto IL_0151;
				case 1:
					list4 = ((cfg.skill.TbDamageDefine)(((Tables)(CfgManager.tables)).TbDamageDefine)).DataList;
					func6 = <>c.<>9__20_1;
					if (func6 == null)
					{
						func5 = func6;
						list3 = list4;
						num = 6;
						break;
					}
					goto IL_0151;
				case 3:
					return ((IEnumerable<cfg.skill.CDamageDefine>)(list2)).Select((Func<cfg.skill.CDamageDefine, ValueDropdownItem>)(func4));
				default:
					list = ((cfg.skill.TbDamageDefine)(((Tables)(CfgManager.tables)).TbDamageDefine)).DataList;
					func3 = <>c.<>9__20_0;
					if (func3 == null)
					{
						func4 = func3;
						list2 = list;
						num = 4;
						break;
					}
					goto IL_0136;
				case 4:
					list = list2;
					func3 = (<>c.<>9__20_0 = (cfg.skill.CDamageDefine x) => new ValueDropdownItem(ZString.Concat((((cfg.skill.CDamageDefine)(x)).Id), (string)(" "), (string)(((cfg.skill.CDamageDefine)(x)).DisplayName())), ((cfg.skill.CDamageDefine)(x)).Id));
					goto IL_0136;
				case 7:
					enumerable2 = enumerable;
					func2 = (<>c.<>9__20_2 = (cfg.skill.CDamageDefine x) => new ValueDropdownItem(ZString.Concat((((cfg.skill.CDamageDefine)(x)).Id), (string)(" "), (string)(((cfg.skill.CDamageDefine)(x)).DisplayName())), ((cfg.skill.CDamageDefine)(x)).Id));
					goto IL_016e;
				case 0:
					{
						return ((IEnumerable<cfg.skill.CDamageDefine>)(enumerable)).Select((Func<cfg.skill.CDamageDefine, ValueDropdownItem>)(func));
					}
					IL_0136:
					func4 = func3;
					list2 = list;
					num = 3;
					break;
					IL_016e:
					func = func2;
					enumerable = enumerable2;
					num = 0;
					break;
					IL_0151:
					func5 = func6;
					list3 = list4;
					num = 5;
					break;
				}
			}
		}

		public static IEnumerable ChangeDefId()
		{
			int num = 0;
			List<CChangeDef> list = default;
			Func<CChangeDef, ValueDropdownItem> func = default;
			while (true)
			{
				List<CChangeDef> list2;
				Func<CChangeDef, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__21_0 = (CChangeDef x) => new ValueDropdownItem(ZString.Concat((string)(((CChangeSkill)(x)).Id.ToString()), (string)(" "), (string)(((CChangeDef)(x)).DisplayName())), ((CChangeSkill)(x)).Id));
					goto IL_006f;
				default:
					list2 = ((TbChangeDef)(((Tables)(CfgManager.tables)).TbChangeDef)).DataList;
					func2 = <>c.<>9__21_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 1;
						break;
					}
					goto IL_006f;
				case 2:
					{
						return ((IEnumerable<CChangeDef>)(list)).Select((Func<CChangeDef, ValueDropdownItem>)(func));
					}
					IL_006f:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public static IEnumerable BattleCharacterId()
		{
			int num = 0;
			Func<cfg.unit.CUnit, ValueDropdownItem> func = default;
			List<cfg.unit.CUnit> list = default;
			while (true)
			{
				List<cfg.unit.CUnit> list2;
				Func<cfg.unit.CUnit, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetBattleCharacters();
					func2 = <>c.<>9__22_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 2;
						break;
					}
					goto IL_006f;
				case 2:
					list2 = list;
					func2 = (<>c.<>9__22_0 = (cfg.unit.CUnit x) => new ValueDropdownItem(ZString.Concat((string)(((cfg.unit.CUnit)(x)).Id.ToString()), (string)(" "), (string)(((cfg.unit.CUnit)(x)).DisplayName())), ((cfg.unit.CUnit)(x)).Id));
					goto IL_006f;
				case 1:
					{
						IEnumerable<ValueDropdownItem> enumerable = ((IEnumerable<cfg.unit.CUnit>)(list)).Select((Func<cfg.unit.CUnit, ValueDropdownItem>)(func));
						ValueDropdownItem[] array = new ValueDropdownItem[1];
						array[0] = new ValueDropdownItem("0 通用", ExprUtility.Multiply((-1691519837), (0)));
						return ((IEnumerable<ValueDropdownItem>)(enumerable)).Concat((IEnumerable<ValueDropdownItem>)(array));
					}
					IL_006f:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public static IEnumerable PassiveSkillId()
		{
			int num = 0;
			Func<cfg.passiveSkill.PassiveSkill, bool> func3 = default;
			List<cfg.passiveSkill.PassiveSkill> list2 = default;
			IEnumerable<cfg.passiveSkill.PassiveSkill> enumerable = default;
			Func<cfg.passiveSkill.PassiveSkill, ValueDropdownItem> func = default;
			while (true)
			{
				List<cfg.passiveSkill.PassiveSkill> list;
				Func<cfg.passiveSkill.PassiveSkill, bool> func2;
				IEnumerable<cfg.passiveSkill.PassiveSkill> enumerable2;
				Func<cfg.passiveSkill.PassiveSkill, ValueDropdownItem> func4;
				switch (num)
				{
				default:
					list = ((cfg.passiveSkill.TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).DataList;
					func2 = <>c.<>9__23_0;
					if (func2 == null)
					{
						func3 = func2;
						list2 = list;
						num = 3;
						break;
					}
					goto IL_00ac;
				case 1:
					enumerable2 = enumerable;
					func4 = (<>c.<>9__23_1 = (cfg.passiveSkill.PassiveSkill x) => new ValueDropdownItem(((cfg.passiveSkill.PassiveSkill)(x)).Name, ((cfg.passiveSkill.PassiveSkill)(x)).Id));
					goto IL_00c7;
				case 2:
					enumerable2 = ((IEnumerable<cfg.passiveSkill.PassiveSkill>)(list2)).Where((Func<cfg.passiveSkill.PassiveSkill, bool>)(func3));
					func4 = <>c.<>9__23_1;
					if (func4 == null)
					{
						func = func4;
						enumerable = enumerable2;
						num = 1;
						break;
					}
					goto IL_00c7;
				case 3:
					list = list2;
					func2 = (<>c.<>9__23_0 = (cfg.passiveSkill.PassiveSkill x) => ((cfg.passiveSkill.PassiveSkill)(x)).Level == (1));
					goto IL_00ac;
				case 4:
					{
						return ((IEnumerable<cfg.passiveSkill.PassiveSkill>)(enumerable)).Select((Func<cfg.passiveSkill.PassiveSkill, ValueDropdownItem>)(func));
					}
					IL_00ac:
					func3 = func2;
					list2 = list;
					num = 2;
					break;
					IL_00c7:
					func = func4;
					enumerable = enumerable2;
					num = 4;
					break;
				}
			}
		}

		public static IEnumerable AllFeature()
		{
			int num = 6;
			List<cfg.Board.CMercenary> list6 = default;
			List<cfg.ip_character.CIPCharacter> list4 = default;
			Func<cfg.ip_character.CIPCharacter, ValueDropdownItem> func4 = default;
			List<cfg.passiveSkill.CFeature> list = default;
			Func<cfg.Board.CMercenary, ValueDropdownItem> func6 = default;
			cfg.Board.ECellType chessTypeInEditor = default;
			Func<cfg.passiveSkill.CFeature, ValueDropdownItem> func = default;
			while (true)
			{
				List<cfg.Board.CMercenary> list5;
				Func<cfg.Board.CMercenary, ValueDropdownItem> func5;
				List<cfg.passiveSkill.CFeature> list2;
				Func<cfg.passiveSkill.CFeature, ValueDropdownItem> func2;
				List<cfg.ip_character.CIPCharacter> list3;
				Func<cfg.ip_character.CIPCharacter, ValueDropdownItem> func3;
				switch (num)
				{
				case 1:
					list5 = list6;
					func5 = (<>c.<>9__24_2 = (cfg.Board.CMercenary x) => new ValueDropdownItem(ZString.Concat((string)("雇佣兵 - "), (string)(((cfg.Board.CMercenary)(x)).Name)), ((cfg.Board.CMercenary)(x)).Id));
					goto IL_01b4;
				case 7:
					return ((IEnumerable<cfg.ip_character.CIPCharacter>)(list4)).Select((Func<cfg.ip_character.CIPCharacter, ValueDropdownItem>)(func4));
				case 0:
					list2 = list;
					func2 = (<>c.<>9__24_0 = (cfg.passiveSkill.CFeature x) => new ValueDropdownItem(ZString.Concat((string)("特性 - "), (string)(((cfg.passiveSkill.CFeature)(x)).Name)), ((cfg.passiveSkill.CFeature)(x)).Id));
					goto IL_01d2;
				case 10:
					list3 = list4;
					func3 = (<>c.<>9__24_1 = (cfg.ip_character.CIPCharacter x) => new ValueDropdownItem(ZString.Concat((string)("角色 - "), (string)(((cfg.ip_character.CIPCharacter)(x)).Name)), (int)((cfg.ip_character.CIPCharacter)(x)).Id));
					goto IL_0198;
				case 4:
					return ((IEnumerable<cfg.Board.CMercenary>)(list6)).Select((Func<cfg.Board.CMercenary, ValueDropdownItem>)(func6));
				default:
					chessTypeInEditor = ChessTypeInEditor;
					num = ((chessTypeInEditor == (cfg.Board.ECellType)(1)) ? 3 : 5);
					break;
				case 5:
					num = ((chessTypeInEditor == (cfg.Board.ECellType)6) ? 9 : 2);
					break;
				case 9:
					list5 = ((cfg.Board.TbMercenary)(((Tables)(CfgManager.tables)).TbMercenary)).DataList;
					func5 = <>c.<>9__24_2;
					if (func5 == null)
					{
						func6 = func5;
						list6 = list5;
						num = 1;
						break;
					}
					goto IL_01b4;
				case 3:
					list3 = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).DataList;
					func3 = <>c.<>9__24_1;
					if (func3 == null)
					{
						func4 = func3;
						list4 = list3;
						num = 10;
						break;
					}
					goto IL_0198;
				case 2:
					list2 = ((cfg.passiveSkill.TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).DataList;
					func2 = <>c.<>9__24_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 0;
						break;
					}
					goto IL_01d2;
				case 8:
					{
						return ((IEnumerable<cfg.passiveSkill.CFeature>)(list)).Select((Func<cfg.passiveSkill.CFeature, ValueDropdownItem>)(func));
					}
					IL_0198:
					func4 = func3;
					list4 = list3;
					num = 7;
					break;
					IL_01d2:
					func = func2;
					list = list2;
					num = 8;
					break;
					IL_01b4:
					func6 = func5;
					list6 = list5;
					num = 4;
					break;
				}
			}
		}

		public static IEnumerable IconNameSelect()
		{
			int num = 0;
			List<Icon> list = default;
			Func<Icon, ValueDropdownItem> func = default;
			while (true)
			{
				List<Icon> list2;
				Func<Icon, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__25_0 = (Icon x) => new ValueDropdownItem(ZString.Concat((string)(((Icon)(x)).Name), (string)("-"), (string)(((Icon)(x)).Comment)), ((Icon)(x)).Name));
					goto IL_006f;
				default:
					list2 = ((TbIcon)(((Tables)(CfgManager.tables)).TbIcon)).DataList;
					func2 = <>c.<>9__25_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 2;
						break;
					}
					goto IL_006f;
				case 1:
					{
						return ((IEnumerable<Icon>)(list)).Select((Func<Icon, ValueDropdownItem>)(func));
					}
					IL_006f:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}
	}
}
