using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum NotificationMessageType
{
	[OriginalName("NotificationMessageType_Unknow")]
	NotificationMessageType_Unknow,
	[OriginalName("NotificationMessageType_AchievementMissionComplete")]
	NotificationMessageType_AchievementMissionComplete,
	[OriginalName("NotificationMessageType_ChallengeMissionComplete")]
	NotificationMessageType_ChallengeMissionComplete,
	[OriginalName("NotificationMessageType_ArenaChallengeMissionComplete")]
	NotificationMessageType_ArenaChallengeMissionComplete,
	[OriginalName("NotificationMessageType_CliqueMissionComplete")]
	NotificationMessageType_CliqueMissionComplete,
	[OriginalName("NotificationMessageType_RiftComplete")]
	NotificationMessageType_RiftComplete,
	[OriginalName("NotificationMessageType_RecipeGain")]
	NotificationMessageType_RecipeGain,
	[OriginalName("NotificationMessageType_weaponReceipt")]
	NotificationMessageType_weaponReceipt,
	[OriginalName("NotificationMessageType_PictureAlbumUnLock")]
	NotificationMessageType_PictureAlbumUnLock,
	[OriginalName("NotificationMessageType_CampDiaryScenarioGroupUnlock")]
	NotificationMessageType_CampDiaryScenarioGroupUnlock,
	[OriginalName("NotificationMessageType_RiftChapterUnLock")]
	NotificationMessageType_RiftChapterUnLock,
	[OriginalName("NotificationMessageType_FootprintAchievementComplete")]
	NotificationMessageType_FootprintAchievementComplete,
	[OriginalName("NotificationMessageType_CharacterFooterGroupUp")]
	NotificationMessageType_CharacterFooterGroupUp,
	[OriginalName("NotificationMessageType_SelectCardUnlock")]
	NotificationMessageType_SelectCardUnlock,
	[OriginalName("NotificationMessageType_CourseMissionComplete")]
	NotificationMessageType_CourseMissionComplete
}
