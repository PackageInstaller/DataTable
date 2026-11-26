using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum CatchPetType
{
	[ProtoEnum(Name = "CPT_SINGLE")]
	CptSingle = 1,
	[ProtoEnum(Name = "CPT_MUILT")]
	CptMuilt
}
