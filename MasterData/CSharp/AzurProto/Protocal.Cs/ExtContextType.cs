using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum ExtContextType
{
	[ProtoEnum(Name = "ECT_QIBO_PUZZLE")]
	EctQiboPuzzle = 1
}
