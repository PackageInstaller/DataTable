using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum StoreId
{
	[OriginalName("StoreId_None")]
	StoreId_None = 0,
	[OriginalName("StoreId_BlackMarket")]
	StoreId_BlackMarket = 1,
	[OriginalName("StoreId_Crystal")]
	StoreId_Crystal = 2,
	[OriginalName("StoreId_Honor")]
	StoreId_Honor = 3,
	[OriginalName("StoreId_Friendship")]
	StoreId_Friendship = 4,
	[OriginalName("StoreId_SkinHero")]
	StoreId_SkinHero = 5,
	[OriginalName("StoreId_SkinSoldier")]
	StoreId_SkinSoldier = 6,
	[OriginalName("StoreId_Gift")]
	StoreId_Gift = 7,
	[OriginalName("StoreId_Privilege")]
	StoreId_Privilege = 8,
	[OriginalName("StoreId_Medal")]
	StoreId_Medal = 9,
	[OriginalName("StoreId_Union")]
	StoreId_Union = 10,
	[OriginalName("StoreId_Recharge")]
	StoreId_Recharge = 11,
	[OriginalName("StoreId_Memory")]
	StoreId_Memory = 12,
	[OriginalName("StoreId_Equipment")]
	StoreId_Equipment = 13,
	[OriginalName("StoreId_GuildPerson")]
	StoreId_GuildPerson = 14,
	[OriginalName("StoreId_UnchartedEquip")]
	StoreId_UnchartedEquip = 15,
	[OriginalName("StoreId_UnchartedSkin")]
	StoreId_UnchartedSkin = 16,
	[OriginalName("StoreId_RefluxBoon")]
	StoreId_RefluxBoon = 17,
	[OriginalName("StoreId_SealBattleField")]
	StoreId_SealBattleField = 18,
	[OriginalName("StoreId_SnowPrestigeShop")]
	StoreId_SnowPrestigeShop = 19,
	[OriginalName("StoreId_PlainPrestigeShop")]
	StoreId_PlainPrestigeShop = 20,
	[OriginalName("StoreId_BorderPrestigeShop")]
	StoreId_BorderPrestigeShop = 21,
	[OriginalName("StoreId_PrestigeShop")]
	StoreId_PrestigeShop = 22,
	[OriginalName("StoreId_SpGift")]
	StoreId_SpGift = 23,
	[OriginalName("StoreId_StrangeMaze")]
	StoreId_StrangeMaze = 24,
	[OriginalName("StoreId_StarColor")]
	StoreId_StarColor = 25,
	[OriginalName("StoreId_BackGift")]
	StoreId_BackGift = 26,
	[OriginalName("StoreId_Maze")]
	StoreId_Maze = 27,
	[OriginalName("StoreId_GiftFree")]
	StoreId_GiftFree = 28,
	[OriginalName("StoreId_FuTuTa")]
	StoreId_FuTuTa = 29,
	[OriginalName("StoreId_OldRegionDiTing")]
	StoreId_OldRegionDiTing = 30,
	[OriginalName("StoreId_Mishi")]
	StoreId_Mishi = 31,
	[OriginalName("StoreId_Xianjian")]
	StoreId_Xianjian = 32,
	[OriginalName("StoreId_BattlePass")]
	StoreId_BattlePass = 33,
	[OriginalName("StoreId_DiceTable")]
	StoreId_DiceTable = 34,
	[OriginalName("StoreId_XuanyuanSword")]
	StoreId_XuanyuanSword = 35,
	[OriginalName("StoreId_SoulStone")]
	StoreId_SoulStone = 36,
	[OriginalName("StoreId_SantuStore")]
	StoreId_SantuStore = 37,
	[OriginalName("StoreId_FeiNiao")]
	StoreId_FeiNiao = 38,
	[OriginalName("StoreId_RechargeActivity")]
	StoreId_RechargeActivity = 39,
	[OriginalName("StoreId_Glacier")]
	StoreId_Glacier = 40,
	[OriginalName("StoreId_QianNv")]
	StoreId_QianNv = 42,
	[OriginalName("StoreId_Fund")]
	StoreId_Fund = 43,
	[OriginalName("StoreId_HuanHai")]
	StoreId_HuanHai = 44,
	[OriginalName("StoreId_ShiLun")]
	StoreId_ShiLun = 45,
	[OriginalName("StoreId_HomeStore")]
	StoreId_HomeStore = 47,
	[OriginalName("StoreId_HomeJournalStore")]
	StoreId_HomeJournalStore = 48,
	[OriginalName("StoreId_UniversalMaterialStore")]
	StoreId_UniversalMaterialStore = 9901,
	[OriginalName("StoreId_QuJiQiYou")]
	StoreId_QuJiQiYou = 50,
	[OriginalName("StoreId_BaoQingTian")]
	StoreId_BaoQingTian = 51,
	[OriginalName("StoreId_YinQingYuanQue")]
	StoreId_YinQingYuanQue = 52,
	[OriginalName("StoreId_HuanHaiChangZhu")]
	StoreId_HuanHaiChangZhu = 55,
	[OriginalName("StoreId_HomeExchangeStore")]
	StoreId_HomeExchangeStore = 56,
	[OriginalName("StoreId_XiaozuGuohe")]
	StoreId_XiaozuGuohe = 57,
	[OriginalName("StoreId_MishiRemix")]
	StoreId_MishiRemix = 58,
	[OriginalName("StoreId_GreenSnake")]
	StoreId_GreenSnake = 59,
	[OriginalName("StoreId_BossChallengeOne")]
	StoreId_BossChallengeOne = 61,
	[OriginalName("StoreId_QianNvRemix")]
	StoreId_QianNvRemix = 62,
	[OriginalName("StoreId_TianDiZhanJi")]
	StoreId_TianDiZhanJi = 63,
	[OriginalName("StoreId_YouHunJueLun")]
	StoreId_YouHunJueLun = 64,
	[OriginalName("StoreId_LevelGift")]
	StoreId_LevelGift = 65,
	[OriginalName("StoreId_MonsterAndGod")]
	StoreId_MonsterAndGod = 66,
	[OriginalName("StoreId_GateShop")]
	StoreId_GateShop = 69,
	[OriginalName("StoreId_BossChallengeTwo")]
	StoreId_BossChallengeTwo = 72,
	[OriginalName("StoreId_GreenSnakeRemix")]
	StoreId_GreenSnakeRemix = 73,
	[OriginalName("StoreId_LevelGiftFree")]
	StoreId_LevelGiftFree = 100,
	[OriginalName("StoreId_DunHuang")]
	StoreId_DunHuang = 101,
	[OriginalName("StoreId_YanGuangXingZhe")]
	StoreId_YanGuangXingZhe = 102,
	[OriginalName("StoreId_BackFlowExchange")]
	StoreId_BackFlowExchange = 103,
	[OriginalName("StoreId_YunShan")]
	StoreId_YunShan = 105,
	[OriginalName("StoreId_TianDiZhanJiRemix")]
	StoreId_TianDiZhanJiRemix = 107,
	[OriginalName("StoreId_BossChallengeThree")]
	StoreId_BossChallengeThree = 108,
	[OriginalName("StoreId_FuYunZhaoLu")]
	StoreId_FuYunZhaoLu = 109,
	[OriginalName("StoreId_QianNvChangZhu")]
	StoreId_QianNvChangZhu = 110,
	[OriginalName("StoreId_XunTianJi")]
	StoreId_XunTianJi = 111,
	[OriginalName("StoreId_SouShen")]
	StoreId_SouShen = 114,
	[OriginalName("StoreId_QuHaiJinGe")]
	StoreId_QuHaiJinGe = 116,
	[OriginalName("StoreId_XiYouStory")]
	StoreId_XiYouStory = 117,
	[OriginalName("StoreId_NewPlayerLimitGiftFree")]
	StoreId_NewPlayerLimitGiftFree = 118,
	[OriginalName("StoreId_NewPlayerLimitGift")]
	StoreId_NewPlayerLimitGift = 119,
	[OriginalName("StoreId_ResonanceShop")]
	StoreId_ResonanceShop = 120,
	[OriginalName("StoreId_ShuYingHengXie")]
	StoreId_ShuYingHengXie = 121,
	[OriginalName("StoreId_XunTianJi2")]
	StoreId_XunTianJi2 = 123,
	[OriginalName("StoreId_FengShenStory")]
	StoreId_FengShenStory = 124,
	[OriginalName("StoreId_YeHuoChunFeng")]
	StoreId_YeHuoChunFeng = 126,
	[OriginalName("StoreId_YuYinZhuoQuan")]
	StoreId_YuYinZhuoQuan = 128,
	[OriginalName("StoreId_BaoQingTianChangZhu")]
	StoreId_BaoQingTianChangZhu = 130,
	[OriginalName("StoreId_MoShangXiaoMeng")]
	StoreId_MoShangXiaoMeng = 131,
	[OriginalName("StoreId_YanGuangXingZhe2")]
	StoreId_YanGuangXingZhe2 = 132,
	[OriginalName("StoreId_ZhaoYun")]
	StoreId_ZhaoYun = 136,
	[OriginalName("StoreId_XuZhouRuMeng")]
	StoreId_XuZhouRuMeng = 137,
	[OriginalName("StoreId_DustOfTime")]
	StoreId_DustOfTime = 140,
	[OriginalName("StoreId_KaiMenJianShan")]
	StoreId_KaiMenJianShan = 142,
	[OriginalName("StoreId_BotGame")]
	StoreId_BotGame = 143,
	[OriginalName("StoreId_GreenSnakeChangZhu")]
	StoreId_GreenSnakeChangZhu = 144,
	[OriginalName("StoreId_Yijianluxinzhang")]
	StoreId_Yijianluxinzhang = 145,
	[OriginalName("StoreId_FuYunZhaoLu2")]
	StoreId_FuYunZhaoLu2 = 147,
	[OriginalName("StoreId_LiBai")]
	StoreId_LiBai = 149,
	[OriginalName("StoreId_DianCangYangHuan")]
	StoreId_DianCangYangHuan = 150,
	[OriginalName("StoreId_ZhaoYun2")]
	StoreId_ZhaoYun2 = 151,
	[OriginalName("StoreId_DunHuangChangZhu")]
	StoreId_DunHuangChangZhu = 155,
	[OriginalName("StoreId_UnrealSeaAnniversary")]
	StoreId_UnrealSeaAnniversary = 156,
	[OriginalName("StoreId_DianCangZiFeng")]
	StoreId_DianCangZiFeng = 157,
	[OriginalName("StoreId_OldWorldClassic")]
	StoreId_OldWorldClassic = 158,
	[OriginalName("StoreId_MonsterAndGod2")]
	StoreId_MonsterAndGod2 = 160,
	[OriginalName("StoreId_XiYouChangZhu")]
	StoreId_XiYouChangZhu = 162,
	[OriginalName("StoreId_UnrealSeaSanGuo")]
	StoreId_UnrealSeaSanGuo = 163,
	[OriginalName("StoreId_ChineseStyle")]
	StoreId_ChineseStyle = 164,
	[OriginalName("StoreId_DianCangYuShaoRong")]
	StoreId_DianCangYuShaoRong = 165,
	[OriginalName("StoreId_LiBai2")]
	StoreId_LiBai2 = 168,
	[OriginalName("StoreId_QuHaiJinGe2")]
	StoreId_QuHaiJinGe2 = 170,
	[OriginalName("StoreId_FengShenStory2")]
	StoreId_FengShenStory2 = 171,
	[OriginalName("StoreId_TaiWuStory")]
	StoreId_TaiWuStory = 174,
	[OriginalName("StoreId_KongShanLaiKe")]
	StoreId_KongShanLaiKe = 175,
	[OriginalName("StoreId_YuWuMingShu")]
	StoreId_YuWuMingShu = 177,
	[OriginalName("StoreId_CaoCao")]
	StoreId_CaoCao = 180,
	[OriginalName("StoreId_ZhaoYun3")]
	StoreId_ZhaoYun3 = 181,
	[OriginalName("StoreId_EveryStore")]
	StoreId_EveryStore = 182
}
