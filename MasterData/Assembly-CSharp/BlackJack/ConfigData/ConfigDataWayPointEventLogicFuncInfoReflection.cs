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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhV2F5UG9pbnRFdmVudExvZ2ljRnVuY0luZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvItUDCiRDb25maWdEYXRhV2F5UG9pbnRF\r\n            dmVudExvZ2ljRnVuY0luZm8SCgoCSUQYAiABKAUSMQoJTmVlZEl0ZW1zGAMg\r\n            AygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8SEgoKVGltZXNM\r\n            aW1pdBgEIAEoBRJDCgtSZWZyZXNoVHlwZRgFIAEoDjIuLkJsYWNrSmFjay5D\r\n            b25maWdEYXRhLldheVBvaW50RXZlbnRSZWZyZXNoVHlwZRIVCg1SZWZyZXNo\r\n            UGFyYW0xGAYgASgFEh0KFUlzU3VwZXJwb3NpdGlvblJld2FyZBgHIAEoCBIS\r\n            CgpVbkxvY2tIaWRlGAggASgIEhQKDENvbXBsZXRlU2hvdxgJIAEoCBIOCgZP\r\n            cHRpb24YCiADKAUSJQodSXNDb21wbGV0ZU9uY2VPcHRpb25EaXNhcHBlYXIY\r\n            CyABKAgSHQoVT3B0aW9uQ29uc3VtZU5lZWRJdGVtGAwgAygFEhMKC0RlcGVu\r\n            ZEV2ZW50GA0gASgFEhUKDUZvcmJvcm5lRXZlbnQYDiABKAUSDwoHSXNTd2Vl\r\n            cBgPIAEoCBIOCgZJdGVtSWQYECABKAUSEgoKTmFtZVN0cktleRgRIAEoCWIG\r\n            cHJvdG8z"), new FileDescriptor[2]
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
