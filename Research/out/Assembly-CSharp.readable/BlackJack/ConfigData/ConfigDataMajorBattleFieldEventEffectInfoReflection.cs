using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMajorBattleFieldEventEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMajorBattleFieldEventEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci9Db25maWdEYXRhTWFqb3JCYXR0bGVGaWVsZEV2ZW50RWZmZWN0SW5mby5w\r\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\r\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iuAEKKUNvbmZpZ0RhdGFNYWpv\r\n            ckJhdHRsZUZpZWxkRXZlbnRFZmZlY3RJbmZvEgoKAklEGAIgASgFEkMKBFR5\r\n            cGUYAyABKA4yNS5CbGFja0phY2suQ29uZmlnRGF0YS5NYWpvckJhdHRsZUZp\r\n            ZWxkRXZlbnRFZmZlY3RUeXBlEgoKAlAxGAQgASgFEgoKAlAyGAUgASgFEgoK\r\n            AlAzGAYgASgFEgoKAlA0GAcgASgFEgoKAlA1GAggASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMajorBattleFieldEventEffectInfo), ConfigDataMajorBattleFieldEventEffectInfo.Parser, new string[7] { "ID", "Type", "P1", "P2", "P3", "P4", "P5" }, null, null, null)
		}));
	}
}
