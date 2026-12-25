using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMajorBattleFieldPresentationTriggerInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMajorBattleFieldPresentationTriggerInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjdDb25maWdEYXRhTWFqb3JCYXR0bGVGaWVsZFByZXNlbnRhdGlvblRyaWdn\r\n            ZXJJbmZvLnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlw\r\n            ZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byK+AQoxQ29uZmln\r\n            RGF0YU1ham9yQmF0dGxlRmllbGRQcmVzZW50YXRpb25UcmlnZ2VySW5mbxIK\r\n            CgJJRBgCIAEoBRIPCgdFbnRyeUlkGAMgASgFElMKCkNvbmRpdGlvbnMYBCAD\r\n            KAsyPy5CbGFja0phY2suQ29uZmlnRGF0YS5NYWpvckJhdHRsZUZpZWxkUHJl\r\n            c2VudGF0aW9uQ29uZGl0aW9uSXRlbRIXCg9QcmVzZW50YXRpb25JZHMYBSAD\r\n            KAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMajorBattleFieldPresentationTriggerInfo), ConfigDataMajorBattleFieldPresentationTriggerInfo.Parser, new string[4] { "ID", "EntryId", "Conditions", "PresentationIds" }, null, null, null)
		}));
	}
}
