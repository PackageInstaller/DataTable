using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSkillRangeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSkillRangeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhU2tpbGxSYW5nZUluZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIuAHChhDb25maWdEYXRhU2tpbGxSYW5nZUluZm8SCgoCSUQY\r\n            AiABKAUSPQoQU3JjU2tpbGxGcm9tVHlwZRgDIAEoDjIjLkJsYWNrSmFjay5D\r\n            b25maWdEYXRhLlNraWxsRm9ybVR5cGUSFgoOTWF4U2VsZWN0UmFuZ2UYBCAB\r\n            KAUSXwoyU2tpbGxGb3JtVHlwZVRyYW5zZm9ybUJ5QWRkaXRpb25hbFNraWxs\r\n            U2VsZWN0UmFuZ2UYBSADKA4yIy5CbGFja0phY2suQ29uZmlnRGF0YS5Ta2ls\r\n            bEZvcm1UeXBlEl8KMlNraWxsRm9ybVR5cGVUcmFuc2Zvcm1CeUFkZGl0aW9u\r\n            YWxTa2lsbEVmZmVjdFJhbmdlGAYgAygOMiMuQmxhY2tKYWNrLkNvbmZpZ0Rh\r\n            dGEuU2tpbGxGb3JtVHlwZRJlCjhTa2lsbEZvcm1UeXBlVHJhbnNmb3JtQnlB\r\n            ZGRpdGlvbmFsQ29tbW9uU2tpbGxTZWxlY3RSYW5nZRgHIAMoDjIjLkJsYWNr\r\n            SmFjay5Db25maWdEYXRhLlNraWxsRm9ybVR5cGUSWQosU2tpbGxGb3JtVHlw\r\n            ZVRyYW5zZm9ybUJ5TGVzc1NraWxsU2VsZWN0UmFuZ2UYCCADKA4yIy5CbGFj\r\n            a0phY2suQ29uZmlnRGF0YS5Ta2lsbEZvcm1UeXBlElkKLFNraWxsRm9ybVR5\r\n            cGVUcmFuc2Zvcm1CeUxlc3NTa2lsbEVmZmVjdFJhbmdlGAkgAygOMiMuQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEuU2tpbGxGb3JtVHlwZRJfCjJTa2lsbEZvcm1U\r\n            eXBlVHJhbnNmb3JtQnlMZXNzQ29tbW9uU2tpbGxTZWxlY3RSYW5nZRgKIAMo\r\n            DjIjLkJsYWNrSmFjay5Db25maWdEYXRhLlNraWxsRm9ybVR5cGUSVQooU2tp\r\n            bGxGb3JtVHlwZVRyYW5zZm9ybUJ5Rml4ZWRTZWxlY3RSYW5nZRgLIAMoDjIj\r\n            LkJsYWNrSmFjay5Db25maWdEYXRhLlNraWxsRm9ybVR5cGUSJAocQ29tbW9u\r\n            U2tpbGxTZWxlY3RSYW5nZVN0cktleRgMIAEoCRIcChRBdHRhY2tUeXBlTmFt\r\n            ZVN0cktleRgNIAEoCRIeChZTa2lsbFNlbGVjdFJhbmdlU3RyS2V5GA4gASgJ\r\n            Eh4KFlNraWxsRWZmZWN0UmFuZ2VTdHJLZXkYDyABKAkSIgoaQm9zc1NraWxs\r\n            U2VsZWN0UmFuZ2VTdHJLZXkYECABKAkSIgoaQm9zc1NraWxsRWZmZWN0UmFu\r\n            Z2VTdHJLZXkYESABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSkillRangeInfo), ConfigDataSkillRangeInfo.Parser, new string[16]
			{
				"ID", "SrcSkillFromType", "MaxSelectRange", "SkillFormTypeTransformByAdditionalSkillSelectRange", "SkillFormTypeTransformByAdditionalSkillEffectRange", "SkillFormTypeTransformByAdditionalCommonSkillSelectRange", "SkillFormTypeTransformByLessSkillSelectRange", "SkillFormTypeTransformByLessSkillEffectRange", "SkillFormTypeTransformByLessCommonSkillSelectRange", "SkillFormTypeTransformByFixedSelectRange",
				"CommonSkillSelectRangeStrKey", "AttackTypeNameStrKey", "SkillSelectRangeStrKey", "SkillEffectRangeStrKey", "BossSkillSelectRangeStrKey", "BossSkillEffectRangeStrKey"
			}, null, null, null)
		}));
	}
}
