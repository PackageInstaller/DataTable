using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnrealSeaBattleSectionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnrealSeaBattleSectionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CipDb25maWdEYXRhVW5yZWFsU2VhQmF0dGxlU2VjdGlvbkluZm8ucHJvdG8S\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIt0BCiRDb25maWdEYXRhVW5yZWFsU2Vh\n            QmF0dGxlU2VjdGlvbkluZm8SCgoCSUQYAiABKAUSEgoKU3RhcnRMZXZlbBgD\n            IAEoBRIVCg1Db21wbGV0ZUxldmVsGAQgASgFEiUKHVRpYW5EaUpvdXJuZXlD\n            b21wbGV0ZUxldmVsSWRzGAUgAygFEkMKCFNob3dUeXBlGAYgASgOMjEuQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEuVW5yZWFsU2VhTGV2ZWxJbmZvdFNob3dUeXBl\n            EhIKCk5hbWVTdHJLZXkYByABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaBattleSectionInfo), ConfigDataUnrealSeaBattleSectionInfo.Parser, new string[6] { "ID", "StartLevel", "CompleteLevel", "TianDiJourneyCompleteLevelIds", "ShowType", "NameStrKey" }, null, null, null)
		}));
	}
}
