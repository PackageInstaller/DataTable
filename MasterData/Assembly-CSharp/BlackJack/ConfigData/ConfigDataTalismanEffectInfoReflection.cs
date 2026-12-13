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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiJDb25maWdEYXRhVGFsaXNtYW5FZmZlY3RJbmZvLnByb3RvEhRCbGFja0ph\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\n            YURlZmluZS5wcm90byKeAwocQ29uZmlnRGF0YVRhbGlzbWFuRWZmZWN0SW5m\n            bxIKCgJJRBgCIAEoBRJNChtUYWxpc21hbkVmZmVjdENvbmRpdGlvbkxpc3QY\n            AyADKAsyKC5CbGFja0phY2suQ29uZmlnRGF0YS5UYWxpc21hbkVmZmVjdENv\n            bmQSFgoOQmF0dGxlQXNzaXN0SWQYBCABKAUSPAoQQmF0dGxlRWZmZWN0TGlz\n            dBgFIAMoCzIiLkJsYWNrSmFjay5Db25maWdEYXRhLkJhdHRsZUVmZmVjdBJA\n            ChBCYXR0bGVFZmZlY3RDb2VmGAYgAygLMiYuQmxhY2tKYWNrLkNvbmZpZ0Rh\n            dGEuQmF0dGxlRWZmZWN0Q29lZhJJChlCYXR0bGVFZmZlY3RDb25kaXRpb25M\n            aXN0GAcgAygLMiYuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQmF0dGxlRWZmZWN0\n            Q29uZBJACg1UcmlnZ2VyVGltaW5nGAggAygLMikuQmxhY2tKYWNrLkNvbmZp\n            Z0RhdGEuVGFsaXNtYW5UcmlnZ2VyVGltZWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTalismanEffectInfo), ConfigDataTalismanEffectInfo.Parser, new string[7] { "ID", "TalismanEffectConditionList", "BattleAssistId", "BattleEffectList", "BattleEffectCoef", "BattleEffectConditionList", "TriggerTiming" }, null, null, null)
		}));
	}
}
