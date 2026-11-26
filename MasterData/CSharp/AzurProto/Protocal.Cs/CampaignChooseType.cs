using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum CampaignChooseType
{
	[ProtoEnum(Name = "CCT_WORLD")]
	CctWorld = 1,
	[ProtoEnum(Name = "CCT_CHOOSE")]
	CctChoose
}
