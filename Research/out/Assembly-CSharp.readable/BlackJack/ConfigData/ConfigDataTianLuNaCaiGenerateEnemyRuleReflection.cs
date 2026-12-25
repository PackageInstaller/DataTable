using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTianLuNaCaiGenerateEnemyRuleReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTianLuNaCaiGenerateEnemyRuleReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhVGlhbkx1TmFDYWlHZW5lcmF0ZUVuZW15UnVsZS5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8igQEKJkNvbmZpZ0RhdGFUaWFuTHVO\r\n            YUNhaUdlbmVyYXRlRW5lbXlSdWxlEgoKAklEGAIgASgFEhcKD1N0YWdlT25l\r\n            VG90YWxIUBgDIAEoBRIXCg9TdGFnZVR3b1RvdGFsSHAYBCABKAUSGQoRU3Rh\r\n            Z2VUaHJlZVRvdGFsSHAYBSABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTianLuNaCaiGenerateEnemyRule), ConfigDataTianLuNaCaiGenerateEnemyRule.Parser, new string[4] { "ID", "StageOneTotalHP", "StageTwoTotalHp", "StageThreeTotalHp" }, null, null, null)
		}));
	}
}
