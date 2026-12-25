using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSBSectHuanShouInitItemsInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSBSectHuanShouInitItemsInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhU0JTZWN0SHVhblNob3VJbml0SXRlbXNJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byJ5CiVDb25maWdEYXRhU0JTZWN0SHVh\r\n            blNob3VJbml0SXRlbXNJbmZvEgoKAklEGAIgASgFEjAKCEl0ZW1MaXN0GAMg\r\n            AygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8SEgoKSXNTZWFz\r\n            b25hbBgEIAEoCGIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectHuanShouInitItemsInfo), ConfigDataSBSectHuanShouInitItemsInfo.Parser, new string[3] { "ID", "ItemList", "IsSeasonal" }, null, null, null)
		}));
	}
}
