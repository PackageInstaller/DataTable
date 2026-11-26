using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum MedicineType
{
	Damage = 1,
	Resistance,
	Relive
}
