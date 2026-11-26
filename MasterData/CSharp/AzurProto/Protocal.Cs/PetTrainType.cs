using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum PetTrainType
{
	[ProtoEnum(Name = "PTT_Randomly")]
	PTTRandomly = 1,
	[ProtoEnum(Name = "PTT_Specify")]
	PTTSpecify
}
