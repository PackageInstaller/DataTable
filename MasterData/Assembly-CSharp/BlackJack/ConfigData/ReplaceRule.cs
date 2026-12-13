using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ReplaceRule
{
	[OriginalName("ReplaceRule_Priority")]
	ReplaceRule_Priority,
	[OriginalName("ReplaceRule_Refresh")]
	ReplaceRule_Refresh,
	[OriginalName("ReplaceRule_Ignore")]
	ReplaceRule_Ignore,
	[OriginalName("ReplaceRule_Overlap")]
	ReplaceRule_Overlap,
	[OriginalName("ReplaceRule_Accumulate")]
	ReplaceRule_Accumulate,
	[OriginalName("ReplaceRule_TimeRemain")]
	ReplaceRule_TimeRemain,
	[OriginalName("ReplaceRule_AccumulateBySource")]
	ReplaceRule_AccumulateBySource,
	[OriginalName("ReplaceRule_OverlapBySrc")]
	ReplaceRule_OverlapBySrc,
	[OriginalName("ReplaceRule_TeammateAccumulate")]
	ReplaceRule_TeammateAccumulate,
	[OriginalName("ReplaceRule_AccumulateTimeMax")]
	ReplaceRule_AccumulateTimeMax
}
