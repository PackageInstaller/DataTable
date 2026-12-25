using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleReportWallAdvancedRuleReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleReportWallAdvancedRuleReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhQmF0dGxlUmVwb3J0V2FsbEFkdmFuY2VkUnVsZS5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iXAomQ29uZmlnRGF0YUJhdHRsZVJl\r\n            cG9ydFdhbGxBZHZhbmNlZFJ1bGUSCgoCSUQYAiABKAUSEgoKU29ydFdlaWdo\r\n            dBgDIAEoBRISCgpOYW1lU3RyS2V5GAQgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleReportWallAdvancedRule), ConfigDataBattleReportWallAdvancedRule.Parser, new string[3] { "ID", "SortWeight", "NameStrKey" }, null, null, null)
		}));
	}
}
