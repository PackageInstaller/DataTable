using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum DungeonItemType
{
	[ProtoEnum(Name = "DIT_INVALID")]
	DitInvalid,
	[ProtoEnum(Name = "DIT_PARTY_KIBO_CARD")]
	DitPartyKiboCard
}
