using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnrealSeaTreasureBoxSectionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnrealSeaTreasureBoxSectionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci9Db25maWdEYXRhVW5yZWFsU2VhVHJlYXN1cmVCb3hTZWN0aW9uSW5mby5w\r\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\r\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iTQopQ29uZmlnRGF0YVVucmVh\r\n            bFNlYVRyZWFzdXJlQm94U2VjdGlvbkluZm8SCgoCSUQYAiABKAUSFAoMUmV3\r\n            YXJkRHJvcElkGAMgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaTreasureBoxSectionInfo), ConfigDataUnrealSeaTreasureBoxSectionInfo.Parser, new string[2] { "ID", "RewardDropId" }, null, null, null)
		}));
	}
}
