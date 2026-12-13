using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBufCategorySetInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBufCategorySetInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiJDb25maWdEYXRhQnVmQ2F0ZWdvcnlTZXRJbmZvLnByb3RvEhRCbGFja0ph\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\n            YURlZmluZS5wcm90byJhChxDb25maWdEYXRhQnVmQ2F0ZWdvcnlTZXRJbmZv\n            EgoKAklEGAIgASgFEjUKCkNhdGVnb3JpZXMYAyADKA4yIS5CbGFja0phY2su\n            Q29uZmlnRGF0YS5CdWZDYXRlZ29yeWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBufCategorySetInfo), ConfigDataBufCategorySetInfo.Parser, new string[2] { "ID", "Categories" }, null, null, null)
		}));
	}
}
