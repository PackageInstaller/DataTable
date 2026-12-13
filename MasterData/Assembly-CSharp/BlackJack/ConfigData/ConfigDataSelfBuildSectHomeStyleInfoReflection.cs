using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSelfBuildSectHomeStyleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSelfBuildSectHomeStyleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhU2VsZkJ1aWxkU2VjdEhvbWVTdHlsZUluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIqYBCiRDb25maWdEYXRhU2VsZkJ1aWxk\r\n            U2VjdEhvbWVTdHlsZUluZm8SCgoCSUQYAiABKAUSDgoGTG9ja2VkGAMgASgF\r\n            EhAKCEhvbWVQYXRoGAQgASgJEhEKCVN0YXJ0VGltZRgFIAEoCRIPCgdFbmRU\r\n            aW1lGAYgASgJEhIKCkRlc2NTdHJLZXkYByABKAkSGAoQVW5sb2NrRGVzY1N0\r\n            cktleRgIIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelfBuildSectHomeStyleInfo), ConfigDataSelfBuildSectHomeStyleInfo.Parser, new string[7] { "ID", "Locked", "HomePath", "StartTime", "EndTime", "DescStrKey", "UnlockDescStrKey" }, null, null, null)
		}));
	}
}
