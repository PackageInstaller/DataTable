using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCollectionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCollectionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch5Db25maWdEYXRhQ29sbGVjdGlvbkluZm8ucHJvdG8SFEJsYWNrSmFjay5D\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\n            aW5lLnByb3RvIoUBChhDb25maWdEYXRhQ29sbGVjdGlvbkluZm8SCgoCSUQY\n            AiABKAUSEgoKQWN0aXZpdHlJZBgDIAEoBRIOCgZJdGVtSWQYBCABKAUSDgoG\n            UmV3YXJkGAUgASgFEhIKCkRlc2NTdHJLZXkYBiABKAkSFQoNR2V0UGF0aFN0\n            cktleRgHIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCollectionInfo), ConfigDataCollectionInfo.Parser, new string[6] { "ID", "ActivityId", "ItemId", "Reward", "DescStrKey", "GetPathStrKey" }, null, null, null)
		}));
	}
}
