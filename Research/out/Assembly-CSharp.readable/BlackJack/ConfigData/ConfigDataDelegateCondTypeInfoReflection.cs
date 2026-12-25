using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDelegateCondTypeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDelegateCondTypeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhRGVsZWdhdGVDb25kVHlwZUluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIlUKHkNvbmZpZ0RhdGFEZWxlZ2F0ZUNvbmRUeXBl\r\n            SW5mbxIKCgJJRBgCIAEoBRISCgpEZXNjU3RyS2V5GAMgASgJEhMKC0Rlc2My\r\n            U3RyS2V5GAQgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDelegateCondTypeInfo), ConfigDataDelegateCondTypeInfo.Parser, new string[3] { "ID", "DescStrKey", "Desc2StrKey" }, null, null, null)
		}));
	}
}
