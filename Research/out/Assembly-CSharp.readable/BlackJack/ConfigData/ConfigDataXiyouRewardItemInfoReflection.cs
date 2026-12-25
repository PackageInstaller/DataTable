using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouRewardItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouRewardItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhWGl5b3VSZXdhcmRJdGVtSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8iswEKHUNvbmZpZ0RhdGFYaXlvdVJld2FyZEl0ZW1J\r\n            bmZvEgoKAklEGAIgASgFEjkKClJld2FyZFR5cGUYAyABKA4yJS5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5YaXlvdVJld2FyZFR5cGUSEwoLUHJvYmFiaWxpdHkY\r\n            BCABKAUSCgoCUDEYBSABKAUSCgoCUDIYBiABKAUSCgoCUDMYByADKAUSEgoK\r\n            RGVzY1N0cktleRgIIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouRewardItemInfo), ConfigDataXiyouRewardItemInfo.Parser, new string[7] { "ID", "RewardType", "Probability", "P1", "P2", "P3", "DescStrKey" }, null, null, null)
		}));
	}
}
