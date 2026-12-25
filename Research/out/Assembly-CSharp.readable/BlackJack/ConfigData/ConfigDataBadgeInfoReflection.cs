using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBadgeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBadgeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChlDb25maWdEYXRhQmFkZ2VJbmZvLnByb3RvEhRCbGFja0phY2suQ29uZmln\r\n            RGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmluZS5w\r\n            cm90byLDAQoTQ29uZmlnRGF0YUJhZGdlSW5mbxIKCgJJRBgCIAEoBRIOCgZT\r\n            b3J0SUQYAyABKAUSFAoMUmVzb3VyY2VQYXRoGAQgASgJEiwKBlJhcml0eRgF\r\n            IAEoDjIcLkJsYWNrSmFjay5Db25maWdEYXRhLlJhcml0eRIOCgZJc0hpZGUY\r\n            BiABKAgSEgoKTmFtZVN0cktleRgHIAEoCRISCgpEZXNjU3RyS2V5GAggASgJ\r\n            EhQKDFNvdXJjZVN0cktleRgJIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBadgeInfo), ConfigDataBadgeInfo.Parser, new string[8] { "ID", "SortID", "ResourcePath", "Rarity", "IsHide", "NameStrKey", "DescStrKey", "SourceStrKey" }, null, null, null)
		}));
	}
}
