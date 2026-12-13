using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleTypeRelationshipWithBattleFormationArchiveTypeReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleTypeRelationshipWithBattleFormationArchiveTypeReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CkRDb25maWdEYXRhQmF0dGxlVHlwZVJlbGF0aW9uc2hpcFdpdGhCYXR0bGVG\n            b3JtYXRpb25BcmNoaXZlVHlwZS5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0Rh\n            dGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJv\n            dG8i2AEKPkNvbmZpZ0RhdGFCYXR0bGVUeXBlUmVsYXRpb25zaGlwV2l0aEJh\n            dHRsZUZvcm1hdGlvbkFyY2hpdmVUeXBlEgoKAklEGAIgASgFEjQKCkJhdHRs\n            ZVR5cGUYAyABKA4yIC5CbGFja0phY2suQ29uZmlnRGF0YS5CYXR0bGVUeXBl\n            ElQKGkJhdHRsZUZvcm1hdGlvbkFyY2hpdmVUeXBlGAQgASgOMjAuQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEuQmF0dGxlRm9ybWF0aW9uQXJjaGl2ZVR5cGViBnBy\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleTypeRelationshipWithBattleFormationArchiveType), ConfigDataBattleTypeRelationshipWithBattleFormationArchiveType.Parser, new string[3] { "ID", "BattleType", "BattleFormationArchiveType" }, null, null, null)
		}));
	}
}
