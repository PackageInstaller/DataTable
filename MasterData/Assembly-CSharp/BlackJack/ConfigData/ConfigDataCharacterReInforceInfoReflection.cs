using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterReInforceInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterReInforceInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhQ2hhcmFjdGVyUmVJbmZvcmNlSW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8i5wEKIENvbmZpZ0RhdGFDaGFyYWN0ZXJSZUlu\n            Zm9yY2VJbmZvEgoKAklEGAIgASgFEg4KBkNoYXJJZBgDIAEoBRIWCg5Vbmxv\n            Y2tOZWVkU3RhchgEIAEoBRI3Cg9VbmxvY2tOZWVkSXRlbXMYBSADKAsyHi5C\n            bGFja0phY2suQ29uZmlnRGF0YS5JdGVtSW5mbxISCgpTa2lsbDRTdGFyGAYg\n            ASgFEhMKC1NraWxsNTZTdGFyGAcgASgFEhUKDUFzc2lzdElkNFN0YXIYCCAB\n            KAUSFgoOQXNzaXN0SWQ1NlN0YXIYCSABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterReInforceInfo), ConfigDataCharacterReInforceInfo.Parser, new string[8] { "ID", "CharId", "UnlockNeedStar", "UnlockNeedItems", "Skill4Star", "Skill56Star", "AssistId4Star", "AssistId56Star" }, null, null, null)
		}));
	}
}
