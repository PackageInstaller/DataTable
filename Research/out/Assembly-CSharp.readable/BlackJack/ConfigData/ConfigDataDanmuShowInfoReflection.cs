using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDanmuShowInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDanmuShowInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhRGFubXVTaG93SW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8ibQoXQ29uZmlnRGF0YURhbm11U2hvd0luZm8SCgoCSUQYAiAB\r\n            KAUSNAoKQmF0dGxlVHlwZRgDIAEoDjIgLkJsYWNrSmFjay5Db25maWdEYXRh\r\n            LkJhdHRsZVR5cGUSEAoISXNFbmFibGUYBCABKAhiBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDanmuShowInfo), ConfigDataDanmuShowInfo.Parser, new string[3] { "ID", "BattleType", "IsEnable" }, null, null, null)
		}));
	}
}
