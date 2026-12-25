using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhVGVhcmxlc3NHYXRlRXZlbnRJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byK2BQofQ29uZmlnRGF0YVRlYXJsZXNzR2F0ZUV2\r\n            ZW50SW5mbxIKCgJJRBgCIAEoBRISCgpWZXJzaW9uVGFnGAMgASgFEj4KCUV2\r\n            ZW50VHlwZRgEIAEoDjIrLkJsYWNrSmFjay5Db25maWdEYXRhLlRlYXJsZXNz\r\n            R2F0ZUV2ZW50VHlwZRIOCgZQYXJhbTEYBSABKAUSDgoGUGFyYW0yGAYgASgF\r\n            Eg4KBlBhcmFtMxgHIAEoBRJFCgpTb3VyY2VUeXBlGAggASgOMjEuQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEuVGVhcmxlc3NHYXRlRXZlbnRTb3VyY2VUeXBlEhYK\r\n            DklzQXV0b0NvbXBsZXRlGAkgASgIEhMKC05leHRFdmVudElkGAogASgFEjoK\r\n            D0FycmFuZ2VJbmZvTGlzdBgLIAMoCzIhLkJsYWNrSmFjay5Db25maWdEYXRh\r\n            LkFycmFuZ2VJbmZvEkUKEVBsYWNlQ29uZEluZm9MaXN0GAwgAygLMiouQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEuVGVhcmxlc3NHYXRlQ29uZEluZm8SSAoUQ29t\r\n            cGxldGVDb25kSW5mb0xpc3QYDSADKAsyKi5CbGFja0phY2suQ29uZmlnRGF0\r\n            YS5UZWFybGVzc0dhdGVDb25kSW5mbxITCgtQcmVEaWFsb2dJZBgOIAEoBRIU\r\n            CgxQb3N0RGlhbG9nSWQYDyABKAUSFwoPSXNEZWZhdWx0UmV2ZWFsGBAgASgI\r\n            EhEKCUV2ZW50SWNvbhgRIAEoCRISCgpFdmVudEltYWdlGBIgASgJEhIKCkV2\r\n            ZW50U3RhdGUYEyABKAkSFgoORXZlbnRJY29uU2NhbGUYFCABKAUSFAoMSXNL\r\n            ZXlNb25zdGVyGBUgASgIEhUKDUNvbmRUaXBTdHJLZXkYFiABKAliBnByb3Rv\r\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateEventInfo), ConfigDataTearlessGateEventInfo.Parser, new string[21]
			{
				"ID", "VersionTag", "EventType", "Param1", "Param2", "Param3", "SourceType", "IsAutoComplete", "NextEventId", "ArrangeInfoList",
				"PlaceCondInfoList", "CompleteCondInfoList", "PreDialogId", "PostDialogId", "IsDefaultReveal", "EventIcon", "EventImage", "EventState", "EventIconScale", "IsKeyMonster",
				"CondTipStrKey"
			}, null, null, null)
		}));
	}
}
