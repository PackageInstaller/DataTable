using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleWinConditionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleWinConditionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhQmF0dGxlV2luQ29uZGl0aW9uSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8i7gEKIENvbmZpZ0RhdGFCYXR0bGVXaW5Db25k\r\n            aXRpb25JbmZvEgoKAklEGAIgASgFEkYKEFdpbkNvbmRpdGlvblR5cGUYAyAB\r\n            KA4yLC5CbGFja0phY2suQ29uZmlnRGF0YS5CYXR0bGVXaW5Db25kaXRpb25U\r\n            eXBlEg4KBlBhcmFtMRgEIAEoBRIOCgZQYXJhbTIYBSABKAUSMgoGUGFyYW0z\r\n            GAYgAygLMiIuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuR3JpZFBvc2l0aW9uEg4K\r\n            BlBhcmFtNBgHIAMoBRISCgpQYXJ0aWFsV2luGAggASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleWinConditionInfo), ConfigDataBattleWinConditionInfo.Parser, new string[7] { "ID", "WinConditionType", "Param1", "Param2", "Param3", "Param4", "PartialWin" }, null, null, null)
		}));
	}
}
