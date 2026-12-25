using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSecretsDailyInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSecretsDailyInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhU2VjcmV0c0RhaWx5SW5mby5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8i+gEKGkNvbmZpZ0RhdGFTZWNyZXRzRGFpbHlJbmZvEgoK\r\n            AklEGAIgASgFEjMKBFR5cGUYAyABKA4yJS5CbGFja0phY2suQ29uZmlnRGF0\r\n            YS5TZWNyZXRzQ29weVR5cGUSEgoKRGFpbHlMaW1pdBgEIAEoBRIZChFEYWls\r\n            eVJld2FyZHNUaW1lcxgFIAEoBRIeChZBY3Rpdml0eURhaWx5UmV3YXJkc0lk\r\n            GAYgASgFEiEKGUFjdGl2aXR5RGFpbHlSZXdhcmRzVGltZXMYByABKAUSFAoM\r\n            VGlja2V0SXRlbUlkGAggASgFEhMKC1N3ZWVwSXRlbUlkGAkgASgFYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSecretsDailyInfo), ConfigDataSecretsDailyInfo.Parser, new string[8] { "ID", "Type", "DailyLimit", "DailyRewardsTimes", "ActivityDailyRewardsId", "ActivityDailyRewardsTimes", "TicketItemId", "SweepItemId" }, null, null, null)
		}));
	}
}
