using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum MallRefreshType
{
	[ProtoEnum(Name = "MallRefreshType_None")]
	MallRefreshTypeNone,
	[ProtoEnum(Name = "MallRefreshType_NoRefresh")]
	MallRefreshTypeNoRefresh,
	[ProtoEnum(Name = "MallRefreshType_Minute")]
	MallRefreshTypeMinute,
	[ProtoEnum(Name = "MallRefreshType_Month")]
	MallRefreshTypeMonth,
	[ProtoEnum(Name = "MallRefreshType_Day")]
	MallRefreshTypeDay,
	[ProtoEnum(Name = "MallRefreshType_Week")]
	MallRefreshTypeWeek,
	[ProtoEnum(Name = "MallRefreshType_BeginTime")]
	MallRefreshTypeBeginTime
}
