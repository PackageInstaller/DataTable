using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMajorBattleFieldSupplyBattleEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMajorBattleFieldSupplyBattleEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjZDb25maWdEYXRhTWFqb3JCYXR0bGVGaWVsZFN1cHBseUJhdHRsZUVmZmVj\r\n            dEluZm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBl\r\n            RGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvInsKMENvbmZpZ0Rh\r\n            dGFNYWpvckJhdHRsZUZpZWxkU3VwcGx5QmF0dGxlRWZmZWN0SW5mbxIKCgJJ\r\n            RBgCIAEoBRIUCgxFZmZlY3RTdXBwbHkYAyABKAUSEQoJRWZmZWN0SWRzGAQg\r\n            AygFEhIKCkRlc2NTdHJLZXkYBSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMajorBattleFieldSupplyBattleEffectInfo), ConfigDataMajorBattleFieldSupplyBattleEffectInfo.Parser, new string[4] { "ID", "EffectSupply", "EffectIds", "DescStrKey" }, null, null, null)
		}));
	}
}
