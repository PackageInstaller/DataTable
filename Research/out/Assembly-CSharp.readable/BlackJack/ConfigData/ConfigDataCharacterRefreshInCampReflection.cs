using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterRefreshInCampReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterRefreshInCampReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhQ2hhcmFjdGVyUmVmcmVzaEluQ2FtcC5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8irQIKIENvbmZpZ0RhdGFDaGFyYWN0ZXJSZWZy\r\n            ZXNoSW5DYW1wEgoKAklEGAIgASgFEhMKC0NoYXJhY3RlcklEGAMgAygFEhAK\r\n            CFByaW9yaXR5GAQgASgFEjwKD0FwcGVhckNvbmRpdGlvbhgFIAMoCzIjLkJs\r\n            YWNrSmFjay5Db25maWdEYXRhLkNvbmRpdGlvbkluZm8SPwoSRGlzYXBwZWFy\r\n            Q29uZGl0aW9uGAYgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29uZGl0\r\n            aW9uSW5mbxI9ChFWYWxpZENhbXBTbG90VHlwZRgHIAEoDjIiLkJsYWNrSmFj\r\n            ay5Db25maWdEYXRhLkNhbXBTbG90VHlwZRIYChBUcmlnZ2VyT3BlcmF0aW9u\r\n            GAggASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterRefreshInCamp), ConfigDataCharacterRefreshInCamp.Parser, new string[7] { "ID", "CharacterID", "Priority", "AppearCondition", "DisappearCondition", "ValidCampSlotType", "TriggerOperation" }, null, null, null)
		}));
	}
}
