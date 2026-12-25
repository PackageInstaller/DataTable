using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataActivityOperationInCampReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataActivityOperationInCampReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhQWN0aXZpdHlPcGVyYXRpb25JbkNhbXAucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIoEFCiFDb25maWdEYXRhQWN0aXZpdHlPcGVy\r\n            YXRpb25JbkNhbXASCgoCSUQYAiABKAUSEQoJSXNJbkRpYXJ5GAMgASgIEhIK\r\n            CkRpYWxvZ3VlSUQYBCABKAUSFwoPVHJpZ2dlclRpbWVMaW5lGAUgASgFEjwK\r\n            D0FwcGVhckNvbmRpdGlvbhgGIAMoCzIjLkJsYWNrSmFjay5Db25maWdEYXRh\r\n            LkNvbmRpdGlvbkluZm8SPwoSRGlzYXBwZWFyQ29uZGl0aW9uGAcgAygLMiMu\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxJGCglGdW5jSW5m\r\n            b3MYCCADKAsyMy5CbGFja0phY2suQ29uZmlnRGF0YS5BY3Rpdml0eUNhbXBP\r\n            cGVyYXRpb25GdW5jSW5mbxIOCgZSZXdhcmQYCSABKAUSRAoIU2hvd1R5cGUY\r\n            CiABKA4yMi5CbGFja0phY2suQ29uZmlnRGF0YS5BY3Rpdml0eURpYWxvZ3Vl\r\n            U2hvd1R5cGVFbnVtEhUKDUlzSGlkZGVuRXZlbnQYCyABKAgSGgoSTm90UmVx\r\n            dWlyZWRSZWZyZXNoGAwgASgIEhIKCklzV2FpdEZ1bmMYDSABKAgSEQoJQ2hh\r\n            cHRlcklkGA4gASgFEhoKEkNhblJlY2FsbERpc2FwcGVhchgPIAEoCBI+ChJS\r\n            ZUNhbGxDdXJyZW5jeVR5cGUYECABKA4yIi5CbGFja0phY2suQ29uZmlnRGF0\r\n            YS5DdXJyZW5jeVR5cGUSEgoKUmVDYWxsQ29zdBgRIAEoBRITCgtXb3Jkc1N0\r\n            cktleRgSIAEoCRIUCgxUaXRsZTJTdHJLZXkYEyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActivityOperationInCamp), ConfigDataActivityOperationInCamp.Parser, new string[18]
			{
				"ID", "IsInDiary", "DialogueID", "TriggerTimeLine", "AppearCondition", "DisappearCondition", "FuncInfos", "Reward", "ShowType", "IsHiddenEvent",
				"NotRequiredRefresh", "IsWaitFunc", "ChapterId", "CanRecallDisappear", "ReCallCurrencyType", "ReCallCost", "WordsStrKey", "Title2StrKey"
			}, null, null, null)
		}));
	}
}
