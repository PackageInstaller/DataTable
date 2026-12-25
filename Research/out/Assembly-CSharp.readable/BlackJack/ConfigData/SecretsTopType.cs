using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SecretsTopType
{
	[OriginalName("SecretsTopType_Unknow")]
	SecretsTopType_Unknow,
	[OriginalName("SecretsTopType_Daily")]
	SecretsTopType_Daily,
	[OriginalName("SecretsTopType_DailyLimit")]
	SecretsTopType_DailyLimit,
	[OriginalName("SecretsTopType_Cycle")]
	SecretsTopType_Cycle,
	[OriginalName("SecretsTopType_Past")]
	SecretsTopType_Past,
	[OriginalName("SecretsTopType_Special")]
	SecretsTopType_Special
}
