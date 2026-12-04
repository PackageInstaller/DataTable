using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class ActivityReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ActivityReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChVvYmplY3QvYWN0aXZpdHkucHJvdG8SDHByb3RvX29iamVjdCLgAwoNQWN0" + "aXZpdHlUYWJsZRISCgphY3Rpdml0eUlkGAEgASgFEhAKCGVudHJhbmNlGAUg" + "ASgFEg0KBW9yZGVyGAYgASgFEg8KB3ZlcnNpb24YByABKAUSDwoHY2hhbm5l" + "bBgIIAEoBRIyCgljb25kaXRpb24YCSADKAsyHy5wcm90b19vYmplY3QuQWN0" + "aXZpdHlDb25kaXRpb24SDwoHaXNDbG9zZRgKIAEoCBIQCgh0aW1lVHlwZRgL" + "IAEoBRIRCglzdGFydFRpbWUYDCABKAMSDwoHZW5kVGltZRgNIAEoAxIUCgxk" + "ZWxheUVuZFRpbWUYDiABKAMSEgoKY3JlYXRlTkRheRgPIAEoBRIOCgZkdXJp" + "bmcYECABKAUSFAoMYWN0aXZpdHlQbGF5GBEgAygFEg4KBmFiVGVzdBgSIAMo" + "BRITCgtleHRyYVBhcmFtcxgTIAMoCRIMCgRpY29uGBQgASgFEg8KB3RpdGxl" + "SWQYFSABKAUSEgoKc3ViVGl0bGVJZBgWIAEoBRIRCgljb250ZW50SWQYFyAB" + "KAUSDgoGaGludElkGBggASgFEg4KBmZhdGhlchgZIAEoBRIQCghvcGVuVGlw" + "cxgaIAEoCBIQCghvcGVuSWNvbhgbIAEoBSImChFBY3Rpdml0eUNvbmRpdGlv" + "bhIRCgljb25kaXRpb24YASADKAUiigEKDEFjdGl2aXR5SW5mbxISCgpBY3Rp" + "dml0eUlkGAEgASgFEg0KBVN0YXRlGAIgASgFEhEKCVN0YXJ0VGltZRgDIAEo" + "AxIPCgdFbmRUaW1lGAQgASgDEhQKDERlbGF5RW5kVGltZRgFIAEoAxINCgVJ" + "c05ldxgGIAEoCBIOCgZJc1Nob3cYByABKAgigAEKEEFjdGl2aXR5QmFzZUlu" + "Zm8SEgoKYWN0aXZpdHlJZBgBIAEoBRIRCglzdGFydFRpbWUYAiABKAMSDwoH" + "ZW5kVGltZRgDIAEoAxIUCgxkZWxheUVuZFRpbWUYBCABKAMSDwoHaXNDbG9z" + "ZRgFIAEoCBINCgVzdGF0ZRgGIAEoBSpBCg5BQ1RJVklUWV9TVEFURRINCglO" + "T1RfU1RBUlQQABILCgdSVU5OSU5HEAESBwoDRU5EEAISCgoGQ0xPU0VEEAMq" + "7AEKDUFDVElWSVRZX1BMQVkSFgoSQUNUSVZJVFlfUExBWV9OT05FEAASCwoH" + "QVRfVEFTSxABEgsKB0FUX1JBTksQAhIUChBBVF9PTkxJTkVfUkVXQVJEEAMS" + "CQoFQVRfQlAQBBILCgdBVF9TSE9QEAUSCwoHQVRfU0lHThAGEhAKDEFUX1NV" + "QlNDUklCRRAHEhMKD0FUX0NBUkRfQ09MTEVDVBAIEhYKEkFUX0VYQ0xVU0lW" + "RV9QUk9QUxAJEhgKFEFUX0JBVFRMRV9MSU1JVF9EUk9QEAoSFQoRQVRfU09D" + "SUFMX0ZJU1NJT04QCyp3ChJBQ1RJVklUWV9USU1FX1RZUEUSDAoIQVRUX05P" + "TkUQABIVChFBVFRfQUJTT0xVVEVfVElNRRABEhMKD0FUVF9DUkVBVEVfUk9M" + "RRACEhIKDkFUVF9MT0NBTF9USU1FEAMSEwoPQVRUX1VTRVJfU1lTVEVNEARC" + "F1oVcHgvcHJvdG8vcHJvdG9fb2JqZWN0YgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(new Type[3]
		{
			typeof(ACTIVITY_STATE),
			typeof(ACTIVITY_PLAY),
			typeof(ACTIVITY_TIME_TYPE)
		}, new GeneratedClrTypeInfo[4]
		{
			new GeneratedClrTypeInfo(typeof(ActivityTable), ActivityTable.Parser, new string[24]
			{
				"ActivityId", "Entrance", "Order", "Version", "Channel", "Condition", "IsClose", "TimeType", "StartTime", "EndTime",
				"DelayEndTime", "CreateNDay", "During", "ActivityPlay", "AbTest", "ExtraParams", "Icon", "TitleId", "SubTitleId", "ContentId",
				"HintId", "Father", "OpenTips", "OpenIcon"
			}, null, null, null),
			new GeneratedClrTypeInfo(typeof(ActivityCondition), ActivityCondition.Parser, new string[1] { "Condition" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ActivityInfo), ActivityInfo.Parser, new string[7] { "ActivityId", "State", "StartTime", "EndTime", "DelayEndTime", "IsNew", "IsShow" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ActivityBaseInfo), ActivityBaseInfo.Parser, new string[6] { "ActivityId", "StartTime", "EndTime", "DelayEndTime", "IsClose", "State" }, null, null, null)
		}));
	}
}
