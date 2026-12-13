using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataArenaBattlePracticeMapInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataArenaBattlePracticeMapInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CipDb25maWdEYXRhQXJlbmFCYXR0bGVQcmFjdGljZU1hcEluZm8ucHJvdG8S\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIn0KJENvbmZpZ0RhdGFBcmVuYUJhdHRs\n            ZVByYWN0aWNlTWFwSW5mbxIKCgJJRBgCIAEoBRIQCghNYXBJbWFnZRgDIAEo\n            CRIMCgRTb3J0GAQgASgFEhUKDU1hcE5hbWVTdHJLZXkYBSABKAkSEgoKRGVz\n            Y1N0cktleRgGIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataArenaBattlePracticeMapInfo), ConfigDataArenaBattlePracticeMapInfo.Parser, new string[5] { "ID", "MapImage", "Sort", "MapNameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
