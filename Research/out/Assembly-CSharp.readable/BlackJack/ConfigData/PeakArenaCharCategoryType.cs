using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum PeakArenaCharCategoryType
{
	[OriginalName("PeakArenaCharCategoryType_None")]
	PeakArenaCharCategoryType_None,
	[OriginalName("PeakArenaCharCategoryType_AttackChar")]
	PeakArenaCharCategoryType_AttackChar,
	[OriginalName("PeakArenaCharCategoryType_DefendChar")]
	PeakArenaCharCategoryType_DefendChar,
	[OriginalName("PeakArenaCharCategoryType_HpChar")]
	PeakArenaCharCategoryType_HpChar,
	[OriginalName("PeakArenaCharCategoryType_WarriorChar")]
	PeakArenaCharCategoryType_WarriorChar
}
