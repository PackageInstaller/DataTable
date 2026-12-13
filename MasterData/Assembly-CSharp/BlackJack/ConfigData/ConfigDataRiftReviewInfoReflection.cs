using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRiftReviewInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRiftReviewInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhUmlmdFJldmlld0luZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIpACChhDb25maWdEYXRhUmlmdFJldmlld0luZm8SCgoCSUQY\r\n            AiABKAUSEgoKQWN0aXZpdHlJZBgDIAEoBRISCgpTZWN0aW9uSWRzGAQgAygF\r\n            EhYKDkhhcmRTZWN0aW9uSWRzGAUgAygFEhYKDlJlYWxTZWN0aW9uSWRzGAYg\r\n            AygFEhMKC1lvbmdIZXJvSWRzGAcgAygFEhQKDExpbWl0SGVyb0lkcxgIIAMo\r\n            BRIXCg9Zb3VDaGVuZ0hlcm9JZHMYCSADKAUSOAoKU2hvd1Jld2FyZBgKIAMo\r\n            CzIkLkJsYWNrSmFjay5Db25maWdEYXRhLlJpZnRTaG93UmV3YXJkEhIKCk5h\r\n            bWVTdHJLZXkYCyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRiftReviewInfo), ConfigDataRiftReviewInfo.Parser, new string[10] { "ID", "ActivityId", "SectionIds", "HardSectionIds", "RealSectionIds", "YongHeroIds", "LimitHeroIds", "YouChengHeroIds", "ShowReward", "NameStrKey" }, null, null, null)
		}));
	}
}
