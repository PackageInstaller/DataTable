using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildAttackInstructionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildAttackInstructionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhR3VpbGRBdHRhY2tJbnN0cnVjdGlvbkluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIkQKJENvbmZpZ0RhdGFHdWlsZEF0dGFj\r\n            a0luc3RydWN0aW9uSW5mbxIKCgJJRBgCIAEoBRIQCghSZXNvdXJjZRgDIAEo\r\n            CWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildAttackInstructionInfo), ConfigDataGuildAttackInstructionInfo.Parser, new string[2] { "ID", "Resource" }, null, null, null)
		}));
	}
}
