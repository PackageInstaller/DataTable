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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhQ29sbGVjdGlvbkluZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIoUBChhDb25maWdEYXRhQ29sbGVjdGlvbkluZm8SCgoCSUQY\r\n            AiABKAUSEgoKQWN0aXZpdHlJZBgDIAEoBRIOCgZJdGVtSWQYBCABKAUSDgoG\r\n            UmV3YXJkGAUgASgFEhIKCkRlc2NTdHJLZXkYBiABKAkSFQoNR2V0UGF0aFN0\r\n            cktleRgHIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCollectionInfo), ConfigDataCollectionInfo.Parser, new string[6] { "ID", "ActivityId", "ItemId", "Reward", "DescStrKey", "GetPathStrKey" }, null, null, null)
		}));
	}
}
