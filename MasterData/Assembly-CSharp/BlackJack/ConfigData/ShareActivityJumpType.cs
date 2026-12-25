using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ShareActivityJumpType
{
	[OriginalName("ShareActivityJumpType_Legacy")]
	ShareActivityJumpType_Legacy,
	[OriginalName("ShareActivityJumpType_CardPool")]
	ShareActivityJumpType_CardPool,
	[OriginalName("ShareActivityJumpType_OperationalActivity")]
	ShareActivityJumpType_OperationalActivity
}
