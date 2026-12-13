using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataOperationInCampReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataOperationInCampReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch9Db25maWdEYXRhT3BlcmF0aW9uSW5DYW1wLnByb3RvEhRCbGFja0phY2su\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\n            ZmluZS5wcm90byLhBAoZQ29uZmlnRGF0YU9wZXJhdGlvbkluQ2FtcBIKCgJJ\n            RBgCIAEoBRISCgpWZXJzaW9uVGFnGAMgASgFEhEKCUlzSW5EaWFyeRgEIAEo\n            CBISCgpEaWFsb2d1ZUlEGAUgASgFEhcKD1RyaWdnZXJUaW1lTGluZRgGIAEo\n            BRI8Cg9BcHBlYXJDb25kaXRpb24YByADKAsyIy5CbGFja0phY2suQ29uZmln\n            RGF0YS5Db25kaXRpb25JbmZvEj8KEkRpc2FwcGVhckNvbmRpdGlvbhgIIAMo\n            CzIjLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbmRpdGlvbkluZm8SPgoJRnVu\n            Y0luZm9zGAkgAygLMisuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ2FtcE9wZXJh\n            dGlvbkZ1bmNJbmZvEg4KBlJld2FyZBgKIAEoBRI8CghTaG93VHlwZRgLIAEo\n            DjIqLkJsYWNrSmFjay5Db25maWdEYXRhLkRpYWxvZ3VlU2hvd1R5cGVFbnVt\n            EhUKDUlzSGlkZGVuRXZlbnQYDCABKAgSGgoSTm90UmVxdWlyZWRSZWZyZXNo\n            GA0gASgIEhIKCklzV2FpdEZ1bmMYDiABKAgSEQoJQ2hhcHRlcklkGA8gASgF\n            Ej4KElJlQ2FsbEN1cnJlbmN5VHlwZRgQIAEoDjIiLkJsYWNrSmFjay5Db25m\n            aWdEYXRhLkN1cnJlbmN5VHlwZRISCgpSZUNhbGxDb3N0GBEgASgFEhMKC1dv\n            cmRzU3RyS2V5GBIgASgJEhQKDFRpdGxlMlN0cktleRgTIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataOperationInCamp), ConfigDataOperationInCamp.Parser, new string[18]
			{
				"ID", "VersionTag", "IsInDiary", "DialogueID", "TriggerTimeLine", "AppearCondition", "DisappearCondition", "FuncInfos", "Reward", "ShowType",
				"IsHiddenEvent", "NotRequiredRefresh", "IsWaitFunc", "ChapterId", "ReCallCurrencyType", "ReCallCost", "WordsStrKey", "Title2StrKey"
			}, null, null, null)
		}));
	}
}
