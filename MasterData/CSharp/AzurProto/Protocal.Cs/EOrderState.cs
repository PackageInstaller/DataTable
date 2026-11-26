using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum EOrderState
{
	[ProtoEnum(Name = "EOS_None")]
	EOSNone,
	[ProtoEnum(Name = "EOS_Accept")]
	EOSAccept,
	[ProtoEnum(Name = "EOS_Complete")]
	EOSComplete
}
