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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhUmlmdFVucmVhbFNlYUluZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvIoMCChtDb25maWdEYXRhUmlmdFVucmVhbFNlYUluZm8S\n            CgoCSUQYAiABKAUSEgoKQWN0aXZpdHlJRBgDIAEoBRIQCghDaGFwdGVycxgE\n            IAMoBRIUCgxIYXJkQ2hhcHRlcnMYBSADKAUSFAoMUmVhbENoYXB0ZXJzGAYg\n            AygFEhIKClByZWZhYlBhdGgYByABKAkSRAoSRXF1aXBTZXBhcmF0b3JUeXBl\n            GAggASgOMiguQmxhY2tKYWNrLkNvbmZpZ0RhdGEuRXF1aXBTZXBhcmF0b3JU\n            eXBlEhgKEFJpZnRSZXZpZXdCb29rSWQYCSABKAUSEgoKTmFtZVN0cktleRgK\n            IAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRiftUnrealSeaInfo), ConfigDataRiftUnrealSeaInfo.Parser, new string[9] { "ID", "ActivityID", "Chapters", "HardChapters", "RealChapters", "PrefabPath", "EquipSeparatorType", "RiftReviewBookId", "NameStrKey" }, null, null, null)
		}));
	}
}
