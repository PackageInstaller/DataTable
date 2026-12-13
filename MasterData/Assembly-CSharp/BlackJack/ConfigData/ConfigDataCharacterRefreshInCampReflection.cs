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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhQ2hhcmFjdGVyUmVmcmVzaEluQ2FtcC5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8irQIKIENvbmZpZ0RhdGFDaGFyYWN0ZXJSZWZy\n            ZXNoSW5DYW1wEgoKAklEGAIgASgFEhMKC0NoYXJhY3RlcklEGAMgAygFEhAK\n            CFByaW9yaXR5GAQgASgFEjwKD0FwcGVhckNvbmRpdGlvbhgFIAMoCzIjLkJs\n            YWNrSmFjay5Db25maWdEYXRhLkNvbmRpdGlvbkluZm8SPwoSRGlzYXBwZWFy\n            Q29uZGl0aW9uGAYgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29uZGl0\n            aW9uSW5mbxI9ChFWYWxpZENhbXBTbG90VHlwZRgHIAEoDjIiLkJsYWNrSmFj\n            ay5Db25maWdEYXRhLkNhbXBTbG90VHlwZRIYChBUcmlnZ2VyT3BlcmF0aW9u\n            GAggASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterRefreshInCamp), ConfigDataCharacterRefreshInCamp.Parser, new string[7] { "ID", "CharacterID", "Priority", "AppearCondition", "DisappearCondition", "ValidCampSlotType", "TriggerOperation" }, null, null, null)
		}));
	}
}
