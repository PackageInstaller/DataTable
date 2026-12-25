using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataStarStepTemplateInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataStarStepTemplateInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhU3RhclN0ZXBUZW1wbGF0ZUluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIo0BCh5Db25maWdEYXRhU3RhclN0ZXBUZW1wbGF0\r\n            ZUluZm8SCgoCSUQYAiABKAUSEgoKVGVtcGxhdGVJZBgDIAEoBRINCgVMZXZl\r\n            bBgEIAEoBRI8CgpQcm9wZXJ0aWVzGAUgAygLMiguQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEuQ29tbW9uUHJvcGVydHlJbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataStarStepTemplateInfo), ConfigDataStarStepTemplateInfo.Parser, new string[4] { "ID", "TemplateId", "Level", "Properties" }, null, null, null)
		}));
	}
}
