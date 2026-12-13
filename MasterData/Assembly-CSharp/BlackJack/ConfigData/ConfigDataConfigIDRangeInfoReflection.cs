using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataConfigIDRangeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataConfigIDRangeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhQ29uZmlnSURSYW5nZUluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhIloKG0NvbmZpZ0RhdGFDb25maWdJRFJhbmdlSW5mbxIK\r\n            CgJJRBgBIAEoBRIYChBDb25maWdPYmplY3ROYW1lGAIgASgJEhUKDUNvbmZp\r\n            Z0lEUmFuZ2UYAyADKAViBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataConfigIDRangeInfo), ConfigDataConfigIDRangeInfo.Parser, new string[3] { "ID", "ConfigObjectName", "ConfigIDRange" }, null, null, null)
		}));
	}
}
