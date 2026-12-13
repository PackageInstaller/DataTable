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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CitDb25maWdEYXRhU0JTZWN0SHVhblNob3VJbml0SXRlbXNJbmZvLnByb3Rv\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\n            bxoTU3ViRGF0YURlZmluZS5wcm90byJ5CiVDb25maWdEYXRhU0JTZWN0SHVh\n            blNob3VJbml0SXRlbXNJbmZvEgoKAklEGAIgASgFEjAKCEl0ZW1MaXN0GAMg\n            AygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8SEgoKSXNTZWFz\n            b25hbBgEIAEoCGIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectHuanShouInitItemsInfo), ConfigDataSBSectHuanShouInitItemsInfo.Parser, new string[3] { "ID", "ItemList", "IsSeasonal" }, null, null, null)
		}));
	}
}
