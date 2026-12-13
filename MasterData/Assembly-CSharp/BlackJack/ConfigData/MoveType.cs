using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MoveType
{
	[OriginalName("MoveType_Fly")]
	MoveType_Fly,
	[OriginalName("MoveType_Walk")]
	MoveType_Walk,
	[OriginalName("MoveType_QingKuang")]
	MoveType_QingKuang,
	[OriginalName("MoveType_Jump")]
	MoveType_Jump,
	[OriginalName("MoveType_FlyJump")]
	MoveType_FlyJump
}
