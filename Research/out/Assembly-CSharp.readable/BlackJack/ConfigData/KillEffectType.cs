using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum KillEffectType
{
	[OriginalName("KillEffectType_Unknow")]
	KillEffectType_Unknow,
	[OriginalName("KillEffectType_Common")]
	KillEffectType_Common,
	[OriginalName("KillEffectType_Privilege")]
	KillEffectType_Privilege
}
