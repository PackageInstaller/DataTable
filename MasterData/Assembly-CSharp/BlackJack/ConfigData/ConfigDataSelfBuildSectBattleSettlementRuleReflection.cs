using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSelfBuildSectBattleSettlementRuleReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSelfBuildSectBattleSettlementRuleReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjFDb25maWdEYXRhU2VsZkJ1aWxkU2VjdEJhdHRsZVNldHRsZW1lbnRSdWxl\n            LnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmlu\n            ZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byKAAQorQ29uZmlnRGF0YVNl\n            bGZCdWlsZFNlY3RCYXR0bGVTZXR0bGVtZW50UnVsZRIKCgJJRBgCIAEoBRIQ\n            CghNaW5Gb3JjZRgDIAEoBRIRCglNaW5Nb3JhbGUYBCABKAUSEQoJQmFzZUZv\n            cmNlGAUgASgFEg0KBUlzV2luGAYgASgIYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelfBuildSectBattleSettlementRule), ConfigDataSelfBuildSectBattleSettlementRule.Parser, new string[5] { "ID", "MinForce", "MinMorale", "BaseForce", "IsWin" }, null, null, null)
		}));
	}
}
