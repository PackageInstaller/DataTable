using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BanpickType
{
	[OriginalName("BanpickType_Ban")]
	BanpickType_Ban,
	[OriginalName("BanpickType_Pick")]
	BanpickType_Pick,
	[OriginalName("BanpickType_PrePick")]
	BanpickType_PrePick
}
