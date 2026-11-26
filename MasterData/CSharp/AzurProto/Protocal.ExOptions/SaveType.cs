using ProtoBuf;

namespace Protocal.ExOptions;

[ProtoContract]
public enum SaveType
{
	[ProtoEnum(Name = "SAVE_NONE")]
	SaveNone,
	[ProtoEnum(Name = "SAVE_SPLIT")]
	SaveSplit,
	[ProtoEnum(Name = "SAVE_BYTES")]
	SaveBytes
}
