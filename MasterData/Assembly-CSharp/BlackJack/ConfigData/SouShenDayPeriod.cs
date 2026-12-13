using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SouShenDayPeriod
{
	[OriginalName("SouShenDayPeriod_Unknow")]
	SouShenDayPeriod_Unknow,
	[OriginalName("SouShenDayPeriod_Morning")]
	SouShenDayPeriod_Morning,
	[OriginalName("SouShenDayPeriod_Noon")]
	SouShenDayPeriod_Noon,
	[OriginalName("SouShenDayPeriod_Evening")]
	SouShenDayPeriod_Evening,
	[OriginalName("SouShenDayPeriod_MidNight")]
	SouShenDayPeriod_MidNight
}
