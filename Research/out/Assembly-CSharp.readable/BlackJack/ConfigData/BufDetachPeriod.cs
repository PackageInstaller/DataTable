using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BufDetachPeriod
{
	[OriginalName("BufDetachPeriod_Never")]
	BufDetachPeriod_Never,
	[OriginalName("BufDetachPeriod_AfterAttack")]
	BufDetachPeriod_AfterAttack,
	[OriginalName("BufDetachPeriod_AfterCastSkill")]
	BufDetachPeriod_AfterCastSkill,
	[OriginalName("BufDetachPeriod_ActionEnd")]
	BufDetachPeriod_ActionEnd,
	[OriginalName("BufDetachPeriod_SkillEnd")]
	BufDetachPeriod_SkillEnd,
	[OriginalName("BufDetachPeriod_AfterActionExec")]
	BufDetachPeriod_AfterActionExec
}
