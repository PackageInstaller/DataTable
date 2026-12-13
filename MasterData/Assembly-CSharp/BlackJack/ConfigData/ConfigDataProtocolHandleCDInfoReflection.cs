using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataProtocolHandleCDInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataProtocolHandleCDInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhUHJvdG9jb2xIYW5kbGVDREluZm8ucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIlIKHkNvbmZpZ0RhdGFQcm90b2NvbEhhbmRsZUNE\n            SW5mbxIKCgJJRBgCIAEoBRILCgNSZXEYAyABKAkSCwoDQWNrGAQgASgJEgoK\n            AkNEGAUgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataProtocolHandleCDInfo), ConfigDataProtocolHandleCDInfo.Parser, new string[4] { "ID", "Req", "Ack", "CD" }, null, null, null)
		}));
	}
}
