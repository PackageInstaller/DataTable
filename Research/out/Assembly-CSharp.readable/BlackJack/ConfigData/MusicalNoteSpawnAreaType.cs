using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MusicalNoteSpawnAreaType
{
	[OriginalName("MusicalNoteSpawnAreaType_Default")]
	MusicalNoteSpawnAreaType_Default,
	[OriginalName("MusicalNoteSpawnAreaType_LeftArea")]
	MusicalNoteSpawnAreaType_LeftArea,
	[OriginalName("MusicalNoteSpawnAreaType_RightArea")]
	MusicalNoteSpawnAreaType_RightArea,
	[OriginalName("MusicalNoteSpawnAreaType_Random")]
	MusicalNoteSpawnAreaType_Random
}
