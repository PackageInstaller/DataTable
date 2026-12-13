using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHotSpringLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHotSpringLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhSG90U3ByaW5nTGV2ZWxJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byKsAgocQ29uZmlnRGF0YUhvdFNwcmluZ0xldmVsSW5m\r\n            bxIKCgJJRBgCIAEoBRINCgVQcmVJZBgDIAEoBRI9ChBVbmxvY2tDb25kaXRp\r\n            b25zGAQgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5m\r\n            bxIRCglQYXNzU29jcmUYBSABKAUSGwoTU3ByaW5nRmVzdGl2YWxMZXZlbBgG\r\n            IAEoBRIXCg9SYW5kb21Sb2xlQ291bnQYByABKAUSDQoFUm9sZXMYCCADKAUS\r\n            DwoHV2VpZ2h0cxgJIAMoBRISCgpMZXZlbE1hcElkGAogASgFEhIKCk5hbWVT\r\n            dHJLZXkYCyABKAkSIQoZVW5sb2NrQ29uZGl0aW9uRGVzY1N0cktleRgMIAEo\r\n            CWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHotSpringLevelInfo), ConfigDataHotSpringLevelInfo.Parser, new string[11]
			{
				"ID", "PreId", "UnlockConditions", "PassSocre", "SpringFestivalLevel", "RandomRoleCount", "Roles", "Weights", "LevelMapId", "NameStrKey",
				"UnlockConditionDescStrKey"
			}, null, null, null)
		}));
	}
}
