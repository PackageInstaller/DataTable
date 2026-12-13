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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhVGVhcmxlc3NHYXRlRXZlbnRJbmZvLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byK2BQofQ29uZmlnRGF0YVRlYXJsZXNzR2F0ZUV2\n            ZW50SW5mbxIKCgJJRBgCIAEoBRISCgpWZXJzaW9uVGFnGAMgASgFEj4KCUV2\n            ZW50VHlwZRgEIAEoDjIrLkJsYWNrSmFjay5Db25maWdEYXRhLlRlYXJsZXNz\n            R2F0ZUV2ZW50VHlwZRIOCgZQYXJhbTEYBSABKAUSDgoGUGFyYW0yGAYgASgF\n            Eg4KBlBhcmFtMxgHIAEoBRJFCgpTb3VyY2VUeXBlGAggASgOMjEuQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEuVGVhcmxlc3NHYXRlRXZlbnRTb3VyY2VUeXBlEhYK\n            DklzQXV0b0NvbXBsZXRlGAkgASgIEhMKC05leHRFdmVudElkGAogASgFEjoK\n            D0FycmFuZ2VJbmZvTGlzdBgLIAMoCzIhLkJsYWNrSmFjay5Db25maWdEYXRh\n            LkFycmFuZ2VJbmZvEkUKEVBsYWNlQ29uZEluZm9MaXN0GAwgAygLMiouQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEuVGVhcmxlc3NHYXRlQ29uZEluZm8SSAoUQ29t\n            cGxldGVDb25kSW5mb0xpc3QYDSADKAsyKi5CbGFja0phY2suQ29uZmlnRGF0\n            YS5UZWFybGVzc0dhdGVDb25kSW5mbxITCgtQcmVEaWFsb2dJZBgOIAEoBRIU\n            CgxQb3N0RGlhbG9nSWQYDyABKAUSFwoPSXNEZWZhdWx0UmV2ZWFsGBAgASgI\n            EhEKCUV2ZW50SWNvbhgRIAEoCRISCgpFdmVudEltYWdlGBIgASgJEhIKCkV2\n            ZW50U3RhdGUYEyABKAkSFgoORXZlbnRJY29uU2NhbGUYFCABKAUSFAoMSXNL\n            ZXlNb25zdGVyGBUgASgIEhUKDUNvbmRUaXBTdHJLZXkYFiABKAliBnByb3Rv\n            Mw=="), new FileDescriptor[2]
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
