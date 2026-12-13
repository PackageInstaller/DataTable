using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildBattleBalanceInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildBattleBalanceInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhR3VpbGRCYXR0bGVCYWxhbmNlSW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8icAogQ29uZmlnRGF0YUd1aWxkQmF0dGxlQmFs\n            YW5jZUluZm8SCgoCSUQYAiABKAUSIAoYQmF0dGxlQmFsYW5jZUFkZERpc3Rh\n            bmNlGAMgASgFEh4KFkZpbmFsQmFsYW5jZURyb3BJZExpc3QYBCADKAViBnBy\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildBattleBalanceInfo), ConfigDataGuildBattleBalanceInfo.Parser, new string[3] { "ID", "BattleBalanceAddDistance", "FinalBalanceDropIdList" }, null, null, null)
		}));
	}
}
