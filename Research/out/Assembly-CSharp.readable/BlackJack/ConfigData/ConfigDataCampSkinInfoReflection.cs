using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCampSkinInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCampSkinInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxDb25maWdEYXRhQ2FtcFNraW5JbmZvLnByb3RvEhRCbGFja0phY2suQ29u\r\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\r\n            ZS5wcm90byJzChZDb25maWdEYXRhQ2FtcFNraW5JbmZvEgoKAklEGAIgASgF\r\n            EgwKBE5hbWUYAyABKAkSEQoJUmVwbGFjZUlEGAQgASgFEg0KBVNjZW5lGAUg\r\n            ASgJEgsKA0JnbRgGIAEoCRIQCghQcmlvcml0eRgHIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCampSkinInfo), ConfigDataCampSkinInfo.Parser, new string[6] { "ID", "Name", "ReplaceID", "Scene", "Bgm", "Priority" }, null, null, null)
		}));
	}
}
