using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BufCategory
{
	[OriginalName("BufCategory_None")]
	BufCategory_None = 0,
	[OriginalName("BufCategory_Enhance")]
	BufCategory_Enhance = 1,
	[OriginalName("BufCategory_Weak")]
	BufCategory_Weak = 2,
	[OriginalName("BufCategory_Strengthen")]
	BufCategory_Strengthen = 3,
	[OriginalName("BufCategory_ShenRui")]
	BufCategory_ShenRui = 4,
	[OriginalName("BufCategory_StrengthenDisable")]
	BufCategory_StrengthenDisable = 5,
	[OriginalName("BufCategory_EnhanceImmune")]
	BufCategory_EnhanceImmune = 6,
	[OriginalName("BufCategory_AttackDown")]
	BufCategory_AttackDown = 7,
	[OriginalName("BufCategory_SpiritDown")]
	BufCategory_SpiritDown = 8,
	[OriginalName("BufCategory_PhysicDefendDown")]
	BufCategory_PhysicDefendDown = 9,
	[OriginalName("BufCategory_MagicDefendDown")]
	BufCategory_MagicDefendDown = 10,
	[OriginalName("BufCategory_CriticalRateDown")]
	BufCategory_CriticalRateDown = 11,
	[OriginalName("BufCategory_CannotControl")]
	BufCategory_CannotControl = 12,
	[OriginalName("BufCategory_Stun")]
	BufCategory_Stun = 13,
	[OriginalName("BufCategory_Sleep")]
	BufCategory_Sleep = 14,
	[OriginalName("BufCategory_MovingDown")]
	BufCategory_MovingDown = 15,
	[OriginalName("BufCategory_FightBackDisable")]
	BufCategory_FightBackDisable = 16,
	[OriginalName("BufCategory_HealDisable")]
	BufCategory_HealDisable = 17,
	[OriginalName("BufCategory_HelToDam")]
	BufCategory_HelToDam = 18,
	[OriginalName("BufCategory_SilentSkill")]
	BufCategory_SilentSkill = 19,
	[OriginalName("BufCategory_SilentPassiveSkill")]
	BufCategory_SilentPassiveSkill = 20,
	[OriginalName("BufCategory_MoveDisable")]
	BufCategory_MoveDisable = 21,
	[OriginalName("BufCategory_QingKungDisable")]
	BufCategory_QingKungDisable = 22,
	[OriginalName("BufCategory_poisoning")]
	BufCategory_poisoning = 23,
	[OriginalName("BufCategory_Slow")]
	BufCategory_Slow = 24,
	[OriginalName("BufCategory_BitingCold")]
	BufCategory_BitingCold = 25,
	[OriginalName("BufCategory_ProtectDisable")]
	BufCategory_ProtectDisable = 26,
	[OriginalName("BufCategory_Fire")]
	BufCategory_Fire = 27,
	[OriginalName("BufCategory_Electricity")]
	BufCategory_Electricity = 28,
	[OriginalName("BufCategory_Ice")]
	BufCategory_Ice = 29,
	[OriginalName("BufCategory_CannotDodge")]
	BufCategory_CannotDodge = 30,
	[OriginalName("BufCategory_PlaqueImmune")]
	BufCategory_PlaqueImmune = 31,
	[OriginalName("BufCategory_Dodge")]
	BufCategory_Dodge = 32,
	[OriginalName("BufCategory_JinBi")]
	BufCategory_JinBi = 33,
	[OriginalName("BufCategory_FengJing")]
	BufCategory_FengJing = 34,
	[OriginalName("BufCategory_DisperseByIce")]
	BufCategory_DisperseByIce = 40,
	[OriginalName("BufCategory_DisperseByElectricity")]
	BufCategory_DisperseByElectricity = 41,
	[OriginalName("BufCategory_DisperseByFire")]
	BufCategory_DisperseByFire = 42,
	[OriginalName("BufCategory_Fast")]
	BufCategory_Fast = 48,
	[OriginalName("BufCategory_Sharp")]
	BufCategory_Sharp = 49,
	[OriginalName("BufCategory_NoKill")]
	BufCategory_NoKill = 52,
	[OriginalName("BufCategory_NoDamage")]
	BufCategory_NoDamage = 53,
	[OriginalName("BufCategory_Blinding")]
	BufCategory_Blinding = 54,
	[OriginalName("BufCategory_CannotDodgeAOE")]
	BufCategory_CannotDodgeAOE = 55,
	[OriginalName("BufCategory_Bloody")]
	BufCategory_Bloody = 64,
	[OriginalName("BufCategory_DuskGrid")]
	BufCategory_DuskGrid = 65,
	[OriginalName("BufCategory_EnhanceCanUp")]
	BufCategory_EnhanceCanUp = 66,
	[OriginalName("BufCategory_DamageSubDown")]
	BufCategory_DamageSubDown = 68,
	[OriginalName("BufCategory_DamageAddDown")]
	BufCategory_DamageAddDown = 69,
	[OriginalName("BufCategory_NoAttack")]
	BufCategory_NoAttack = 71,
	[OriginalName("BufCategory_NoShow")]
	BufCategory_NoShow = 72,
	[OriginalName("BufCategory_NiQue")]
	BufCategory_NiQue = 74,
	[OriginalName("BufCategory_JinLiao")]
	BufCategory_JinLiao = 75,
	[OriginalName("BufCategory_DianDaoWeiZhi")]
	BufCategory_DianDaoWeiZhi = 76,
	[OriginalName("BufCategory_AllChaoFeng")]
	BufCategory_AllChaoFeng = 79,
	[OriginalName("BufCategory_SpecialCount1")]
	BufCategory_SpecialCount1 = 81,
	[OriginalName("BufCategory_SpecialCount2")]
	BufCategory_SpecialCount2 = 82,
	[OriginalName("BufCategory_TempCount1")]
	BufCategory_TempCount1 = 83,
	[OriginalName("BufCategory_TempCount2")]
	BufCategory_TempCount2 = 84,
	[OriginalName("BufCategory_TempFlag")]
	BufCategory_TempFlag = 85,
	[OriginalName("BufCategory_TempFlag2")]
	BufCategory_TempFlag2 = 86,
	[OriginalName("BufCategory_SpecialMark")]
	BufCategory_SpecialMark = 87,
	[OriginalName("BufCategory_NonBoss")]
	BufCategory_NonBoss = 88,
	[OriginalName("BufCategory_Assassination")]
	BufCategory_Assassination = 89,
	[OriginalName("BufCategory_Plaque")]
	BufCategory_Plaque = 90,
	[OriginalName("BufCategory_SpiritLine")]
	BufCategory_SpiritLine = 91,
	[OriginalName("BufCategory_FireGrid")]
	BufCategory_FireGrid = 92,
	[OriginalName("BufCategory_IceGrid")]
	BufCategory_IceGrid = 93,
	[OriginalName("BufCategory_ElectricityGrid")]
	BufCategory_ElectricityGrid = 94,
	[OriginalName("BufCategory_LightGrid")]
	BufCategory_LightGrid = 95,
	[OriginalName("BufCategory_ShadowGrid")]
	BufCategory_ShadowGrid = 96,
	[OriginalName("BufCategory_Item")]
	BufCategory_Item = 97,
	[OriginalName("BufCategory_SpiderVenom")]
	BufCategory_SpiderVenom = 98,
	[OriginalName("BufCategory_Invincible")]
	BufCategory_Invincible = 99,
	[OriginalName("BufCategory_SpecialFlag")]
	BufCategory_SpecialFlag = 100,
	[OriginalName("BufCategory_Fly")]
	BufCategory_Fly = 101,
	[OriginalName("BufCategory_AIAttackFly")]
	BufCategory_AIAttackFly = 102,
	[OriginalName("BufCategory_CannotDoubleHit")]
	BufCategory_CannotDoubleHit = 103,
	[OriginalName("BufCategory_CannotChaseHit")]
	BufCategory_CannotChaseHit = 104,
	[OriginalName("BufCategory_Assassination2")]
	BufCategory_Assassination2 = 105,
	[OriginalName("BufCategory_MissDodge")]
	BufCategory_MissDodge = 106,
	[OriginalName("BufCategory_Dodged")]
	BufCategory_Dodged = 107,
	[OriginalName("BufCategory_SPDodge")]
	BufCategory_SPDodge = 108,
	[OriginalName("BufCategory_Pig")]
	BufCategory_Pig = 109,
	[OriginalName("BufCategory_DidDodge")]
	BufCategory_DidDodge = 110,
	[OriginalName("BufCategory_NoRobot")]
	BufCategory_NoRobot = 111,
	[OriginalName("BufCategory_DarkFeather")]
	BufCategory_DarkFeather = 112,
	[OriginalName("BufCategory_Dispersed")]
	BufCategory_Dispersed = 113,
	[OriginalName("BufCategory_XinMo")]
	BufCategory_XinMo = 114,
	[OriginalName("BufCategory_JianQi1")]
	BufCategory_JianQi1 = 115,
	[OriginalName("BufCategory_JianQi3")]
	BufCategory_JianQi3 = 116,
	[OriginalName("BufCategory_MoJia")]
	BufCategory_MoJia = 117,
	[OriginalName("BufCategory_BroHeart")]
	BufCategory_BroHeart = 118,
	[OriginalName("BufCategory_LeiTai")]
	BufCategory_LeiTai = 119,
	[OriginalName("BufCategory_TianMo")]
	BufCategory_TianMo = 120,
	[OriginalName("BufCategory_ZhangQi")]
	BufCategory_ZhangQi = 121,
	[OriginalName("BufCategory_Beast")]
	BufCategory_Beast = 122,
	[OriginalName("BufCategory_YouHuan")]
	BufCategory_YouHuan = 123,
	[OriginalName("BufCategory_BingSha")]
	BufCategory_BingSha = 124,
	[OriginalName("BufCategory_NoSkillUsed")]
	BufCategory_NoSkillUsed = 125,
	[OriginalName("BufCategory_WuGui")]
	BufCategory_WuGui = 126,
	[OriginalName("BufCategory_AdvancedGuard")]
	BufCategory_AdvancedGuard = 127,
	[OriginalName("BufCategory_HuangHe")]
	BufCategory_HuangHe = 128,
	[OriginalName("BufCategory_JinMie")]
	BufCategory_JinMie = 129,
	[OriginalName("BufCategory_ShenQi")]
	BufCategory_ShenQi = 130,
	[OriginalName("BufCategory_XuanMoKeYing")]
	BufCategory_XuanMoKeYing = 131,
	[OriginalName("BufCategory_HealSub")]
	BufCategory_HealSub = 132,
	[OriginalName("BufCategory_Qi")]
	BufCategory_Qi = 133,
	[OriginalName("BufCategory_YinNi")]
	BufCategory_YinNi = 134,
	[OriginalName("BufCategory_YouQian")]
	BufCategory_YouQian = 135,
	[OriginalName("BufCategory_QingShi")]
	BufCategory_QingShi = 136,
	[OriginalName("BufCategory_YuJing")]
	BufCategory_YuJing = 137,
	[OriginalName("BufCategory_FogGrid")]
	BufCategory_FogGrid = 138,
	[OriginalName("BufCategory_XieDu")]
	BufCategory_XieDu = 139,
	[OriginalName("BufCategory_XieDu2")]
	BufCategory_XieDu2 = 140,
	[OriginalName("BufCategory_ChunLan")]
	BufCategory_ChunLan = 141,
	[OriginalName("BufCategory_XianMen")]
	BufCategory_XianMen = 142,
	[OriginalName("BufCategory_YingGuang")]
	BufCategory_YingGuang = 143,
	[OriginalName("BufCategory_FuChou")]
	BufCategory_FuChou = 144,
	[OriginalName("BufCategory_ShiMengMo")]
	BufCategory_ShiMengMo = 145,
	[OriginalName("BufCategory_ShuiYi")]
	BufCategory_ShuiYi = 146,
	[OriginalName("BufCategory_ShuiMian")]
	BufCategory_ShuiMian = 147,
	[OriginalName("BufCategory_YouZai")]
	BufCategory_YouZai = 148,
	[OriginalName("BufCategory_BuKeHangDong")]
	BufCategory_BuKeHangDong = 149,
	[OriginalName("BufCategory_GuangKai")]
	BufCategory_GuangKai = 150,
	[OriginalName("BufCategory_AnKai")]
	BufCategory_AnKai = 151,
	[OriginalName("BufCategory_LeiKai")]
	BufCategory_LeiKai = 152,
	[OriginalName("BufCategory_YanKai")]
	BufCategory_YanKai = 153,
	[OriginalName("BufCategory_FenYan")]
	BufCategory_FenYan = 154,
	[OriginalName("BufCategory_YinQi")]
	BufCategory_YinQi = 155,
	[OriginalName("BufCategory_LingHun")]
	BufCategory_LingHun = 156,
	[OriginalName("BufCategory_YouZaiCount")]
	BufCategory_YouZaiCount = 157,
	[OriginalName("BufCategory_DuoHun")]
	BufCategory_DuoHun = 158,
	[OriginalName("BufCategory_BenTi")]
	BufCategory_BenTi = 159,
	[OriginalName("BufCategory_JianYing")]
	BufCategory_JianYing = 160,
	[OriginalName("BufCategory_ShiDu")]
	BufCategory_ShiDu = 161,
	[OriginalName("BufCategory_ShengZhang")]
	BufCategory_ShengZhang = 162,
	[OriginalName("BufCategory_ShuaiBai")]
	BufCategory_ShuaiBai = 163,
	[OriginalName("BufCategory_Yao")]
	BufCategory_Yao = 164,
	[OriginalName("BufCategory_Fo")]
	BufCategory_Fo = 165,
	[OriginalName("BufCategory_JinZhanDou")]
	BufCategory_JinZhanDou = 166,
	[OriginalName("BufCategory_WeiJinZhanDou")]
	BufCategory_WeiJinZhanDou = 167,
	[OriginalName("BufCategory_FaHaiBOSS")]
	BufCategory_FaHaiBOSS = 168,
	[OriginalName("BufCategory_HanQi")]
	BufCategory_HanQi = 169,
	[OriginalName("BufCategory_SheDu")]
	BufCategory_SheDu = 170,
	[OriginalName("BufCategory_GongHuiShuiJing")]
	BufCategory_GongHuiShuiJing = 171,
	[OriginalName("BufCategory_JinZhiZaiDong")]
	BufCategory_JinZhiZaiDong = 172,
	[OriginalName("BufCategory_QiBuSheDu")]
	BufCategory_QiBuSheDu = 173,
	[OriginalName("BufCategory_PuGongJinHua")]
	BufCategory_PuGongJinHua = 174,
	[OriginalName("BufCategory_WuZhuo")]
	BufCategory_WuZhuo = 175,
	[OriginalName("BufCategory_JianShiBiLi")]
	BufCategory_JianShiBiLi = 176,
	[OriginalName("BufCategory_JiShiHuoYong")]
	BufCategory_JiShiHuoYong = 177,
	[OriginalName("BufCategory_KuangShiBing")]
	BufCategory_KuangShiBing = 178,
	[OriginalName("BufCategory_ZiFengFaBao")]
	BufCategory_ZiFengFaBao = 179,
	[OriginalName("BufCategory_FeiTeng")]
	BufCategory_FeiTeng = 180,
	[OriginalName("BufCategory_NingGu")]
	BufCategory_NingGu = 181,
	[OriginalName("BufCategory_DuskFire")]
	BufCategory_DuskFire = 182,
	[OriginalName("BufCategory_StunFututa")]
	BufCategory_StunFututa = 183,
	[OriginalName("BufCategory_DianRan")]
	BufCategory_DianRan = 184,
	[OriginalName("BufCategory_InVisibleBuff")]
	BufCategory_InVisibleBuff = 185,
	[OriginalName("BufCategory_KuoYu")]
	BufCategory_KuoYu = 186,
	[OriginalName("BufCategory_YouKai")]
	BufCategory_YouKai = 187,
	[OriginalName("BufCategory_JinShi")]
	BufCategory_JinShi = 188,
	[OriginalName("BufCategory_ShiHeng")]
	BufCategory_ShiHeng = 189,
	[OriginalName("BufCategory_IgnoreImmuneDamageSigh")]
	BufCategory_IgnoreImmuneDamageSigh = 190,
	[OriginalName("BufCategory_JianYi")]
	BufCategory_JianYi = 191,
	[OriginalName("BufCategory_ShuaXinBaoHu")]
	BufCategory_ShuaXinBaoHu = 192,
	[OriginalName("BufCategory_mingshi")]
	BufCategory_mingshi = 193,
	[OriginalName("BufCategory_anshi")]
	BufCategory_anshi = 194,
	[OriginalName("BufCategory_YinShi")]
	BufCategory_YinShi = 195,
	[OriginalName("BufCategory_YangShi")]
	BufCategory_YangShi = 196,
	[OriginalName("BufCategory_YinYangZhiYi")]
	BufCategory_YinYangZhiYi = 197,
	[OriginalName("BufCategory_Shengsibu")]
	BufCategory_Shengsibu = 198,
	[OriginalName("BufCategory_Fenli")]
	BufCategory_Fenli = 199,
	[OriginalName("BufCategory_JianQi2")]
	BufCategory_JianQi2 = 200,
	[OriginalName("BufCategory_To201")]
	BufCategory_To201 = 201,
	[OriginalName("BufCategory_To202")]
	BufCategory_To202 = 202,
	[OriginalName("BufCategory_To203")]
	BufCategory_To203 = 203,
	[OriginalName("BufCategory_To204")]
	BufCategory_To204 = 204,
	[OriginalName("BufCategory_SpecialFlag2")]
	BufCategory_SpecialFlag2 = 205,
	[OriginalName("BufCategory_SpecialFlag3")]
	BufCategory_SpecialFlag3 = 206,
	[OriginalName("BufCategory_NoWay1")]
	BufCategory_NoWay1 = 207,
	[OriginalName("BufCategory_NoWay2")]
	BufCategory_NoWay2 = 208,
	[OriginalName("BufCategory_NoWay3")]
	BufCategory_NoWay3 = 209,
	[OriginalName("BufCategory_Jiyixiaosan")]
	BufCategory_Jiyixiaosan = 210,
	[OriginalName("BufCategory_MoSuo1")]
	BufCategory_MoSuo1 = 211,
	[OriginalName("BufCategory_MoSuo2")]
	BufCategory_MoSuo2 = 212,
	[OriginalName("BufCategory_MoSuo3")]
	BufCategory_MoSuo3 = 213,
	[OriginalName("BufCategory_MoSuo4")]
	BufCategory_MoSuo4 = 214,
	[OriginalName("BufCategory_MoSuo5")]
	BufCategory_MoSuo5 = 215,
	[OriginalName("BufCategory_MoSuo6")]
	BufCategory_MoSuo6 = 216,
	[OriginalName("BufCategory_MoSuo7")]
	BufCategory_MoSuo7 = 217,
	[OriginalName("BufCategory_Suotan1")]
	BufCategory_Suotan1 = 221,
	[OriginalName("BufCategory_Suotan2")]
	BufCategory_Suotan2 = 222,
	[OriginalName("BufCategory_Suotan3")]
	BufCategory_Suotan3 = 223,
	[OriginalName("BufCategory_Dawu")]
	BufCategory_Dawu = 224,
	[OriginalName("BufCategory_BingShuang")]
	BufCategory_BingShuang = 225,
	[OriginalName("BufCategory_BingJie")]
	BufCategory_BingJie = 226,
	[OriginalName("BufCategory_SuoChi")]
	BufCategory_SuoChi = 227,
	[OriginalName("BufCategory_BingShuang3")]
	BufCategory_BingShuang3 = 228,
	[OriginalName("BufCategory_LaoYu")]
	BufCategory_LaoYu = 229,
	[OriginalName("BufCategory_Mengdu")]
	BufCategory_Mengdu = 230,
	[OriginalName("BufCategory_Hanfeng")]
	BufCategory_Hanfeng = 231,
	[OriginalName("BufCategory_TanShe")]
	BufCategory_TanShe = 232,
	[OriginalName("BufCategory_Mabi")]
	BufCategory_Mabi = 233,
	[OriginalName("BufCategory_ShaHuo")]
	BufCategory_ShaHuo = 234,
	[OriginalName("BufCategory_NoSensationWeak")]
	BufCategory_NoSensationWeak = 241,
	[OriginalName("BufCategory_NoSensationEnhance")]
	BufCategory_NoSensationEnhance = 242,
	[OriginalName("BufCategory_QiHunMoney")]
	BufCategory_QiHunMoney = 243,
	[OriginalName("BufCategory_CangChenOrder")]
	BufCategory_CangChenOrder = 244,
	[OriginalName("BufCategory_HunPo")]
	BufCategory_HunPo = 245,
	[OriginalName("BufCategory_StoreCamp")]
	BufCategory_StoreCamp = 246,
	[OriginalName("BufCategory_CatCamp")]
	BufCategory_CatCamp = 247,
	[OriginalName("BufCategory_Xsign")]
	BufCategory_Xsign = 248,
	[OriginalName("BufCategory_JiaChen")]
	BufCategory_JiaChen = 249,
	[OriginalName("BufCategory_ChuanSong")]
	BufCategory_ChuanSong = 250,
	[OriginalName("BufCategory_SelfCoverHuangTan")]
	BufCategory_SelfCoverHuangTan = 251,
	[OriginalName("BufCategory_Yibianjisu")]
	BufCategory_Yibianjisu = 252,
	[OriginalName("BufCategory_BugSign")]
	BufCategory_BugSign = 253,
	[OriginalName("BufCategory_WeakCanUp")]
	BufCategory_WeakCanUp = 254,
	[OriginalName("BufCategory_GodOrder")]
	BufCategory_GodOrder = 255,
	[OriginalName("BufCategory_WeakHasLv")]
	BufCategory_WeakHasLv = 256,
	[OriginalName("BufCategory_HanShuang")]
	BufCategory_HanShuang = 257,
	[OriginalName("BufCategory_DemonOrder")]
	BufCategory_DemonOrder = 258,
	[OriginalName("BufCategory_WeakFire")]
	BufCategory_WeakFire = 259,
	[OriginalName("BufCategory_ShenKai")]
	BufCategory_ShenKai = 260,
	[OriginalName("BufCategory_MoKai")]
	BufCategory_MoKai = 261,
	[OriginalName("BufCategory_TianMenDiZi")]
	BufCategory_TianMenDiZi = 270,
	[OriginalName("BufCategory_GoodForDefense")]
	BufCategory_GoodForDefense = 280,
	[OriginalName("BufCategory_GoodForAttack")]
	BufCategory_GoodForAttack = 281,
	[OriginalName("BufCategory_CampFireOn")]
	BufCategory_CampFireOn = 282,
	[OriginalName("BufCategory_CampFireOff")]
	BufCategory_CampFireOff = 283,
	[OriginalName("BufCategory_YiBian")]
	BufCategory_YiBian = 284,
	[OriginalName("BufCategory_TanShi")]
	BufCategory_TanShi = 285,
	[OriginalName("BufCategory_BadForDefense")]
	BufCategory_BadForDefense = 286,
	[OriginalName("BufCategory_BadForAttack")]
	BufCategory_BadForAttack = 287,
	[OriginalName("BufCategory_WuMou62")]
	BufCategory_WuMou62 = 289,
	[OriginalName("BufCategory_KuangBao63")]
	BufCategory_KuangBao63 = 290,
	[OriginalName("BufCategory_YuHe")]
	BufCategory_YuHe = 301,
	[OriginalName("BufCategory_NiePan")]
	BufCategory_NiePan = 302,
	[OriginalName("BufCategory_AngerReduce")]
	BufCategory_AngerReduce = 310,
	[OriginalName("BufCategory_NonBoss2")]
	BufCategory_NonBoss2 = 372,
	[OriginalName("BufCategory_NonBoss3")]
	BufCategory_NonBoss3 = 373,
	[OriginalName("BufCategory_DaoHuo")]
	BufCategory_DaoHuo = 374,
	[OriginalName("BufCategory_ZiQi")]
	BufCategory_ZiQi = 375,
	[OriginalName("BufCategory_ShenXiao")]
	BufCategory_ShenXiao = 376,
	[OriginalName("BufCategory_ShenXiaoHuiFu")]
	BufCategory_ShenXiaoHuiFu = 377,
	[OriginalName("BufCategory_AnShen")]
	BufCategory_AnShen = 378,
	[OriginalName("BufCategory_HaveAttack")]
	BufCategory_HaveAttack = 379,
	[OriginalName("BufCategory_ShenXiaoFaBao")]
	BufCategory_ShenXiaoFaBao = 381,
	[OriginalName("BufCategory_LvShuang")]
	BufCategory_LvShuang = 382,
	[OriginalName("BufCategory_Change2Fire")]
	BufCategory_Change2Fire = 401,
	[OriginalName("BufCategory_Change2Ice")]
	BufCategory_Change2Ice = 402,
	[OriginalName("BufCategory_Change2Electricity")]
	BufCategory_Change2Electricity = 403,
	[OriginalName("BufCategory_Change2Light")]
	BufCategory_Change2Light = 404,
	[OriginalName("BufCategory_Change2Shadow")]
	BufCategory_Change2Shadow = 405,
	[OriginalName("BufCategory_Change2None")]
	BufCategory_Change2None = 406,
	[OriginalName("BufCategory_Change2Dusk")]
	BufCategory_Change2Dusk = 407,
	[OriginalName("BufCategory_Change2God")]
	BufCategory_Change2God = 408,
	[OriginalName("BufCategory_Change2Demon")]
	BufCategory_Change2Demon = 409,
	[OriginalName("BufCategory_Huaji")]
	BufCategory_Huaji = 410,
	[OriginalName("BufCategory_TDXHT")]
	BufCategory_TDXHT = 500,
	[OriginalName("BufCategory_Inherited")]
	BufCategory_Inherited = 600,
	[OriginalName("BufCategory_Dot")]
	BufCategory_Dot = 700,
	[OriginalName("BufCategory_Hot")]
	BufCategory_Hot = 701,
	[OriginalName("BufCategory_Revive")]
	BufCategory_Revive = 800,
	[OriginalName("BufCategory_CaoQin")]
	BufCategory_CaoQin = 1019,
	[OriginalName("BufCategory_Xuechi")]
	BufCategory_Xuechi = 1075,
	[OriginalName("BufCategory_YouHuangXieYan")]
	BufCategory_YouHuangXieYan = 1102,
	[OriginalName("BufCategory_LaGong")]
	BufCategory_LaGong = 1127,
	[OriginalName("BufCategory_HunChuang")]
	BufCategory_HunChuang = 1224,
	[OriginalName("BufCategory_JianQiSQ")]
	BufCategory_JianQiSQ = 1318,
	[OriginalName("BufCategory_XinLian")]
	BufCategory_XinLian = 2001,
	[OriginalName("BufCategory_YuHuo")]
	BufCategory_YuHuo = 2002,
	[OriginalName("BufCategory_NvWaShi")]
	BufCategory_NvWaShi = 2003,
	[OriginalName("BufCategory_XiaoQian")]
	BufCategory_XiaoQian = 2009,
	[OriginalName("BufCategory_SwordGrid")]
	BufCategory_SwordGrid = 2012,
	[OriginalName("BufCategory_FaHai")]
	BufCategory_FaHai = 2014,
	[OriginalName("BufCategory_YaZhi")]
	BufCategory_YaZhi = 2015,
	[OriginalName("BufCategory_DisableAttackBack")]
	BufCategory_DisableAttackBack = 2016,
	[OriginalName("BufCategory_ZhuJueTuan")]
	BufCategory_ZhuJueTuan = 2900,
	[OriginalName("BufCategory_LiveNorDie")]
	BufCategory_LiveNorDie = 3001,
	[OriginalName("BufCategory_BaiLangYiZhi")]
	BufCategory_BaiLangYiZhi = 3002,
	[OriginalName("BufCategory_LieYing")]
	BufCategory_LieYing = 3003,
	[OriginalName("BufCategory_TeleportCD")]
	BufCategory_TeleportCD = 3004,
	[OriginalName("BufCategory_LieYingXin")]
	BufCategory_LieYingXin = 3005,
	[OriginalName("BufCategory_WanShengZhiZi")]
	BufCategory_WanShengZhiZi = 9997,
	[OriginalName("BufCategory_NewZheTianBiRi")]
	BufCategory_NewZheTianBiRi = 9998,
	[OriginalName("BufCategory_ZheTianBiRi")]
	BufCategory_ZheTianBiRi = 9999,
	[OriginalName("BufCategory_MengPaiBuild")]
	BufCategory_MengPaiBuild = 23150,
	[OriginalName("BufCategory_ShiKong")]
	BufCategory_ShiKong = 23151,
	[OriginalName("BufCategory_YangCaiPaint")]
	BufCategory_YangCaiPaint = 24902,
	[OriginalName("BufCategory_AngYang")]
	BufCategory_AngYang = 24903,
	[OriginalName("BufCategory_KuiSang")]
	BufCategory_KuiSang = 24904,
	[OriginalName("BufCategory_WanLaiJi")]
	BufCategory_WanLaiJi = 100200,
	[OriginalName("BufCategory_ShuangTianJianShi")]
	BufCategory_ShuangTianJianShi = 100900,
	[OriginalName("BufCategory_HanTianJianShi")]
	BufCategory_HanTianJianShi = 100901,
	[OriginalName("BufCategory_2XianGong")]
	BufCategory_2XianGong = 100902,
	[OriginalName("BufCategory_3XianGong")]
	BufCategory_3XianGong = 100903,
	[OriginalName("BufCategory_NXianGong")]
	BufCategory_NXianGong = 100904,
	[OriginalName("BufCategory_HuanYueJianShi")]
	BufCategory_HuanYueJianShi = 110001,
	[OriginalName("BufCategory_WuliLin")]
	BufCategory_WuliLin = 101600,
	[OriginalName("BufCategory_FaShuLin")]
	BufCategory_FaShuLin = 101601,
	[OriginalName("BufCategory_ZhaoYouLin")]
	BufCategory_ZhaoYouLin = 101602,
	[OriginalName("BufCategory_FuDingQianKun3")]
	BufCategory_FuDingQianKun3 = 101603,
	[OriginalName("BufCategory_FangYun")]
	BufCategory_FangYun = 122300,
	[OriginalName("BufCategory_XuanYuJingJie")]
	BufCategory_XuanYuJingJie = 102500,
	[OriginalName("BufCategory_XuanYu3")]
	BufCategory_XuanYu3 = 102501,
	[OriginalName("BufCategory_XuanYu4")]
	BufCategory_XuanYu4 = 102502,
	[OriginalName("BufCategory_XuanYu5")]
	BufCategory_XuanYu5 = 102503,
	[OriginalName("BufCategory_XuanYu6")]
	BufCategory_XuanYu6 = 102504,
	[OriginalName("BufCategory_XiGeSQ")]
	BufCategory_XiGeSQ = 102700,
	[OriginalName("BufCategory_ShuangXiao")]
	BufCategory_ShuangXiao = 103000,
	[OriginalName("BufCategory_YinMa")]
	BufCategory_YinMa = 103001,
	[OriginalName("BufCategory_YinMa3")]
	BufCategory_YinMa3 = 103003,
	[OriginalName("BufCategory_YinMa4")]
	BufCategory_YinMa4 = 103004,
	[OriginalName("BufCategory_YinMa5")]
	BufCategory_YinMa5 = 103005,
	[OriginalName("BufCategory_YinMa6")]
	BufCategory_YinMa6 = 103006,
	[OriginalName("BufCategory_WuXiang3")]
	BufCategory_WuXiang3 = 103203,
	[OriginalName("BufCategory_WuXiang4")]
	BufCategory_WuXiang4 = 103204,
	[OriginalName("BufCategory_WuXiang5")]
	BufCategory_WuXiang5 = 103205,
	[OriginalName("BufCategory_WuXiang6")]
	BufCategory_WuXiang6 = 103206,
	[OriginalName("BufCategory_KongXing")]
	BufCategory_KongXing = 103207,
	[OriginalName("BufCategory_BaoNu")]
	BufCategory_BaoNu = 103208,
	[OriginalName("BufCategory_EXin")]
	BufCategory_EXin = 103209,
	[OriginalName("BufCategory_BaoNuNo")]
	BufCategory_BaoNuNo = 103210,
	[OriginalName("BufCategory_LingHui")]
	BufCategory_LingHui = 103400,
	[OriginalName("BufCategory_BaAiEr56")]
	BufCategory_BaAiEr56 = 103401,
	[OriginalName("BufCategory_BaAiEr")]
	BufCategory_BaAiEr = 103402,
	[OriginalName("BufCategory_LiangGe")]
	BufCategory_LiangGe = 103403,
	[OriginalName("BufCategory_SanGe")]
	BufCategory_SanGe = 103404,
	[OriginalName("BufCategory_BaShenBing")]
	BufCategory_BaShenBing = 103405,
	[OriginalName("BufCategory_MoTian")]
	BufCategory_MoTian = 104000,
	[OriginalName("BufCategory_WanLv")]
	BufCategory_WanLv = 104100,
	[OriginalName("BufCategory_QingYi6")]
	BufCategory_QingYi6 = 104101,
	[OriginalName("BufCategory_ZhongJian")]
	BufCategory_ZhongJian = 104102,
	[OriginalName("BufCategory_Aqiu")]
	BufCategory_Aqiu = 104300,
	[OriginalName("BufCategory_QLJU")]
	BufCategory_QLJU = 104301,
	[OriginalName("BufCategory_NuanJi")]
	BufCategory_NuanJi = 104302,
	[OriginalName("BufCategory_DuJiaoXian")]
	BufCategory_DuJiaoXian = 104303,
	[OriginalName("BufCategory_DunDi")]
	BufCategory_DunDi = 104400,
	[OriginalName("BufCategory_JueXingZhiLi")]
	BufCategory_JueXingZhiLi = 104600,
	[OriginalName("BufCategory_ShengQiangZhiLi")]
	BufCategory_ShengQiangZhiLi = 104601,
	[OriginalName("BufCategory_MianSi")]
	BufCategory_MianSi = 104602,
	[OriginalName("BufCategory_ShouYu")]
	BufCategory_ShouYu = 104603,
	[OriginalName("BufCategory_ShouYuOn")]
	BufCategory_ShouYuOn = 104604,
	[OriginalName("BufCategory_QiYueNone")]
	BufCategory_QiYueNone = 104710,
	[OriginalName("BufCategory_ZhuNeng")]
	BufCategory_ZhuNeng = 104800,
	[OriginalName("BufCategory_WenDuLengQue")]
	BufCategory_WenDuLengQue = 104801,
	[OriginalName("BufCategory_ShunShuiZhiYuan")]
	BufCategory_ShunShuiZhiYuan = 104900,
	[OriginalName("BufCategory_QingLiu")]
	BufCategory_QingLiu = 104901,
	[OriginalName("BufCategory_ShunShuiZhiYuan3C")]
	BufCategory_ShunShuiZhiYuan3C = 104902,
	[OriginalName("BufCategory_YaoGuanJie")]
	BufCategory_YaoGuanJie = 105000,
	[OriginalName("BufCategory_StarDash")]
	BufCategory_StarDash = 105001,
	[OriginalName("BufCategory_Dubhe")]
	BufCategory_Dubhe = 105002,
	[OriginalName("BufCategory_Megrez")]
	BufCategory_Megrez = 105003,
	[OriginalName("BufCategory_Alioth")]
	BufCategory_Alioth = 105004,
	[OriginalName("BufCategory_Mizar")]
	BufCategory_Mizar = 105005,
	[OriginalName("BufCategory_Merak")]
	BufCategory_Merak = 105006,
	[OriginalName("BufCategory_Phecda")]
	BufCategory_Phecda = 105007,
	[OriginalName("BufCategory_XuanJiSP3")]
	BufCategory_XuanJiSP3 = 105008,
	[OriginalName("BufCategory_XuanJiSP4")]
	BufCategory_XuanJiSP4 = 105009,
	[OriginalName("BufCategory_XuanJiSP5")]
	BufCategory_XuanJiSP5 = 105010,
	[OriginalName("BufCategory_XuanJiSP6")]
	BufCategory_XuanJiSP6 = 105011,
	[OriginalName("BufCategory_Book")]
	BufCategory_Book = 105012,
	[OriginalName("BufCategory_Baohu")]
	BufCategory_Baohu = 105013,
	[OriginalName("BufCategory_Gifted")]
	BufCategory_Gifted = 105014,
	[OriginalName("BufCategory_3C1050")]
	BufCategory_3C1050 = 105015,
	[OriginalName("BufCategory_JiaoLi")]
	BufCategory_JiaoLi = 105200,
	[OriginalName("BufCategory_KongChaoJiShu")]
	BufCategory_KongChaoJiShu = 105201,
	[OriginalName("BufCategory_KongChao")]
	BufCategory_KongChao = 105202,
	[OriginalName("BufCategory_JiaoXinDangYi")]
	BufCategory_JiaoXinDangYi = 105203,
	[OriginalName("BufCategory_WeiShe")]
	BufCategory_WeiShe = 105500,
	[OriginalName("BufCategory_ShuangSrcActor")]
	BufCategory_ShuangSrcActor = 105601,
	[OriginalName("BufCategory_TouLangYiZhi")]
	BufCategory_TouLangYiZhi = 107501,
	[OriginalName("BufCategory_CangLang")]
	BufCategory_CangLang = 107502,
	[OriginalName("BufCategory_62shipoche")]
	BufCategory_62shipoche = 107503,
	[OriginalName("BufCategory_BaiLu")]
	BufCategory_BaiLu = 107600,
	[OriginalName("BufCategory_ShengMian")]
	BufCategory_ShengMian = 107603,
	[OriginalName("BufCategory_HuoYuan")]
	BufCategory_HuoYuan = 107604,
	[OriginalName("BufCategory_ChangYeRuMengCD")]
	BufCategory_ChangYeRuMengCD = 107605,
	[OriginalName("BufCategory_XuMengZhiJing")]
	BufCategory_XuMengZhiJing = 107606,
	[OriginalName("BufCategory_LongYao")]
	BufCategory_LongYao = 110000,
	[OriginalName("BufCategory_ChongZhen")]
	BufCategory_ChongZhen = 110100,
	[OriginalName("BufCategory_ChongZhen2")]
	BufCategory_ChongZhen2 = 110102,
	[OriginalName("BufCategory_ShangGuanYuan4")]
	BufCategory_ShangGuanYuan4 = 110104,
	[OriginalName("BufCategory_ShangGuanYuan5")]
	BufCategory_ShangGuanYuan5 = 110105,
	[OriginalName("BufCategory_ShangGuanYuan6")]
	BufCategory_ShangGuanYuan6 = 110106,
	[OriginalName("BufCategory_JieBei")]
	BufCategory_JieBei = 110107,
	[OriginalName("BufCategory_ZhuAn")]
	BufCategory_ZhuAn = 112500,
	[OriginalName("BufCategory_HeiLong")]
	BufCategory_HeiLong = 113200,
	[OriginalName("BufCategory_YinXi3")]
	BufCategory_YinXi3 = 113401,
	[OriginalName("BufCategory_YinXi4")]
	BufCategory_YinXi4 = 113402,
	[OriginalName("BufCategory_YinXi5")]
	BufCategory_YinXi5 = 113403,
	[OriginalName("BufCategory_YinXi6")]
	BufCategory_YinXi6 = 113404,
	[OriginalName("BufCategory_ShouHuLingYong")]
	BufCategory_ShouHuLingYong = 114300,
	[OriginalName("BufCategory_HunTian")]
	BufCategory_HunTian = 114600,
	[OriginalName("BufCategory_HuoYong3")]
	BufCategory_HuoYong3 = 114603,
	[OriginalName("BufCategory_HuoYong4")]
	BufCategory_HuoYong4 = 114604,
	[OriginalName("BufCategory_HuoYong5")]
	BufCategory_HuoYong5 = 114605,
	[OriginalName("BufCategory_HuoYong6")]
	BufCategory_HuoYong6 = 114606,
	[OriginalName("BufCategory_ElementOrb")]
	BufCategory_ElementOrb = 114610,
	[OriginalName("BufCategory_HanLan")]
	BufCategory_HanLan = 114611,
	[OriginalName("BufCategory_FenYu")]
	BufCategory_FenYu = 114612,
	[OriginalName("BufCategory_XuanYou")]
	BufCategory_XuanYou = 114613,
	[OriginalName("BufCategory_JiangYao")]
	BufCategory_JiangYao = 114614,
	[OriginalName("BufCategory_EnemyWeatherExist")]
	BufCategory_EnemyWeatherExist = 114615,
	[OriginalName("BufCategory_BaShanShenNv1")]
	BufCategory_BaShanShenNv1 = 114701,
	[OriginalName("BufCategory_BaShanShenNv2")]
	BufCategory_BaShanShenNv2 = 114702,
	[OriginalName("BufCategory_BaShanShenNv3")]
	BufCategory_BaShanShenNv3 = 114703,
	[OriginalName("BufCategory_JiuKun")]
	BufCategory_JiuKun = 114800,
	[OriginalName("BufCategory_LingQu")]
	BufCategory_LingQu = 114801,
	[OriginalName("BufCategory_JueXin")]
	BufCategory_JueXin = 114900,
	[OriginalName("BufCategory_ZhiLu")]
	BufCategory_ZhiLu = 114901,
	[OriginalName("BufCategory_TwoCircle")]
	BufCategory_TwoCircle = 114902,
	[OriginalName("BufCategory_FengMa")]
	BufCategory_FengMa = 114903,
	[OriginalName("BufCategory_MoHuaHuang6")]
	BufCategory_MoHuaHuang6 = 114904,
	[OriginalName("BufCategory_ZeroExtraMove")]
	BufCategory_ZeroExtraMove = 120000,
	[OriginalName("BufCategory_JiNu")]
	BufCategory_JiNu = 120100,
	[OriginalName("BufCategory_KuangMo1")]
	BufCategory_KuangMo1 = 120101,
	[OriginalName("BufCategory_KuangMo2")]
	BufCategory_KuangMo2 = 120102,
	[OriginalName("BufCategory_TieShou3")]
	BufCategory_TieShou3 = 120103,
	[OriginalName("BufCategory_TieShou4")]
	BufCategory_TieShou4 = 120104,
	[OriginalName("BufCategory_TieShou5")]
	BufCategory_TieShou5 = 120105,
	[OriginalName("BufCategory_TieShou6")]
	BufCategory_TieShou6 = 120106,
	[OriginalName("BufCategory_SiMie")]
	BufCategory_SiMie = 120107,
	[OriginalName("BufCategory_KuangMo")]
	BufCategory_KuangMo = 120108,
	[OriginalName("BufCategory_MianSiChuFa")]
	BufCategory_MianSiChuFa = 120110,
	[OriginalName("BufCategory_TianMoHuKai")]
	BufCategory_TianMoHuKai = 120401,
	[OriginalName("BufCategory_YanTianMoNeng")]
	BufCategory_YanTianMoNeng = 120402,
	[OriginalName("BufCategory_ZhengYing")]
	BufCategory_ZhengYing = 121000,
	[OriginalName("BufCategory_HuiLingEye")]
	BufCategory_HuiLingEye = 121001,
	[OriginalName("BufCategory_XuanMieEye")]
	BufCategory_XuanMieEye = 121002,
	[OriginalName("BufCategory_HuiLingSQ")]
	BufCategory_HuiLingSQ = 121003,
	[OriginalName("BufCategory_XuanMieSQ")]
	BufCategory_XuanMieSQ = 121004,
	[OriginalName("BufCategory_XuanMieAim")]
	BufCategory_XuanMieAim = 121005,
	[OriginalName("BufCategory_ZhengYingSQ1")]
	BufCategory_ZhengYingSQ1 = 121011,
	[OriginalName("BufCategory_ZhengYingSQ5")]
	BufCategory_ZhengYingSQ5 = 121015,
	[OriginalName("BufCategory_WuYingZhong3")]
	BufCategory_WuYingZhong3 = 122403,
	[OriginalName("BufCategory_WuYingZhong4")]
	BufCategory_WuYingZhong4 = 122404,
	[OriginalName("BufCategory_WuYingZhong5")]
	BufCategory_WuYingZhong5 = 122405,
	[OriginalName("BufCategory_WuYingZhong6")]
	BufCategory_WuYingZhong6 = 122406,
	[OriginalName("BufCategory_XueZhou")]
	BufCategory_XueZhou = 122500,
	[OriginalName("BufCategory_ChaoFeng")]
	BufCategory_ChaoFeng = 122501,
	[OriginalName("BufCategory_TuLu")]
	BufCategory_TuLu = 122502,
	[OriginalName("BufCategory_XianYuChao")]
	BufCategory_XianYuChao = 122503,
	[OriginalName("BufCategory_DuanLongZhan3C")]
	BufCategory_DuanLongZhan3C = 122504,
	[OriginalName("BufCategory_QieNuo")]
	BufCategory_QieNuo = 122505,
	[OriginalName("BufCategory_QieNuo1")]
	BufCategory_QieNuo1 = 122506,
	[OriginalName("BufCategory_LongYe")]
	BufCategory_LongYe = 130100,
	[OriginalName("BufCategory_LongYeXueHun")]
	BufCategory_LongYeXueHun = 130110,
	[OriginalName("BufCategory_XiongShou")]
	BufCategory_XiongShou = 130111,
	[OriginalName("BufCategory_XueQi")]
	BufCategory_XueQi = 130112,
	[OriginalName("BufCategory_XueHunZhiXi")]
	BufCategory_XueHunZhiXi = 130113,
	[OriginalName("BufCategory_XueShi")]
	BufCategory_XueShi = 130114,
	[OriginalName("BufCategory_LongYeShenBing1")]
	BufCategory_LongYeShenBing1 = 130120,
	[OriginalName("BufCategory_LongYeShenBing2")]
	BufCategory_LongYeShenBing2 = 130121,
	[OriginalName("BufCategory_LongYeShenBing3")]
	BufCategory_LongYeShenBing3 = 130122,
	[OriginalName("BufCategory_LongYeShenBing4")]
	BufCategory_LongYeShenBing4 = 130123,
	[OriginalName("BufCategory_LongYeShenBing5")]
	BufCategory_LongYeShenBing5 = 130124,
	[OriginalName("BufCategory_YinQianYang")]
	BufCategory_YinQianYang = 130200,
	[OriginalName("BufCategory_SheFu")]
	BufCategory_SheFu = 130201,
	[OriginalName("BufCategory_YinQianYangIn3")]
	BufCategory_YinQianYangIn3 = 130202,
	[OriginalName("BufCategory_YinQianYangSQ")]
	BufCategory_YinQianYangSQ = 130203,
	[OriginalName("BufCategory_GaoHuang")]
	BufCategory_GaoHuang = 131401,
	[OriginalName("BufCategory_TianJiYin")]
	BufCategory_TianJiYin = 131402,
	[OriginalName("BufCategory_JianWei")]
	BufCategory_JianWei = 131900,
	[OriginalName("BufCategory_YuDi")]
	BufCategory_YuDi = 132000,
	[OriginalName("BufCategory_MaxAttack3")]
	BufCategory_MaxAttack3 = 132001,
	[OriginalName("BufCategory_ChuTi")]
	BufCategory_ChuTi = 132002,
	[OriginalName("BufCategory_XiaoHe3C")]
	BufCategory_XiaoHe3C = 132003,
	[OriginalName("BufCategory_SheXuan")]
	BufCategory_SheXuan = 140001,
	[OriginalName("BufCategory_GongShen")]
	BufCategory_GongShen = 140002,
	[OriginalName("BufCategory_GongShenCarrier")]
	BufCategory_GongShenCarrier = 140003,
	[OriginalName("BufCategory_FuSang3")]
	BufCategory_FuSang3 = 140004,
	[OriginalName("BufCategory_FuSang4")]
	BufCategory_FuSang4 = 140005,
	[OriginalName("BufCategory_FuSang5")]
	BufCategory_FuSang5 = 140006,
	[OriginalName("BufCategory_FuSang6")]
	BufCategory_FuSang6 = 140007,
	[OriginalName("BufCategory_JinTing")]
	BufCategory_JinTing = 140008,
	[OriginalName("BufCategory_JiZhiJie")]
	BufCategory_JiZhiJie = 140009,
	[OriginalName("BufCategory_FuSangDamage")]
	BufCategory_FuSangDamage = 140010,
	[OriginalName("BufCategory_FuSangNoDamage")]
	BufCategory_FuSangNoDamage = 140011,
	[OriginalName("BufCategory_Temp1400")]
	BufCategory_Temp1400 = 140012,
	[OriginalName("BufCategory_WuShuang")]
	BufCategory_WuShuang = 140100,
	[OriginalName("BufCategory_WuShuang1")]
	BufCategory_WuShuang1 = 140101,
	[OriginalName("BufCategory_LongDan")]
	BufCategory_LongDan = 140102,
	[OriginalName("BufCategory_ZhaoYunFire")]
	BufCategory_ZhaoYunFire = 140103,
	[OriginalName("BufCategory_ZhaoYunIce")]
	BufCategory_ZhaoYunIce = 140104,
	[OriginalName("BufCategory_ZhaoYunElectrical")]
	BufCategory_ZhaoYunElectrical = 140105,
	[OriginalName("BufCategory_LongXing")]
	BufCategory_LongXing = 140106,
	[OriginalName("BufCategory_LongDanCD")]
	BufCategory_LongDanCD = 140107,
	[OriginalName("BufCategory_ZhaoYunChuanRen")]
	BufCategory_ZhaoYunChuanRen = 140108,
	[OriginalName("BufCategory_ChongYou")]
	BufCategory_ChongYou = 150101,
	[OriginalName("BufCategory_NoAttack1501")]
	BufCategory_NoAttack1501 = 1501002,
	[OriginalName("BufCategory_ShenBin1501")]
	BufCategory_ShenBin1501 = 1501003,
	[OriginalName("BufCategory_Live1501")]
	BufCategory_Live1501 = 1501004,
	[OriginalName("BufCategory_ExtraSkill1501")]
	BufCategory_ExtraSkill1501 = 1501005,
	[OriginalName("BufCategory_NoRpalce")]
	BufCategory_NoRpalce = 1501006,
	[OriginalName("BufCategory_DeathSummon")]
	BufCategory_DeathSummon = 1501007,
	[OriginalName("BufCategory_DeathSteal")]
	BufCategory_DeathSteal = 1501008,
	[OriginalName("BufCategory_liuwuweapon")]
	BufCategory_liuwuweapon = 1503001,
	[OriginalName("BufCategory_3C1503")]
	BufCategory_3C1503 = 1503002,
	[OriginalName("BufCategory_Count1503")]
	BufCategory_Count1503 = 1503003,
	[OriginalName("BufCategory_Loc1503")]
	BufCategory_Loc1503 = 1503004,
	[OriginalName("BufCategory_Loc21503")]
	BufCategory_Loc21503 = 1503005,
	[OriginalName("BufCategory_Dead1503")]
	BufCategory_Dead1503 = 1503006,
	[OriginalName("BufCategory_NoAttack1503")]
	BufCategory_NoAttack1503 = 1503007,
	[OriginalName("BufCategory_Lixiaoyao45")]
	BufCategory_Lixiaoyao45 = 200001,
	[OriginalName("BufCategory_Lixiaoyao6")]
	BufCategory_Lixiaoyao6 = 200002,
	[OriginalName("BufCategory_wangyue")]
	BufCategory_wangyue = 200003,
	[OriginalName("BufCategory_LinYueRu3")]
	BufCategory_LinYueRu3 = 200200,
	[OriginalName("BufCategory_LinYueRu4")]
	BufCategory_LinYueRu4 = 200201,
	[OriginalName("BufCategory_LinYueRu5")]
	BufCategory_LinYueRu5 = 200202,
	[OriginalName("BufCategory_LinYueRu6")]
	BufCategory_LinYueRu6 = 200203,
	[OriginalName("BufCategory_LinYueRuSQ1")]
	BufCategory_LinYueRuSQ1 = 200211,
	[OriginalName("BufCategory_LinYueRuSQ2")]
	BufCategory_LinYueRuSQ2 = 200212,
	[OriginalName("BufCategory_LinYueRuSQ3")]
	BufCategory_LinYueRuSQ3 = 200213,
	[OriginalName("BufCategory_LinYueRuSQ4")]
	BufCategory_LinYueRuSQ4 = 200214,
	[OriginalName("BufCategory_LinYueRuSQ5")]
	BufCategory_LinYueRuSQ5 = 200215,
	[OriginalName("BufCategory_ZhaoLingEr3")]
	BufCategory_ZhaoLingEr3 = 200100,
	[OriginalName("BufCategory_ZhaoLingEr4")]
	BufCategory_ZhaoLingEr4 = 200101,
	[OriginalName("BufCategory_ZhaoLingEr5")]
	BufCategory_ZhaoLingEr5 = 200102,
	[OriginalName("BufCategory_ZhaoLingEr6")]
	BufCategory_ZhaoLingEr6 = 200103,
	[OriginalName("BufCategory_ZhaolingerSQ1to4")]
	BufCategory_ZhaolingerSQ1to4 = 200111,
	[OriginalName("BufCategory_ZhaolingerSQ5")]
	BufCategory_ZhaolingerSQ5 = 200112,
	[OriginalName("BufCategory_YuXiaoXue")]
	BufCategory_YuXiaoXue = 200300,
	[OriginalName("BufCategory_LongXiang")]
	BufCategory_LongXiang = 200400,
	[OriginalName("BufCategory_PaoZhen")]
	BufCategory_PaoZhen = 200401,
	[OriginalName("BufCategory_ChiLian")]
	BufCategory_ChiLian = 102200,
	[OriginalName("BufCategory_HuaHuo")]
	BufCategory_HuaHuo = 102300,
	[OriginalName("BufCategory_Yin")]
	BufCategory_Yin = 200900,
	[OriginalName("BufCategory_Yang")]
	BufCategory_Yang = 200901,
	[OriginalName("BufCategory_YanChiXia3")]
	BufCategory_YanChiXia3 = 201000,
	[OriginalName("BufCategory_YanChiXia4")]
	BufCategory_YanChiXia4 = 201001,
	[OriginalName("BufCategory_YanChiXia5")]
	BufCategory_YanChiXia5 = 201002,
	[OriginalName("BufCategory_YanChiXia6")]
	BufCategory_YanChiXia6 = 201003,
	[OriginalName("BufCategory_ChunLanSQ")]
	BufCategory_ChunLanSQ = 102600,
	[OriginalName("BufCategory_QiYuan")]
	BufCategory_QiYuan = 102800,
	[OriginalName("BufCategory_LingPo")]
	BufCategory_LingPo = 102801,
	[OriginalName("BufCategory_BaiShou")]
	BufCategory_BaiShou = 102802,
	[OriginalName("BufCategory_QiYuanFlag")]
	BufCategory_QiYuanFlag = 102803,
	[OriginalName("BufCategory_RenDuanLi3")]
	BufCategory_RenDuanLi3 = 103101,
	[OriginalName("BufCategory_RenDuanLi4")]
	BufCategory_RenDuanLi4 = 103102,
	[OriginalName("BufCategory_RenDuanLi5")]
	BufCategory_RenDuanLi5 = 103103,
	[OriginalName("BufCategory_RenDuanLi6")]
	BufCategory_RenDuanLi6 = 103104,
	[OriginalName("BufCategory_JiXing")]
	BufCategory_JiXing = 103105,
	[OriginalName("BufCategory_LiangSheng")]
	BufCategory_LiangSheng = 103106,
	[OriginalName("BufCategory_YiMengXiang")]
	BufCategory_YiMengXiang = 103701,
	[OriginalName("BufCategory_ChuCun")]
	BufCategory_ChuCun = 103801,
	[OriginalName("BufCategory_ChuNiang")]
	BufCategory_ChuNiang = 103802,
	[OriginalName("BufCategory_SuiJiu3")]
	BufCategory_SuiJiu3 = 103803,
	[OriginalName("BufCategory_SuiJiu4")]
	BufCategory_SuiJiu4 = 103804,
	[OriginalName("BufCategory_SuiJiu5")]
	BufCategory_SuiJiu5 = 103805,
	[OriginalName("BufCategory_SuiJiu6")]
	BufCategory_SuiJiu6 = 103806,
	[OriginalName("BufCategory_Zhangzhao")]
	BufCategory_Zhangzhao = 201200,
	[OriginalName("BufCategory_ZhangzhaoJian")]
	BufCategory_ZhangzhaoJian = 201201,
	[OriginalName("BufCategory_XiaYi")]
	BufCategory_XiaYi = 201300,
	[OriginalName("BufCategory_ExtraMoveSign")]
	BufCategory_ExtraMoveSign = 201301,
	[OriginalName("BufCategory_BaiYuTang3")]
	BufCategory_BaiYuTang3 = 201302,
	[OriginalName("BufCategory_BaiYuTang4")]
	BufCategory_BaiYuTang4 = 201303,
	[OriginalName("BufCategory_BaiYuTang5")]
	BufCategory_BaiYuTang5 = 201304,
	[OriginalName("BufCategory_FaLi")]
	BufCategory_FaLi = 201600,
	[OriginalName("BufCategory_NUDS")]
	BufCategory_NUDS = 201601,
	[OriginalName("BufCategory_ShiZhou")]
	BufCategory_ShiZhou = 201602,
	[OriginalName("BufCategory_ShenSuan")]
	BufCategory_ShenSuan = 201603,
	[OriginalName("BufCategory_ShenSuan1")]
	BufCategory_ShenSuan1 = 201604,
	[OriginalName("BufCategory_SanMeiZhenHuo")]
	BufCategory_SanMeiZhenHuo = 201605,
	[OriginalName("BufCategory_YunJia")]
	BufCategory_YunJia = 103600,
	[OriginalName("BufCategory_YunJiaXingShou")]
	BufCategory_YunJiaXingShou = 103601,
	[OriginalName("BufCategory_YunJiaPoDun")]
	BufCategory_YunJiaPoDun = 103602,
	[OriginalName("BufCategory_YunJiaSQ")]
	BufCategory_YunJiaSQ = 103603,
	[OriginalName("BufCategory_LiJian")]
	BufCategory_LiJian = 104201,
	[OriginalName("BufCategory_ShanDong")]
	BufCategory_ShanDong = 104202,
	[OriginalName("BufCategory_WanYanLie5")]
	BufCategory_WanYanLie5 = 104203,
	[OriginalName("BufCategory_WanYanLie6")]
	BufCategory_WanYanLie6 = 104204,
	[OriginalName("BufCategory_FuChu")]
	BufCategory_FuChu = 201500,
	[OriginalName("BufCategory_FuChu2")]
	BufCategory_FuChu2 = 201501,
	[OriginalName("BufCategory_QingShe1")]
	BufCategory_QingShe1 = 201502,
	[OriginalName("BufCategory_QingShe2")]
	BufCategory_QingShe2 = 201503,
	[OriginalName("BufCategory_QingShe3")]
	BufCategory_QingShe3 = 201504,
	[OriginalName("BufCategory_QingSheFeiCi")]
	BufCategory_QingSheFeiCi = 201505,
	[OriginalName("BufCategory_QingShe")]
	BufCategory_QingShe = 201506,
	[OriginalName("BufCategory_QingSheZaiDong")]
	BufCategory_QingSheZaiDong = 201507,
	[OriginalName("BufCategory_QingShenBing1")]
	BufCategory_QingShenBing1 = 201511,
	[OriginalName("BufCategory_QingShenBing2")]
	BufCategory_QingShenBing2 = 201512,
	[OriginalName("BufCategory_QingShenBing3")]
	BufCategory_QingShenBing3 = 201513,
	[OriginalName("BufCategory_QingShenBing4")]
	BufCategory_QingShenBing4 = 201514,
	[OriginalName("BufCategory_QingShenBing5")]
	BufCategory_QingShenBing5 = 201515,
	[OriginalName("BufCategory_ZhuiFa")]
	BufCategory_ZhuiFa = 201400,
	[OriginalName("BufCategory_NieXiaoQiangSQ")]
	BufCategory_NieXiaoQiangSQ = 200902,
	[OriginalName("BufCategory_StormEye")]
	BufCategory_StormEye = 201010,
	[OriginalName("BufCategory_YanChiXiaSQ")]
	BufCategory_YanChiXiaSQ = 201011,
	[OriginalName("BufCategory_FoxFire")]
	BufCategory_FoxFire = 103900,
	[OriginalName("BufCategory_Charm")]
	BufCategory_Charm = 103901,
	[OriginalName("BufCategory_FoxFireCount")]
	BufCategory_FoxFireCount = 103902,
	[OriginalName("BufCategory_FoxFireCount2")]
	BufCategory_FoxFireCount2 = 103903,
	[OriginalName("BufCategory_JiLe")]
	BufCategory_JiLe = 106101,
	[OriginalName("BufCategory_YouHuang3")]
	BufCategory_YouHuang3 = 106201,
	[OriginalName("BufCategory_YouHuang4")]
	BufCategory_YouHuang4 = 106202,
	[OriginalName("BufCategory_YouHuang5")]
	BufCategory_YouHuang5 = 106203,
	[OriginalName("BufCategory_YouHuang6")]
	BufCategory_YouHuang6 = 106204,
	[OriginalName("BufCategory_HunPoZhiLi")]
	BufCategory_HunPoZhiLi = 106220,
	[OriginalName("BufCategory_XuRuo")]
	BufCategory_XuRuo = 106221,
	[OriginalName("BufCategory_ChaoZai")]
	BufCategory_ChaoZai = 106222,
	[OriginalName("BufCategory_CaoQinSQ")]
	BufCategory_CaoQinSQ = 101900,
	[OriginalName("BufCategory_JiuSheLu")]
	BufCategory_JiuSheLu = 106300,
	[OriginalName("BufCategory_FeiTianLei")]
	BufCategory_FeiTianLei = 106401,
	[OriginalName("BufCategory_FeiTianGuang")]
	BufCategory_FeiTianGuang = 106402,
	[OriginalName("BufCategory_FeiTian3C")]
	BufCategory_FeiTian3C = 106403,
	[OriginalName("BufCategory_ShuFuFaZhen")]
	BufCategory_ShuFuFaZhen = 300001,
	[OriginalName("BufCategory_PuTiShu")]
	BufCategory_PuTiShu = 310001,
	[OriginalName("BufCategory_Chen")]
	BufCategory_Chen = 310002,
	[OriginalName("BufCategory_Chen5")]
	BufCategory_Chen5 = 310003,
	[OriginalName("BufCategory_ChenYuan")]
	BufCategory_ChenYuan = 310004,
	[OriginalName("BufCategory_KuiHua")]
	BufCategory_KuiHua = 310005,
	[OriginalName("BufCategory_FenHuo")]
	BufCategory_FenHuo = 310006,
	[OriginalName("BufCategory_HuangYe")]
	BufCategory_HuangYe = 310007,
	[OriginalName("BufCategory_LingHunYouDang")]
	BufCategory_LingHunYouDang = 310008,
	[OriginalName("BufCategory_HaveBoom")]
	BufCategory_HaveBoom = 310009,
	[OriginalName("BufCategory_LingHunZuZhou")]
	BufCategory_LingHunZuZhou = 310010,
	[OriginalName("BufCategory_SiWangBaoHu")]
	BufCategory_SiWangBaoHu = 310011,
	[OriginalName("BufCategory_ChuXing")]
	BufCategory_ChuXing = 106700,
	[OriginalName("BufCategory_HaveFlag")]
	BufCategory_HaveFlag = 105900,
	[OriginalName("BufCategory_ZhuJin")]
	BufCategory_ZhuJin = 105901,
	[OriginalName("BufCategory_In5Ge")]
	BufCategory_In5Ge = 105902,
	[OriginalName("BufCategory_DuiJue")]
	BufCategory_DuiJue = 105903,
	[OriginalName("BufCategory_HadJinWu")]
	BufCategory_HadJinWu = 105904,
	[OriginalName("BufCategory_zhujin3C")]
	BufCategory_zhujin3C = 105905,
	[OriginalName("BufCategory_LingXuChenZhui")]
	BufCategory_LingXuChenZhui = 330000,
	[OriginalName("BufCategory_ZhaoHuanBiaoJi")]
	BufCategory_ZhaoHuanBiaoJi = 330001,
	[OriginalName("BufCategory_DuskIce")]
	BufCategory_DuskIce = 105100,
	[OriginalName("BufCategory_Friendly")]
	BufCategory_Friendly = 107000,
	[OriginalName("BufCategory_ShengXi")]
	BufCategory_ShengXi = 107001,
	[OriginalName("BufCategory_MingSha")]
	BufCategory_MingSha = 107002,
	[OriginalName("BufCategory_LingCao")]
	BufCategory_LingCao = 107003,
	[OriginalName("BufCategory_ChangMing")]
	BufCategory_ChangMing = 107200,
	[OriginalName("BufCategory_FuZhi")]
	BufCategory_FuZhi = 107201,
	[OriginalName("BufCategory_QuMuZhiSQ1")]
	BufCategory_QuMuZhiSQ1 = 107211,
	[OriginalName("BufCategory_QuMuZhiSQ2")]
	BufCategory_QuMuZhiSQ2 = 107212,
	[OriginalName("BufCategory_BoXunJiangLing")]
	BufCategory_BoXunJiangLing = 107300,
	[OriginalName("BufCategory_BoXunChain")]
	BufCategory_BoXunChain = 107301,
	[OriginalName("BufCategory_BoXunYuNiang")]
	BufCategory_BoXunYuNiang = 107302,
	[OriginalName("BufCategory_BoXunZhiLi")]
	BufCategory_BoXunZhiLi = 107303,
	[OriginalName("BufCategory_JinYing")]
	BufCategory_JinYing = 350001,
	[OriginalName("BufCategory_QILuan")]
	BufCategory_QILuan = 350002,
	[OriginalName("BufCategory_HuLingFu")]
	BufCategory_HuLingFu = 350003,
	[OriginalName("BufCategory_PoShi")]
	BufCategory_PoShi = 350004,
	[OriginalName("BufCategory_ShaoYin")]
	BufCategory_ShaoYin = 350101,
	[OriginalName("BufCategory_ShaoYang")]
	BufCategory_ShaoYang = 350102,
	[OriginalName("BufCategory_YinYangXiangHui")]
	BufCategory_YinYangXiangHui = 350103,
	[OriginalName("BufCategory_YinYangTiaoHe")]
	BufCategory_YinYangTiaoHe = 350104,
	[OriginalName("BufCategory_LeiChi")]
	BufCategory_LeiChi = 350005,
	[OriginalName("BufCategory_ZhuYan")]
	BufCategory_ZhuYan = 350006,
	[OriginalName("BufCategory_ZiDian")]
	BufCategory_ZiDian = 350007,
	[OriginalName("BufCategory_TiaoXin")]
	BufCategory_TiaoXin = 350008,
	[OriginalName("BufCategory_HuLingFuAura")]
	BufCategory_HuLingFuAura = 350009,
	[OriginalName("BufCategory_XianLing")]
	BufCategory_XianLing = 107100,
	[OriginalName("BufCategory_YaoChiXianShou")]
	BufCategory_YaoChiXianShou = 107101,
	[OriginalName("BufCategory_XianZui")]
	BufCategory_XianZui = 107102,
	[OriginalName("BufCategory_YiXianZhiMing")]
	BufCategory_YiXianZhiMing = 107103,
	[OriginalName("BufCategory_ZhiNian")]
	BufCategory_ZhiNian = 111301,
	[OriginalName("BufCategory_TianMoJieJie")]
	BufCategory_TianMoJieJie = 241401,
	[OriginalName("BufCategory_ZhongJi2018")]
	BufCategory_ZhongJi2018 = 201800,
	[OriginalName("BufCategory_ZhangYing")]
	BufCategory_ZhangYing = 201801,
	[OriginalName("BufCategory_SaiTe3")]
	BufCategory_SaiTe3 = 201901,
	[OriginalName("BufCategory_SaiTe4")]
	BufCategory_SaiTe4 = 201902,
	[OriginalName("BufCategory_SaiTe5")]
	BufCategory_SaiTe5 = 201903,
	[OriginalName("BufCategory_SaiTe6")]
	BufCategory_SaiTe6 = 201904,
	[OriginalName("BufCategory_WanGong")]
	BufCategory_WanGong = 201700,
	[OriginalName("BufCategory_MieDao")]
	BufCategory_MieDao = 201701,
	[OriginalName("BufCategory_NiKe")]
	BufCategory_NiKe = 201702,
	[OriginalName("BufCategory_ZhongJiSanHun")]
	BufCategory_ZhongJiSanHun = 201703,
	[OriginalName("BufCategory_DixianDir")]
	BufCategory_DixianDir = 202301,
	[OriginalName("BufCategory_Pingtian2")]
	BufCategory_Pingtian2 = 202302,
	[OriginalName("BufCategory_FengLao")]
	BufCategory_FengLao = 202303,
	[OriginalName("BufCategory_HunTianLin")]
	BufCategory_HunTianLin = 202501,
	[OriginalName("BufCategory_NeZhaSign")]
	BufCategory_NeZhaSign = 202502,
	[OriginalName("BufCategory_NeZhaWeapon")]
	BufCategory_NeZhaWeapon = 202503,
	[OriginalName("BufCategory_CCHuFu")]
	BufCategory_CCHuFu = 203601,
	[OriginalName("BufCategory_CCFightOrder")]
	BufCategory_CCFightOrder = 203602,
	[OriginalName("BufCategory_CCTacticsOrder")]
	BufCategory_CCTacticsOrder = 203603,
	[OriginalName("BufCategory_CCRestOrder")]
	BufCategory_CCRestOrder = 203604,
	[OriginalName("BufCategory_CCDamage")]
	BufCategory_CCDamage = 203605,
	[OriginalName("BufCategory_CCNoDamageSkill")]
	BufCategory_CCNoDamageSkill = 203606,
	[OriginalName("BufCategory_CCStandBy")]
	BufCategory_CCStandBy = 203607,
	[OriginalName("BufCategory_CCMouNi")]
	BufCategory_CCMouNi = 203608,
	[OriginalName("BufCategory_CCShow")]
	BufCategory_CCShow = 203609,
	[OriginalName("BufCategory_CCLiBai")]
	BufCategory_CCLiBai = 203610,
	[OriginalName("BufCategory_CCDeathP")]
	BufCategory_CCDeathP = 203611,
	[OriginalName("BufCategory_ChiBaAoe")]
	BufCategory_ChiBaAoe = 250201,
	[OriginalName("BufCategory_ChiBaDamage")]
	BufCategory_ChiBaDamage = 250301,
	[OriginalName("BufCategory_TianFa")]
	BufCategory_TianFa = 250302,
	[OriginalName("BufCategory_MouDong")]
	BufCategory_MouDong = 250303,
	[OriginalName("BufCategory_FuYang")]
	BufCategory_FuYang = 250304,
	[OriginalName("BufCategory_ChiBaNoDamageSkill")]
	BufCategory_ChiBaNoDamageSkill = 250305,
	[OriginalName("BufCategory_ChiBaStandBy")]
	BufCategory_ChiBaStandBy = 250306,
	[OriginalName("BufCategory_THLM")]
	BufCategory_THLM = 250307,
	[OriginalName("BufCategory_YHRZ")]
	BufCategory_YHRZ = 250308,
	[OriginalName("BufCategory_SuShen")]
	BufCategory_SuShen = 250309,
	[OriginalName("BufCategory_ChiBa3")]
	BufCategory_ChiBa3 = 250310,
	[OriginalName("BufCategory_ChiBa4")]
	BufCategory_ChiBa4 = 250311,
	[OriginalName("BufCategory_ChiBa5")]
	BufCategory_ChiBa5 = 250312,
	[OriginalName("BufCategory_ChiBa6")]
	BufCategory_ChiBa6 = 250313,
	[OriginalName("BufCategory_Presage")]
	BufCategory_Presage = 250314,
	[OriginalName("BufCategory_SelfCoverChiBa")]
	BufCategory_SelfCoverChiBa = 250315,
	[OriginalName("BufCategory_DelayedWeather")]
	BufCategory_DelayedWeather = 250316,
	[OriginalName("BufCategory_TianFa2")]
	BufCategory_TianFa2 = 250317,
	[OriginalName("BufCategory_MouDong2")]
	BufCategory_MouDong2 = 250318,
	[OriginalName("BufCategory_FuYang2")]
	BufCategory_FuYang2 = 250319,
	[OriginalName("BufCategory_JieGuang")]
	BufCategory_JieGuang = 250401,
	[OriginalName("BufCategory_PrincessNormal")]
	BufCategory_PrincessNormal = 250402,
	[OriginalName("BufCategory_PrincessFly")]
	BufCategory_PrincessFly = 250403,
	[OriginalName("BufCategory_ShuYuan")]
	BufCategory_ShuYuan = 250404,
	[OriginalName("BufCategory_YinChuanWeapon")]
	BufCategory_YinChuanWeapon = 250405,
	[OriginalName("BufCategory_Releasetrans")]
	BufCategory_Releasetrans = 250406,
	[OriginalName("BufCategory_SpecialMark2504")]
	BufCategory_SpecialMark2504 = 250407,
	[OriginalName("BufCategory_Special2Mark2504")]
	BufCategory_Special2Mark2504 = 250408,
	[OriginalName("BufCategory_DaiShen66")]
	BufCategory_DaiShen66 = 250901,
	[OriginalName("BufCategory_QianYin66")]
	BufCategory_QianYin66 = 250902,
	[OriginalName("BufCategory_KunYin66")]
	BufCategory_KunYin66 = 250903,
	[OriginalName("BufCategory_SelfCoverZiFen")]
	BufCategory_SelfCoverZiFen = 250904,
	[OriginalName("BufCategory_ThunderSign")]
	BufCategory_ThunderSign = 250905,
	[OriginalName("BufCategory_SPZiFen3")]
	BufCategory_SPZiFen3 = 250906,
	[OriginalName("BufCategory_SPZiFen4")]
	BufCategory_SPZiFen4 = 250907,
	[OriginalName("BufCategory_SPZiFen5")]
	BufCategory_SPZiFen5 = 250908,
	[OriginalName("BufCategory_SPZiFen6")]
	BufCategory_SPZiFen6 = 250909,
	[OriginalName("BufCategory_Lin66")]
	BufCategory_Lin66 = 250910,
	[OriginalName("BufCategory_Lang66")]
	BufCategory_Lang66 = 250911,
	[OriginalName("BufCategory_LinLang66")]
	BufCategory_LinLang66 = 250912,
	[OriginalName("BufCategory_SPZiFenWeapon")]
	BufCategory_SPZiFenWeapon = 250913,
	[OriginalName("BufCategory_MoQuWu")]
	BufCategory_MoQuWu = 360001,
	[OriginalName("BufCategory_MoQuFa")]
	BufCategory_MoQuFa = 360002,
	[OriginalName("BufCategory_MoLiGuoZai")]
	BufCategory_MoLiGuoZai = 360003,
	[OriginalName("BufCategory_CunChuZhi")]
	BufCategory_CunChuZhi = 360004,
	[OriginalName("BufCategory_MoLi")]
	BufCategory_MoLi = 360005,
	[OriginalName("BufCategory_YouYinShengNv")]
	BufCategory_YouYinShengNv = 105401,
	[OriginalName("BufCategory_YouJin")]
	BufCategory_YouJin = 105402,
	[OriginalName("BufCategory_NiQiao")]
	BufCategory_NiQiao = 115001,
	[OriginalName("BufCategory_NiQiaoXianShi")]
	BufCategory_NiQiaoXianShi = 115002,
	[OriginalName("BufCategory_ChanTui")]
	BufCategory_ChanTui = 115003,
	[OriginalName("BufCategory_JianJue")]
	BufCategory_JianJue = 115004,
	[OriginalName("BufCategory_ShuangHai")]
	BufCategory_ShuangHai = 370010,
	[OriginalName("BufCategory_YuHan")]
	BufCategory_YuHan = 370011,
	[OriginalName("BufCategory_ZongMingGeSha")]
	BufCategory_ZongMingGeSha = 105405,
	[OriginalName("BufCategory_ShiZhi")]
	BufCategory_ShiZhi = 105406,
	[OriginalName("BufCategory_JinGongJie")]
	BufCategory_JinGongJie = 133600,
	[OriginalName("BufCategory_SelfCover")]
	BufCategory_SelfCover = 133601,
	[OriginalName("BufCategory_GiftCD2")]
	BufCategory_GiftCD2 = 133602,
	[OriginalName("BufCategory_GiftCD3")]
	BufCategory_GiftCD3 = 133603,
	[OriginalName("BufCategory_GiftCD4")]
	BufCategory_GiftCD4 = 133604,
	[OriginalName("BufCategory_JinGong1")]
	BufCategory_JinGong1 = 133605,
	[OriginalName("BufCategory_JinGong2")]
	BufCategory_JinGong2 = 133606,
	[OriginalName("BufCategory_FangShou1")]
	BufCategory_FangShou1 = 133607,
	[OriginalName("BufCategory_FangShou2")]
	BufCategory_FangShou2 = 133608,
	[OriginalName("BufCategory_1336Heal")]
	BufCategory_1336Heal = 133609,
	[OriginalName("BufCategory_3C1336")]
	BufCategory_3C1336 = 133610,
	[OriginalName("BufCategory_YunYin")]
	BufCategory_YunYin = 115101,
	[OriginalName("BufCategory_FengXi")]
	BufCategory_FengXi = 115102,
	[OriginalName("BufCategory_AngMao")]
	BufCategory_AngMao = 115103,
	[OriginalName("BufCategory_Jiu")]
	BufCategory_Jiu = 107700,
	[OriginalName("BufCategory_JLQIn3")]
	BufCategory_JLQIn3 = 107701,
	[OriginalName("BufCategory_JLQShenBing")]
	BufCategory_JLQShenBing = 107702,
	[OriginalName("BufCategory_ShouMai")]
	BufCategory_ShouMai = 107703,
	[OriginalName("BufCategory_BanJiu")]
	BufCategory_BanJiu = 107704,
	[OriginalName("BufCategory_JiuChi")]
	BufCategory_JiuChi = 107705,
	[OriginalName("BufCategory_TiaoHe")]
	BufCategory_TiaoHe = 115200,
	[OriginalName("BufCategory_ZhiShi")]
	BufCategory_ZhiShi = 115201,
	[OriginalName("BufCategory_TiaoHeWuXiao")]
	BufCategory_TiaoHeWuXiao = 115202,
	[OriginalName("BufCategory_XieLongHun")]
	BufCategory_XieLongHun = 400001,
	[OriginalName("BufCategory_XieLongDun")]
	BufCategory_XieLongDun = 400002,
	[OriginalName("BufCategory_XieLongHunHand")]
	BufCategory_XieLongHunHand = 400003,
	[OriginalName("BufCategory_XieLongDunHand")]
	BufCategory_XieLongDunHand = 400004,
	[OriginalName("BufCategory_XieLongHunFoot")]
	BufCategory_XieLongHunFoot = 400005,
	[OriginalName("BufCategory_XieLongDunFoot")]
	BufCategory_XieLongDunFoot = 400006,
	[OriginalName("BufCategory_HunDunZuZhou")]
	BufCategory_HunDunZuZhou = 400007,
	[OriginalName("BufCategory_YanZuZhou")]
	BufCategory_YanZuZhou = 400008,
	[OriginalName("BufCategory_BingZuZhou")]
	BufCategory_BingZuZhou = 400009,
	[OriginalName("BufCategory_LeiZuZhou")]
	BufCategory_LeiZuZhou = 400010,
	[OriginalName("BufCategory_TouHun")]
	BufCategory_TouHun = 401001,
	[OriginalName("BufCategory_TouDun")]
	BufCategory_TouDun = 401002,
	[OriginalName("BufCategory_ZuaHun")]
	BufCategory_ZuaHun = 401003,
	[OriginalName("BufCategory_ZuaDun")]
	BufCategory_ZuaDun = 401004,
	[OriginalName("BufCategory_WeiHun")]
	BufCategory_WeiHun = 401005,
	[OriginalName("BufCategory_WeiDun")]
	BufCategory_WeiDun = 401006,
	[OriginalName("BufCategory_ZuZhouHunDun")]
	BufCategory_ZuZhouHunDun = 401007,
	[OriginalName("BufCategory_ZuZhouHuo")]
	BufCategory_ZuZhouHuo = 401008,
	[OriginalName("BufCategory_ZuZhouBing")]
	BufCategory_ZuZhouBing = 401009,
	[OriginalName("BufCategory_ZuZhouLei")]
	BufCategory_ZuZhouLei = 401010,
	[OriginalName("BufCategory_BeHit")]
	BufCategory_BeHit = 410001,
	[OriginalName("BufCategory_HSQSGZ")]
	BufCategory_HSQSGZ = 989999,
	[OriginalName("BufCategory_Taunt")]
	BufCategory_Taunt = 990000,
	[OriginalName("BufCategory_DivineShield")]
	BufCategory_DivineShield = 990001,
	[OriginalName("BufCategory_HSJJ")]
	BufCategory_HSJJ = 990002,
	[OriginalName("BufCategory_Stealth")]
	BufCategory_Stealth = 990003,
	[OriginalName("BufCategory_HSJFY")]
	BufCategory_HSJFY = 991081,
	[OriginalName("BufCategory_YuanZeng")]
	BufCategory_YuanZeng = 108100,
	[OriginalName("BufCategory_GiftCD1")]
	BufCategory_GiftCD1 = 108101,
	[OriginalName("BufCategory_LuWenSheng")]
	BufCategory_LuWenSheng = 108000,
	[OriginalName("BufCategory_SheYing")]
	BufCategory_SheYing = 108001,
	[OriginalName("BufCategory_1083Attack")]
	BufCategory_1083Attack = 108302,
	[OriginalName("BufCategory_1083Defend")]
	BufCategory_1083Defend = 108303,
	[OriginalName("BufCategory_Wu")]
	BufCategory_Wu = 115301,
	[OriginalName("BufCategory_Juan")]
	BufCategory_Juan = 115302,
	[OriginalName("BufCategory_Yi")]
	BufCategory_Yi = 115303,
	[OriginalName("BufCategory_XinJian")]
	BufCategory_XinJian = 115304,
	[OriginalName("BufCategory_JianDao")]
	BufCategory_JianDao = 115305,
	[OriginalName("BufCategory_PoZhan")]
	BufCategory_PoZhan = 115306,
	[OriginalName("BufCategory_JuePo")]
	BufCategory_JuePo = 115307,
	[OriginalName("BufCategory_TianXuan")]
	BufCategory_TianXuan = 115308,
	[OriginalName("BufCategory_PoMo")]
	BufCategory_PoMo = 115309,
	[OriginalName("BufCategory_YuJian")]
	BufCategory_YuJian = 115310,
	[OriginalName("BufCategory_SanYan")]
	BufCategory_SanYan = 115311,
	[OriginalName("BufCategory_Reuse")]
	BufCategory_Reuse = 115312,
	[OriginalName("BufCategory_FirstCD")]
	BufCategory_FirstCD = 115313,
	[OriginalName("BufCategory_Mythical")]
	BufCategory_Mythical = 116001,
	[OriginalName("BufCategory_WuKong")]
	BufCategory_WuKong = 202100,
	[OriginalName("BufCategory_HaoMao")]
	BufCategory_HaoMao = 202101,
	[OriginalName("BufCategory_WuKong1")]
	BufCategory_WuKong1 = 202102,
	[OriginalName("BufCategory_WuKong2")]
	BufCategory_WuKong2 = 202103,
	[OriginalName("BufCategory_WuKong3")]
	BufCategory_WuKong3 = 202104,
	[OriginalName("BufCategory_DouZhan")]
	BufCategory_DouZhan = 202105,
	[OriginalName("BufCategory_ShenWei")]
	BufCategory_ShenWei = 202106,
	[OriginalName("BufCategory_WuKongBianShen")]
	BufCategory_WuKongBianShen = 202107,
	[OriginalName("BufCategory_2022HuaXing")]
	BufCategory_2022HuaXing = 202201,
	[OriginalName("BufCategory_HSSilence")]
	BufCategory_HSSilence = 994400,
	[OriginalName("BufCategory_BoXunYuJieYD")]
	BufCategory_BoXunYuJieYD = 400101,
	[OriginalName("BufCategory_BoXunYuJieWD")]
	BufCategory_BoXunYuJieWD = 400102,
	[OriginalName("BufCategory_QiQingDuanMing")]
	BufCategory_QiQingDuanMing = 400103,
	[OriginalName("BufCategory_GuiWangHua")]
	BufCategory_GuiWangHua = 400111,
	[OriginalName("BufCategory_BanMingQiang")]
	BufCategory_BanMingQiang = 106001,
	[OriginalName("BufCategory_xygbj")]
	BufCategory_xygbj = 440000,
	[OriginalName("BufCategory_GuiZhaoCD")]
	BufCategory_GuiZhaoCD = 106002,
	[OriginalName("BufCategory_1084AnMing")]
	BufCategory_1084AnMing = 108401,
	[OriginalName("BufCategory_SangranDuiyou")]
	BufCategory_SangranDuiyou = 108501,
	[OriginalName("BufCategory_SangranDiren")]
	BufCategory_SangranDiren = 108502,
	[OriginalName("BufCategory_SangranOne")]
	BufCategory_SangranOne = 108503,
	[OriginalName("BufCategory_SangranTwo")]
	BufCategory_SangranTwo = 108504,
	[OriginalName("BufCategory_SangranThree")]
	BufCategory_SangranThree = 108505,
	[OriginalName("BufCategory_SRKKD")]
	BufCategory_SRKKD = 108506,
	[OriginalName("BufCategory_SRKSX")]
	BufCategory_SRKSX = 108507,
	[OriginalName("BufCategory_JiangLing")]
	BufCategory_JiangLing = 108508,
	[OriginalName("BufCategory_TuTengExisted")]
	BufCategory_TuTengExisted = 108509,
	[OriginalName("BufCategory_TuTeng3C")]
	BufCategory_TuTeng3C = 108510,
	[OriginalName("BufCategory_XuHuanXingTi")]
	BufCategory_XuHuanXingTi = 108511,
	[OriginalName("BufCategory_SangRanHuwei1")]
	BufCategory_SangRanHuwei1 = 108512,
	[OriginalName("BufCategory_SangRanHuwei2")]
	BufCategory_SangRanHuwei2 = 108513,
	[OriginalName("BufCategory_SangRanHuwei3")]
	BufCategory_SangRanHuwei3 = 108514,
	[OriginalName("BufCategory_SangRan14Star")]
	BufCategory_SangRan14Star = 108515,
	[OriginalName("BufCategory_SangRan56Star")]
	BufCategory_SangRan56Star = 108516,
	[OriginalName("BufCategory_ChiMingYe71")]
	BufCategory_ChiMingYe71 = 109301,
	[OriginalName("BufCategory_DeleAura71")]
	BufCategory_DeleAura71 = 109302,
	[OriginalName("BufCategory_DeleFan71")]
	BufCategory_DeleFan71 = 109303,
	[OriginalName("BufCategory_LQSMark")]
	BufCategory_LQSMark = 109401,
	[OriginalName("BufCategory_LQSFMark")]
	BufCategory_LQSFMark = 109402,
	[OriginalName("BufCategory_ColdAir")]
	BufCategory_ColdAir = 109403,
	[OriginalName("BufCategory_Frozen")]
	BufCategory_Frozen = 109404,
	[OriginalName("BufCategory_73Cold")]
	BufCategory_73Cold = 109405,
	[OriginalName("BufCategory_73Mark")]
	BufCategory_73Mark = 109406,
	[OriginalName("BufCategory_73Mark2")]
	BufCategory_73Mark2 = 109407,
	[OriginalName("BufCategory_73Mark3")]
	BufCategory_73Mark3 = 109408,
	[OriginalName("BufCategory_YinMaSecret")]
	BufCategory_YinMaSecret = 450000,
	[OriginalName("BufCategory_HSdsxj")]
	BufCategory_HSdsxj = 450001,
	[OriginalName("BufCategory_HSydyg")]
	BufCategory_HSydyg = 450002,
	[OriginalName("BufCategory_HSyjsxj")]
	BufCategory_HSyjsxj = 450003,
	[OriginalName("BufCategory_CopySkillNotInherit")]
	BufCategory_CopySkillNotInherit = 450004,
	[OriginalName("BufCategory_CopySkillBufDelete")]
	BufCategory_CopySkillBufDelete = 450005,
	[OriginalName("BufCategory_BaiShen")]
	BufCategory_BaiShen = 108517,
	[OriginalName("BufCategory_JiangLingImmune")]
	BufCategory_JiangLingImmune = 108518,
	[OriginalName("BufCategory_SkyLock1")]
	BufCategory_SkyLock1 = 150102,
	[OriginalName("BufCategory_SkyLock2")]
	BufCategory_SkyLock2 = 150103,
	[OriginalName("BufCategory_SkyLockFinal")]
	BufCategory_SkyLockFinal = 150104,
	[OriginalName("BufCategory_1086Feather")]
	BufCategory_1086Feather = 108601,
	[OriginalName("BufCategory_1086Wind")]
	BufCategory_1086Wind = 108602,
	[OriginalName("BufCategory_MoonYin")]
	BufCategory_MoonYin = 115401,
	[OriginalName("BufCategory_MoonYang")]
	BufCategory_MoonYang = 115402,
	[OriginalName("BufCategory_XianShenZhen")]
	BufCategory_XianShenZhen = 108519,
	[OriginalName("BufCategory_ShadowGrid2")]
	BufCategory_ShadowGrid2 = 115403,
	[OriginalName("BufCategory_YinJi")]
	BufCategory_YinJi = 115404,
	[OriginalName("BufCategory_MingYueZengShang")]
	BufCategory_MingYueZengShang = 115405,
	[OriginalName("BufCategory_MingyueMianShang")]
	BufCategory_MingyueMianShang = 115406,
	[OriginalName("BufCategory_YinYang")]
	BufCategory_YinYang = 115407,
	[OriginalName("BufCategory_SoulBullet")]
	BufCategory_SoulBullet = 115701,
	[OriginalName("BufCategory_OverHeat")]
	BufCategory_OverHeat = 115702,
	[OriginalName("BufCategory_Temp1157")]
	BufCategory_Temp1157 = 115703,
	[OriginalName("BufCategory_Temp115702")]
	BufCategory_Temp115702 = 115704,
	[OriginalName("BufCategory_Temp115703")]
	BufCategory_Temp115703 = 115705,
	[OriginalName("BufCategory_SangranSan1")]
	BufCategory_SangranSan1 = 108520,
	[OriginalName("BufCategory_SangranSan2")]
	BufCategory_SangranSan2 = 108521,
	[OriginalName("BufCategory_SangranSan3")]
	BufCategory_SangranSan3 = 108522,
	[OriginalName("BufCategory_TianNeng")]
	BufCategory_TianNeng = 115408,
	[OriginalName("BufCategory_ChenZhang")]
	BufCategory_ChenZhang = 470001,
	[OriginalName("BufCategory_BoXunXuYing")]
	BufCategory_BoXunXuYing = 470010,
	[OriginalName("BufCategory_RenHun")]
	BufCategory_RenHun = 250001,
	[OriginalName("BufCategory_YaoHun")]
	BufCategory_YaoHun = 250002,
	[OriginalName("BufCategory_TianHua")]
	BufCategory_TianHua = 250003,
	[OriginalName("BufCategory_ShuangHun")]
	BufCategory_ShuangHun = 250004,
	[OriginalName("BufCategory_RenYaoCd")]
	BufCategory_RenYaoCd = 250005,
	[OriginalName("BufCategory_ShanHeTu")]
	BufCategory_ShanHeTu = 250006,
	[OriginalName("BufCategory_YinLing")]
	BufCategory_YinLing = 250007,
	[OriginalName("BufCategory_WuKongCopyImmune")]
	BufCategory_WuKongCopyImmune = 250008,
	[OriginalName("BufCategory_ZhuLingTuiSan")]
	BufCategory_ZhuLingTuiSan = 250009,
	[OriginalName("BufCategory_ShanHeTuMianYi")]
	BufCategory_ShanHeTuMianYi = 250010,
	[OriginalName("BufCategory_TianNengBiaoXian")]
	BufCategory_TianNengBiaoXian = 115409,
	[OriginalName("BufCategory_1088ChunDiao")]
	BufCategory_1088ChunDiao = 108800,
	[OriginalName("BufCategory_1088BiDiao")]
	BufCategory_1088BiDiao = 108801,
	[OriginalName("BufCategory_1088Get")]
	BufCategory_1088Get = 108802,
	[OriginalName("BufCategory_FeiyanBounce")]
	BufCategory_FeiyanBounce = 108701,
	[OriginalName("BufCategory_1087NoRemove")]
	BufCategory_1087NoRemove = 108702,
	[OriginalName("BufCategory_1087QiShou")]
	BufCategory_1087QiShou = 108703,
	[OriginalName("BufCategory_1087ShenBin")]
	BufCategory_1087ShenBin = 108704,
	[OriginalName("BufCategory_FireTag")]
	BufCategory_FireTag = 2406011,
	[OriginalName("BufCategory_IceTag")]
	BufCategory_IceTag = 2406012,
	[OriginalName("BufCategory_ElectricityTag")]
	BufCategory_ElectricityTag = 2406013,
	[OriginalName("BufCategory_ElectricitySpider")]
	BufCategory_ElectricitySpider = 2406014,
	[OriginalName("BufCategory_FireSpider")]
	BufCategory_FireSpider = 2406015,
	[OriginalName("BufCategory_IceSpider")]
	BufCategory_IceSpider = 2406016,
	[OriginalName("BufCategory_ElectricityHehao")]
	BufCategory_ElectricityHehao = 2406017,
	[OriginalName("BufCategory_FireHehao")]
	BufCategory_FireHehao = 2406018,
	[OriginalName("BufCategory_IceHehao")]
	BufCategory_IceHehao = 2406019,
	[OriginalName("BufCategory_ElectricityWugui")]
	BufCategory_ElectricityWugui = 2406020,
	[OriginalName("BufCategory_FireWugui")]
	BufCategory_FireWugui = 2406021,
	[OriginalName("BufCategory_IceWugui")]
	BufCategory_IceWugui = 2406022,
	[OriginalName("BufCategory_JiuQi")]
	BufCategory_JiuQi = 2406023,
	[OriginalName("BufCategory_ZuiJiu")]
	BufCategory_ZuiJiu = 2406024,
	[OriginalName("BufCategory_LanZui")]
	BufCategory_LanZui = 2406025,
	[OriginalName("BufCategory_FireMan")]
	BufCategory_FireMan = 2406026,
	[OriginalName("BufCategory_IceMan")]
	BufCategory_IceMan = 2406027,
	[OriginalName("BufCategory_ElectricityMan")]
	BufCategory_ElectricityMan = 2406028,
	[OriginalName("BufCategory_JiGuanShou")]
	BufCategory_JiGuanShou = 2406029,
	[OriginalName("BufCategory_Spider")]
	BufCategory_Spider = 2406030,
	[OriginalName("BufCategory_HeHao")]
	BufCategory_HeHao = 2406031,
	[OriginalName("BufCategory_WuGui1")]
	BufCategory_WuGui1 = 2406032,
	[OriginalName("BufCategory_WuGuiBoss")]
	BufCategory_WuGuiBoss = 2406033,
	[OriginalName("BufCategory_HurtA")]
	BufCategory_HurtA = 2406034,
	[OriginalName("BufCategory_HurtB")]
	BufCategory_HurtB = 2406035,
	[OriginalName("BufCategory_FireHammer")]
	BufCategory_FireHammer = 2406036,
	[OriginalName("BufCategory_FireShield")]
	BufCategory_FireShield = 2406037,
	[OriginalName("BufCategory_IceShield")]
	BufCategory_IceShield = 2406038,
	[OriginalName("BufCategory_SpiderNpc")]
	BufCategory_SpiderNpc = 2406039,
	[OriginalName("BufCategory_LingJianLicense")]
	BufCategory_LingJianLicense = 2406040,
	[OriginalName("BufCategory_FireTag2")]
	BufCategory_FireTag2 = 2406041,
	[OriginalName("BufCategory_IceTag2")]
	BufCategory_IceTag2 = 2406042,
	[OriginalName("BufCategory_ElectricityTag2")]
	BufCategory_ElectricityTag2 = 2406043,
	[OriginalName("BufCategory_2026YouFang")]
	BufCategory_2026YouFang = 202601,
	[OriginalName("BufCategory_2026DiFang")]
	BufCategory_2026DiFang = 202602,
	[OriginalName("BufCategory_2026SanGe")]
	BufCategory_2026SanGe = 202603,
	[OriginalName("BufCategory_2026ChangLiu")]
	BufCategory_2026ChangLiu = 202604,
	[OriginalName("BufCategory_2026ChangMing")]
	BufCategory_2026ChangMing = 202605,
	[OriginalName("BufCategory_2026GuBu")]
	BufCategory_2026GuBu = 202606,
	[OriginalName("BufCategory_FuJin")]
	BufCategory_FuJin = 202402,
	[OriginalName("BufCategory_HuangZhao")]
	BufCategory_HuangZhao = 202403,
	[OriginalName("BufCategory_YangJian")]
	BufCategory_YangJian = 202404,
	[OriginalName("BufCategory_XiaoTianQuan")]
	BufCategory_XiaoTianQuan = 202405,
	[OriginalName("BufCategory_ShaYu")]
	BufCategory_ShaYu = 202406,
	[OriginalName("BufCategory_NoShaYu")]
	BufCategory_NoShaYu = 202408,
	[OriginalName("BufCategory_HaveShaYu")]
	BufCategory_HaveShaYu = 202409,
	[OriginalName("BufCategory_XiaoTianQuan2")]
	BufCategory_XiaoTianQuan2 = 202410,
	[OriginalName("BufCategory_HaveHuangZhao")]
	BufCategory_HaveHuangZhao = 202411,
	[OriginalName("BufCategory_YangJianBiaoJi")]
	BufCategory_YangJianBiaoJi = 202412,
	[OriginalName("BufCategory_WangHuanJia")]
	BufCategory_WangHuanJia = 202607,
	[OriginalName("BufCategory_WangHuanZhou")]
	BufCategory_WangHuanZhou = 202608,
	[OriginalName("BufCategory_ShadowGrid3")]
	BufCategory_ShadowGrid3 = 202609,
	[OriginalName("BufCategory_KuangReBiaoJi")]
	BufCategory_KuangReBiaoJi = 202610,
	[OriginalName("BufCategory_ZhaoShi")]
	BufCategory_ZhaoShi = 202611,
	[OriginalName("BufCategory_WangHuanTanshe")]
	BufCategory_WangHuanTanshe = 202612,
	[OriginalName("BufCategory_ZiQi1")]
	BufCategory_ZiQi1 = 109001,
	[OriginalName("BufCategory_ZiQi2")]
	BufCategory_ZiQi2 = 109002,
	[OriginalName("BufCategory_1089JinHua")]
	BufCategory_1089JinHua = 108901,
	[OriginalName("BufCategory_1089Pinghun")]
	BufCategory_1089Pinghun = 108902,
	[OriginalName("BufCategory_1057GuiYi3C")]
	BufCategory_1057GuiYi3C = 105711,
	[OriginalName("BufCategory_yuqingbiaoji")]
	BufCategory_yuqingbiaoji = 105712,
	[OriginalName("BufCategory_YeZhaoPu")]
	BufCategory_YeZhaoPu = 108903,
	[OriginalName("BufCategory_YeZhaoHan")]
	BufCategory_YeZhaoHan = 108904,
	[OriginalName("BufCategory_YeZhaoMi")]
	BufCategory_YeZhaoMi = 108905,
	[OriginalName("BufCategory_PoYe")]
	BufCategory_PoYe = 108906,
	[OriginalName("BufCategory_1500HunJia")]
	BufCategory_1500HunJia = 150001,
	[OriginalName("BufCategory_1500RongGu")]
	BufCategory_1500RongGu = 150002,
	[OriginalName("BufCategory_1091BinSi")]
	BufCategory_1091BinSi = 109101,
	[OriginalName("BufCategory_AnHui")]
	BufCategory_AnHui = 109102,
	[OriginalName("BufCategory_Mogu52")]
	BufCategory_Mogu52 = 2410071,
	[OriginalName("BufCategory_MoguHudun52")]
	BufCategory_MoguHudun52 = 2410072,
	[OriginalName("BufCategory_fenshen52")]
	BufCategory_fenshen52 = 2410073,
	[OriginalName("BufCategory_MangPi52")]
	BufCategory_MangPi52 = 2410074,
	[OriginalName("BufCategory_Wushang52")]
	BufCategory_Wushang52 = 2410075,
	[OriginalName("BufCategory_Buju52")]
	BufCategory_Buju52 = 2410076,
	[OriginalName("BufCategory_YaoJiang")]
	BufCategory_YaoJiang = 752013120,
	[OriginalName("BufCategory_YaoJiang2")]
	BufCategory_YaoJiang2 = 752013122,
	[OriginalName("BufCategory_huanxiang53")]
	BufCategory_huanxiang53 = 763154530,
	[OriginalName("BufCategory_MoZhiYuan")]
	BufCategory_MoZhiYuan = 759200020,
	[OriginalName("BufCategory_HanSha")]
	BufCategory_HanSha = 2410077,
	[OriginalName("BufCategory_HanShuang52")]
	BufCategory_HanShuang52 = 2410078,
	[OriginalName("BufCategory_HuaYu54")]
	BufCategory_HuaYu54 = 108201,
	[OriginalName("BufCategory_Leiji54")]
	BufCategory_Leiji54 = 108202,
	[OriginalName("BufCategory_WanJian54")]
	BufCategory_WanJian54 = 763155330,
	[OriginalName("BufCategory_SaijiTishen")]
	BufCategory_SaijiTishen = 763155026,
	[OriginalName("BufCategory_SaijiTishen2")]
	BufCategory_SaijiTishen2 = 763155027,
	[OriginalName("BufCategory_55jianyin")]
	BufCategory_55jianyin = 763156303,
	[OriginalName("BufCategory_55jianqi")]
	BufCategory_55jianqi = 763156308,
	[OriginalName("BufCategory_55yechi")]
	BufCategory_55yechi = 763156105,
	[OriginalName("BufCategory_TempSkill")]
	BufCategory_TempSkill = 763154900,
	[OriginalName("BufCategory_55zhumingjian")]
	BufCategory_55zhumingjian = 763156229,
	[OriginalName("BufCategory_55shuijing")]
	BufCategory_55shuijing = 763156230,
	[OriginalName("BufCategory_55yujian")]
	BufCategory_55yujian = 115005,
	[OriginalName("BufCategory_YuanMu")]
	BufCategory_YuanMu = 763156787,
	[OriginalName("BufCategory_XuLiYiJi")]
	BufCategory_XuLiYiJi = 763156823,
	[OriginalName("BufCategory_CanHun1")]
	BufCategory_CanHun1 = 763157011,
	[OriginalName("BufCategory_CanHun2")]
	BufCategory_CanHun2 = 763157012,
	[OriginalName("BufCategory_CanHun3")]
	BufCategory_CanHun3 = 763157016,
	[OriginalName("BufCategory_CanHun0")]
	BufCategory_CanHun0 = 763157000,
	[OriginalName("BufCategory_JianShi56")]
	BufCategory_JianShi56 = 763157001,
	[OriginalName("BufCategory_ShenGuangJian")]
	BufCategory_ShenGuangJian = 763157002,
	[OriginalName("BufCategory_ZaiDongMiBao")]
	BufCategory_ZaiDongMiBao = 763156879,
	[OriginalName("BufCategory_BoJiao")]
	BufCategory_BoJiao = 763157155,
	[OriginalName("BufCategory_GuoFengZaiDong")]
	BufCategory_GuoFengZaiDong = 763156942,
	[OriginalName("BufCategory_57yaoqi")]
	BufCategory_57yaoqi = 2410080,
	[OriginalName("BufCategory_57xuehun")]
	BufCategory_57xuehun = 2410081,
	[OriginalName("BufCategory_57shenzhu")]
	BufCategory_57shenzhu = 2410082,
	[OriginalName("BufCategory_57huima")]
	BufCategory_57huima = 2410083,
	[OriginalName("BufCategory_57du")]
	BufCategory_57du = 2410084,
	[OriginalName("BufCategory_57yaojiang")]
	BufCategory_57yaojiang = 2410085,
	[OriginalName("BufCategory_57chimo")]
	BufCategory_57chimo = 2410086,
	[OriginalName("BufCategory_57wanghuan")]
	BufCategory_57wanghuan = 2410087,
	[OriginalName("BufCategory_57miansi")]
	BufCategory_57miansi = 763158393,
	[OriginalName("BufCategory_RuMeng")]
	BufCategory_RuMeng = 115501,
	[OriginalName("BufCategory_ChenMian")]
	BufCategory_ChenMian = 115502,
	[OriginalName("BufCategory_KunJuan")]
	BufCategory_KunJuan = 115503,
	[OriginalName("BufCategory_RuMengZhuan")]
	BufCategory_RuMengZhuan = 115505,
	[OriginalName("BufCategory_BeiZhan")]
	BufCategory_BeiZhan = 721600234,
	[OriginalName("BufCategory_58huershenbin")]
	BufCategory_58huershenbin = 115601,
	[OriginalName("BufCategory_58huercifu")]
	BufCategory_58huercifu = 115602,
	[OriginalName("BufCategory_59hudun")]
	BufCategory_59hudun = 763159200,
	[OriginalName("BufCategory_59lingyu")]
	BufCategory_59lingyu = 763159201,
	[OriginalName("BufCategory_59tuluo")]
	BufCategory_59tuluo = 763159251,
	[OriginalName("BufCategory_59fengxi")]
	BufCategory_59fengxi = 763159256,
	[OriginalName("BufCategory_XingJianGu59")]
	BufCategory_XingJianGu59 = 250601,
	[OriginalName("BufCategory_XSXingJianGu59")]
	BufCategory_XSXingJianGu59 = 250602,
	[OriginalName("BufCategory_JianShi59")]
	BufCategory_JianShi59 = 250603,
	[OriginalName("BufCategory_CangFeng59")]
	BufCategory_CangFeng59 = 250604,
	[OriginalName("BufCategory_TianShuang59")]
	BufCategory_TianShuang59 = 250605,
	[OriginalName("BufCategory_XiFeng59")]
	BufCategory_XiFeng59 = 250606,
	[OriginalName("BufCategory_PanDing59")]
	BufCategory_PanDing59 = 250607,
	[OriginalName("BufCategory_GuYun59")]
	BufCategory_GuYun59 = 250608,
	[OriginalName("BufCategory_NvXing59")]
	BufCategory_NvXing59 = 250609,
	[OriginalName("BufCategory_LianXiangYi59")]
	BufCategory_LianXiangYi59 = 250610,
	[OriginalName("BufCategory_SuoJingHong59")]
	BufCategory_SuoJingHong59 = 250611,
	[OriginalName("BufCategory_ShiMu")]
	BufCategory_ShiMu = 140201,
	[OriginalName("BufCategory_JinGui")]
	BufCategory_JinGui = 140202,
	[OriginalName("BufCategory_JuShen")]
	BufCategory_JuShen = 140203,
	[OriginalName("BufCategory_JiDuWeapon")]
	BufCategory_JiDuWeapon = 140204,
	[OriginalName("BufCategory_3C1402")]
	BufCategory_3C1402 = 140205,
	[OriginalName("BufCategory_3C14022")]
	BufCategory_3C14022 = 140206,
	[OriginalName("BufCategory_JuShenReduce")]
	BufCategory_JuShenReduce = 140207,
	[OriginalName("BufCategory_ShiMuHuiFu")]
	BufCategory_ShiMuHuiFu = 140208,
	[OriginalName("BufCategory_JuShenAttack")]
	BufCategory_JuShenAttack = 140209,
	[OriginalName("BufCategory_JuShenMianYi")]
	BufCategory_JuShenMianYi = 140210,
	[OriginalName("BufCategory_JuShen3")]
	BufCategory_JuShen3 = 140211,
	[OriginalName("BufCategory_60youhen")]
	BufCategory_60youhen = 122601,
	[OriginalName("BufCategory_60fengjie")]
	BufCategory_60fengjie = 122602,
	[OriginalName("BufCategory_60xiahoubiaoji")]
	BufCategory_60xiahoubiaoji = 122603,
	[OriginalName("BufCategory_60kurong")]
	BufCategory_60kurong = 122604,
	[OriginalName("BufCategory_60kurongA")]
	BufCategory_60kurongA = 122605,
	[OriginalName("BufCategory_60kurongB")]
	BufCategory_60kurongB = 122606,
	[OriginalName("BufCategory_60kunshan")]
	BufCategory_60kunshan = 751345083,
	[OriginalName("BufCategory_1500YouJiLuZhaoYi")]
	BufCategory_1500YouJiLuZhaoYi = 150003,
	[OriginalName("BufCategory_TanYing")]
	BufCategory_TanYing = 150004,
	[OriginalName("BufCategory_TanYingAura")]
	BufCategory_TanYingAura = 150005,
	[OriginalName("BufCategory_TanYingExtra")]
	BufCategory_TanYingExtra = 150006,
	[OriginalName("BufCategory_YeWuLingLevel")]
	BufCategory_YeWuLingLevel = 150007,
	[OriginalName("BufCategory_SelfCoverYouxia")]
	BufCategory_SelfCoverYouxia = 122607,
	[OriginalName("BufCategory_70Zong")]
	BufCategory_70Zong = 122701,
	[OriginalName("BufCategory_70Heng")]
	BufCategory_70Heng = 122702,
	[OriginalName("BufCategory_MingGuangTriggerGarrisonAttack")]
	BufCategory_MingGuangTriggerGarrisonAttack = 122703,
	[OriginalName("BufCategory_JianHneg")]
	BufCategory_JianHneg = 122704,
	[OriginalName("BufCategory_MingGuangJianSheng")]
	BufCategory_MingGuangJianSheng = 122705,
	[OriginalName("BufCategory_CanSummon70")]
	BufCategory_CanSummon70 = 122706,
	[OriginalName("BufCategory_70Xianshi")]
	BufCategory_70Xianshi = 122707,
	[OriginalName("BufCategory_ChangeSaber70")]
	BufCategory_ChangeSaber70 = 122708,
	[OriginalName("BufCategory_70ChangeForm")]
	BufCategory_70ChangeForm = 122709,
	[OriginalName("BufCategory_DieWu61")]
	BufCategory_DieWu61 = 115801,
	[OriginalName("BufCategory_YouJie")]
	BufCategory_YouJie = 115802,
	[OriginalName("BufCategory_FuXinDuoXiang61")]
	BufCategory_FuXinDuoXiang61 = 115803,
	[OriginalName("BufCategory_SiYin61")]
	BufCategory_SiYin61 = 115804,
	[OriginalName("BufCategory_BianShen61")]
	BufCategory_BianShen61 = 115805,
	[OriginalName("BufCategory_ZhuoJiu")]
	BufCategory_ZhuoJiu = 202701,
	[OriginalName("BufCategory_ZuiShi")]
	BufCategory_ZuiShi = 202702,
	[OriginalName("BufCategory_ShiXian")]
	BufCategory_ShiXian = 202703,
	[OriginalName("BufCategory_NoAttack2027")]
	BufCategory_NoAttack2027 = 202704,
	[OriginalName("BufCategory_LiBaiChuanRen")]
	BufCategory_LiBaiChuanRen = 202705,
	[OriginalName("BufCategory_ShenCang")]
	BufCategory_ShenCang = 202706,
	[OriginalName("BufCategory_QianLi")]
	BufCategory_QianLi = 202707,
	[OriginalName("BufCategory_ZuiShiCount")]
	BufCategory_ZuiShiCount = 202708,
	[OriginalName("BufCategory_NoShiJing")]
	BufCategory_NoShiJing = 202709,
	[OriginalName("BufCategory_ShengDeng")]
	BufCategory_ShengDeng = 742407121,
	[OriginalName("BufCategory_YuanPan")]
	BufCategory_YuanPan = 742407147,
	[OriginalName("BufCategory_PoHun")]
	BufCategory_PoHun = 742407122,
	[OriginalName("BufCategory_OB62shangyuanshenbing")]
	BufCategory_OB62shangyuanshenbing = 202801,
	[OriginalName("BufCategory_62qingluhua")]
	BufCategory_62qingluhua = 202802,
	[OriginalName("BufCategory_62lvshangshuang")]
	BufCategory_62lvshangshuang = 202803,
	[OriginalName("BufCategory_62xiegong")]
	BufCategory_62xiegong = 202804,
	[OriginalName("BufCategory_62yungeduan")]
	BufCategory_62yungeduan = 202805,
	[OriginalName("BufCategory_62bingbao")]
	BufCategory_62bingbao = 202806,
	[OriginalName("BufCategory_Tipsy")]
	BufCategory_Tipsy = 763162210,
	[OriginalName("BufCategory_62cunqiandai")]
	BufCategory_62cunqiandai = 763155044,
	[OriginalName("BufCategory_62qiandai")]
	BufCategory_62qiandai = 763155045,
	[OriginalName("BufCategory_Cheers")]
	BufCategory_Cheers = 763162242,
	[OriginalName("BufCategory_FeiChi")]
	BufCategory_FeiChi = 250700,
	[OriginalName("BufCategory_ChiCheng")]
	BufCategory_ChiCheng = 250701,
	[OriginalName("BufCategory_XiaoQi3")]
	BufCategory_XiaoQi3 = 250702,
	[OriginalName("BufCategory_XiaMa")]
	BufCategory_XiaMa = 250703,
	[OriginalName("BufCategory_AnYaoYangHuan")]
	BufCategory_AnYaoYangHuan = 250704,
	[OriginalName("BufCategory_63zhushi")]
	BufCategory_63zhushi = 763151110,
	[OriginalName("BufCategory_63shetong")]
	BufCategory_63shetong = 763151130,
	[OriginalName("BufCategory_63jianghua")]
	BufCategory_63jianghua = 763151135,
	[OriginalName("BufCategory_63zhushicengshu")]
	BufCategory_63zhushicengshu = 763151108,
	[OriginalName("BufCategory_63ningshi")]
	BufCategory_63ningshi = 763151312,
	[OriginalName("BufCategory_63zizhong")]
	BufCategory_63zizhong = 763201220,
	[OriginalName("BufCategory_63zhushicengshuReal")]
	BufCategory_63zhushicengshuReal = 763151097,
	[OriginalName("BufCategory_63Jixiepower")]
	BufCategory_63Jixiepower = 763201420,
	[OriginalName("BufCategory_64zaidong")]
	BufCategory_64zaidong = 115901,
	[OriginalName("BufCategory_ob64Revive")]
	BufCategory_ob64Revive = 763201600,
	[OriginalName("BufCategory_OB64Flag")]
	BufCategory_OB64Flag = 763201660,
	[OriginalName("BufCategory_64wanghuan")]
	BufCategory_64wanghuan = 763162399,
	[OriginalName("BufCategory_65miejian")]
	BufCategory_65miejian = 140301,
	[OriginalName("BufCategory_65fenjie")]
	BufCategory_65fenjie = 140302,
	[OriginalName("BufCategory_65chuanyue")]
	BufCategory_65chuanyue = 140303,
	[OriginalName("BufCategory_XiuGuang")]
	BufCategory_XiuGuang = 150401,
	[OriginalName("BufCategory_XiuAn")]
	BufCategory_XiuAn = 150402,
	[OriginalName("BufCategory_XiuYou")]
	BufCategory_XiuYou = 150403,
	[OriginalName("BufCategory_MoXiuCount")]
	BufCategory_MoXiuCount = 150404,
	[OriginalName("BufCategory_SongJu")]
	BufCategory_SongJu = 150405,
	[OriginalName("BufCategory_MoXiuTriggerGarrisonAttack")]
	BufCategory_MoXiuTriggerGarrisonAttack = 150406,
	[OriginalName("BufCategory_MoXiuCount2")]
	BufCategory_MoXiuCount2 = 150407,
	[OriginalName("BufCategory_MoXiuShuYuan")]
	BufCategory_MoXiuShuYuan = 150408,
	[OriginalName("BufCategory_NoAttack1504")]
	BufCategory_NoAttack1504 = 150409,
	[OriginalName("BufCategory_65Killed")]
	BufCategory_65Killed = 763201951,
	[OriginalName("BufCategory_65Blood")]
	BufCategory_65Blood = 763201950,
	[OriginalName("BufCategory_65Hate")]
	BufCategory_65Hate = 763201990,
	[OriginalName("BufCategory_66Hanqianxiu")]
	BufCategory_66Hanqianxiu = 880121230,
	[OriginalName("BufCategory_LowLv66")]
	BufCategory_LowLv66 = 763162572,
	[OriginalName("BufCategory_HighLv66")]
	BufCategory_HighLv66 = 763162573,
	[OriginalName("BufCategory_LvUp66")]
	BufCategory_LvUp66 = 840000082,
	[OriginalName("BufCategory_DanYun66")]
	BufCategory_DanYun66 = 840000091,
	[OriginalName("BufCategory_DanYunP66")]
	BufCategory_DanYunP66 = 840000092,
	[OriginalName("BufCategory_GodBless")]
	BufCategory_GodBless = 140400,
	[OriginalName("BufCategory_Shuanghu")]
	BufCategory_Shuanghu = 140401,
	[OriginalName("BufCategory_Huoyun")]
	BufCategory_Huoyun = 140402,
	[OriginalName("BufCategory_Leidong")]
	BufCategory_Leidong = 140403,
	[OriginalName("BufCategory_PXWeapon67")]
	BufCategory_PXWeapon67 = 763162940,
	[OriginalName("BufCategory_HeroWeapon67")]
	BufCategory_HeroWeapon67 = 763162930,
	[OriginalName("BufCategory_PXliandao67")]
	BufCategory_PXliandao67 = 763162941,
	[OriginalName("BufCategory_PXyue67")]
	BufCategory_PXyue67 = 763162942,
	[OriginalName("BufCategory_PXfeng67")]
	BufCategory_PXfeng67 = 763162943,
	[OriginalName("BufCategory_PXci67")]
	BufCategory_PXci67 = 763162944,
	[OriginalName("BufCategory_67boxunwofang")]
	BufCategory_67boxunwofang = 741073902,
	[OriginalName("BufCategory_67boxundifang")]
	BufCategory_67boxundifang = 741073903,
	[OriginalName("BufCategory_QiXingDeng")]
	BufCategory_QiXingDeng = 203100,
	[OriginalName("BufCategory_ShiQiUp")]
	BufCategory_ShiQiUp = 203101,
	[OriginalName("BufCategory_ShiQiDown")]
	BufCategory_ShiQiDown = 203102,
	[OriginalName("BufCategory_ZhuGeBaiLu")]
	BufCategory_ZhuGeBaiLu = 203103,
	[OriginalName("BufCategory_ZhuGeStandBy")]
	BufCategory_ZhuGeStandBy = 203104,
	[OriginalName("BufCategory_ZhuGeGuanXing")]
	BufCategory_ZhuGeGuanXing = 203105,
	[OriginalName("BufCategory_XuanTuBuCe")]
	BufCategory_XuanTuBuCe = 203106,
	[OriginalName("BufCategory_LianCeZhiHuo")]
	BufCategory_LianCeZhiHuo = 203107,
	[OriginalName("BufCategory_FengLing")]
	BufCategory_FengLing = 203108,
	[OriginalName("BufCategory_QiXingDengRevive")]
	BufCategory_QiXingDengRevive = 203109,
	[OriginalName("BufCategory_ZhengLian")]
	BufCategory_ZhengLian = 203200,
	[OriginalName("BufCategory_NiLian")]
	BufCategory_NiLian = 203201,
	[OriginalName("BufCategory_ZouHuoRuMo")]
	BufCategory_ZouHuoRuMo = 203202,
	[OriginalName("BufCategory_ShangShi")]
	BufCategory_ShangShi = 203203,
	[OriginalName("BufCategory_FengLi")]
	BufCategory_FengLi = 203204,
	[OriginalName("BufCategory_FengShu")]
	BufCategory_FengShu = 203205,
	[OriginalName("BufCategory_XueTongTiMing")]
	BufCategory_XueTongTiMing = 203300,
	[OriginalName("BufCategory_JiXi1")]
	BufCategory_JiXi1 = 203301,
	[OriginalName("BufCategory_JiXi2")]
	BufCategory_JiXi2 = 203302,
	[OriginalName("BufCategory_JiXi3")]
	BufCategory_JiXi3 = 203303,
	[OriginalName("BufCategory_JiXiZainXingDong")]
	BufCategory_JiXiZainXingDong = 203304,
	[OriginalName("BufCategory_NuoZhan")]
	BufCategory_NuoZhan = 203401,
	[OriginalName("BufCategory_GuiShenShaJing")]
	BufCategory_GuiShenShaJing = 203402,
	[OriginalName("BufCategory_GuiShenShaJingAreaCore")]
	BufCategory_GuiShenShaJingAreaCore = 203403,
	[OriginalName("BufCategory_LuBuPoQiCore")]
	BufCategory_LuBuPoQiCore = 203404,
	[OriginalName("BufCategory_LuBuSilentDismount")]
	BufCategory_LuBuSilentDismount = 203405,
	[OriginalName("BufCategory_LuBuChiTu")]
	BufCategory_LuBuChiTu = 203406,
	[OriginalName("BufCategory_LuBuCombatIdentity")]
	BufCategory_LuBuCombatIdentity = 203407,
	[OriginalName("BufCategory_GuiShenShaJingEnemyArea")]
	BufCategory_GuiShenShaJingEnemyArea = 203408,
	[OriginalName("BufCategory_GuanYu68")]
	BufCategory_GuanYu68 = 202901,
	[OriginalName("BufCategory_WeiZhen68")]
	BufCategory_WeiZhen68 = 202902,
	[OriginalName("BufCategory_68daoba1")]
	BufCategory_68daoba1 = 763202700,
	[OriginalName("BufCategory_68daoba2")]
	BufCategory_68daoba2 = 763202701,
	[OriginalName("BufCategory_Chushibiao")]
	BufCategory_Chushibiao = 751355149,
	[OriginalName("BufCategory_All")]
	BufCategory_All = 999999999,
	[OriginalName("BufCategory_68NoFlag")]
	BufCategory_68NoFlag = 763202550,
	[OriginalName("BufCategory_69Yaoyou")]
	BufCategory_69Yaoyou = 251001,
	[OriginalName("BufCategory_69gongji")]
	BufCategory_69gongji = 251002,
	[OriginalName("BufCategory_69laren")]
	BufCategory_69laren = 251003,
	[OriginalName("BufCategory_69tianqian")]
	BufCategory_69tianqian = 251004,
	[OriginalName("BufCategory_69shuxing3C")]
	BufCategory_69shuxing3C = 251005,
	[OriginalName("BufCategory_70shenji")]
	BufCategory_70shenji = 763203211,
	[OriginalName("BufCategory_70guiyi")]
	BufCategory_70guiyi = 763203226,
	[OriginalName("BufCategory_70zhiyan")]
	BufCategory_70zhiyan = 763203304,
	[OriginalName("BufCategory_70xiaohuandan")]
	BufCategory_70xiaohuandan = 763155080,
	[OriginalName("BufCategory_70chuanguo")]
	BufCategory_70chuanguo = 763203531,
	[OriginalName("BufCategory_70Aliang")]
	BufCategory_70Aliang = 763155111,
	[OriginalName("BufCategory_70jszaijihuo")]
	BufCategory_70jszaijihuo = 763203612,
	[OriginalName("BufCategory_71zhengji")]
	BufCategory_71zhengji = 763205001,
	[OriginalName("BufCategory_71fuji")]
	BufCategory_71fuji = 763205002,
	[OriginalName("BufCategory_71dianneng")]
	BufCategory_71dianneng = 763205003,
	[OriginalName("BufCategory_71Shufu")]
	BufCategory_71Shufu = 763205204,
	[OriginalName("BufCategory_71Wangnian")]
	BufCategory_71Wangnian = 763205250,
	[OriginalName("BufCategory_71Tank")]
	BufCategory_71Tank = 763205381,
	[OriginalName("BufCategory_71Shack")]
	BufCategory_71Shack = 763205380,
	[OriginalName("BufCategory_Full1")]
	BufCategory_Full1 = 763205428,
	[OriginalName("BufCategory_Full2")]
	BufCategory_Full2 = 763205429,
	[OriginalName("BufCategory_Full3")]
	BufCategory_Full3 = 763205430,
	[OriginalName("BufCategory_Full4")]
	BufCategory_Full4 = 763205431,
	[OriginalName("BufCategory_Full5")]
	BufCategory_Full5 = 763205432,
	[OriginalName("BufCategory_71qiyuzhishu")]
	BufCategory_71qiyuzhishu = 763204543,
	[OriginalName("BufCategory_72ZhenNi")]
	BufCategory_72ZhenNi = 763206390,
	[OriginalName("BufCategory_72Line")]
	BufCategory_72Line = 763206291,
	[OriginalName("BufCategory_72jianbing")]
	BufCategory_72jianbing = 203206,
	[OriginalName("BufCategory_liudaoNoDamage")]
	BufCategory_liudaoNoDamage = 763207022,
	[OriginalName("BufCategory_JiXiZaiXingDong")]
	BufCategory_JiXiZaiXingDong = 763207023,
	[OriginalName("BufCategory_73BSFP")]
	BufCategory_73BSFP = 763207210,
	[OriginalName("BufCategory_73WXLZ")]
	BufCategory_73WXLZ = 763207340,
	[OriginalName("BufCategory_73NoFemale")]
	BufCategory_73NoFemale = 763207820,
	[OriginalName("BufCategory_73BossandMon")]
	BufCategory_73BossandMon = 763207500,
	[OriginalName("BufCategory_EnclCaoQin")]
	BufCategory_EnclCaoQin = 741095901,
	[OriginalName("BufCategory_MieShi74")]
	BufCategory_MieShi74 = 763208222,
	[OriginalName("BufCategory_74ZhuMu")]
	BufCategory_74ZhuMu = 763208401,
	[OriginalName("BufCategory_74Weilie")]
	BufCategory_74Weilie = 109501,
	[OriginalName("BufCategory_Ob75TalismanExcludedParticipant")]
	BufCategory_Ob75TalismanExcludedParticipant = 763250412,
	[OriginalName("BufCategory_TalismanJiZhouQualifiedTarget")]
	BufCategory_TalismanJiZhouQualifiedTarget = 763250474,
	[OriginalName("BufCategory_Ob75BountyTalismanKillFlag")]
	BufCategory_Ob75BountyTalismanKillFlag = 763250722,
	[OriginalName("BufCategory_Ob75ShieldHitMark")]
	BufCategory_Ob75ShieldHitMark = 763250510,
	[OriginalName("BufCategory_Ob75ShieldMechanism")]
	BufCategory_Ob75ShieldMechanism = 763250512,
	[OriginalName("BufCategory_Ob75SoulOut")]
	BufCategory_Ob75SoulOut = 763250560,
	[OriginalName("BufCategory_75xueji")]
	BufCategory_75xueji = 763250582,
	[OriginalName("BufCategory_73YiShang")]
	BufCategory_73YiShang = 763207600,
	[OriginalName("BufCategory_75Qianzhi")]
	BufCategory_75Qianzhi = 763250720,
	[OriginalName("BufCategory_Qianzhi")]
	BufCategory_Qianzhi = 763250721,
	[OriginalName("BufCategory_Food50")]
	BufCategory_Food50 = 763208950,
	[OriginalName("BufCategory_Food51")]
	BufCategory_Food51 = 763208951
}
