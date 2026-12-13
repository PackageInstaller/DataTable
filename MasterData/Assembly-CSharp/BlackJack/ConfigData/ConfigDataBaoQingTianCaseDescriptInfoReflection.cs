using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBaoQingTianCaseDescriptInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBaoQingTianCaseDescriptInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhQmFvUWluZ1RpYW5DYXNlRGVzY3JpcHRJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byLjAQolQ29uZmlnRGF0YUJhb1FpbmdU\r\n            aWFuQ2FzZURlc2NyaXB0SW5mbxIKCgJJRBgCIAEoBRIOCgZDYXNlSWQYAyAB\r\n            KAUSNwoKVW5sb2NrQ29uZBgEIAMoCzIjLkJsYWNrSmFjay5Db25maWdEYXRh\r\n            LkNvbmRpdGlvbkluZm8SFwoPVGl0bGVJbWFnZVN0YXRlGAUgASgFEg8KB1Zp\r\n            ZGVvSWQYBiABKAUSEgoKV2F5UG9pbnRJZBgHIAEoBRITCgtUaXRsZVN0cktl\r\n            eRgIIAEoCRISCgpEZXNjU3RyS2V5GAkgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBaoQingTianCaseDescriptInfo), ConfigDataBaoQingTianCaseDescriptInfo.Parser, new string[8] { "ID", "CaseId", "UnlockCond", "TitleImageState", "VideoId", "WayPointId", "TitleStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
