using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TeamMemberAIType
{
	[OriginalName("TeamMemberAIType_Default")]
	TeamMemberAIType_Default,
	[OriginalName("TeamMemberAIType_Follow")]
	TeamMemberAIType_Follow,
	[OriginalName("TeamMemberAIType_Transfer")]
	TeamMemberAIType_Transfer,
	[OriginalName("TeamMemberAIType_Harted")]
	TeamMemberAIType_Harted,
	[OriginalName("TeamMemberAIType_Guard")]
	TeamMemberAIType_Guard,
	[OriginalName("TeamMemberAIType_Turret")]
	TeamMemberAIType_Turret,
	[OriginalName("TeamMemberAIType_Dependent")]
	TeamMemberAIType_Dependent,
	[OriginalName("TeamMemberAIType_Escape")]
	TeamMemberAIType_Escape,
	[OriginalName("TeamMemberAIType_PursueAttack")]
	TeamMemberAIType_PursueAttack,
	[OriginalName("TeamMemberAIType_Harted2")]
	TeamMemberAIType_Harted2
}
