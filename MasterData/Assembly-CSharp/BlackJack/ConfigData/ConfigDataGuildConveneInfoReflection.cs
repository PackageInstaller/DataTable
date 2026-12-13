using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildConveneInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildConveneInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhR3VpbGRDb252ZW5lSW5mby5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8iigIKGkNvbmZpZ0RhdGFHdWlsZENvbnZlbmVJbmZvEgoK\r\n            AklEGAIgASgFEhUKDU9wZXJhdGlvbmFsSWQYAyABKAUSEAoITWlzc2lvbnMY\r\n            BCADKAUSWQoXQ29udHJpYnV0aW9uUmV3YXJkSW5mb3MYBSADKAsyOC5CbGFj\r\n            a0phY2suQ29uZmlnRGF0YS5HdWlsZENvbnZlbmVDb250cmlidXRpb25SZXdh\r\n            cmRJbmZvEh8KF1BsYXllckNvbnRyaWJ1dGlvbkxpbWl0GAYgASgFEh4KFkd1\r\n            aWxkQ29udHJpYnV0aW9uTGltaXQYByABKAUSGwoTQ29udHJpYnV0aW9uRGF5\r\n            U2hvdxgIIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildConveneInfo), ConfigDataGuildConveneInfo.Parser, new string[7] { "ID", "OperationalId", "Missions", "ContributionRewardInfos", "PlayerContributionLimit", "GuildContributionLimit", "ContributionDayShow" }, null, null, null)
		}));
	}
}
