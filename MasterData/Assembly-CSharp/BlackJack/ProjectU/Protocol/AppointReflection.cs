using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class AppointReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static AppointReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Cg1BcHBvaW50LnByb3RvEhtCbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wa\r\n            EkNvbW1vbkRlZmluZS5wcm90byJHCg9BcHBvaW50U3RhcnRSZXESEQoJQXBw\r\n            b2ludElkGAEgASgFEg0KBVJvdW5kGAIgASgFEhIKCkNoYXJJZExpc3QYAyAD\r\n            KAUigwEKD0FwcG9pbnRTdGFydEFjaxIOCgZSZXN1bHQYASABKAUSEQoJQXBw\r\n            b2ludElkGAIgASgFEg0KBVJvdW5kGAMgASgFEhIKCkNoYXJJZExpc3QYBCAD\r\n            KAUSEQoJU3RhcnRUaW1lGAUgASgDEhcKD0NvbXBsZXRlVGltZVNlYxgGIAEo\r\n            BSLfAQoSQXBwb2ludENvbXBsZXRlTnRmEhEKCUFwcG9pbnRJZBgBIAEoBRIi\r\n            ChpVc2VEYWlseVJld2FyZEZ1bmN0aW9uVHlwZRgCIAEoBRI8CgdSZXdhcmRz\r\n            GAMgAygLMisuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0JhZ0l0\r\n            ZW1JbmZvEhUKDU5leHRTdGFydFRpbWUYCiABKAMSHgoWQXV0b1VzZUVuZXJn\r\n            eUZpc2hDb3VudBgLIAEoBRIdChVBdXRvVXNlQm94RW5lcmd5Q291bnQYDCAB\r\n            KAUiEgoQQXBwb2ludENhbmNlbFJlcSIiChBBcHBvaW50Q2FuY2VsQWNrEg4K\r\n            BlJlc3VsdBgBIAEoBSJICiBBcHBvaW50U2V0VXNlRGFpbHlSZXdhcmRUaW1l\r\n            c1JlcRIUCgxGdW5jdGlvblR5cGUYASABKAUSDgoGQ2FuVXNlGAIgASgIIlgK\r\n            IEFwcG9pbnRTZXRVc2VEYWlseVJld2FyZFRpbWVzQWNrEg4KBlJlc3VsdBgB\r\n            IAEoBRIUCgxGdW5jdGlvblR5cGUYAiABKAUSDgoGQ2FuVXNlGAMgASgIIjsK\r\n            I0FwcG9pbnRTZXRQcmVmZXJEYWlseVJld2FyZFRpbWVzUmVxEhQKDEZ1bmN0\r\n            aW9uVHlwZRgBIAEoBSJLCiNBcHBvaW50U2V0UHJlZmVyRGFpbHlSZXdhcmRU\r\n            aW1lc0FjaxIOCgZSZXN1bHQYASABKAUSFAoMRnVuY3Rpb25UeXBlGAIgASgF\r\n            IigKF0FwcG9pbnRBZGRFbmdlcnlGaXNoUmVxEg0KBUNvdW50GAEgASgFIjgK\r\n            F0FwcG9pbnRBZGRFbmdlcnlGaXNoQWNrEg4KBlJlc3VsdBgBIAEoBRINCgVD\r\n            b3VudBgCIAEoBSIRCg9BcHBvaW50UmVzZXRSZXEiIQoPQXBwb2ludFJlc2V0\r\n            QWNrEg4KBlJlc3VsdBgBIAEoBSInChZBcHBvaW50QWRkQm94RW5lcmd5UmVx\r\n            Eg0KBUNvdW50GAIgASgFIjcKFkFwcG9pbnRBZGRCb3hFbmVyZ3lBY2sSDgoG\r\n            UmVzdWx0GAEgASgFEg0KBUNvdW50GAIgASgFYgZwcm90bzM="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[15]
		{
			new GeneratedClrTypeInfo(typeof(AppointStartReq), AppointStartReq.Parser, new string[3] { "AppointId", "Round", "CharIdList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(AppointStartAck), AppointStartAck.Parser, new string[6] { "Result", "AppointId", "Round", "CharIdList", "StartTime", "CompleteTimeSec" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(AppointCompleteNtf), AppointCompleteNtf.Parser, new string[6] { "AppointId", "UseDailyRewardFunctionType", "Rewards", "NextStartTime", "AutoUseEnergyFishCount", "AutoUseBoxEnergyCount" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(AppointCancelReq), AppointCancelReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(AppointCancelAck), AppointCancelAck.Parser, new string[1] { "Result" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(AppointSetUseDailyRewardTimesReq), AppointSetUseDailyRewardTimesReq.Parser, new string[2] { "FunctionType", "CanUse" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(AppointSetUseDailyRewardTimesAck), AppointSetUseDailyRewardTimesAck.Parser, new string[3] { "Result", "FunctionType", "CanUse" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(AppointSetPreferDailyRewardTimesReq), AppointSetPreferDailyRewardTimesReq.Parser, new string[1] { "FunctionType" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(AppointSetPreferDailyRewardTimesAck), AppointSetPreferDailyRewardTimesAck.Parser, new string[2] { "Result", "FunctionType" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(AppointAddEngeryFishReq), AppointAddEngeryFishReq.Parser, new string[1] { "Count" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(AppointAddEngeryFishAck), AppointAddEngeryFishAck.Parser, new string[2] { "Result", "Count" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(AppointResetReq), AppointResetReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(AppointResetAck), AppointResetAck.Parser, new string[1] { "Result" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(AppointAddBoxEnergyReq), AppointAddBoxEnergyReq.Parser, new string[1] { "Count" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(AppointAddBoxEnergyAck), AppointAddBoxEnergyAck.Parser, new string[2] { "Result", "Count" }, null, null, null)
		}));
	}
}
