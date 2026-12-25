using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BattleAssistType
{
	[OriginalName("BattleAssistType_Unknow")]
	BattleAssistType_Unknow,
	[OriginalName("BattleAssistType_PlayerAssist")]
	BattleAssistType_PlayerAssist,
	[OriginalName("BattleAssistType_ArenaAssist")]
	BattleAssistType_ArenaAssist,
	[OriginalName("BattleAssistType_MountainAssist")]
	BattleAssistType_MountainAssist,
	[OriginalName("BattleAssistType_TearlessGateAssist")]
	BattleAssistType_TearlessGateAssist,
	[OriginalName("BattleAssistType_FaBaoAssist")]
	BattleAssistType_FaBaoAssist,
	[OriginalName("BattleAssistType_SBSectAssist")]
	BattleAssistType_SBSectAssist,
	[OriginalName("BattleAssistType_XiyouAssist")]
	BattleAssistType_XiyouAssist,
	[OriginalName("BattleAssistType_EightDiagram")]
	BattleAssistType_EightDiagram,
	[OriginalName("BattleAssistType_GDTribulation")]
	BattleAssistType_GDTribulation,
	[OriginalName("BattleAssistType_RelicBattle")]
	BattleAssistType_RelicBattle,
	[OriginalName("BattleAssistType_ReinforceSkill")]
	BattleAssistType_ReinforceSkill,
	[OriginalName("BattleAssistType_SixXuanXu")]
	BattleAssistType_SixXuanXu
}
