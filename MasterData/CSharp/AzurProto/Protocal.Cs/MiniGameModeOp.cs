using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum MiniGameModeOp
{
	[ProtoEnum(Name = "MINI_GAME_MODE_OP_ASK")]
	MiniGameModeOpAsk,
	[ProtoEnum(Name = "MINI_GAME_MODE_OP_FAIL")]
	MiniGameModeOpFail,
	[ProtoEnum(Name = "MINI_GAME_MODE_OP_SUCC")]
	MiniGameModeOpSucc
}
