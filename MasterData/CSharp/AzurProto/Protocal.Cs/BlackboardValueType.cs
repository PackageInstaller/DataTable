using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum BlackboardValueType
{
	Int,
	Float,
	Bool,
	Vector3,
	Entity
}
