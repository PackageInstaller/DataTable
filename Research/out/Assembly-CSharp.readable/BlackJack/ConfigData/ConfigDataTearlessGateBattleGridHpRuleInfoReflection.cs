using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateBattleGridHpRuleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateBattleGridHpRuleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjBDb25maWdEYXRhVGVhcmxlc3NHYXRlQmF0dGxlR3JpZEhwUnVsZUluZm8u\r\n            cHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5l\r\n            LnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIn0KKkNvbmZpZ0RhdGFUZWFy\r\n            bGVzc0dhdGVCYXR0bGVHcmlkSHBSdWxlSW5mbxIKCgJJRBgCIAEoBRIZChFF\r\n            eHRlcm5hbEhwUGVyY2VudBgDIAEoBRIZChFJbnRlcm5hbEhwUGVyY2VudBgE\r\n            IAEoBRINCgVHcm91cBgFIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateBattleGridHpRuleInfo), ConfigDataTearlessGateBattleGridHpRuleInfo.Parser, new string[4] { "ID", "ExternalHpPercent", "InternalHpPercent", "Group" }, null, null, null)
		}));
	}
}
