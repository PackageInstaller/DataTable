using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum SummonType
{
	[ProtoEnum(Name = "monster")]
	Monster = 1,
	[ProtoEnum(Name = "item")]
	Item,
	[ProtoEnum(Name = "independent")]
	Independent,
	[ProtoEnum(Name = "kibo_pet")]
	KiboPet,
	[ProtoEnum(Name = "kibo_monster")]
	KiboMonster
}
