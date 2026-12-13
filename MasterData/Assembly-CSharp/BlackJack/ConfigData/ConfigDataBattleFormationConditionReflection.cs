using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleFormationConditionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleFormationConditionReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CihDb25maWdEYXRhQmF0dGxlRm9ybWF0aW9uQ29uZGl0aW9uLnByb3RvEhRC\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\n            U3ViRGF0YURlZmluZS5wcm90byKWAQoiQ29uZmlnRGF0YUJhdHRsZUZvcm1h\n            dGlvbkNvbmRpdGlvbhIKCgJJRBgCIAEoBRJECghDb25kVHlwZRgDIAEoDjIy\n            LkJsYWNrSmFjay5Db25maWdEYXRhLkJhdHRsZUZvcm1hdGlvbkNvbmRpdGlv\n            blR5cGUSDgoGUGFyYW0xGAQgASgFEg4KBlBhcmFtMhgFIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleFormationCondition), ConfigDataBattleFormationCondition.Parser, new string[4] { "ID", "CondType", "Param1", "Param2" }, null, null, null)
		}));
	}
}
