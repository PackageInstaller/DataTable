using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterStargazingLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterStargazingLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhQ2hhcmFjdGVyU3RhcmdhemluZ0xldmVsSW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8i/wEKJkNvbmZpZ0RhdGFDaGFyYWN0\r\n            ZXJTdGFyZ2F6aW5nTGV2ZWxJbmZvEgoKAklEGAIgASgFEg4KBlN0ZXBJZBgD\r\n            IAEoBRINCgVMZXZlbBgEIAEoBRIRCglGb290cHJpbnQYBSABKAUSMQoJTWF0\r\n            ZXJpYWxzGAYgAygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8S\r\n            PAoKUHJvcGVydGllcxgHIAMoCzIoLkJsYWNrSmFjay5Db25maWdEYXRhLkNv\r\n            bW1vblByb3BlcnR5SW5mbxINCgVCdWZmcxgIIAMoBRIXCg9EZXNjcmlwdDJT\r\n            dHJLZXkYCSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterStargazingLevelInfo), ConfigDataCharacterStargazingLevelInfo.Parser, new string[8] { "ID", "StepId", "Level", "Footprint", "Materials", "Properties", "Buffs", "Descript2StrKey" }, null, null, null)
		}));
	}
}
