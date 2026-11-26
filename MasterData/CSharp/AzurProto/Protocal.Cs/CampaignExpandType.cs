using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum CampaignExpandType
{
	[ProtoEnum(Name = "CET_ROGUE_BOX")]
	CetRogueBox = 1
}
