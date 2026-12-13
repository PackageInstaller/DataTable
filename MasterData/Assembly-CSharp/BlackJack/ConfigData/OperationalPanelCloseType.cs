using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum OperationalPanelCloseType
{
	[OriginalName("OperationalPanelCloseType_RewardEnd")]
	OperationalPanelCloseType_RewardEnd,
	[OriginalName("OperationalPanelCloseType_Complete")]
	OperationalPanelCloseType_Complete,
	[OriginalName("OperationalPanelCloseType_GetReward")]
	OperationalPanelCloseType_GetReward
}
