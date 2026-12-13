using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCliqueChallengeEventCompleteInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCliqueChallengeEventCompleteInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjBDb25maWdEYXRhQ2xpcXVlQ2hhbGxlbmdlRXZlbnRDb21wbGV0ZUluZm8u\r\n            cHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5l\r\n            LnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIsEBCipDb25maWdEYXRhQ2xp\r\n            cXVlQ2hhbGxlbmdlRXZlbnRDb21wbGV0ZUluZm8SCgoCSUQYAiABKAUSTAoM\r\n            Q29tcGxldGVUeXBlGAMgASgOMjYuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ2xp\r\n            cXVlQ2hhbGxlbmdlRXZlbnRDb21wbGV0ZVR5cGUSEQoJUGFyYW1MaXN0GAQg\r\n            AygFEhIKCk5hbWVTdHJLZXkYBSABKAkSEgoKRGVzY1N0cktleRgGIAEoCWIG\r\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCliqueChallengeEventCompleteInfo), ConfigDataCliqueChallengeEventCompleteInfo.Parser, new string[5] { "ID", "CompleteType", "ParamList", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
