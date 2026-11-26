using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum CampaignSceneStatusType
{
	[ProtoEnum(Name = "CSST_NORMAL")]
	CsstNormal,
	[ProtoEnum(Name = "CSST_FINISH")]
	CsstFinish
}
