using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MailType
{
	[OriginalName("MailType_Unknow")]
	MailType_Unknow,
	[OriginalName("MailType_Custom")]
	MailType_Custom,
	[OriginalName("MailType_SystemReward")]
	MailType_SystemReward,
	[OriginalName("MailType_Announcement")]
	MailType_Announcement,
	[OriginalName("MailType_GameFunc")]
	MailType_GameFunc
}
