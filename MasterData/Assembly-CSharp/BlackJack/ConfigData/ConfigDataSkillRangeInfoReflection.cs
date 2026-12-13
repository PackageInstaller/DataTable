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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch5Db25maWdEYXRhU2tpbGxSYW5nZUluZm8ucHJvdG8SFEJsYWNrSmFjay5D\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\n            aW5lLnByb3RvIuAHChhDb25maWdEYXRhU2tpbGxSYW5nZUluZm8SCgoCSUQY\n            AiABKAUSPQoQU3JjU2tpbGxGcm9tVHlwZRgDIAEoDjIjLkJsYWNrSmFjay5D\n            b25maWdEYXRhLlNraWxsRm9ybVR5cGUSFgoOTWF4U2VsZWN0UmFuZ2UYBCAB\n            KAUSXwoyU2tpbGxGb3JtVHlwZVRyYW5zZm9ybUJ5QWRkaXRpb25hbFNraWxs\n            U2VsZWN0UmFuZ2UYBSADKA4yIy5CbGFja0phY2suQ29uZmlnRGF0YS5Ta2ls\n            bEZvcm1UeXBlEl8KMlNraWxsRm9ybVR5cGVUcmFuc2Zvcm1CeUFkZGl0aW9u\n            YWxTa2lsbEVmZmVjdFJhbmdlGAYgAygOMiMuQmxhY2tKYWNrLkNvbmZpZ0Rh\n            dGEuU2tpbGxGb3JtVHlwZRJlCjhTa2lsbEZvcm1UeXBlVHJhbnNmb3JtQnlB\n            ZGRpdGlvbmFsQ29tbW9uU2tpbGxTZWxlY3RSYW5nZRgHIAMoDjIjLkJsYWNr\n            SmFjay5Db25maWdEYXRhLlNraWxsRm9ybVR5cGUSWQosU2tpbGxGb3JtVHlw\n            ZVRyYW5zZm9ybUJ5TGVzc1NraWxsU2VsZWN0UmFuZ2UYCCADKA4yIy5CbGFj\n            a0phY2suQ29uZmlnRGF0YS5Ta2lsbEZvcm1UeXBlElkKLFNraWxsRm9ybVR5\n            cGVUcmFuc2Zvcm1CeUxlc3NTa2lsbEVmZmVjdFJhbmdlGAkgAygOMiMuQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEuU2tpbGxGb3JtVHlwZRJfCjJTa2lsbEZvcm1U\n            eXBlVHJhbnNmb3JtQnlMZXNzQ29tbW9uU2tpbGxTZWxlY3RSYW5nZRgKIAMo\n            DjIjLkJsYWNrSmFjay5Db25maWdEYXRhLlNraWxsRm9ybVR5cGUSVQooU2tp\n            bGxGb3JtVHlwZVRyYW5zZm9ybUJ5Rml4ZWRTZWxlY3RSYW5nZRgLIAMoDjIj\n            LkJsYWNrSmFjay5Db25maWdEYXRhLlNraWxsRm9ybVR5cGUSJAocQ29tbW9u\n            U2tpbGxTZWxlY3RSYW5nZVN0cktleRgMIAEoCRIcChRBdHRhY2tUeXBlTmFt\n            ZVN0cktleRgNIAEoCRIeChZTa2lsbFNlbGVjdFJhbmdlU3RyS2V5GA4gASgJ\n            Eh4KFlNraWxsRWZmZWN0UmFuZ2VTdHJLZXkYDyABKAkSIgoaQm9zc1NraWxs\n            U2VsZWN0UmFuZ2VTdHJLZXkYECABKAkSIgoaQm9zc1NraWxsRWZmZWN0UmFu\n            Z2VTdHJLZXkYESABKAliBnByb3RvMw=="), new FileDescriptor[2]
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
