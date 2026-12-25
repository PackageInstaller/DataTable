using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildBattleAttackInstructionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildBattleAttackInstructionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjBDb25maWdEYXRhR3VpbGRCYXR0bGVBdHRhY2tJbnN0cnVjdGlvbkluZm8u\r\n            cHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5l\r\n            LnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIjgKKkNvbmZpZ0RhdGFHdWls\r\n            ZEJhdHRsZUF0dGFja0luc3RydWN0aW9uSW5mbxIKCgJJRBgCIAEoBWIGcHJv\r\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildBattleAttackInstructionInfo), ConfigDataGuildBattleAttackInstructionInfo.Parser, new string[1] { "ID" }, null, null, null)
		}));
	}
}
