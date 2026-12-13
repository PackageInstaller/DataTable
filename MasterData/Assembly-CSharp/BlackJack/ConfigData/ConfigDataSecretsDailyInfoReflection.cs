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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiBDb25maWdEYXRhU2VjcmV0c0RhaWx5SW5mby5wcm90bxIUQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\n            ZWZpbmUucHJvdG8i+gEKGkNvbmZpZ0RhdGFTZWNyZXRzRGFpbHlJbmZvEgoK\n            AklEGAIgASgFEjMKBFR5cGUYAyABKA4yJS5CbGFja0phY2suQ29uZmlnRGF0\n            YS5TZWNyZXRzQ29weVR5cGUSEgoKRGFpbHlMaW1pdBgEIAEoBRIZChFEYWls\n            eVJld2FyZHNUaW1lcxgFIAEoBRIeChZBY3Rpdml0eURhaWx5UmV3YXJkc0lk\n            GAYgASgFEiEKGUFjdGl2aXR5RGFpbHlSZXdhcmRzVGltZXMYByABKAUSFAoM\n            VGlja2V0SXRlbUlkGAggASgFEhMKC1N3ZWVwSXRlbUlkGAkgASgFYgZwcm90\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSecretsDailyInfo), ConfigDataSecretsDailyInfo.Parser, new string[8] { "ID", "Type", "DailyLimit", "DailyRewardsTimes", "ActivityDailyRewardsId", "ActivityDailyRewardsTimes", "TicketItemId", "SweepItemId" }, null, null, null)
		}));
	}
}
