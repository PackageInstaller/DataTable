using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGDTribulationFaBaoInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGDTribulationFaBaoInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhR0RUcmlidWxhdGlvbkZhQmFvSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8irQEKIENvbmZpZ0RhdGFHRFRyaWJ1bGF0aW9u\r\n            RmFCYW9JbmZvEgoKAklEGAIgASgFEhIKClByZUZhQmFvSUQYAyABKAUSFwoP\r\n            U3R1ZHlOZWVkUG9pbnRzGAQgASgFEg4KBkJ1ZklkcxgFIAMoBRIMCgRJY29u\r\n            GAYgASgJEhgKEE1vZHVsZU5hbWVTdHJLZXkYByABKAkSGAoQTW9kdWxlRGVz\r\n            Y1N0cktleRgIIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGDTribulationFaBaoInfo), ConfigDataGDTribulationFaBaoInfo.Parser, new string[7] { "ID", "PreFaBaoID", "StudyNeedPoints", "BufIds", "Icon", "ModuleNameStrKey", "ModuleDescStrKey" }, null, null, null)
		}));
	}
}
