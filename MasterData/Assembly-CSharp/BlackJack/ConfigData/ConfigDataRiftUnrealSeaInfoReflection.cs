using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRiftUnrealSeaInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRiftUnrealSeaInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhUmlmdFVucmVhbFNlYUluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIoMCChtDb25maWdEYXRhUmlmdFVucmVhbFNlYUluZm8S\r\n            CgoCSUQYAiABKAUSEgoKQWN0aXZpdHlJRBgDIAEoBRIQCghDaGFwdGVycxgE\r\n            IAMoBRIUCgxIYXJkQ2hhcHRlcnMYBSADKAUSFAoMUmVhbENoYXB0ZXJzGAYg\r\n            AygFEhIKClByZWZhYlBhdGgYByABKAkSRAoSRXF1aXBTZXBhcmF0b3JUeXBl\r\n            GAggASgOMiguQmxhY2tKYWNrLkNvbmZpZ0RhdGEuRXF1aXBTZXBhcmF0b3JU\r\n            eXBlEhgKEFJpZnRSZXZpZXdCb29rSWQYCSABKAUSEgoKTmFtZVN0cktleRgK\r\n            IAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRiftUnrealSeaInfo), ConfigDataRiftUnrealSeaInfo.Parser, new string[9] { "ID", "ActivityID", "Chapters", "HardChapters", "RealChapters", "PrefabPath", "EquipSeparatorType", "RiftReviewBookId", "NameStrKey" }, null, null, null)
		}));
	}
}
