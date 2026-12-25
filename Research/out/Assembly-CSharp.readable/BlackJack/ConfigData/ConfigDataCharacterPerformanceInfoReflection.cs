using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterPerformanceInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterPerformanceInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhQ2hhcmFjdGVyUGVyZm9ybWFuY2VJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byLOAQoiQ29uZmlnRGF0YUNoYXJhY3RlclBl\r\n            cmZvcm1hbmNlSW5mbxIKCgJJRBgCIAEoBRI4CgtVbmxvY2tWYWx1ZRgDIAMo\r\n            CzIjLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbmRpdGlvbkluZm8SEQoJQW5p\r\n            bWF0aW9uGAQgASgJEg0KBVZvaWNlGAUgASgJEhIKCk5hbWVTdHJLZXkYBiAB\r\n            KAkSGAoQVW5sb2NrRGVzY1N0cktleRgHIAEoCRISCgpXb3JkU3RyS2V5GAgg\r\n            ASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterPerformanceInfo), ConfigDataCharacterPerformanceInfo.Parser, new string[7] { "ID", "UnlockValue", "Animation", "Voice", "NameStrKey", "UnlockDescStrKey", "WordStrKey" }, null, null, null)
		}));
	}
}
