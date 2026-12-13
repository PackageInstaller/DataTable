using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum XianJianArriveEffectType
{
	[OriginalName("XianJianArriveEffectType_Unknow")]
	XianJianArriveEffectType_Unknow,
	[OriginalName("XianJianArriveEffectType_NormalDead")]
	XianJianArriveEffectType_NormalDead,
	[OriginalName("XianJianArriveEffectType_AttackCrystal")]
	XianJianArriveEffectType_AttackCrystal
}
