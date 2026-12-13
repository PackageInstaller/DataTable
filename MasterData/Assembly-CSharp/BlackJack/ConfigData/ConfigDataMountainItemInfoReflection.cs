using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMountainItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMountainItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhTW91bnRhaW5JdGVtSW5mby5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8i6AEKGkNvbmZpZ0RhdGFNb3VudGFpbkl0ZW1JbmZvEgoK\r\n            AklEGAIgASgFEjQKBFR5cGUYAyABKA4yJi5CbGFja0phY2suQ29uZmlnRGF0\r\n            YS5Nb3VudGFpbkl0ZW1UeXBlEhIKCkZ1bmNQYXJhbTEYBCABKAUSEgoKRnVu\r\n            Y1BhcmFtMhgFIAEoCBIxCgpGdW5jUGFyYW0zGAYgAygLMh0uQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEuSW50UGFpchItCgVQcmljZRgHIAMoCzIeLkJsYWNrSmFj\r\n            ay5Db25maWdEYXRhLkl0ZW1JbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMountainItemInfo), ConfigDataMountainItemInfo.Parser, new string[6] { "ID", "Type", "FuncParam1", "FuncParam2", "FuncParam3", "Price" }, null, null, null)
		}));
	}
}
