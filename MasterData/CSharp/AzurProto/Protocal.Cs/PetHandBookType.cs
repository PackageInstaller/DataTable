using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum PetHandBookType
{
	[ProtoEnum(Name = "PHBT_exp")]
	PHBTexp = 1,
	[ProtoEnum(Name = "PHBT_reward")]
	PHBTreward
}
