using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBaoQingTianNoteInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBaoQingTianNoteInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhQmFvUWluZ1RpYW5Ob3RlSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8ivAEKHUNvbmZpZ0RhdGFCYW9RaW5nVGlhbk5vdGVJ\r\n            bmZvEgoKAklEGAIgASgFEg4KBkNhc2VJZBgDIAEoBRI3CgpVbmxvY2tDb25k\r\n            GAQgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxIU\r\n            CgxQcm9jZXNzQ291bnQYBSABKAUSGAoQVW5sb2NrRGlhbG9ndWVJZBgGIAEo\r\n            BRIWCg5Mb2NrRGlhbG9ndWVJZBgHIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBaoQingTianNoteInfo), ConfigDataBaoQingTianNoteInfo.Parser, new string[6] { "ID", "CaseId", "UnlockCond", "ProcessCount", "UnlockDialogueId", "LockDialogueId" }, null, null, null)
		}));
	}
}
