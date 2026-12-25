using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RedPointSystem : Singleton<RedPointSystem>
{
	public enum E_UIList
	{
		E_MAIN,
		E_MAIN_MAIL,
		E_MAIN_MAIL_SYSTEM,
		E_MAIN_MAIL_FRIEND,
		E_MAIN_MAIL_GUILD,
		E_MAIN_TASK,
		E_MAIN_GUILD,
		E_MAIN_FRIEND,
		E_MAIN_FRIEND_APPLY,
		E_MAIN_FRIEND_GIVE_ALL,
		E_MAIN_FRIEND_RECEIVE_ALL,
		E_MAIN_CHARACTER_POOL,
		E_MAIN_CHARACTER_POOL_HEROID,
		E_MAIN_CHARACTER_POOL_HEROID_UPGRADE,
		E_MAIN_CHARACTER_POOL_HEROID_DETAIL,
		E_MAIN_CHARACTER_POOL_HEROID_DETAIL_STATE,
		E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON,
		E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_STONE,
		E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_STONEID,
		E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_UPGRADE,
		E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_UPGRADE_ID,
		E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_LEVEUP,
		E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_DIVINE,
		E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_DIVINE_ID,
		E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP,
		E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_HELMET,
		E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_ARMOUR,
		E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_BELT,
		E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_JEWELRY,
		E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_ENCHANT_HELMET,
		E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_ENCHANT_ARMOUR,
		E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_ENCHANT_BELT,
		E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_ENCHANT_JEWELRY,
		E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_Receipt,
		E_MAIN_CHARACTER_POOL_HEROID_DETAIL_INNER,
		E_MAIN_CHARACTER_POOL_SETUP,
		E_MAIN_CHARACTER_YELLOWPOOL_HEROID,
		E_MAIN_CHARACTER_YELLOWPOOL_HEROID_DETAIL_INNER,
		E_MAIN_DESTINY,
		E_MAIN_DESTINY_HEROID,
		E_MAIN_DESTINY_FOOTPRINT,
		E_MAIN_DESTINY_TOASTRO,
		E_MAIN_ADVEVENT,
		E_MAIN_MISSION,
		E_MAIN_MISSION_DAILY,
		E_MAIN_MISSION_ACHIEVEMENT,
		E_MAIN_CHAT,
		E_MAIN_CHAT_PRIVATE,
		E_MAIN_CHAT_PRIVATE_PLAYER,
		E_MAIN_GUILDCHAT,
		E_MAIN_GUILDCHAT_GUILD,
		E_MAIN_COMPOSE,
		E_MAIN_COMPOSE_SELECTRECIPE,
		E_MAIN_COMPOSE_LIANHUA,
		E_MAIN_COMPOSE_LIANHUA_SOUL,
		E_MAIN_COMPOSE_LIANHUA_SOUL_ID,
		E_MAIN_COMPOSE_LIANHUA_RECEIPT,
		E_MAIN_COMPOSE_LIANHUA_RECEIPT_ID,
		E_MAIN_COMPOSE_LIANHUA_RECEIPT_NEW,
		E_MAIN_COMPOSE_LIANHUA_RECEIPT_NEW_ID,
		E_MAIN_COMPOSE_LIANHUA_Speical,
		E_MAIN_COMPOSE_LIANHUA_Speical_ID,
		E_MAIN_COMPOSE_LIANHUA_WEAPON,
		E_MAIN_COMPOSE_LIANHUA_WEAPON_ID,
		E_MAIN_ACTIVITY,
		E_MAIN_ACTIVITY_FRESH,
		E_MAIN_DELEGATE,
		E_MAIN_DELEGATE_MISSION,
		E_MAIN_DELEGATE_MISSION_SLOTINDEX,
		E_MAIN_ENTERCAMP,
		E_MAIN_DIARY,
		E_MAIN_DIARY_UPGRADE,
		E_MAIN_DIARY_DIARYBOOK,
		E_MAIN_DIARY_DIARYBOOK_CHAPTER,
		E_MAIN_DIARY_DIARYBOOK_CHAPTER_ID,
		E_MAIN_DIARY_DIARYBOOK_STORY,
		E_MAIN_DIARY_DIARYBOOK_STORY_ID,
		E_MAIN_DIARY_RECORD,
		E_MAIN_DIARY_RECORD_ID,
		E_MAIN_DIARY_CLIQUE,
		E_MAIN_DIARY_CLIQUE_ID,
		E_MAIN_OPERATEACTIVITY,
		E_MAIN_BACKFLOWACTIVITY,
		E_MAIN_LONGTIMEBACKFLOWACTIVITY,
		E_MAIN_LONGTIMEBACKFLOWACTIVITY_SUBACTIVITY,
		E_MAIN_LONGTIMEBACKFLOWACTIVITY_SUBACTIVITY_ITEM,
		E_MAIN_MISSION_CHALLENGE,
		E_MAIN_SELECTCARD,
		E_MAIN_SELECTCARD_UNLOCK_ID,
		E_MAIN_GUILDNEW,
		E_MAIN_GUILDNEW_MISSION,
		E_MAIN_GUILDNEW_EXPEDIT,
		E_MAIN_GUILDNEWDYNAMIC,
		E_MAIN_GUILDNEW_APPLY,
		E_MAIN_GUILDNEW_STORE,
		E_MAIN_GUILDNEW_INVITE,
		E_MAIN_GUILDNEW_GUILDBATTLE,
		E_MAIN_ARENA,
		E_MAIN_ARENA_REWARD,
		E_MAIN_ARENA_DEFEND,
		E_MAIN_ARENA_DEFEND_ACHIEVEMENT,
		E_MAIN_ARENA_REPORT,
		E_MAIN_ARENA_ACHIEVEMENT,
		E_MAIN_PEAKARENA,
		E_MAIN_PEAKARENA_PVPPLUS,
		E_MAIN_PEAKARENA_SEASONDATA,
		E_MAIN_PEAKARENA_SEASONDATA_HERO,
		E_MAIN_PEAKARENA_SEASONDATA_HERO_ITEM,
		E_MAIN_STORE,
		E_MAIN_STORE_RECHARGE,
		E_MAIN_STORE_GIFT,
		E_MAIN_STORE_GOLDSTORE,
		E_MAIN_STORE_SKIN,
		E_MAIN_STORE_SKIN_TAB,
		E_MAIN_STORE_SKIN_ITEM,
		E_MAIN_STORE_GIFT_SP,
		E_MAIN_STORE_GIFT_NORMAL,
		E_MAIN_STORE_GIFT_PRI,
		E_MAIN_STORE_GIFT_BACK,
		E_MAIN_STORE_GIFT_LEVEL,
		E_MAIN_STORE_GIFT_NEWPLAYERLIMITGIFT,
		E_MAIN_STORE_GIFT_NEWPLAYERLIMITGIFT_ITEM,
		E_MAIN_STORE_GOLDSTORE_CRYSTAL,
		E_MAIN_STORE_GOLDSTORE_FRIENDSHIP,
		E_MAIN_STORE_GOLDSTORE_HORNOR,
		E_MAIN_STORE_GOLDSTORE_PRESTIGE,
		E_MAIN_STORE_GOLDSTORE_UNION,
		E_MAIN_STORE_GOLDSTORE_EQUIP,
		E_MAIN_STORE_GOLDSTORE_MEMORY,
		E_MAIN_STORE_GOLDSTORE_GATE,
		E_MAIN_STORE_GOLDSTORE_OldWORLDCLASSIC,
		E_MAIN_STRANGEMAZE,
		E_MAIN_STRANGEMAZE_STORE,
		E_MAIN_STRANGEMAZE_MISSION,
		E_MAIN_STRANGEMAZE_MISSION_DAILY,
		E_MAIN_STRANGEMAZE_MISSION_CHALLENGE,
		E_MAIN_BAG,
		E_MAIN_BAG_ITEM,
		E_MAIN_BAG_ITEM_SOULPARTICLE,
		E_MAIN_BAG_ITEM_ITEMCOMPOSE,
		E_MAIN_CHASM,
		E_MAIN_CHASM_SUBITEM,
		E_MAIN_XIANJIAN,
		E_MAIN_XIANJIAN_BOSS,
		E_MAIN_XIANJIAN_SMALLGAME,
		E_MAIN_XIANJIAN_SMALLGAME_CHALLENGE,
		E_MAIN_XIANJIAN_SMALLGAME_CANPLAY,
		E_MAIN_BATTLEPASS,
		E_MAIN_BATTLEPASS_GETREWARD,
		E_MAIN_BATTLEPASS_MISSION,
		E_MAIN_BATTLEPASS_MISSION_Tab,
		E_MAIN_OLDREGION,
		E_MAIN_ClimbTowerMain,
		E_MAIN_ClimbTowerMain_BossChallenge,
		E_MAIN_ClimbTowerMain_Store,
		E_MAIN_ClimbTowerMain_Achievement,
		E_MAIN_SPRINGFESTIVAL,
		E_MAIN_SPRINGFESTIVAL_WORD,
		E_MAIN_SPRINGFESTIVAL_MISSION,
		E_MAIN_SPRINGFESTIVAL_TIANLUNACAI,
		E_MAIN_SPRINGFESTIVAL_TIANLUNACAI_CANPLAY,
		E_MAIN_SPRINGFESTIVAL_TIANLUNACAI_ACHIEVEMENT,
		E_MAIN_SPRINGFESTIVAL_LIONDANCE,
		E_MAIN_SPRINGFESTIVAL_LIONDANCE_ACHIEVEMENT,
		E_MAIN_SPRINGFESTIVAL_CrossWord,
		E_MAIN_SPRINGFESTIVAL_CrossWord_Map,
		E_MAIN_SPRINGFESTIVAL_CrossWord_Level,
		E_MAIN_SPRINGFESTIVAL_CrossWord_Reward,
		E_MAIN_SPRINGFESTIVAL_LEVEL,
		E_MAIN_SPRINGFESTIVAL_ShiTang,
		E_MAIN_BATTLEREPORTWALL,
		E_MAIN_Home,
		E_MAIN_Home_FlowerPool,
		E_MAIN_Home_FlowerPool_Node,
		E_MAIN_Home_LevelUp,
		E_MAIN_HOME_LEVEL_Func,
		E_MAIN_HOME_Travel,
		E_MAIN_HOME_REPUTATION,
		E_MAIN_HOME_REPUTATION_ID,
		E_MAIN_HOME_REPUTATION_Mission,
		E_MAIN_HOME_COOKING,
		E_MAIN_HOME_COOKING_DISH_CANAUTOCOOK,
		E_MAIN_HOME_COOKING_DISH_UNLOCK,
		E_MAIN_HOME_PLANTING,
		E_MAIN_HOME_PLANTING_SLOTAVAILABLE,
		E_MAIN_HOME_PLANTING_HARVEST,
		E_MAIN_BAOQING_TIAN,
		E_MAIN_MIDAUTUMN,
		E_MAIN_MIDAUTUMN_EXCHANGESTORE,
		E_MAIN_MIDAUTUMN_GIFTPACKS,
		E_MAIN_MIDAUTUMN_WEBACTIVITY,
		E_MAIN_MIDAUTUMN_GAMEDICE,
		E_MAIN_MIDAUTUMN_GAMECOPY,
		E_MAIN_NEWBOSSCHALLENGE,
		E_MAIN_NEWBOSSCHALLENGE_REWARD,
		E_MAIN_NEWBOSSCHALLENGE_DAILY,
		E_MAIN_JIANGHU,
		E_MAIN_JIANGHU_SBSECT,
		E_MAIN_JIANGHU_FLOPGAME,
		E_MAIN_JIANGHU_FABAO,
		E_MAIN_JIANGHU_SWEEP,
		E_MAIN_JIANGHU_COLLECT,
		E_MAIN_TIANDIJOURNEY,
		E_MAIN_TIANDIJOURNEY_TROPHY,
		E_MAIN_GREENSNAKE,
		E_MAIN_GREENSNAKE_ID,
		E_MAIN_YIJIANLU,
		E_MAIN_YIJIANLU_ENTRY,
		E_MAIN_YIJIANLU_BOOK,
		E_MAIN_TIANDIZHANJI,
		E_MAIN_TIANDIZHANJI_STORY,
		E_MAIN_TIANDIZHANJI_CHALLENGE,
		E_MAIN_TIANDIZHANJI_EXCHANGESTORE,
		E_MAIN_TIANDIZHANJI_CHALLENGE_EXCHANGESTORE,
		E_MAIN_FlopGame,
		E_MAIN_FlopGame_WeeklyReward,
		E_MAIN_FlopGame_Collection,
		E_MAIN_FlopGame_TalentTree,
		E_MAIN_FlopGame_TreasureHandbook,
		E_MAIN_FlopGame_Mission,
		E_MAIN_DUNHUANG,
		E_MAIN_DUNHUANG_MISSION,
		E_MAIN_DUNHUANG_CARD,
		E_MAIN_DUNHUANG_PAINTMURAL,
		E_MAIN_DUNHUANG_PAINTMURAL_ID,
		E_MAIN_FishGame,
		E_MAIN_FishGame_ACH,
		E_MAIN_FishGame_LEVEL,
		E_MAIN_FishGame_LEVEL_ID,
		E_MAIN_FABAO,
		E_MAIN_FABAO_ID,
		E_MAIN_FABAO_ID_UNLOCK,
		E_MAIN_FABAO_ID_SOUL,
		E_MAIN_FABAO_ID_SOUL_ID,
		E_MAIN_FABAO_ID_LEVELUP,
		E_MAIN_FABAO_ID_JUHUA,
		E_MAIN_FABAO_ID_FUMO,
		E_MAIN_YunShan,
		E_MAIN_YunShan_OpenDay,
		E_MAIN_YunShan_Area,
		E_MAIN_YunShan_LianYao,
		E_MAIN_YunShan_LianYao_Book,
		E_MAIN_YunShan_LianYao_Book_Daily,
		E_MAIN_YunShan_LianYao_Book_Mission,
		E_MAIN_GAOHUANGJUN,
		E_MAIN_GAOHUANGJUNSTORE_EXCHANGESTORE,
		E_MAIN_GAOHUANGJUN_UNREALSEA,
		E_MAIN_GAOHUANGJUN_MINIGAME,
		E_MAIN_GAOHUANGJUN_MINIGAME_CHALLENGE,
		E_MAIN_SBSECT,
		E_MAIN_SBSECT_MEMBERLIST,
		E_MAIN_SBSECT_MECHANISM,
		E_MAIN_SBSECT_MECHANISM_ORGAN,
		E_MAIN_SBSECT_MECHANISM_ORGAN_ORGANITEM,
		E_MAIN_SBSECT_MECHANISM_ORGANSURGERY,
		E_MAIN_SBSECT_MECHANISM_ORGANSURGERY_ORGANSURGERYITEM,
		E_MAIN_SBSECT_HALL,
		E_MAIN_SBSECT_HALL_HALL,
		E_MAIN_SBSECT_HALL_HALL_ITEM,
		E_MAIN_SBSECT_HALL_PLAQUE,
		E_MAIN_SBSECT_HALL_PLAQUE_ITEM,
		E_MAIN_SBSECT_REPUTATION,
		E_MAIN_SBSECT_REPUTATION_LEVEL,
		E_MAIN_SBSECT_REPUTATION_MISSION,
		E_MAIN_SBSECT_REPORT,
		E_MAIN_SBSECT_DEFENSE,
		E_MAIN_SBSECT_DEFENSE_CITY,
		E_MAIN_HuanShou,
		E_MAIN_HuanShou_HangUp,
		E_MAIN_HuanShou_Save,
		E_Main_HuanShou_StarCry,
		E_Main_HuanShou_CiTiao,
		E_MAIN_SOUSHEN,
		E_MAIN_SOUSHEN_MENTORVOLUME,
		E_MAIN_SOUSHEN_MENTORVOLUME_ITEM,
		E_MAIN_SOUSHEN_GuildHall,
		E_MAIN_SOUSHEN_GuildHall_ACHIEVEMENT,
		E_MAIN_SOUSHEN_GuildHall_ACHIEVEMENT_TAB,
		E_MAIN_SOUSHEN_GuildHall_Refine,
		E_MAIN_SOUSHENPVP,
		E_MAIN_SOUSHENPVP_WeekReward,
		E_MAIN_SOUSHEN_GuildHall_TravelMission,
		E_MAIN_Appoint,
		E_MAIN_ShenQueGift,
		E_MAIN_ShenQueGift_LEVELMISSION,
		E_MAIN_ShenQueGift_NEWPLAYER,
		E_MAIN_ShenQueGift_NEWPLAYER_ITEM,
		E_MAIN_XIYOU,
		E_MAIN_XIYOU_story,
		E_MAIN_XIYOU_MISSION,
		E_MAIN_RiftReview,
		E_MAIN_RiftReview_Mission,
		E_MAIN_RiftReview_Level,
		E_MAIN_ULR,
		E_MAIN_ULR_Card,
		E_MAIN_ULR_Card_ID,
		E_MAIN_ULRACTIVITY,
		E_MAIN_NankeDream,
		E_MAIN_NankeDream_Mission,
		E_MAIN_NankeDream_Level,
		E_MAIN_ActivityIntegrationEntry,
		E_MAIN_ActivityIntegrationEntry_SubEntry,
		E_MAIN_WangZhi,
		E_MAIN_WangZhi_Reward,
		E_MAIN_HotSpringGame,
		E_MAIN_HotSpringGame_FeelingReward,
		E_MAIN_HotSpringGame_Achievement,
		E_MAIN_GDTribulation_EntryId,
		E_MAIN_GDTribulation_EntryId_FaBao,
		E_MAIN_GDTribulation_EntryId_SpHero,
		E_MAIN_GDTribulation_EntryId_BossChallenge,
		E_MAIN_GDTribulation_EntryId_BossChallenge_ScoreReward,
		E_MAIN_GDTribulation_EntryId_JiYiChallenge_Reward,
		E_MAIN_RelicBattle,
		E_MAIN_RelicBattle_Mission,
		E_MAIN_RelicBattle_Level,
		E_MAIN_RelicBattle_Level_ID,
		E_MAIN_CTriditionalStyle,
		E_MAIN_CTriditionalStyle_Mission,
		E_MAIN_TianDiJi_ShenMoBook,
		E_MAIN_TianDiJi_ShenMoBook_Chapter,
		E_MAIN_BotGame_Mission_Reward,
		E_MAIN_BotGame_Mission_Reward_Item,
		E_MAIN_BotGame_Prize_Reward,
		E_MAIN_BotGame_Prize_Reward_Battle_Damage,
		E_MAIN_JiuRuPro,
		E_MAIN_JiuRuPro_Mission,
		E_MAIN_CelebrifyStory,
		E_MAIN_CelebrifyStory_Mission,
		E_MAIN_BotGameAssist,
		E_MAIN_OLDWORLDCLASSIC,
		E_MAIN_SIMULATIONGAME,
		E_MAIN_SIMULATIONGAME_NEW_TUNETITLE,
		E_MAIN_SIMULATIONGAME_HALL_UPGRADE,
		E_MAIN_SIMULATIONGAME_NEW_COMMENT,
		E_MAIN_SIMULATIONGAME_TASK_COMPLETE,
		E_MAIN_SIMULATIONGAME_RECUITACTOR,
		E_MAIN_StorySummary,
		E_MAIN_StorySummary_Tab,
		E_MAIN_StorySummary_Tab_Entry,
		E_MAIN_ARENA_REWARD_LEVEL,
		E_MAIN_ARENA_REWARD_SHILUN,
		E_MAIN_ActivityIntegrationEntry_ShiLun,
		E_MAIN_MAJORBATTLE_MISSION,
		E_MAIN_MAJORBATTLE_EASTEREGG,
		E_MAIN_STORE_GIFT_EVERYDAY
	}

	private static List<string> _0024fYA = new List<string>
	{
		"Main", "Main.Mail", "Main.Mail.System", "Main.Mail.Friend", "Main.Mail.Guild", "Main.Task", "Main.Guild", "Main.Frined", "Main.Frined.Apply", "Main.Frined.GiveAll",
		"Main.Frined.ReceiveAll", "Main.CharacterPool", "Main.CharacterPool.{0}", "Main.CharacterPool.{0}.StarUpgrade", "Main.CharacterPool.{0}.Detail", "Main.CharacterPool.{0}.Detail.State", "Main.CharacterPool.{0}.Detail.Weapon", "Main.CharacterPool.{0}.Detail.Weapon.Soul", "Main.CharacterPool.{0}.Detail.Weapon.Soul.{1}", "Main.CharacterPool.{0}.Detail.Weapon.Upgrade",
		"Main.CharacterPool.{0}.Detail.Weapon.Upgrade.{1}", "Main.CharacterPool.{0}.Detail.Weapon.Level", "Main.CharacterPool.{0}.Detail.Weapon.Divine", "Main.CharacterPool.{0}.Detail.Weapon.Divine.{1}", "Main.CharacterPool.{0}.Detail.Equip", "Main.CharacterPool.{0}.Detail.Equip.Helmet", "Main.CharacterPool.{0}.Detail.Equip.Armour", "Main.CharacterPool.{0}.Detail.Equip.Belt", "Main.CharacterPool.{0}.Detail.Equip.Jewelry", "Main.CharacterPool.{0}.Detail.Equip.Enchant.Helmet",
		"Main.CharacterPool.{0}.Detail.Equip.Enchant.Armour", "Main.CharacterPool.{0}.Detail.Equip.Enchant.Belt", "Main.CharacterPool.{0}.Detail.Equip.Enchant.Jewelryt", "Main.CharacterPool.{0}.Detail.Equip.Receipt", "Main.CharacterPool.{0}.Detail.Inner", "Main.CharacterPool.Setup", "Main.CharacterYellowPool.{0}", "Main.CharacterYellowPool.{0}.Detail.Inner", "Main.Destiny", "Main.Destiny.{0}",
		"Main.Destiny.FootPrint.{0}", "Main.Destiny.Toastro", "Main.AdvEvent", "Main.Mission", "Main.Mission.Daily", "Main.Mission.Achievement", "Main.Chat", "Main.Chat.Private", "Main.Chat.Private.{0}", "Main.GuildChat",
		"Main.GuildChat.Guild", "Main.Compose", "Main.Compose.SelectRecipe", "Main.Compose.LianHua", "Main.Compose.LianHua.Soul", "Main.Compose.LianHua.Soul.{0}", "Main.Compose.LianHua.Receipt", "Main.Compose.LianHua.Receipt.{0}", "Main.Compose.LianHua.Receipt.New", "Main.Compose.LianHua.Receipt.New.{0}",
		"Main.Compose.LianHua.Sepcial", "Main.Compose.LianHua.Sepcial.{0}", "Main.Compose.LianHua.Weapon", "Main.Compose.LianHua.Weapon.{0}", "Main.Activity", "Main.Activity.Fresh", "Main.Delegate", "Main.Delegate.Mission", "Main.Delegate.Mission.{0}", "Main.CampEnter",
		"Main.Diary", "Main.Diary.Upgrade", "Main.Diary.DiaryBook", "Main.Diary.DiaryBook.Chapter", "Main.Diary.DiaryBook.Chapter.{0}", "Main.Diary.DiaryBook.Story", "Main.Diary.DiaryBook.Story.{0}", "Main.Diary.Record", "Main.Diary.Record.{0}", "Main.Diary.Clique",
		"Main.Diary.Clique.{0}", "Main.OperateActivity", "Main.BackFlowActivity", "Main.LongTimeBackFlowActivity", "Main.LongTimeBackFlowActivity.{0}", "Main.LongTimeBackFlowActivity.{0}.{1}", "Main.Mission.Challenge", "Main.SelectCard", "Main.SelectCard.Unlock.{0}", "Main.GuildNew",
		"Main.GuildNew.Mission", "Main.GuildNew.Expedit", "Main.GuildNewDynamic", "Main.GuildNew.Apply", "Main.GuildNew.Store", "Main.GuildNew.Invite", "Main.GuildNew.GuildBattle", "Main.Arena", "Main.Arena.Reward", "Main.Arena.Defend",
		"Main.Arena.Defend.{0}", "Main.Arena.Report", "Main.Arena.Achievement", "Main.PeakArena", "Main.PeakArena.PVPPlus", "Main.PeakArena.SeasonData", "Main.PeakArena.SeasonData.Hero", "Main.PeakArena.SeasonData.Hero.{0}", "Main.Store", "Main.Store.Recharge",
		"Main.Store.Gift", "Main.Store.GoldStore", "Main.Store.Skin", "Main.Store.Skin.{0}", "Main.Store.Skin.{0}.{1}", "Main.Store.Gift.Sp", "Main.Store.Gift.Normal", "Main.Store.Gift.Pri", "Main.Store.Gift.Back", "Main.Store.Gift.Level",
		"Main.Store.Gift.NewPlayerLimitGift", "Main.Store.Gift.NewPlayerLimitGift.{0}.{1}", "Main.Store.GoldStore.Crystal", "Main.Store.GoldStore.FriendShip", "Main.Store.GoldStore.Hornor", "Main.Store.GoldStore.Prestige", "Main.Store.GoldStore.Union", "Main.Store.GoldStore.Equip", "Main.Store.GoldStore.Memory", "Main.Store.GoldStore.Gate",
		"Main.Store.GoldStore.OldWorldClassic", "Main.StrangeMaze", "Main.StrangeMaze.Store", "Main.StrangeMaze.Mission", "Main.StrangeMaze.Mission.Daily", "Main.StrangeMaze.Mission.Challenge", "Main.Bag", "Main.Bag.Item", "Main.Bag.Item.SoulParticle", "Main.Bag.Item.ItemCompose",
		"Main.Chasm", "Main.Chasm.SubItem", "Main.XianJian", "Main.XianJian.Boss", "Main.XianJian.SmallGame", "Main.XianJian.SmallGame.Challenge", "Main.XianJian.SmallGame.CanPlay", "Main.BattlePass", "Main.BattlePass.GetReward", "Main.BattlePass.Mission",
		"Main.BattlePass.Mission.{0}", "Main.OldRegion", "Main.ClimbTowerMain", "Main.ClimbTowerMain.BossChallenge", "Main.ClimbTowerMain.Store", "Main.ClimbTowerMain.Achievement", "Main.SpringFestival", "Main.SpringFestival.Word", "Main.SpringFestival.Mission", "Main.SpringFestival.TianLuNaCai",
		"Main.SpringFestival.TianLuNaCai.CanPlay", "Main.SpringFestival.TianLuNaCai.Achievement", "Main.SpringFestival.LionDance", "Main.SpringFestival.LionDance.Achievement", "Main.SpringFestival.CrossWord", "Main.SpringFestival.CrossWord.Map", "Main.SpringFestival.CrossWord.Level", "Main.SpringFestival.CrossWord.Reward", "Main.SpringFestival.Level", "Main.SpringFestival.ShiTang",
		"Main.BattleReportWall", "Main.Home", "Main.Home.FlowerPool", "Main.Home.FlowerPool.{0}", "Main.Home.LevelUp", "Main.Home.LevelUp.{0}", "Main.Home.Travel", "Main.Home.Reputation", "Main.Home.Reputation.{0}", "Main.Home.Reputation.Mission",
		"Main.Home.Cooking", "Main.Home.Cooking.Dish.CanAutoCook", "Main.Home.Cooking.Dish.Unlock.{0}", "Main.Home.Planting", "Main.Home.Planting.SlotAvailable", "Main.Home.Planting.Harvest", "Main.BaoQingTian", "Main.MidAutumn", "Main.MidAutumn.ExchangeStore", "Main.MidAutumn.GiftPacks",
		"Main.MidAutumn.WebActivity", "Main.MidAutumn.GameDice", "Main.MidAutumn.GameCopy", "Main.NewBossChallenge", "Main.NewBossChallenge.Reward", "Main.NewBossChallenge.Daily", "Main.JiangHu", "Main.JiangHu.Sbect", "Main.JiangHu.FlopGame", "Main.JiangHu.FaBao",
		"Main.JiangHu.Sweep", "Main.JiangHu.Collect", "Main.TiandiJourney", "Main.TiandiJourney.Trophy", "Main.GreenSnake", "Main.GreenSnake.{0}", "Main.YiJianLu", "Main.YiJianLu.Entry", "Main.YiJianLu.Book", "Main.TianDiZhanJi",
		"Main.TianDiZhanJi.Story", "Main.TianDiZhanJi.Challenge", "Main.TianDiZhanJi.ExchangeStore", "Main.TianDiZhanJi.Challenge.ExchangeStore", "Main.FlopGame", "Main.FlopGame.WeeklyReward", "Main.FlopGame.Collection", "Main.FlopGame.TalentTree", "Main.FlopGame.TreasureHandbook", "Main.FlopGame.Mission",
		"Main.DunHuang", "Main.DunHuang.Mission", "Main.DunHuang.Card", "Main.DunHuang.PaintMural", "Main.DunHuang.PaintMural.{0}", "Main.Fish", "Main.Fish.Ach", "Main.Fish.Level", "Main.Fish.Level.{0}", "Main.FaBao",
		"Main.FaBao.{0}", "Main.FaBao.{0}.UnLock", "Main.FaBao.{0}.Soul", "Main.FaBao.{0}.Soul.{1}", "Main.FaBao.{0}.LevelUp", "Main.FaBao.{0}.JuHua", "Main.FaBao.{0}.FuMo", "Main.YunShan", "Main.YunShan.OpenDay", "Main.YunShan.{0}",
		"Main.YunShan.LianYao", "Main.YunShan.LianYao.Book", "Main.YunShan.LianYao.Book.Daily", "Main.YunShan.LianYao.Book.Mission", "Main.GaoHuangJun", "Main.GaoHuangJunStore.ExchangeStore", "Main.GaoHuangJun.UnrealSea", "Main.GaoHuangJun.MiniGame", "Main.GaoHuangJun.MiniGame.Challenge", "Main.SBSect",
		"Main.SBSect.MemberList", "Main.SBSect.Mechanism", "Main.SBSect.Mechanism.Organ", "Main.SBSect.Mechanism.Organ.{0}", "Main.SBSect.Mechanism.OrganSurgery", "Main.SBSect.Mechanism.OrganSurgery.{0}", "Main.SBSect.Hall", "Main.SBSect.Hall.Hall", "Main.SBSect.Hall.Hall.{0}", "Main.SBSect.Hall.Plaque",
		"Main.SBSect.Hall.Plaque.{0}", "Main.SBSect.Reputation", "Main.SBSect.Reputation.Level", "Main.SBSect.Reputation.Mission", "Main.SBSectReport", "Main.SBSect.Defense", "Main.SBSect.Defense.{0}", "Main.HuanShou", "Main.HuanShou.HangUp", "Main.HuanShou.Save",
		"Main.HuanShou.StarCry", "Main.HuanShou.CiTiao", "Main.SouShen", "Main.SouShen.MentorVolume", "Main.SouShen.MentorVolume.{0}", "Main.SouShen.GuildHall", "Main.SouShen.GuildHall.Achievement", "Main.SouShen.GuildHall.Achievement.{0}", "Main.SouShen.GuildHall.Refine", "Main.ShouShenPvp",
		"Main.ShouShenPvp.WeekReward", "Main.SouShen.GuildHall.TravelMission", "Main.Appoint", "Main.ShenQueGift", "Main.ShenQueGift.LevelMission", "Main.ShenQueGift.NewPlayerGift", "Main.ShenQueGift.NewPlayerGift.{0}.{1}", "Main.XiYou", "Main.XiYou.Story", "Main.XiYou.Mission",
		"Main.RiftReview", "Main.RiftReview.Mission", "Main.RiftReview.Level", "Main.ULR", "Main.ULR.Card", "Main.ULR.Card.{0}", "Main.ULRActivity", "Main.NankeDream", "Main.NankeDream.Mission", "Main.NankeDream.Level",
		"Main.ActivityIntegrationEntry", "Main.ActivityIntegrationEntry.{0}", "Main.WangZhi", "Main.WangZhi.Reward.{0}.{1}", "Main.HotSpringGame", "Main.HotSpringGame.FeelingReward", "Main.HotSpringGame.Achievement", "Main.GDTribulation.{0}", "Main.GDTribulation.{0}.FaBao", "Main.GDTribulation.{0}.SpHero",
		"Main.GDTribulation.{0}.BossChallenge", "Main.GDTribulation.{0}.BossChallenge.ScoreReward", "Main.GDTribulation.{0}.JiYiChallenge.ScoreReward", "Main.RelicBattle", "Main.RelicBattle.Mission", "Main.RelicBattle.Level", "Main.RelicBattle.Level.{0}", "Main.CTriditionalStyle", "Main.CTriditionalStyle.Mission", "Main.TianDiJi.ShenMoBook",
		"Main.TianDiJi.ShenMoBook.{0}", "Main.BotGame.MissionReward", "Main.BotGame.MissionReward.{0}", "Main.BotGame.PrizeReward", "Main.BotGame.PrizeReward.BattleDamage", "Main.JiuRuPro", "Main.JiuRuPro.Mission", "Main.CelebrifyStory", "Main.CelebrifyStory.Mission", "Main.BotGameAssist",
		"Main.OldWorldClassic", "Main.SimulationGame", "Main.SimulationGame.NewTuneTitle", "Main.SimulationGame.HallUpgrade", "Main.SimulationGame.NewComment", "Main.SimulationGame.TaskComplete", "Main.SimulationGame.RecuitActor", "Main.StorySummary", "Main.StorySummary.Tab.{0}", "Main.StorySummary.Tab.{0}.{1}",
		"Main.Arena.Reward.Level", "Main.Arena.Reward.ShiLun", "Main.ActivityIntegrationEntry.ShiLun", "Main.MajorBattle.Mission", "Main.MajorBattle.EasterEgg", "Main.Store.Gift.EveryDay"
	};

	private RedPointNode _0024FYA;

	private Dictionary<string, RedPointNode> _0024gYA;

	private Dictionary<int, RedPointCacheName> _0024GYA;

	[CompilerGenerated]
	private bool _0024hYA;

	public bool Inited
	{
		[CompilerGenerated]
		get
		{
			return _0024hYA;
		}
		[CompilerGenerated]
		set
		{
			_0024hYA = value;
		}
	}

	protected override void Init()
	{
		if (Inited)
		{
			return;
		}
		_0024FYA = new RedPointNode(_0024fYA.get_Item(0));
		_0024gYA = new Dictionary<string, RedPointNode>();
		_0024GYA = new Dictionary<int, RedPointCacheName>();
		foreach (string item in _0024fYA)
		{
			RedPointNode redPointNode = _0024FYA;
			string[] array = item.Split('.');
			if (array[0] != _0024FYA.Name)
			{
				Debug.LogError("[RedPoint] Tree Root Node Error: " + item);
				continue;
			}
			if (array.Length > 1)
			{
				for (int i = 1; i < array.Length && !_0024Aqb(array[i]); i++)
				{
					RedPointNode redPointNode2 = redPointNode._0024QPb(array[i]);
					redPointNode = ((redPointNode2 != null) ? redPointNode2 : redPointNode._0024rPb(new RedPointNode(array[i])));
				}
			}
			if (redPointNode != null && !_0024bqb(item))
			{
				_0024gYA.Add(item, redPointNode);
			}
		}
		base.Init();
		Inited = true;
	}

	public void _0024UPb(string p1, RedPointNode.OnPointNumChangeCB p2)
	{
		RedPointNode value = null;
		if (_0024gYA.TryGetValue(p1, out value))
		{
			value.ChangeFunc -= p2;
			value.ChangeFunc += p2;
		}
	}

	public void _0024vPb(string p1, RedPointNode.OnPointNumChangeCB p2)
	{
		RedPointNode value = null;
		if (_0024gYA.TryGetValue(p1, out value))
		{
			value.ChangeFunc -= p2;
		}
	}

	public void _0024VPb(E_UIList p1, RedPointNode.OnPointNumChangeCB p2)
	{
		RedPointNode value = null;
		if (_0024gYA.TryGetValue(_0024zPb(p1), out value))
		{
			value.ChangeFunc -= p2;
		}
	}

	public void _0024wPb(E_UIList p1, RedPointNode.OnPointNumChangeCB p2)
	{
		_0024UPb(_0024zPb(p1), p2);
	}

	public void _0024WPb(string p1, int p2, int p3 = int.MaxValue)
	{
		RedPointNode value = null;
		if (_0024gYA.TryGetValue(p1, out value))
		{
			value._0024sPb(p2, --p3);
		}
		else
		{
			_0024Cqb(p1)?._0024sPb(p2, --p3);
		}
	}

	public int _0024xPb(string p1)
	{
		RedPointNode value = null;
		if (_0024gYA.TryGetValue(p1, out value))
		{
			return value.PointNum;
		}
		if (!string.IsNullOrEmpty(p1))
		{
			value = _0024Cqb(p1);
			if (value != null)
			{
				return value.PointNum;
			}
			Debug.LogError("Can't find :" + p1);
		}
		return 0;
	}

	public int _0024XPb(E_UIList p1)
	{
		string text = _0024zPb(p1);
		RedPointNode value = null;
		if (_0024gYA.TryGetValue(text, out value))
		{
			return value.PointNum;
		}
		value = _0024Cqb(text);
		if (value != null)
		{
			return value.PointNum;
		}
		Debug.LogError("Can't find :" + text);
		return 0;
	}

	public void _0024yPb(E_UIList p1, int p2)
	{
		_0024WPb(_0024zPb(p1), p2);
	}

	[Obsolete("use GetUIName(E_UIList eUI, int param) first then SetRedPointNum(string redPointName, int num")]
	public void _0024YPb(E_UIList p1, int p2, params object[] p3)
	{
		string p4 = string.Format(_0024zPb(p1), p3);
		_0024WPb(p4, p2);
	}

	public string _0024zPb(E_UIList p1)
	{
		return _0024fYA.get_Item((int)p1);
	}

	public string _0024ZPb(E_UIList p1, int p2)
	{
		RedPointCacheName value = null;
		if (_0024GYA.TryGetValue((int)p1, out value))
		{
			return value._0024TPb(p2);
		}
		RedPointCacheName redPointCacheName = new RedPointCacheName(p1);
		_0024GYA.set_Item((int)p1, redPointCacheName);
		return redPointCacheName._0024TPb(p2);
	}

	public string _0024aqb(E_UIList p1, int p2, int p3)
	{
		RedPointCacheName value = null;
		if (_0024GYA.TryGetValue((int)p1, out value))
		{
			return value._0024uPb(p2, p3);
		}
		RedPointCacheName redPointCacheName = new RedPointCacheName(p1);
		_0024GYA.set_Item((int)p1, redPointCacheName);
		return redPointCacheName._0024uPb(p2, p3);
	}

	private bool _0024Aqb(string p1)
	{
		if (p1.StartsWith("{") && p1.EndsWith("}"))
		{
			return true;
		}
		return false;
	}

	public bool _0024bqb(string p1)
	{
		if (p1.Contains("{0}"))
		{
			return true;
		}
		return false;
	}

	public bool _0024Bqb(E_UIList p1)
	{
		return _0024bqb(_0024zPb(p1));
	}

	public void _0024cqb(string p1)
	{
		RedPointNode value = null;
		_0024gYA.TryGetValue(p1, out value);
		Debug.LogError(value.Name + " point num is " + value.PointNum);
		foreach (TreeNode<RedPointNode> child in value.Tree.Children)
		{
			_0024cqb(child.Data.Name);
		}
	}

	public RedPointNode _0024Cqb(string p1)
	{
		if (_0024gYA.ContainsKey(p1))
		{
			return _0024gYA.get_Item(p1);
		}
		RedPointNode redPointNode = _0024FYA;
		string[] array = p1.Split('.');
		if (array[0] != _0024FYA.Name)
		{
			Debug.LogError("[RedPoint] Tree Root Node Error: " + p1);
			return null;
		}
		if (_0024bqb(p1))
		{
			Debug.LogError("[RedPoint] Tree Root Node can't has dynamic node, you should handle dynamic node first.: " + p1);
			return null;
		}
		if (array.Length > 1)
		{
			for (int i = 1; i < array.Length; i++)
			{
				RedPointNode redPointNode2 = redPointNode._0024QPb(array[i]);
				redPointNode = ((redPointNode2 != null) ? redPointNode2 : redPointNode._0024rPb(new RedPointNode(array[i])));
			}
		}
		if (redPointNode != null)
		{
			_0024gYA.Add(p1, redPointNode);
		}
		return redPointNode;
	}

	public void _0024dqb(E_UIList p1)
	{
		string p2 = _0024zPb(p1);
		_0024Dqb(p2);
	}

	public void _0024Dqb(string p1)
	{
		if (_0024gYA.TryGetValue(p1, out var value))
		{
			value._0024SPb();
		}
	}
}
