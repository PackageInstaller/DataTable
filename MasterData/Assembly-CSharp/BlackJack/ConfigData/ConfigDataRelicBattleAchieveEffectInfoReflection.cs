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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CixDb25maWdEYXRhUmVsaWNCYXR0bGVBY2hpZXZlRWZmZWN0SW5mby5wcm90\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iagomQ29uZmlnRGF0YVJlbGljQmF0\n            dGxlQWNoaWV2ZUVmZmVjdEluZm8SCgoCSUQYAiABKAUSDAoESWNvbhgDIAEo\n            CRISCgpEZXNjU3RyS2V5GAQgASgJEhIKCk5hbWVTdHJLZXkYBSABKAliBnBy\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRelicBattleAchieveEffectInfo), ConfigDataRelicBattleAchieveEffectInfo.Parser, new string[4] { "ID", "Icon", "DescStrKey", "NameStrKey" }, null, null, null)
		}));
	}
}
