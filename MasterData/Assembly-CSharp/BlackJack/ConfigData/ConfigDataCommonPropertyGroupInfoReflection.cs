using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCommonPropertyGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCommonPropertyGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhQ29tbW9uUHJvcGVydHlHcm91cEluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIm0KIUNvbmZpZ0RhdGFDb21tb25Qcm9wZXJ0\r\n            eUdyb3VwSW5mbxIKCgJJRBgCIAEoBRI8CgpQcm9wZXJ0aWVzGAMgAygLMigu\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29tbW9uUHJvcGVydHlJbmZvYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCommonPropertyGroupInfo), ConfigDataCommonPropertyGroupInfo.Parser, new string[2] { "ID", "Properties" }, null, null, null)
		}));
	}
}
