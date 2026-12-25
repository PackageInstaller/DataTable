using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum IntegrationActivityJumpType
{
	[OriginalName("IntegrationActivityJumpType_None")]
	IntegrationActivityJumpType_None,
	[OriginalName("IntegrationActivityJumpType_Activity")]
	IntegrationActivityJumpType_Activity,
	[OriginalName("IntegrationActivityJumpType_BossChallenge")]
	IntegrationActivityJumpType_BossChallenge,
	[OriginalName("IntegrationActivityJumpType_SoulAbyssNewHard")]
	IntegrationActivityJumpType_SoulAbyssNewHard
}
