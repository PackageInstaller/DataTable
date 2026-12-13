using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWayPointEventLogicFuncInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWayPointEventLogicFuncInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CipDb25maWdEYXRhV2F5UG9pbnRFdmVudExvZ2ljRnVuY0luZm8ucHJvdG8S\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvItUDCiRDb25maWdEYXRhV2F5UG9pbnRF\n            dmVudExvZ2ljRnVuY0luZm8SCgoCSUQYAiABKAUSMQoJTmVlZEl0ZW1zGAMg\n            AygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8SEgoKVGltZXNM\n            aW1pdBgEIAEoBRJDCgtSZWZyZXNoVHlwZRgFIAEoDjIuLkJsYWNrSmFjay5D\n            b25maWdEYXRhLldheVBvaW50RXZlbnRSZWZyZXNoVHlwZRIVCg1SZWZyZXNo\n            UGFyYW0xGAYgASgFEh0KFUlzU3VwZXJwb3NpdGlvblJld2FyZBgHIAEoCBIS\n            CgpVbkxvY2tIaWRlGAggASgIEhQKDENvbXBsZXRlU2hvdxgJIAEoCBIOCgZP\n            cHRpb24YCiADKAUSJQodSXNDb21wbGV0ZU9uY2VPcHRpb25EaXNhcHBlYXIY\n            CyABKAgSHQoVT3B0aW9uQ29uc3VtZU5lZWRJdGVtGAwgAygFEhMKC0RlcGVu\n            ZEV2ZW50GA0gASgFEhUKDUZvcmJvcm5lRXZlbnQYDiABKAUSDwoHSXNTd2Vl\n            cBgPIAEoCBIOCgZJdGVtSWQYECABKAUSEgoKTmFtZVN0cktleRgRIAEoCWIG\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWayPointEventLogicFuncInfo), ConfigDataWayPointEventLogicFuncInfo.Parser, new string[16]
			{
				"ID", "NeedItems", "TimesLimit", "RefreshType", "RefreshParam1", "IsSuperpositionReward", "UnLockHide", "CompleteShow", "Option", "IsCompleteOnceOptionDisappear",
				"OptionConsumeNeedItem", "DependEvent", "ForborneEvent", "IsSweep", "ItemId", "NameStrKey"
			}, null, null, null)
		}));
	}
}
