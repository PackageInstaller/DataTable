using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum MultiCampaignPlayerStatusType
{
	[ProtoEnum(Name = "MCPS_INIT")]
	McpsInit,
	[ProtoEnum(Name = "MCPS_READY")]
	McpsReady,
	[ProtoEnum(Name = "MCPS_QUIT")]
	McpsQuit,
	[ProtoEnum(Name = "MCPS_MANUAL_QUIT")]
	McpsManualQuit
}
