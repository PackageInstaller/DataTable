using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleSceneFacilitieFormationInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleSceneFacilitieFormationInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjFDb25maWdEYXRhQmF0dGxlU2NlbmVGYWNpbGl0aWVGb3JtYXRpb25JbmZv\r\n            LnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmlu\r\n            ZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byL7AQorQ29uZmlnRGF0YUJh\r\n            dHRsZVNjZW5lRmFjaWxpdGllRm9ybWF0aW9uSW5mbxIKCgJJRBgCIAEoBRIb\r\n            ChNBdHRhY2tGYWNpbGl0aWVMaXN0GAMgAygFEhsKE0RlZmVuZEZhY2lsaXRp\r\n            ZUxpc3QYBCADKAUSQgoWQXR0YWNrQXJlYUZvckZhY2lsaXRpZRgFIAMoCzIi\r\n            LkJsYWNrSmFjay5Db25maWdEYXRhLkdyaWRQb3NpdGlvbhJCChZEZWZlbmRB\r\n            cmVhRm9yRmFjaWxpdGllGAYgAygLMiIuQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\r\n            R3JpZFBvc2l0aW9uYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleSceneFacilitieFormationInfo), ConfigDataBattleSceneFacilitieFormationInfo.Parser, new string[5] { "ID", "AttackFacilitieList", "DefendFacilitieList", "AttackAreaForFacilitie", "DefendAreaForFacilitie" }, null, null, null)
		}));
	}
}
