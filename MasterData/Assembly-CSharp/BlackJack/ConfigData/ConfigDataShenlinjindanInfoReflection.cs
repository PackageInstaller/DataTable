using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataShenlinjindanInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataShenlinjindanInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhU2hlbmxpbmppbmRhbkluZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvIpkBChtDb25maWdEYXRhU2hlbmxpbmppbmRhbkluZm8S\n            CgoCSUQYAiABKAUSRQoNVXNlQ29uZGl0aW9ucxgDIAMoCzIuLkJsYWNrSmFj\n            ay5Db25maWdEYXRhLlNoZW5saW5qaW5kYW5Vc2VDb25kSW5mbxISCgpUZW1w\n            bGF0ZUlkGAQgASgFEhMKC1N0b3JlSXRlbUlkGAUgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataShenlinjindanInfo), ConfigDataShenlinjindanInfo.Parser, new string[4] { "ID", "UseConditions", "TemplateId", "StoreItemId" }, null, null, null)
		}));
	}
}
