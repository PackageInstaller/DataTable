using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildTalentTreeReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildTalentTreeReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch9Db25maWdEYXRhR3VpbGRUYWxlbnRUcmVlLnByb3RvEhRCbGFja0phY2su\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\n            ZmluZS5wcm90byKMAgoZQ29uZmlnRGF0YUd1aWxkVGFsZW50VHJlZRIKCgJJ\n            RBgCIAEoBRIMCgROYW1lGAMgASgJEhQKDE5vZGVMb2NhdGlvbhgEIAEoBRI1\n            CgtQcmVyZXF1ZXN0cxgFIAMoCzIgLkJsYWNrSmFjay5Db25maWdEYXRhLlBy\n            ZXJlcXVlc3QSEAoITGV2ZWxFeHAYBiADKAUSQQoIRWZmZWN0SUQYByABKA4y\n            Ly5CbGFja0phY2suQ29uZmlnRGF0YS5HdWlsZFRhbGVudFRyZWVFZmZlY3RU\n            eXBlEhMKC0VmZmVjdFZhbHVlGAggAygFEgwKBEluZm8YCSABKAkSEAoISWNv\n            blBhdGgYCiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildTalentTree), ConfigDataGuildTalentTree.Parser, new string[9] { "ID", "Name", "NodeLocation", "Prerequests", "LevelExp", "EffectID", "EffectValue", "Info", "IconPath" }, null, null, null)
		}));
	}
}
