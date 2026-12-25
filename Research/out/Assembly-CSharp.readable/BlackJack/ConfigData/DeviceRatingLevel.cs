using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum DeviceRatingLevel
{
	[OriginalName("DeviceRatingLevel_UnSupported")]
	DeviceRatingLevel_UnSupported,
	[OriginalName("DeviceRatingLevel_Low")]
	DeviceRatingLevel_Low,
	[OriginalName("DeviceRatingLevel_Medium")]
	DeviceRatingLevel_Medium,
	[OriginalName("DeviceRatingLevel_High")]
	DeviceRatingLevel_High,
	[OriginalName("DeviceRatingLevel_Perfect")]
	DeviceRatingLevel_Perfect
}
