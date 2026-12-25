using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSBSectHuanShouResourcePointRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSBSectHuanShouResourcePointRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjVDb25maWdEYXRhU0JTZWN0SHVhblNob3VSZXNvdXJjZVBvaW50UmV3YXJk\r\n            SW5mby5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVE\r\n            ZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iaAovQ29uZmlnRGF0\r\n            YVNCU2VjdEh1YW5TaG91UmVzb3VyY2VQb2ludFJld2FyZEluZm8SCgoCSUQY\r\n            AiABKAUSEQoJU2VjdExldmVsGAMgASgFEhYKDk9uY2VQcm9kdWN0aW9uGAQg\r\n            ASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectHuanShouResourcePointRewardInfo), ConfigDataSBSectHuanShouResourcePointRewardInfo.Parser, new string[3] { "ID", "SectLevel", "OnceProduction" }, null, null, null)
		}));
	}
}
