using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBaoQingTianQuestionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBaoQingTianQuestionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhQmFvUWluZ1RpYW5RdWVzdGlvbkluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIrUCCiFDb25maWdEYXRhQmFvUWluZ1RpYW5R\r\n            dWVzdGlvbkluZm8SCgoCSUQYAiABKAUSDgoGQ2FzZUlkGAMgASgFEhcKD1Bl\r\n            clF1ZXN0aW9uTGlzdBgEIAMoBRI3CgpVbmxvY2tDb25kGAUgAygLMiMuQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxISCgpBbnN3ZXJMaXN0\r\n            GAYgAygFEhsKE1N1Y2Nlc3NlZERpYWxvZ3VlSWQYByABKAUSHAoURmFpbGVk\r\n            T25jZURpYWxvZ3VlSWQYCCABKAUSIwobRmFpbGVkVGhyaWNlVGltZXNEaWFs\r\n            b2d1ZUlkGAkgASgFEhUKDUNvbnRlbnRTdHJLZXkYCiABKAkSFwoPU3VjY2Vz\r\n            c2VkU3RyS2V5GAsgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBaoQingTianQuestionInfo), ConfigDataBaoQingTianQuestionInfo.Parser, new string[10] { "ID", "CaseId", "PerQuestionList", "UnlockCond", "AnswerList", "SuccessedDialogueId", "FailedOnceDialogueId", "FailedThriceTimesDialogueId", "ContentStrKey", "SuccessedStrKey" }, null, null, null)
		}));
	}
}
