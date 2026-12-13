using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataNoviceLevelMissionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataNoviceLevelMissionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhTm92aWNlTGV2ZWxNaXNzaW9uSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8ibgogQ29uZmlnRGF0YU5vdmljZUxldmVsTWlz\r\n            c2lvbkluZm8SCgoCSUQYAiABKAUSEwoLQWNjZXB0UXVlc3QYAyADKAUSEAoI\r\n            RnJlZUdpZnQYBCABKAUSFwoPUmVjb21tZW5kZWRHaWZ0GAUgAygFYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataNoviceLevelMissionInfo), ConfigDataNoviceLevelMissionInfo.Parser, new string[4] { "ID", "AcceptQuest", "FreeGift", "RecommendedGift" }, null, null, null)
		}));
	}
}
