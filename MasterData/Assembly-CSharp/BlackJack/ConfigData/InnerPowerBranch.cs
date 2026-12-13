using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum InnerPowerBranch
{
	[OriginalName("InnerPowerBranch_Unknow")]
	InnerPowerBranch_Unknow,
	[OriginalName("InnerPowerBranch_Main")]
	InnerPowerBranch_Main,
	[OriginalName("InnerPowerBranch_Support1")]
	InnerPowerBranch_Support1,
	[OriginalName("InnerPowerBranch_Support2")]
	InnerPowerBranch_Support2
}
