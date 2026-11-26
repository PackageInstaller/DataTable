using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum ModuleGamingType
{
	[ProtoEnum(Name = "MGT_WORLD_BATTLE")]
	MgtWorldBattle,
	[ProtoEnum(Name = "MGT_KIBO_DUEL")]
	MgtKiboDuel
}
