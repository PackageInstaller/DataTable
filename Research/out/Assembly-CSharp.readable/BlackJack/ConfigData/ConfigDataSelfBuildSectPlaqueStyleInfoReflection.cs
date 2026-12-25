using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSelfBuildSectPlaqueStyleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSelfBuildSectPlaqueStyleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhU2VsZkJ1aWxkU2VjdFBsYXF1ZVN0eWxlSW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8ihgEKJkNvbmZpZ0RhdGFTZWxmQnVp\r\n            bGRTZWN0UGxhcXVlU3R5bGVJbmZvEgoKAklEGAIgASgFEg4KBkxvY2tlZBgD\r\n            IAEoBRISCgpQbGFxdWVQYXRoGAQgASgJEhIKCkRlc2NTdHJLZXkYBSABKAkS\r\n            GAoQVW5sb2NrRGVzY1N0cktleRgGIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelfBuildSectPlaqueStyleInfo), ConfigDataSelfBuildSectPlaqueStyleInfo.Parser, new string[5] { "ID", "Locked", "PlaquePath", "DescStrKey", "UnlockDescStrKey" }, null, null, null)
		}));
	}
}
