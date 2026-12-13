using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDistrictInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDistrictInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxDb25maWdEYXRhRGlzdHJpY3RJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\r\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\r\n            ZS5wcm90byLWAQoWQ29uZmlnRGF0YURpc3RyaWN0SW5mbxIKCgJJRBgCIAEo\r\n            BRIPCgdDaGFzbUlkGAMgASgFEhYKDkRpc3RyaWN0U29ydElkGAQgASgFEhAK\r\n            CEljb25QYXRoGAUgASgJEhAKCE5hbWVQYXRoGAYgASgJEg4KBk9wZW5JRBgH\r\n            IAEoBRIWCg5CYWNrZ3JvdW5kUGF0aBgIIAEoCRITCgtIYXNQcmVzdGlnZRgJ\r\n            IAEoCBISCgpOYW1lU3RyS2V5GAogASgJEhIKCkRlc2NTdHJLZXkYCyABKAli\r\n            BnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDistrictInfo), ConfigDataDistrictInfo.Parser, new string[10] { "ID", "ChasmId", "DistrictSortId", "IconPath", "NamePath", "OpenID", "BackgroundPath", "HasPrestige", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
