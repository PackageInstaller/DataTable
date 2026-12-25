using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BattleRuleType
{
	[OriginalName("BattleRuleType_Normal")]
	BattleRuleType_Normal,
	[OriginalName("BattleRuleType_Rotation")]
	BattleRuleType_Rotation,
	[OriginalName("BattleRuleType_NormalTeamBNpcFirst")]
	BattleRuleType_NormalTeamBNpcFirst,
	[OriginalName("BattleRuleType_NormalTeamBPlayerFirst")]
	BattleRuleType_NormalTeamBPlayerFirst,
	[OriginalName("BattleRuleType_NormalTeamAPlayerFirst")]
	BattleRuleType_NormalTeamAPlayerFirst,
	[OriginalName("BattleRuleType_RotationTeamAFirst")]
	BattleRuleType_RotationTeamAFirst,
	[OriginalName("BattleRuleType_RotationTeamBFirst")]
	BattleRuleType_RotationTeamBFirst,
	[OriginalName("BattleRuleType_TeamRotation")]
	BattleRuleType_TeamRotation,
	[OriginalName("BattleRuleType_TeamRotationRandom")]
	BattleRuleType_TeamRotationRandom
}
