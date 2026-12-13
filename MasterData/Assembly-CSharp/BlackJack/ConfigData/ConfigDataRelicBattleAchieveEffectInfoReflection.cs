using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRelicBattleAchieveEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRelicBattleAchieveEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhUmVsaWNCYXR0bGVBY2hpZXZlRWZmZWN0SW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iagomQ29uZmlnRGF0YVJlbGljQmF0\r\n            dGxlQWNoaWV2ZUVmZmVjdEluZm8SCgoCSUQYAiABKAUSDAoESWNvbhgDIAEo\r\n            CRISCgpEZXNjU3RyS2V5GAQgASgJEhIKCk5hbWVTdHJLZXkYBSABKAliBnBy\r\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRelicBattleAchieveEffectInfo), ConfigDataRelicBattleAchieveEffectInfo.Parser, new string[4] { "ID", "Icon", "DescStrKey", "NameStrKey" }, null, null, null)
		}));
	}
}
