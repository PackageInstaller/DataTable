using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum AttackAngleType
{
	[OriginalName("AttackAngleType_None")]
	AttackAngleType_None,
	[OriginalName("AttackAngleType_Slash")]
	AttackAngleType_Slash,
	[OriginalName("AttackAngleType_Stab")]
	AttackAngleType_Stab
}
