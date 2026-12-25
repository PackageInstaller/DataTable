using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSoulLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSoulLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhU291bExldmVsSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8icwoXQ29uZmlnRGF0YVNvdWxMZXZlbEluZm8SCgoCSUQYAiAB\r\n            KAUSCwoDRXhwGAMgASgFEhMKC1VubG9ja0NvdW50GAQgASgFEhcKD05lZWRQ\r\n            bGF5ZXJMZXZlbBgFIAEoBRIRCglLZWVwUmF0aW8YBiABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSoulLevelInfo), ConfigDataSoulLevelInfo.Parser, new string[5] { "ID", "Exp", "UnlockCount", "NeedPlayerLevel", "KeepRatio" }, null, null, null)
		}));
	}
}
