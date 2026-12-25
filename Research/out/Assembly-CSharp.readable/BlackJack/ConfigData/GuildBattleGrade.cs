using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum GuildBattleGrade
{
	[OriginalName("GuildBattleGrade_Unknow")]
	GuildBattleGrade_Unknow,
	[OriginalName("GuildBattleGrade_Bronze")]
	GuildBattleGrade_Bronze,
	[OriginalName("GuildBattleGrade_Silver")]
	GuildBattleGrade_Silver,
	[OriginalName("GuildBattleGrade_Gold")]
	GuildBattleGrade_Gold,
	[OriginalName("GuildBattleGrade_Platinum")]
	GuildBattleGrade_Platinum,
	[OriginalName("GuildBattleGrade_Peak")]
	GuildBattleGrade_Peak
}
