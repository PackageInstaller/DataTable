using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouDifficultyEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouDifficultyEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhWGl5b3VEaWZmaWN1bHR5RWZmZWN0SW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8imAIKI0NvbmZpZ0RhdGFYaXlvdURpZmZp\r\n            Y3VsdHlFZmZlY3RJbmZvEgoKAklEGAIgASgFEhUKDVByZURpZmZpY3VsdHkY\r\n            AyABKAUSDQoFTGV2ZWwYBCABKAUSTQoURGlmZmljdWx0eUVmZmVjdFR5cGUY\r\n            BSABKA4yLy5CbGFja0phY2suQ29uZmlnRGF0YS5YaXlvdURpZmZpY3VsdHlF\r\n            ZmZlY3RUeXBlEgoKAlAxGAYgASgFEgoKAlAyGAcgASgFEhYKDkJvc3NEYW1h\r\n            Z2VSYXRlGAggASgFEhIKCk5hbWVTdHJLZXkYCSABKAkSEgoKRGVzY1N0cktl\r\n            eRgKIAEoCRIYChBVbmxjb2tEZXNjU3RyS2V5GAsgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouDifficultyEffectInfo), ConfigDataXiyouDifficultyEffectInfo.Parser, new string[10] { "ID", "PreDifficulty", "Level", "DifficultyEffectType", "P1", "P2", "BossDamageRate", "NameStrKey", "DescStrKey", "UnlcokDescStrKey" }, null, null, null)
		}));
	}
}
