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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CitDb25maWdEYXRhQmFvUWluZ1RpYW5DYXNlRGVzY3JpcHRJbmZvLnByb3Rv\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\n            bxoTU3ViRGF0YURlZmluZS5wcm90byLjAQolQ29uZmlnRGF0YUJhb1FpbmdU\n            aWFuQ2FzZURlc2NyaXB0SW5mbxIKCgJJRBgCIAEoBRIOCgZDYXNlSWQYAyAB\n            KAUSNwoKVW5sb2NrQ29uZBgEIAMoCzIjLkJsYWNrSmFjay5Db25maWdEYXRh\n            LkNvbmRpdGlvbkluZm8SFwoPVGl0bGVJbWFnZVN0YXRlGAUgASgFEg8KB1Zp\n            ZGVvSWQYBiABKAUSEgoKV2F5UG9pbnRJZBgHIAEoBRITCgtUaXRsZVN0cktl\n            eRgIIAEoCRISCgpEZXNjU3RyS2V5GAkgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBaoQingTianCaseDescriptInfo), ConfigDataBaoQingTianCaseDescriptInfo.Parser, new string[8] { "ID", "CaseId", "UnlockCond", "TitleImageState", "VideoId", "WayPointId", "TitleStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
