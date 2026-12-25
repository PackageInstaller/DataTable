using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataJiuruCompanionGradeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataJiuruCompanionGradeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhSml1cnVDb21wYW5pb25HcmFkZUluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvImsKIUNvbmZpZ0RhdGFKaXVydUNvbXBhbmlv\r\n            bkdyYWRlSW5mbxIKCgJJRBgCIAEoBRISCgpQcmVHcmFkZUlkGAMgASgFEhIK\r\n            CkFjdGl2aXR5SWQYBCABKAUSEgoKTmFtZVN0cktleRgFIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJiuruCompanionGradeInfo), ConfigDataJiuruCompanionGradeInfo.Parser, new string[4] { "ID", "PreGradeId", "ActivityId", "NameStrKey" }, null, null, null)
		}));
	}
}
