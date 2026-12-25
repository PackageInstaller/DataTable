using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateFatigueRuleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateFatigueRuleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhVGVhcmxlc3NHYXRlRmF0aWd1ZVJ1bGVJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byKcAQolQ29uZmlnRGF0YVRlYXJsZXNz\r\n            R2F0ZUZhdGlndWVSdWxlSW5mbxIKCgJJRBgCIAEoBRIUCgxGYXRpZ3VlVmFs\r\n            dWUYAyABKAUSFgoOQmF0dGxlQXNzaXN0SWQYBCABKAUSDQoFR3JvdXAYBSAB\r\n            KAUSFgoOQ2FuU3RhcnRCYXR0bGUYBiABKAgSEgoKRGVzY1N0cktleRgHIAEo\r\n            CWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateFatigueRuleInfo), ConfigDataTearlessGateFatigueRuleInfo.Parser, new string[6] { "ID", "FatigueValue", "BattleAssistId", "Group", "CanStartBattle", "DescStrKey" }, null, null, null)
		}));
	}
}
