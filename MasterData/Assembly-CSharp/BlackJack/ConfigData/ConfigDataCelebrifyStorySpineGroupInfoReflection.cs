using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCelebrifyStorySpineGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCelebrifyStorySpineGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CixDb25maWdEYXRhQ2VsZWJyaWZ5U3RvcnlTcGluZUdyb3VwSW5mby5wcm90\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8ifgomQ29uZmlnRGF0YUNlbGVicmlm\n            eVN0b3J5U3BpbmVHcm91cEluZm8SCgoCSUQYAiABKAUSFAoMRW50cnlHcm91\n            cElkGAMgASgFEhAKCFN0YXJ0QWdlGAQgASgFEg4KBkVuZEFnZRgFIAEoBRIQ\n            CghTcGluZUlkcxgGIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCelebrifyStorySpineGroupInfo), ConfigDataCelebrifyStorySpineGroupInfo.Parser, new string[5] { "ID", "EntryGroupId", "StartAge", "EndAge", "SpineIds" }, null, null, null)
		}));
	}
}
