using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum FrameType
{
	[OriginalName("FrameType_Common")]
	FrameType_Common = 0,
	[OriginalName("FrameType_Shock")]
	FrameType_Shock = 1,
	[OriginalName("FrameType_Aside")]
	FrameType_Aside = 2,
	[OriginalName("FrameType_Empty")]
	FrameType_Empty = 3,
	[OriginalName("FrameType_Think")]
	FrameType_Think = 4,
	[OriginalName("FrameType_Damascus")]
	FrameType_Damascus = 6,
	[OriginalName("FrameType_Europe")]
	FrameType_Europe = 7,
	[OriginalName("FrameType_China")]
	FrameType_China = 8,
	[OriginalName("FrameType_FullScreenAside")]
	FrameType_FullScreenAside = 5,
	[OriginalName("FrameType_FullScreenBaomu")]
	FrameType_FullScreenBaomu = 9,
	[OriginalName("FrameType_Think_taiwu")]
	FrameType_Think_taiwu = 10,
	[OriginalName("FrameType_Shock_taiwu")]
	FrameType_Shock_taiwu = 11,
	[OriginalName("FrameType_Common_taiwu")]
	FrameType_Common_taiwu = 12,
	[OriginalName("FrameType_Aside_taiwu")]
	FrameType_Aside_taiwu = 13
}
