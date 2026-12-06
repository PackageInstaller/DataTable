using Google.Protobuf.Reflection;

public enum MFFGIPINBBC
{
	[OriginalName("MSG_NONE")]
	MsgNone = 0,
	[OriginalName("MSG_MIN")]
	MsgMin = 1200,
	[OriginalName("MSG_MAX")]
	MsgMax = 1300,
	[OriginalName("MSG_CN_ChannelLogin")]
	MsgCnChannelLogin = 1201,
	[OriginalName("MSG_NC_ChannelLogin")]
	MsgNcChannelLogin = 1202,
	[OriginalName("MSG_CN_ChannelFetch")]
	MsgCnChannelFetch = 1203,
	[OriginalName("MSG_NC_ChannelFetch")]
	MsgNcChannelFetch = 1204,
	[OriginalName("MSG_NC_ChannelBatchMsgs")]
	MsgNcChannelBatchMsgs = 1205,
	[OriginalName("MSG_NC_ChannelLogout")]
	MsgNcChannelLogout = 1206,
	[OriginalName("MSG_CN_ChannelTakeDetail")]
	MsgCnChannelTakeDetail = 1207,
	[OriginalName("MSG_NC_ChannelTakeDetail")]
	MsgNcChannelTakeDetail = 1208
}
