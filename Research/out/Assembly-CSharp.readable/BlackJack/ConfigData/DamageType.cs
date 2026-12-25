using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum DamageType
{
	[OriginalName("DamageType_Physic")]
	DamageType_Physic,
	[OriginalName("DamageType_Magic")]
	DamageType_Magic,
	[OriginalName("DamageType_Absolute")]
	DamageType_Absolute,
	[OriginalName("DamageType_KillMe")]
	DamageType_KillMe
}
