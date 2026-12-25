using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCelebrifyStoryConditionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCelebrifyStoryConditionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhQ2VsZWJyaWZ5U3RvcnlDb25kaXRpb25JbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byL3AQolQ29uZmlnRGF0YUNlbGVicmlm\r\n            eVN0b3J5Q29uZGl0aW9uSW5mbxIKCgJJRBgCIAEoBRI3CglQcm9wQ29uZHMY\r\n            AyADKAsyJC5CbGFja0phY2suQ29uZmlnRGF0YS5DU1Byb3BDb25kSW5mbxI5\r\n            CgpFdmVudENvbmRzGAQgAygLMiUuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ1NF\r\n            dmVudENvbmRJbmZvEhEKCUdhbWVUaW1lcxgFIAEoBRI7CgtPcmlnaW5Db25k\r\n            cxgGIAMoCzImLkJsYWNrSmFjay5Db25maWdEYXRhLkNTT3JpZ2luQ29uZElu\r\n            Zm9iBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCelebrifyStoryConditionInfo), ConfigDataCelebrifyStoryConditionInfo.Parser, new string[5] { "ID", "PropConds", "EventConds", "GameTimes", "OriginConds" }, null, null, null)
		}));
	}
}
