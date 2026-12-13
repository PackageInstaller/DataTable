using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ULRBoxPosIndex
{
	[OriginalName("ULRBoxPosIndex_Unknow")]
	ULRBoxPosIndex_Unknow,
	[OriginalName("ULRBoxPosIndex_Box")]
	ULRBoxPosIndex_Box,
	[OriginalName("ULRBoxPosIndex_HeroDisplay")]
	ULRBoxPosIndex_HeroDisplay,
	[OriginalName("ULRBoxPosIndex_HeroCard")]
	ULRBoxPosIndex_HeroCard,
	[OriginalName("ULRBoxPosIndex_Sound")]
	ULRBoxPosIndex_Sound,
	[OriginalName("ULRBoxPosIndex_Clay")]
	ULRBoxPosIndex_Clay,
	[OriginalName("ULRBoxPosIndex_HangSet")]
	ULRBoxPosIndex_HangSet,
	[OriginalName("ULRBoxPosIndex_HangPicture")]
	ULRBoxPosIndex_HangPicture,
	[OriginalName("ULRBoxPosIndex_HeadPorite")]
	ULRBoxPosIndex_HeadPorite,
	[OriginalName("ULRBoxPosIndex_EntryBox")]
	ULRBoxPosIndex_EntryBox
}
