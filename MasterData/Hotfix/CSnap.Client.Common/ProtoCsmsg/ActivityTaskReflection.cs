using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class ActivityTaskReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ActivityTaskReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChttZXNzYWdlL2FjdGl2aXR5X3Rhc2sucHJvdG8SC3Byb3RvX2NzbXNnGhpv" + "YmplY3QvYWN0aXZpdHlfdGFzay5wcm90byJOChVTQ19Ob3RpZnlBY3Rpdml0" + "eVRhc2sSNQoQYWN0aXZpdHlUYXNrTGlzdBgBIAMoCzIbLnByb3RvX29iamVj" + "dC5BY3Rpdml0eVRhc2tzIlAKG1NDX05vdGlmeUFjdGl2aXR5VGFza1N0YXR1" + "cxIxCgxhY3Rpdml0eVRhc2sYASABKAsyGy5wcm90b19vYmplY3QuQWN0aXZp" + "dHlUYXNrcyJOCiRDU19HZXRBY3Rpdml0eVRhc2tSZXdhcmRCeVRhc2tJZExp" + "c3QSEgoKYWN0aXZpdHlJZBgBIAEoBRISCgp0YXNrSWRMaXN0GAIgAygFIuIB" + "CiRTQ19HZXRBY3Rpdml0eVRhc2tSZXdhcmRCeVRhc2tJZExpc3QSEQoJZXJy" + "b3JDb2RlGAEgASgFEhIKCmFjdGl2aXR5SWQYAiABKAUSEgoKdGFza0lkTGlz" + "dBgDIAMoBRJPCgdpdGVtTWFwGAQgAygLMj4ucHJvdG9fY3Ntc2cuU0NfR2V0" + "QWN0aXZpdHlUYXNrUmV3YXJkQnlUYXNrSWRMaXN0Lkl0ZW1NYXBFbnRyeRou" + "CgxJdGVtTWFwRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgDOgI4" + "ASJQCiVDU19HZXRBY3Rpdml0eVRhc2tSZXdhcmRCeUdyb3VwSWRMaXN0EhIK" + "CmFjdGl2aXR5SWQYASABKAUSEwoLZ3JvdXBJZExpc3QYAiADKAUi5QEKJVND" + "X0dldEFjdGl2aXR5VGFza1Jld2FyZEJ5R3JvdXBJZExpc3QSEQoJZXJyb3JD" + "b2RlGAEgASgFEhIKCmFjdGl2aXR5SWQYAiABKAUSEwoLZ3JvdXBJZExpc3QY" + "AyADKAUSUAoHaXRlbU1hcBgEIAMoCzI/LnByb3RvX2NzbXNnLlNDX0dldEFj" + "dGl2aXR5VGFza1Jld2FyZEJ5R3JvdXBJZExpc3QuSXRlbU1hcEVudHJ5Gi4K" + "DEl0ZW1NYXBFbnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAM6AjgB" + "Ij8KKUNTX0dldEFjdGl2aXR5R3JvdXBUYXNrUmV3YXJkQnlBY3Rpdml0eUlk" + "EhIKCmFjdGl2aXR5SWQYASABKAUi2AEKKVNDX0dldEFjdGl2aXR5R3JvdXBU" + "YXNrUmV3YXJkQnlBY3Rpdml0eUlkEhEKCWVycm9yQ29kZRgBIAEoBRISCgph" + "Y3Rpdml0eUlkGAIgASgFElQKB2l0ZW1NYXAYAyADKAsyQy5wcm90b19jc21z" + "Zy5TQ19HZXRBY3Rpdml0eUdyb3VwVGFza1Jld2FyZEJ5QWN0aXZpdHlJZC5J" + "dGVtTWFwRW50cnkaLgoMSXRlbU1hcEVudHJ5EgsKA2tleRgBIAEoBRINCgV2" + "YWx1ZRgCIAEoAzoCOAFCFloUcHgvcHJvdG8vcHJvdG9fY3Ntc2diBnByb3Rv" + "Mw=="), new FileDescriptor[1] { ProtoObject.ActivityTaskReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[8]
		{
			new GeneratedClrTypeInfo(typeof(SC_NotifyActivityTask), SC_NotifyActivityTask.Parser, new string[1] { "ActivityTaskList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NotifyActivityTaskStatus), SC_NotifyActivityTaskStatus.Parser, new string[1] { "ActivityTask" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_GetActivityTaskRewardByTaskIdList), CS_GetActivityTaskRewardByTaskIdList.Parser, new string[2] { "ActivityId", "TaskIdList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GetActivityTaskRewardByTaskIdList), SC_GetActivityTaskRewardByTaskIdList.Parser, new string[4] { "ErrorCode", "ActivityId", "TaskIdList", "ItemMap" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(CS_GetActivityTaskRewardByGroupIdList), CS_GetActivityTaskRewardByGroupIdList.Parser, new string[2] { "ActivityId", "GroupIdList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GetActivityTaskRewardByGroupIdList), SC_GetActivityTaskRewardByGroupIdList.Parser, new string[4] { "ErrorCode", "ActivityId", "GroupIdList", "ItemMap" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(CS_GetActivityGroupTaskRewardByActivityId), CS_GetActivityGroupTaskRewardByActivityId.Parser, new string[1] { "ActivityId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GetActivityGroupTaskRewardByActivityId), SC_GetActivityGroupTaskRewardByActivityId.Parser, new string[3] { "ErrorCode", "ActivityId", "ItemMap" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
