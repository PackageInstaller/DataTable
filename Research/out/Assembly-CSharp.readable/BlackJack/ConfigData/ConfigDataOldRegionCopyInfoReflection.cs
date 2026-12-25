using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataOldRegionCopyInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataOldRegionCopyInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhT2xkUmVnaW9uQ29weUluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIpoDChtDb25maWdEYXRhT2xkUmVnaW9uQ29weUluZm8S\r\n            CgoCSUQYAiABKAUSOQoIQ29weVR5cGUYAyABKA4yJy5CbGFja0phY2suQ29u\r\n            ZmlnRGF0YS5PbGRSZWdpb25Db3B5VHlwZRIRCglUeXBlUGFyYW0YBCABKAUS\r\n            FAoMT3BlbmVkQmdQYXRoGAUgASgJEg4KBklzT3BlbhgGIAEoCBIQCghPcGVu\r\n            VGltZRgHIAMoCRI6Cg1PcGVuQ29uZGl0aW9uGAggAygLMiMuQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxIRCglUZWFtQ291bnQYCSABKAUS\r\n            EQoJTGV2ZWxMaXN0GAogAygFEg0KBUxldmVsGAsgASgFEhUKDVByZXZpZXdE\r\n            cm9wSWQYDCABKAUSFgoOTmFtZURlc2NTdHJLZXkYDSABKAkSFgoORGVzY0Rl\r\n            c2NTdHJLZXkYDiABKAkSFQoNTG9ja0Rlc1N0cktleRgPIAEoCRIaChJPcGVu\r\n            VGltZURlc2NTdHJLZXkYECABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataOldRegionCopyInfo), ConfigDataOldRegionCopyInfo.Parser, new string[15]
			{
				"ID", "CopyType", "TypeParam", "OpenedBgPath", "IsOpen", "OpenTime", "OpenCondition", "TeamCount", "LevelList", "Level",
				"PreviewDropId", "NameDescStrKey", "DescDescStrKey", "LockDesStrKey", "OpenTimeDescStrKey"
			}, null, null, null)
		}));
	}
}
