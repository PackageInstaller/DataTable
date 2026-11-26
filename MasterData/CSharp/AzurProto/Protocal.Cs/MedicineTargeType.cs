using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum MedicineTargeType
{
	Single = 1,
	[ProtoEnum(Name = "all")]
	All
}
