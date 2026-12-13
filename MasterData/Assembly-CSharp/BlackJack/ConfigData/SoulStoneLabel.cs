using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SoulStoneLabel
{
	[OriginalName("SoulStoneLabel_None")]
	SoulStoneLabel_None,
	[OriginalName("SoulStoneLabel_Attack")]
	SoulStoneLabel_Attack,
	[OriginalName("SoulStoneLabel_Defense")]
	SoulStoneLabel_Defense,
	[OriginalName("SoulStoneLabel_Support")]
	SoulStoneLabel_Support,
	[OriginalName("SoulStoneLabel_Merge")]
	SoulStoneLabel_Merge,
	[OriginalName("SoulStoneLabel_Special")]
	SoulStoneLabel_Special,
	[OriginalName("SoulStoneLabel_Suhun")]
	SoulStoneLabel_Suhun
}
