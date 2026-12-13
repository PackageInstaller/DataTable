using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCelebrifyStoryEntryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCelebrifyStoryEntryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhQ2VsZWJyaWZ5U3RvcnlFbnRyeUluZm8ucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvIpQCCiFDb25maWdEYXRhQ2VsZWJyaWZ5U3Rv\n            cnlFbnRyeUluZm8SCgoCSUQYAiABKAUSFQoNT3JpZ2luR3JvdXBJZBgDIAEo\n            BRIUCgxPcmlnaW5OdW1NYXgYBCABKAUSFwoPSW5pdE9yZ2luUG9pbnRzGAUg\n            ASgFEkIKEUluaXRPcmlnaW5Qcm9wTWF4GAYgAygLMicuQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEuT3JpZ2luUHJvcE1heEluZm8SFQoNRGVmYXVsdFNvdU1pbhgH\n            IAEoBRIWCg5CYWNrR3JvdXBQaWNJZBgIIAEoBRIUCgxFdmVudEdyb3VwSWQY\n            CSABKAUSFAoMU3BpbmVHcm91cElkGAogASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCelebrifyStoryEntryInfo), ConfigDataCelebrifyStoryEntryInfo.Parser, new string[9] { "ID", "OriginGroupId", "OriginNumMax", "InitOrginPoints", "InitOriginPropMax", "DefaultSouMin", "BackGroupPicId", "EventGroupId", "SpineGroupId" }, null, null, null)
		}));
	}
}
