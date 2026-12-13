using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum AchievementType
{
	[OriginalName("AchievementType_Unknow")]
	AchievementType_Unknow,
	[OriginalName("AchievementType_Challenge")]
	AchievementType_Challenge,
	[OriginalName("AchievementType_Achievement")]
	AchievementType_Achievement,
	[OriginalName("AchievementType_ArenaChallenge")]
	AchievementType_ArenaChallenge,
	[OriginalName("AchievementType_PictureAlbum")]
	AchievementType_PictureAlbum,
	[OriginalName("AchievementType_Rift")]
	AchievementType_Rift,
	[OriginalName("AchievementType_OldRegion")]
	AchievementType_OldRegion,
	[OriginalName("AchievementType_BossChallenge")]
	AchievementType_BossChallenge,
	[OriginalName("AchievementType_UnrealSea")]
	AchievementType_UnrealSea,
	[OriginalName("AchievementType_RiftReview")]
	AchievementType_RiftReview,
	[OriginalName("AchievementType_FaBaoChallenge")]
	AchievementType_FaBaoChallenge
}
