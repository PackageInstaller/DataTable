using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWuDaoCupEntryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWuDaoCupEntryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhV3VEYW9DdXBFbnRyeUluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvInsKG0NvbmZpZ0RhdGFXdURhb0N1cEVudHJ5SW5mbxIK\r\n            CgJJRBgCIAEoBRISCgpBY3Rpdml0eUlkGAMgASgFEg8KB1NlY3RJZHMYBCAD\r\n            KAUSFQoNUHJvc3Blcml0eUlkcxgFIAMoBRIUCgxEaWZmaWN1bHRpZXMYBiAD\r\n            KAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWuDaoCupEntryInfo), ConfigDataWuDaoCupEntryInfo.Parser, new string[5] { "ID", "ActivityId", "SectIds", "ProsperityIds", "Difficulties" }, null, null, null)
		}));
	}
}
