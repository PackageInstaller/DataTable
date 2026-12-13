using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnrealSeaInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnrealSeaInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhVW5yZWFsU2VhSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8iqQMKF0NvbmZpZ0RhdGFVbnJlYWxTZWFJbmZvEgoKAklEGAIg\r\n            ASgFEhcKD0JhdHRsZVNlY3Rpb25JZBgDIAEoBRIXCg9EaWFsb2dTZWN0aW9u\r\n            SWQYBCABKAUSHAoUVHJlYXN1cmVCb3hTZWN0aW9uSWQYBSABKAUSNwoKVW5s\r\n            b2NrQ29uZBgGIAMoCzIjLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbmRpdGlv\r\n            bkluZm8SEgoKUHJlU2VjdGlvbhgHIAMoBRIZChFEYXlzU2luY2VGdW5jT3Bl\r\n            bhgIIAEoBRINCgVJbWFnZRgJIAEoCRITCgtJbWFnZUJlZm9yZRgKIAEoCRIa\r\n            ChJVbkxvY2tCZWZvcmVBY3Rpb24YCyADKAUSGQoRVW5Mb2NrQWZ0ZXJBY3Rp\r\n            b24YDCADKAUSQwoLQ2hhcHRlclR5cGUYDSABKA4yLi5CbGFja0phY2suQ29u\r\n            ZmlnRGF0YS5VbnJlYWxTZWFOb2RlQ2hhcHRlclR5cGUSEgoKTmFtZVN0cktl\r\n            eRgOIAEoCRIWCg5TY2VuYXJpb1N0cktleRgPIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaInfo), ConfigDataUnrealSeaInfo.Parser, new string[14]
			{
				"ID", "BattleSectionId", "DialogSectionId", "TreasureBoxSectionId", "UnlockCond", "PreSection", "DaysSinceFuncOpen", "Image", "ImageBefore", "UnLockBeforeAction",
				"UnLockAfterAction", "ChapterType", "NameStrKey", "ScenarioStrKey"
			}, null, null, null)
		}));
	}
}
