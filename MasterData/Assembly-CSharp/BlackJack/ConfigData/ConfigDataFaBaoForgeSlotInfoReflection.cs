using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFaBaoForgeSlotInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFaBaoForgeSlotInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhRmFCYW9Gb3JnZVNsb3RJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byK2AQocQ29uZmlnRGF0YUZhQmFvRm9yZ2VTbG90SW5m\r\n            bxIKCgJJRBgCIAEoBRIPCgdGYUJhb0lkGAMgASgFEkAKDlByb3BlcnRpZXNM\r\n            aXN0GAQgAygLMiguQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29tbW9uUHJvcGVy\r\n            dHlJbmZvEjcKD0FjdGl2ZU5lZWRJdGVtcxgFIAMoCzIeLkJsYWNrSmFjay5D\r\n            b25maWdEYXRhLkl0ZW1JbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoForgeSlotInfo), ConfigDataFaBaoForgeSlotInfo.Parser, new string[4] { "ID", "FaBaoId", "PropertiesList", "ActiveNeedItems" }, null, null, null)
		}));
	}
}
