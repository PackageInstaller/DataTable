using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum AliveStateType
{
	[ProtoEnum(Name = "AST_Alive")]
	ASTAlive,
	[ProtoEnum(Name = "AST_Dead")]
	ASTDead,
	[ProtoEnum(Name = "AST_OverHurt")]
	ASTOverHurt
}
