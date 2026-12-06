using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class LogicCache
{
	private static Dictionary<string, string> OrderCache = new Dictionary<string, string>();

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicCommonConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_config", "key");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicEliteUpConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_elite_up", "cardId");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicResoureceInfoByr_typeConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_resourece_info", "r_type");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicArmyTypeConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_army_type", "type", "specify");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicSkillBuffRelationshipConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_skill_buff_tag_relationship", "tag");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicBattleStoryTriggerConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_battle_story_trigger", "map_id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicSpecialitySkillLvUpConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_speciality_skill_level_up", "potential");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicCardPictureConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_card_skin", "cardId");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicSkillLockConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_skill_lock", "star", "elite");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicSpecSkillLockConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_skill_lock", "star", "speciality");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicSkillLockStarListConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_skill_lock", "star");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicChapterConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_chapter", "type");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicExtendChapterConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_extend_chapter", "type");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicMapsByTypeChapterIdConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_maps", "type", "chapterId");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicEliteMapsByTypeChapterIdConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_elite_maps", "type", "chapterId");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicEliteMapsByChapterIdNodeIdConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_elite_maps", "chapterId", "nodeid");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicExtendMapsByTypeChapterIdConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_extend_chapter_maps", "type", "chapterId");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicExtendEliteMapsByTypeChapterIdConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_extend_chapter_maps_elite", "type", "chapterId");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicExtendEliteMapsByChapterIdNodeIdConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_extend_chapter_maps_elite", "chapterId", "nodeid");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicDrawCardConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_draw_card_config", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicBeginnerGuideStoryConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_beginner_guide_story", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicStrengthPanelConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_strength_panel", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicMissionConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_mission_config", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicNormalMissionByIdConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_normal_mission", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicDailyMissionConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_daily_mission", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicWeeklyMissionConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_weekly_mission", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicDailySignInConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_daily_sign_in", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicTrainMissionConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_train_mission", "id");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicBattleStoryContentConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_battle_story_content", "script_id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicMapGridEffectConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_map_grid_effect", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicSensitiveWordConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_sensitive_word", "offstring", assertNoSameKey: false);
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicRandnameLibConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_randname_lib", "id");
		}
	}

	public static IReadOnlyDictionary<int, Dictionary<int, IReadOnlyDictionary<string, string>>> DicCardAudioConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_card_audio", "id", "skin");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicCardAudioIdTranslateConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_card_audio_id_translate", "source_id");
		}
	}

	public static IReadOnlyDictionary<string, Dictionary<string, IReadOnlyDictionary<string, string>>> DicPlayerCardAudioTypeConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdsString("t_card_audioplayertype", "armysoldier", "armyspecify");
		}
	}

	public static IReadOnlyDictionary<string, Dictionary<string, IReadOnlyDictionary<string, string>>> DicEnemyCardAudioTypeConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdsString("t_card_audioenemytype", "armysoldier", "armyspecify");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicCardConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_card", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicCardCommanderConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_card_commander", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicActiveSkill
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_skill_active", "id", "level");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicCommandSkill
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_skill_command", "id", "level");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicPassiveSkill
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_skill_passive", "id", "level");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicTacticsSkill
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_skill_tactics", "id", "level");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicWeatherSkill
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_skill_weather", "id", "level");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicSkillStatus
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_skill_status", "id");
		}
	}

	public static IReadOnlyDictionary<int, Dictionary<int, IReadOnlyDictionary<string, string>>> DicCardEliteConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_card_elite", "id", "elite");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicCardSkillConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_card_skill", "cardId");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicCardSkillLevelName
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_skill_level_name", "level");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicMonsterSkillConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_monster_skill", "cardId");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicMonsterConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_monster", "id");
		}
	}

	public static IReadOnlyDictionary<int, Dictionary<int, IReadOnlyDictionary<string, string>>> DicMonsterEliteConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_monster_elite", "id", "elite");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicMonsterCardSkinConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_monster_skin", "cardId", "skinId");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicBattleEditLanguageConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_battle_edit_language", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicEffectAudio
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_effect_audio", "id", "effect");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicHitEffectOnShield
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_hit_effect_on_shield", "effect");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicCardExpConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_card_exp", "id", "elite");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicCardPotenConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_card_poten", "cardId");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicCardSyncConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_syncvalue_config", "cardId");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicCardSkinConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_card_skin", "cardId", "skinId");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicSkinAloneIdConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_card_skin", "skin_alone_id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicCardSkins
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_card_skin", "cardId", assertNoSameKey: false);
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicCardFileConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_card_file", "cardid");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicCardVoiceConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_card_voice", "cardid");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicCardVoiceByCardVoiceIdConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_card_voice", "cardid", "sortid");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicGridEffects
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_map_grid_effect", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicResInfo
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_resourece_info", "r_id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicGoodsConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_goods", "goods_id");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicGoodsConfigList
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_goods", "goods_type");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicShopsConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_shops", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicShopsTabsConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_shops_tabs", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicMapInfos
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_maps", "id");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicMapBeforeStoryConfigsList
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_maps", "before_battle_story");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicMapAfterStoryConfigsList
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_maps", "win_story");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicSecretMapBeforeStoryConfigsList
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_secret_chapter_maps", "before_battle_story");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicSecretMapAfterStoryConfigsList
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_secret_chapter_maps", "win_story");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicExtendMapBeforeStoryConfigsList
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_extend_chapter_maps", "before_battle_story");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicExtendMapAfterStoryConfigsList
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_extend_chapter_maps", "win_story");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicEliteMapInfos
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_elite_maps", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicExtendChapterMapInfos
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_extend_chapter_maps", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicEliteExtendChapterMapInfos
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_extend_chapter_maps_elite", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicCollectChapterInfos
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_resource_chapter", "chapterId");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicCollectMapsInfos
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_resource_chapter_maps", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicCollectStoryLine
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_resource_story_line", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicPlayerInfos
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_player_level", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicCardEffect
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_card_effect_map", "id", "model");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicBattleTipsConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_battle_tips", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicCardFitLevelConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_fit_level", "fit_level");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicAchievementTypeConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_achievement_type", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicAchievementConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_achievement", "id");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicBadgeExchangeTypeConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_badge_exchange_config", "badge_type");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicKitExchangeConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_kit_exchange_config", "goods_id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicBadgeExchangeStarsGetConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_badge_exchange_stars_get", "stars");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicExtraChapterShopConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_extra_chapter_shop", "goods_id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicSynopsisConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_synopsis", "script_id");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicSynopsisByTypeConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_synopsis", "type");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicControlLevelConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_control_level", "id", "lv");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicPowerLevelConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_power_level", "id", "lv");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicMiningLevelConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_mining_level", "id", "lv");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicDormitoryLevelConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_dormitory_level", "id", "lv");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicRefineryLevelConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_refinery_level", "id", "lv");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicRefineryCrewConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_refinery_crew", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicTransportLevelConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_transport_level", "id", "lv");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicTransportRouteConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_transport_route", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicPlatformConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_platform", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicSpecialWordsConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_special_words", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicChapterStoryLineConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_chapter_story_line", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicExtendChapterStoryLineConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_extend_story_line", "chapter_id", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicMapEnvironmentConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_environment_desc", "type", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicCardPoolConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_card_pool", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicStarFireBgConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_last_star_fire_bg", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicCardAudioIdTranslate
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_card_audio_id_translate", "source_id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicGuideSignInConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_7day_sign_in", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicRhineTigerSignInConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_rhinetiger_7day_sign_in", "id");
		}
	}

	public static IReadOnlyDictionary<int, Dictionary<int, IReadOnlyDictionary<string, string>>> DicReLiSignInConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_reli_7day_sign_in", "activityId", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicRewardPoolConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_reward_pool_config", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicRewardConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_reward_config", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicRewardPoolGroupConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_reward_pool_group", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicPlatformUnlockConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_platform_unlock", "control_level");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicNodeInfos
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_nodes", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicTrainMapInfos
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_train_maps", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicTrainChapterInfos
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_train_chapter", "chapterId");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicTrainMapsConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_train_maps", "chapterId");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicGuideMissionInfos
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_guide_mission", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicGuideMissionStageInfos
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_mission_stage", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicBackgroundInfos
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_background", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicHeadImageInfos
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_head", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicHeadImageParam
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_head", "param");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicTitleInfos
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_title", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicFeatureUnlockConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_feature_unlock", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicDamageFormulaParam
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_damage_formula_param", "key");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicDamageValueType
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_damage_value_type", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicDebuffPool
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_debuff_pool", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicTimeSlotConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_time_slot", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicXydUseId
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_xyd_useid", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicXydConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_xyd_config", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicExtraChapterMissionConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_extra_chapter_mission", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicRogueTicketConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_rogue_ticket", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicRogueMapInfos
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_rogue_maps", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicRogueStoryLineConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_rogue_story_line", "id");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicGuideTypeConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_guide_type", "guide_type");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicMapTryCardsConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_maps_try_cards", "mapId");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicActivityMapInfos
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_activity_chapter_maps", "id");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicActivityMapInfosOfChapter
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_activity_chapter_maps", "chapterId");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicActivityChapterConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_activity_chapter", "type", "chapterId");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicActivityStoryLine
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_activity_story_line", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicExtendChapterConfigByTypeChapter
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_extend_chapter", "type", "chapterId");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicResourcesChapterConfigByTypeChapter
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_resource_chapter", "type", "chapterId");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicChapterConfigByTypeChapter
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_chapter", "type", "chapterId");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicActivityMissionConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_activity_mission", "id");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicActivityMissionConfigByChapter
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_activity_mission", "chapterId");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicActivityMissionStageConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_activity_stage", "chapterId", "stageId");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicActivityOpenTimeConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_activity_open_time", "id");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicAdvMonthCardLevelAwardsInfoList
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_advanced_monthly_card_lv_info", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicAdvMonthCardLevelAwardsInfo
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_advanced_monthly_card_lv_info", "id", "level");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicAdvMonthCardBaseConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_advanced_monthly_card_config", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicAdvMonthCardDailyMissionInfo
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_adv_mon_card_daily_mission", "activityId", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicAdvMonthCardWeeklyMissionInfo
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_adv_mon_card_weekly_mission", "activityId", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicAdvMonthCardNormalMissionInfo
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_adv_mon_card_normal_mission", "activityId", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicGoodsCurrencyConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_goods_currency", "currency");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DictGiftBagShopConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_gift_bag_shop", "goods_id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicSkillPlatform
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_skill_platform", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicMonsterPostTypeConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_moster_post_type", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicAlbumConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_audio_album", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicSignleConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_audio_single", "id");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicSignleListConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_audio_single", "album_id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicChargeSkillConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_charge_skill_config", "id");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicStarAwardsConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_star_awards", "type", "chapterId");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicStarAwardsByIdConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_star_awards", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicMultiRaidConfigByType
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_multi_raid_chapter", "type", "chapterId");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicMultiRaidMapsConfigByStoryNode
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_multi_raid_chapter_maps", "storyLineID", "nodeid");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicMultiRaidMapConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_multi_raid_chapter_maps", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicMultiRaidStoryLineConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_multi_raid_chapter_story_line", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicFirstPageConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_chapter_first_page", "type");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicGuideDictionaryConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_guide_dictionary", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicFillShareCodeConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_user_reward", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicGetShareCodeConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_sharecode_config", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicShareCodeMissionConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_sharer_reward", "id");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicSP1StoryByScriptId
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_story_content_SP1", "script_id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicKitConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_kit", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicKitSellConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_kit_sell", "type");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicJiangJunDesicionConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_jiangjun_decision", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicReShaDicisionAward
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_decision_score_award", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicSkyKnightDesicionConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_skyknight_decision", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicSkyKnightDicisionAward
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_skyknight_score_award", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicBossChapterConfigByTypeChapter
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_boss_chapter", "type", "chapterId");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicBossChapterInfos
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_boss_chapter", "chapterId");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicBossChapterStoryLine
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_boss_story_line", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicBossChanllengeAddBuff
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_addbuff_group", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicBossMapsConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_boss_maps", "id");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicOneBossMapsConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_boss_maps", "boss_id");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicBossMapsModeConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_boss_maps", "mode");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicRankAwardConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_rank_awards", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicBossWeekScoreStageConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_boss_week_score_stage", "boss_id", "stage");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicBossOneceScoreStageConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_everyboss_once_score_stage", "boss_id", "boss_level", "stage");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicBossOneceScoreStageListConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_everyboss_once_score_stage", "boss_id", "boss_level");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicBossSuggestSoldierConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_suggest_soldier_type_group", "id");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicBossWeekScoreStageListConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_boss_week_score_stage", "boss_id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicBossRefreshCalendar
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_boss_refresh_calendar", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicReShaDiciousFoodConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_resha_delicious_food", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicRhineTigerDeclassificationInfoConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_rhinetiger_declassification", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicMainLeftNoticeRoundConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_main_left_notice_round", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicMainLeftNoticeConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_main_left_notice", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicMainAdsRoundConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_main_ads_round", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicMainAdsConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_main_ads", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicSecretChapterStoryLineConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_secret_story_line", "chapter_id", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicSecretChapterConfigByTypeChapter
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_secret_chapter", "type", "chapterId");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicSecretChapterMapInfos
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_secret_chapter_maps", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicEliteSecretChapterMapInfos
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_secret_chapter_maps_elite", "id");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicSecretMapsByTypeChapterIdConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_secret_chapter_maps", "type", "chapterId");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicEliteSecretMapsByTypeChapterIdConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_secret_chapter_maps_elite", "type", "chapterId");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicEliteSecretMapsByChapterIdNodeIdConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_secret_chapter_maps_elite", "chapterId", "nodeid");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicSecretChapterConfigByType
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_secret_chapter", "type");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicSummerTrainRoundConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_summer_train_round", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicCountryAreaConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_country_rea", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicRhineTigerShopConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_rhine_tiger_chapter_shop", "goods_id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicLastStarPersonShopConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_last_star_person_chapter_shop", "goods_id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicFirstStarShopConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_first_start_fire_chapter_shop", "goods_id");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicExtendShopTabConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_extend_shop_tabs", "activity_id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicExtendShopTabById
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_extend_shop_tabs", "id");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicAttributeInfoById
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_attribute_info", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicAdvancedWarsStoryLineConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_advancedwars_story_line", "chapter_id", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicAdvancedWarsChapterConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdStringConcat("t_advancedwars_chapter", "type", "chapterId");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicAdvancedWarsMapInfos
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_advancedwars_maps", "id");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicEliteAdvancedWarsMapInfos
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_advancedwars_maps_elite", "id");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicAdvancedWarsMapsByTypeChapterIdConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_advancedwars_maps", "type", "chapterId");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicEliteAdvancedWarsMapsByTypeChapterIdConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_advancedwars_maps_elite", "type", "chapterId");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicEliteAdvancedWarsByChapterIdNodeIdConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_advancedwars_maps_elite", "chapterId", "nodeid");
		}
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> DicAdvancedWarsChapterConfigByType
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexToArrayByIdStringConcat("t_advancedwars_chapter", "type");
		}
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> DicAdvancedWarsSkillConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdString("t_advancedwars_skill", "cardId");
		}
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> DicAdvancedWarsAttackConfig
	{
		[CompilerGenerated]
		get
		{
			return LogicCacheUtils.IndexByIdInt("t_advancedwars_attack", "soldier_id");
		}
	}

	public static void Clear()
	{
		LogicCacheUtils.Clear();
		OrderCache.Clear();
	}

	public static void Init()
	{
		Clear();
		WMClientLanguage.LoadData();
		object obj = null;
		obj = DicCardConfig;
		obj = DicCardEliteConfig;
		obj = DicMonsterConfig;
		obj = DicMonsterEliteConfig;
		obj = DicMonsterCardSkinConfig;
		obj = DicBattleEditLanguageConfig;
		obj = DicCardSyncConfig;
		obj = DicCardPotenConfig;
		obj = DicCardSkinConfig;
		obj = DicCardSkins;
		obj = DicCardFileConfig;
		obj = DicCardVoiceConfig;
		obj = DicCardVoiceByCardVoiceIdConfig;
		obj = DicGridEffects;
		obj = DicResInfo;
		obj = DicGoodsConfig;
		obj = DicGoodsConfigList;
		obj = DicShopsConfig;
		obj = DicShopsTabsConfig;
		obj = DicMapInfos;
		obj = DicEliteMapInfos;
		obj = DicExtendChapterMapInfos;
		obj = DicEliteExtendChapterMapInfos;
		obj = DicCollectChapterInfos;
		obj = DicCardSkillConfig;
		obj = DicMonsterSkillConfig;
		obj = DicActiveSkill;
		obj = DicCommandSkill;
		obj = DicPassiveSkill;
		obj = DicTacticsSkill;
		obj = DicWeatherSkill;
		obj = DicSkillStatus;
		obj = DicPlayerInfos;
		obj = DicCardEffect;
		obj = DicCommonConfig;
		obj = DicEliteUpConfig;
		obj = DicResoureceInfoByr_typeConfig;
		obj = DicArmyTypeConfig;
		obj = DicSkillBuffRelationshipConfig;
		obj = DicBattleStoryTriggerConfig;
		obj = DicSpecialitySkillLvUpConfig;
		obj = DicCardPictureConfig;
		obj = DicSkillLockConfig;
		obj = DicSpecSkillLockConfig;
		obj = DicSkillLockStarListConfig;
		obj = DicChapterConfig;
		obj = DicMapsByTypeChapterIdConfig;
		obj = DicDrawCardConfig;
		obj = DicBeginnerGuideStoryConfig;
		obj = DicStrengthPanelConfig;
		obj = DicMissionConfig;
		obj = DicNormalMissionByIdConfig;
		obj = DicDailyMissionConfig;
		obj = DicWeeklyMissionConfig;
		obj = DicDailySignInConfig;
		obj = DicTrainMissionConfig;
		obj = DicBattleStoryContentConfig;
		obj = DicMapGridEffectConfig;
		obj = DicSensitiveWordConfig;
		obj = DicRandnameLibConfig;
		obj = DicCardExpConfig;
		obj = DicBattleTipsConfig;
		obj = DicCardFitLevelConfig;
		obj = DicAchievementTypeConfig;
		obj = DicAchievementConfig;
		obj = DicBadgeExchangeTypeConfig;
		obj = DicKitExchangeConfig;
		obj = DicSynopsisConfig;
		obj = DicBadgeExchangeStarsGetConfig;
		obj = DicSpecialWordsConfig;
		obj = DicChapterStoryLineConfig;
		obj = DicCardPoolConfig;
		obj = DicNodeInfos;
		obj = DicCollectMapsInfos;
		obj = DicTrainChapterInfos;
		obj = DicTrainMapInfos;
		obj = DicGuideMissionInfos;
		obj = DicGuideMissionStageInfos;
		obj = DicHeadImageInfos;
		obj = DicHeadImageParam;
		obj = DicTitleInfos;
		obj = DicCardAudioConfig;
		obj = DicCardAudioIdTranslateConfig;
		obj = DicPlayerCardAudioTypeConfig;
		obj = DicEnemyCardAudioTypeConfig;
		obj = DicCardSkillLevelName;
		obj = DicFeatureUnlockConfig;
		obj = DicEffectAudio;
		obj = DicHitEffectOnShield;
		obj = DicDamageFormulaParam;
		obj = DicDamageValueType;
		obj = DicDebuffPool;
		obj = DicTimeSlotConfig;
		obj = DicXydUseId;
		obj = DicXydConfig;
		obj = DicExtraChapterShopConfig;
		obj = DicExtraChapterMissionConfig;
		obj = DicExtendChapterStoryLineConfig;
		obj = DicExtendChapterConfig;
		obj = DicRefineryLevelConfig;
		obj = DicRefineryCrewConfig;
		obj = DicTransportLevelConfig;
		obj = DicTransportRouteConfig;
		obj = DicMapEnvironmentConfig;
		obj = DicRogueTicketConfig;
		obj = DicSkinAloneIdConfig;
		obj = DicRogueMapInfos;
		obj = DicRogueStoryLineConfig;
		obj = DicGuideTypeConfig;
		obj = DicMapTryCardsConfig;
		obj = DicActivityMapInfos;
		obj = DicActivityChapterConfig;
		obj = DicActivityStoryLine;
		obj = DicExtendChapterConfigByTypeChapter;
		obj = DicResourcesChapterConfigByTypeChapter;
		obj = DicBossChapterConfigByTypeChapter;
		obj = DicChapterConfigByTypeChapter;
		obj = DicActivityMissionConfig;
		obj = DicActivityMissionConfigByChapter;
		obj = DicActivityMissionStageConfig;
		obj = DicActivityOpenTimeConfig;
		obj = DicAdvMonthCardLevelAwardsInfoList;
		obj = DicAdvMonthCardLevelAwardsInfo;
		obj = DicAdvMonthCardBaseConfig;
		obj = DicGoodsCurrencyConfig;
		obj = DicSkillPlatform;
		obj = DicAdvMonthCardDailyMissionInfo;
		obj = DicAdvMonthCardWeeklyMissionInfo;
		obj = DicAdvMonthCardNormalMissionInfo;
		obj = DicMonsterPostTypeConfig;
		obj = DicActivityMapInfosOfChapter;
		obj = DicEliteMapsByTypeChapterIdConfig;
		obj = DicExtendMapsByTypeChapterIdConfig;
		obj = DicExtendEliteMapsByTypeChapterIdConfig;
		obj = DictGiftBagShopConfig;
		obj = DicSynopsisByTypeConfig;
		obj = DicAlbumConfig;
		obj = DicSignleConfig;
		obj = DicSignleListConfig;
		obj = DicBackgroundInfos;
		obj = DicChargeSkillConfig;
		obj = DicBossChapterInfos;
		obj = DicStarAwardsConfig;
		obj = DicFirstPageConfig;
		obj = DicGuideDictionaryConfig;
		obj = DicStarAwardsByIdConfig;
		obj = DicSP1StoryByScriptId;
		obj = DicKitConfig;
		obj = DicKitSellConfig;
		obj = DicJiangJunDesicionConfig;
		obj = DicReShaDicisionAward;
		obj = DicSkyKnightDicisionAward;
		obj = DicSkyKnightDesicionConfig;
		obj = DicBossChanllengeAddBuff;
		obj = DicBossMapsConfig;
		obj = DicOneBossMapsConfig;
		obj = DicRankAwardConfig;
		obj = DicBossMapsModeConfig;
		obj = DicBossWeekScoreStageConfig;
		obj = DicBossOneceScoreStageConfig;
		obj = DicBossOneceScoreStageListConfig;
		obj = DicBossSuggestSoldierConfig;
		obj = DicBossWeekScoreStageListConfig;
		obj = DicBossRefreshCalendar;
		obj = DicReShaDiciousFoodConfig;
		obj = DicMainLeftNoticeConfig;
		obj = DicMainLeftNoticeRoundConfig;
		obj = DicSecretChapterStoryLineConfig;
		obj = DicSecretChapterMapInfos;
		obj = DicSecretChapterConfigByTypeChapter;
		obj = DicEliteSecretChapterMapInfos;
		obj = DicMainAdsRoundConfig;
		obj = DicMainAdsConfig;
		obj = DicMapBeforeStoryConfigsList;
		obj = DicMapAfterStoryConfigsList;
		obj = DicSecretMapBeforeStoryConfigsList;
		obj = DicSecretMapAfterStoryConfigsList;
		obj = DicExtendMapBeforeStoryConfigsList;
		obj = DicExtendMapAfterStoryConfigsList;
		obj = DicReLiSignInConfig;
		obj = DicRewardPoolConfig;
		obj = DicRewardConfig;
		obj = DicRewardPoolGroupConfig;
		obj = DicPlatformUnlockConfig;
		obj = DicRhineTigerShopConfig;
		obj = DicExtendShopTabConfig;
		obj = DicExtendShopTabById;
		obj = DicAttributeInfoById;
		obj = DicLastStarPersonShopConfig;
		obj = DicFirstStarShopConfig;
		obj = DicStarFireBgConfig;
		obj = DicCardAudioIdTranslate;
		obj = DicAdvancedWarsStoryLineConfig;
		obj = DicAdvancedWarsChapterConfig;
		obj = DicAdvancedWarsMapInfos;
		obj = DicEliteAdvancedWarsMapInfos;
		obj = DicAdvancedWarsMapsByTypeChapterIdConfig;
		obj = DicEliteAdvancedWarsMapsByTypeChapterIdConfig;
		obj = DicEliteAdvancedWarsByChapterIdNodeIdConfig;
		obj = DicAdvancedWarsChapterConfigByType;
		obj = DicAdvancedWarsSkillConfig;
		obj = DicAdvancedWarsAttackConfig;
	}

	public static void OrderByDic(List<IReadOnlyDictionary<string, string>> srcList, string orderKey, string key, string dicName)
	{
		string key2 = key + "#" + dicName;
		if (OrderCache.ContainsKey(key2) && OrderCache.get_Item(key2) == orderKey)
		{
			return;
		}
		for (int i = 0; i < srcList.Count - 1; i++)
		{
			for (int j = 0; j < srcList.Count - 1 - i; j++)
			{
				int num = int.Parse(srcList.get_Item(j).get_Item(orderKey));
				int num2 = int.Parse(srcList.get_Item(j + 1).get_Item(orderKey));
				if (num > num2)
				{
					IReadOnlyDictionary<string, string> value = srcList.get_Item(j + 1);
					srcList.set_Item(j + 1, srcList.get_Item(j));
					srcList.set_Item(j, value);
				}
			}
		}
		OrderCache.set_Item(key2, orderKey);
	}

	public static List<IReadOnlyDictionary<string, string>> GetListByKey<T1>(T1 key, IReadOnlyDictionary<T1, List<IReadOnlyDictionary<string, string>>> dic)
	{
		List<IReadOnlyDictionary<string, string>> value = null;
		if (!dic.TryGetValue(key, out value))
		{
			return new List<IReadOnlyDictionary<string, string>>(0);
		}
		return value;
	}

	public static IReadOnlyDictionary<string, string> GetDicByKey<T1>(T1 key, IReadOnlyDictionary<T1, IReadOnlyDictionary<string, string>> dic)
	{
		IReadOnlyDictionary<string, string> value = null;
		if (!dic.TryGetValue(key, out value))
		{
			return new Dictionary<string, string>(0);
		}
		return value;
	}

	public static List<IReadOnlyDictionary<string, string>> GetStoryList(string tableName, string script_id)
	{
		IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> dic = LogicCacheUtils.IndexToArrayByIdStringConcat(tableName, "script_id");
		return GetListByKey(script_id, dic);
	}

	public static IReadOnlyDictionary<string, string> GetMapsDicByKey(string key)
	{
		IReadOnlyDictionary<string, string> value = null;
		if (DicMapInfos.TryGetValue(key, out value))
		{
			return value;
		}
		if (DicEliteMapInfos.TryGetValue(key, out value))
		{
			return value;
		}
		if (DicMultiRaidMapConfig.TryGetValue(key, out value))
		{
			return value;
		}
		if (DicCollectMapsInfos.TryGetValue(key, out value))
		{
			return value;
		}
		if (DicTrainMapInfos.TryGetValue(key, out value))
		{
			return value;
		}
		if (DicExtendChapterMapInfos.TryGetValue(key, out value))
		{
			return value;
		}
		if (DicEliteExtendChapterMapInfos.TryGetValue(key, out value))
		{
			return value;
		}
		if (DicRogueMapInfos.TryGetValue(key, out value))
		{
			return value;
		}
		if (DicActivityMapInfos.TryGetValue(key, out value))
		{
			return value;
		}
		if (DicBossMapsConfig.TryGetValue(key, out value))
		{
			return value;
		}
		if (DicSecretChapterMapInfos.TryGetValue(key, out value))
		{
			return value;
		}
		if (DicEliteSecretChapterMapInfos.TryGetValue(key, out value))
		{
			return value;
		}
		if (DicAdvancedWarsMapInfos.TryGetValue(key, out value))
		{
			return value;
		}
		if (DicEliteAdvancedWarsMapInfos.TryGetValue(key, out value))
		{
			return value;
		}
		return new Dictionary<string, string>(0);
	}

	public static IReadOnlyDictionary<string, string> GetStoryLineConfigByKey(int typeId, int chapterId, int storyLineId)
	{
		IReadOnlyDictionary<string, string> readOnlyDictionary = null;
		switch (typeId)
		{
		case 4:
		case 9:
			return DicExtendChapterStoryLineConfig.get_Item(chapterId + "_" + storyLineId);
		case 1:
		case 6:
			return DicChapterStoryLineConfig.get_Item(storyLineId);
		case 10:
			return DicRogueStoryLineConfig.get_Item(storyLineId);
		case 5:
			return DicCollectStoryLine.get_Item(storyLineId);
		case 7:
			return DicActivityStoryLine.get_Item(storyLineId);
		case 11:
			return DicBossChapterStoryLine.get_Item(storyLineId);
		case 12:
		case 13:
			return DicMultiRaidStoryLineConfig.get_Item(storyLineId);
		case 14:
		case 15:
			return DicSecretChapterStoryLineConfig.get_Item(chapterId + "_" + storyLineId);
		case 16:
		case 17:
			return DicAdvancedWarsStoryLineConfig.get_Item(chapterId + "_" + storyLineId);
		default:
			return new Dictionary<string, string>(0);
		}
	}

	public static IReadOnlyDictionary<string, string> GetMapConfigByStoryId(string storyId)
	{
		IReadOnlyDictionary<string, string> readOnlyDictionary = null;
		if (DicMapBeforeStoryConfigsList.ContainsKey(storyId))
		{
			return DicMapBeforeStoryConfigsList.get_Item(storyId).get_Item(0);
		}
		if (DicMapAfterStoryConfigsList.ContainsKey(storyId))
		{
			return DicMapAfterStoryConfigsList.get_Item(storyId).get_Item(0);
		}
		if (DicSecretMapAfterStoryConfigsList.ContainsKey(storyId))
		{
			return DicSecretMapAfterStoryConfigsList.get_Item(storyId).get_Item(0);
		}
		if (DicSecretMapBeforeStoryConfigsList.ContainsKey(storyId))
		{
			return DicSecretMapBeforeStoryConfigsList.get_Item(storyId).get_Item(0);
		}
		if (DicExtendMapAfterStoryConfigsList.ContainsKey(storyId))
		{
			return DicExtendMapAfterStoryConfigsList.get_Item(storyId).get_Item(0);
		}
		if (DicExtendMapBeforeStoryConfigsList.ContainsKey(storyId))
		{
			return DicExtendMapBeforeStoryConfigsList.get_Item(storyId).get_Item(0);
		}
		return new Dictionary<string, string>(0);
	}

	public static List<IReadOnlyDictionary<string, string>> GetNodeConfigByChapterIdNodeId(int typeId, string chapterId, string nodeId)
	{
		List<IReadOnlyDictionary<string, string>> value = null;
		if (typeId == 6 && DicEliteMapsByChapterIdNodeIdConfig.TryGetValue(chapterId + "_" + nodeId, out value))
		{
			return value;
		}
		if (typeId == 15 && DicEliteSecretMapsByChapterIdNodeIdConfig.TryGetValue(chapterId + "_" + nodeId, out value))
		{
			return value;
		}
		if (typeId == 9 && DicExtendEliteMapsByChapterIdNodeIdConfig.TryGetValue(chapterId + "_" + nodeId, out value))
		{
			return value;
		}
		if (typeId == 17 && DicEliteAdvancedWarsByChapterIdNodeIdConfig.TryGetValue(chapterId + "_" + nodeId, out value))
		{
			return value;
		}
		return new List<IReadOnlyDictionary<string, string>>(0);
	}

	public static IReadOnlyDictionary<string, string> GetPlatformDicByTypeKey(PlatformType type, string key)
	{
		IReadOnlyDictionary<string, string> value = null;
		if (type == PlatformType.Control && DicControlLevelConfig.TryGetValue(key, out value))
		{
			return value;
		}
		if (type == PlatformType.Mining && DicMiningLevelConfig.TryGetValue(key, out value))
		{
			return value;
		}
		if (type == PlatformType.Power && DicPowerLevelConfig.TryGetValue(key, out value))
		{
			return value;
		}
		if (type == PlatformType.Dormitory && DicDormitoryLevelConfig.TryGetValue(key, out value))
		{
			return value;
		}
		if (type == PlatformType.Refinery && DicRefineryLevelConfig.TryGetValue(key, out value))
		{
			return value;
		}
		if (type == PlatformType.Transport && DicTransportLevelConfig.TryGetValue(key, out value))
		{
			return value;
		}
		return new Dictionary<string, string>(0);
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> GetPlatformDicsByType(PlatformType type)
	{
		return type switch
		{
			PlatformType.Control => DicControlLevelConfig, 
			PlatformType.Mining => DicMiningLevelConfig, 
			PlatformType.Power => DicPowerLevelConfig, 
			PlatformType.Dormitory => DicDormitoryLevelConfig, 
			PlatformType.Refinery => DicRefineryLevelConfig, 
			PlatformType.Transport => DicTransportLevelConfig, 
			_ => new Dictionary<string, IReadOnlyDictionary<string, string>>(0), 
		};
	}

	public static IReadOnlyDictionary<string, string> GetSkillConfigBySkillIdLv(string skId, int skLv)
	{
		WMUtils.Assert(int.Parse(skId) > 0 && skLv > -1);
		IReadOnlyDictionary<string, string> readOnlyDictionary = GetDicByKey(dic: (skId.get_Chars(0) == '1') ? DicActiveSkill : ((skId.get_Chars(0) == '2') ? DicCommandSkill : ((skId.get_Chars(0) == '3') ? DicPassiveSkill : ((skId.get_Chars(0) != '4') ? DicWeatherSkill : DicTacticsSkill))), key: skId + "_" + skLv);
		if (readOnlyDictionary == null)
		{
			return null;
		}
		return readOnlyDictionary;
	}

	public static int GetActivityIdByTypeChapter(int type, int chapter)
	{
		IReadOnlyDictionary<string, string> readOnlyDictionary = DicExtendChapterConfigByTypeChapter.get_Item(type + "_" + chapter);
		return int.Parse(readOnlyDictionary.get_Item("activityId"));
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> GetDecisionByActivity(int activityId)
	{
		return activityId switch
		{
			5 => DicJiangJunDesicionConfig, 
			19 => DicSkyKnightDesicionConfig, 
			_ => new Dictionary<int, IReadOnlyDictionary<string, string>>(0), 
		};
	}
}
