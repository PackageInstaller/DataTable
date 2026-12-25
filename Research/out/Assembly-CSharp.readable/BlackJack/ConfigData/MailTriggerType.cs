using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MailTriggerType
{
	[OriginalName("MailTriggerType_Unknow")]
	MailTriggerType_Unknow,
	[OriginalName("MailTriggerType_PlayerLevelUp")]
	MailTriggerType_PlayerLevelUp
}
