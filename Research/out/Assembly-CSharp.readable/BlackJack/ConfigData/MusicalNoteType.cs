using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MusicalNoteType
{
	[OriginalName("MusicalNoteType_Left")]
	MusicalNoteType_Left,
	[OriginalName("MusicalNoteType_Right")]
	MusicalNoteType_Right,
	[OriginalName("MusicalNoteType_LeftLong")]
	MusicalNoteType_LeftLong,
	[OriginalName("MusicalNoteType_RightLong")]
	MusicalNoteType_RightLong,
	[OriginalName("MusicalNoteType_Pair")]
	MusicalNoteType_Pair,
	[OriginalName("MusicalNoteType_ComboLeft")]
	MusicalNoteType_ComboLeft,
	[OriginalName("MusicalNoteType_ComboRight")]
	MusicalNoteType_ComboRight
}
