using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenBufInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenBufInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch5Db25maWdEYXRhU291U2hlbkJ1ZkluZm8ucHJvdG8SFEJsYWNrSmFjay5D\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\n            aW5lLnByb3RvIqECChhDb25maWdEYXRhU291U2hlbkJ1ZkluZm8SCgoCSUQY\n            AiABKAUSNQoHQnVmVHlwZRgDIAEoDjIkLkJsYWNrSmFjay5Db25maWdEYXRh\n            LlNvdVNoZW5CdWZUeXBlEgoKAlAxGAQgASgFEgoKAlAyGAUgASgFEgoKAlAz\n            GAYgASgFEgoKAlA0GAcgASgFEgoKAlA1GAggAygFEgoKAlA2GAkgASgFEhQK\n            DFRyaWdnZXJDb25kcxgKIAMoBRIUCgxUcmlnZ2VyQ291bnQYCyABKAUSEwoL\n            RGV0YWNoQ29uZHMYDCADKAUSEwoLQWN0aXZlQ29uZHMYDSADKAUSEAoISXNV\n            bmlxdWUYDiABKAUSEgoKTmFtZVN0cktleRgPIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenBufInfo), ConfigDataSouShenBufInfo.Parser, new string[14]
			{
				"ID", "BufType", "P1", "P2", "P3", "P4", "P5", "P6", "TriggerConds", "TriggerCount",
				"DetachConds", "ActiveConds", "IsUnique", "NameStrKey"
			}, null, null, null)
		}));
	}
}
