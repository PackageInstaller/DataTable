using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMajorBattleFieldGridEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMajorBattleFieldGridEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci5Db25maWdEYXRhTWFqb3JCYXR0bGVGaWVsZEdyaWRFZmZlY3RJbmZvLnBy\r\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\r\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byLCAwooQ29uZmlnRGF0YU1ham9y\r\n            QmF0dGxlRmllbGRHcmlkRWZmZWN0SW5mbxIKCgJJRBgCIAEoBRIOCgZSZW1h\r\n            cmsYAyABKAkSQgoEVHlwZRgEIAEoDjI0LkJsYWNrSmFjay5Db25maWdEYXRh\r\n            Lk1ham9yQmF0dGxlRmllbGRHcmlkRWZmZWN0VHlwZRIKCgJQMRgFIAEoBRIK\r\n            CgJQMhgGIAEoBRIKCgJQMxgHIAEoBRIKCgJQNBgIIAEoBRIKCgJQNRgJIAEo\r\n            BRJMCgpDb25kaXRpb25zGAogAygLMjguQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\r\n            TWFqb3JCYXR0bGVGaWVsZEV2ZW50Q29uZGl0aW9uSXRlbRIRCglJc0R5bmFt\r\n            aWMYCyABKAgSUgoQVW5sb2NrQ29uZGl0aW9ucxgMIAMoCzI4LkJsYWNrSmFj\r\n            ay5Db25maWdEYXRhLk1ham9yQmF0dGxlRmllbGRFdmVudENvbmRpdGlvbkl0\r\n            ZW0SDAoESWNvbhgNIAEoCRIPCgdWaXNpYmxlGA4gASgIEhIKCk5hbWVTdHJL\r\n            ZXkYDyABKAkSEgoKRGVzY1N0cktleRgQIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMajorBattleFieldGridEffectInfo), ConfigDataMajorBattleFieldGridEffectInfo.Parser, new string[15]
			{
				"ID", "Remark", "Type", "P1", "P2", "P3", "P4", "P5", "Conditions", "IsDynamic",
				"UnlockConditions", "Icon", "Visible", "NameStrKey", "DescStrKey"
			}, null, null, null)
		}));
	}
}
