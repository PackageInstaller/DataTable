using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFundInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFundInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChhDb25maWdEYXRhRnVuZEluZm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdE\n            YXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnBy\n            b3RvIlMKEkNvbmZpZ0RhdGFGdW5kSW5mbxIKCgJJRBgCIAEoBRIdChVBY3Rp\n            dmVHaWZ0U3RvcmVJdGVtSWQYAyABKAUSEgoKQWN0aXZpdHlJZBgEIAEoBWIG\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFundInfo), ConfigDataFundInfo.Parser, new string[3] { "ID", "ActiveGiftStoreItemId", "ActivityId" }, null, null, null)
		}));
	}
}
