using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TeamAIType
{
	[OriginalName("TeamAIType_Default")]
	TeamAIType_Default,
	[OriginalName("TeamAIType_Alert")]
	TeamAIType_Alert,
	[OriginalName("TeamAIType_Sleep")]
	TeamAIType_Sleep,
	[OriginalName("TeamAIType_Follow")]
	TeamAIType_Follow,
	[OriginalName("TeamAIType_Transfer")]
	TeamAIType_Transfer,
	[OriginalName("TeamAIType_Turret")]
	TeamAIType_Turret,
	[OriginalName("TeamAIType_Dependent")]
	TeamAIType_Dependent,
	[OriginalName("TeamAIType_RandomMove")]
	TeamAIType_RandomMove,
	[OriginalName("TeamAIType_DependentBuf")]
	TeamAIType_DependentBuf
}
