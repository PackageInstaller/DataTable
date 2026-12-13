using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTalismanEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTalismanEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhVGFsaXNtYW5FZmZlY3RJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byKeAwocQ29uZmlnRGF0YVRhbGlzbWFuRWZmZWN0SW5m\r\n            bxIKCgJJRBgCIAEoBRJNChtUYWxpc21hbkVmZmVjdENvbmRpdGlvbkxpc3QY\r\n            AyADKAsyKC5CbGFja0phY2suQ29uZmlnRGF0YS5UYWxpc21hbkVmZmVjdENv\r\n            bmQSFgoOQmF0dGxlQXNzaXN0SWQYBCABKAUSPAoQQmF0dGxlRWZmZWN0TGlz\r\n            dBgFIAMoCzIiLkJsYWNrSmFjay5Db25maWdEYXRhLkJhdHRsZUVmZmVjdBJA\r\n            ChBCYXR0bGVFZmZlY3RDb2VmGAYgAygLMiYuQmxhY2tKYWNrLkNvbmZpZ0Rh\r\n            dGEuQmF0dGxlRWZmZWN0Q29lZhJJChlCYXR0bGVFZmZlY3RDb25kaXRpb25M\r\n            aXN0GAcgAygLMiYuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQmF0dGxlRWZmZWN0\r\n            Q29uZBJACg1UcmlnZ2VyVGltaW5nGAggAygLMikuQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEuVGFsaXNtYW5UcmlnZ2VyVGltZWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTalismanEffectInfo), ConfigDataTalismanEffectInfo.Parser, new string[7] { "ID", "TalismanEffectConditionList", "BattleAssistId", "BattleEffectList", "BattleEffectCoef", "BattleEffectConditionList", "TriggerTiming" }, null, null, null)
		}));
	}
}
