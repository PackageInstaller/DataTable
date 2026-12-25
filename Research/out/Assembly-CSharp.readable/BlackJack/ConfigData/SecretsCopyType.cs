using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SecretsCopyType
{
	[OriginalName("SecretsCopyType_None")]
	SecretsCopyType_None = 0,
	[OriginalName("SecretsCopyType_CreateLife")]
	SecretsCopyType_CreateLife = 100,
	[OriginalName("SecretsCopyType_SpiritLight")]
	SecretsCopyType_SpiritLight = 101,
	[OriginalName("SecretsCopyType_ArrestWarrant")]
	SecretsCopyType_ArrestWarrant = 102,
	[OriginalName("SecretsCopyType_ExpInstance")]
	SecretsCopyType_ExpInstance = 103,
	[OriginalName("SecretsCopyType_CaveRaid")]
	SecretsCopyType_CaveRaid = 301,
	[OriginalName("SecretsCopyType_JiuRuTower")]
	SecretsCopyType_JiuRuTower = 401,
	[OriginalName("SecretsCopyType_AbyssChallenge")]
	SecretsCopyType_AbyssChallenge = 501,
	[OriginalName("SecretsCopyType_SouShen")]
	SecretsCopyType_SouShen = 601,
	[OriginalName("SecretsCopyType_AbyssChallengeNewHard")]
	SecretsCopyType_AbyssChallengeNewHard = 701,
	[OriginalName("SecretsCopyType_GDTribulation")]
	SecretsCopyType_GDTribulation = 801,
	[OriginalName("SecretsCopyType_SixXuanXu")]
	SecretsCopyType_SixXuanXu = 901
}
