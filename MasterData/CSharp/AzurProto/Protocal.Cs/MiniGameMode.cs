using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum MiniGameMode
{
	[ProtoEnum(Name = "MINI_GAME_MODE_FAIR")]
	MiniGameModeFair,
	[ProtoEnum(Name = "MINI_GAME_MODE_INIT")]
	MiniGameModeInit
}
