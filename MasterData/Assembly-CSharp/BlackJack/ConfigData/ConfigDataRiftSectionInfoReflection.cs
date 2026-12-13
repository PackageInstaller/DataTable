using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRiftSectionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRiftSectionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhUmlmdFNlY3Rpb25JbmZvLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byKmBQoZQ29uZmlnRGF0YVJpZnRTZWN0aW9uSW5mbxIKCgJJ\r\n            RBgCIAEoBRISCgpWZXJzaW9uVGFnGAMgASgFEkgKElNlY3Rpb25Db250ZW50\r\n            VHlwZRgEIAEoDjIsLkJsYWNrSmFjay5Db25maWdEYXRhLlJpZnRTZWN0aW9u\r\n            Q29udGVudFR5cGUSSAoSU2VjdGlvbkJlaGF2aWVUeXBlGAUgASgOMiwuQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEuUmlmdFNlY3Rpb25CZWhhdmllVHlwZRITCgtS\r\n            aWZ0TGV2ZWxJZBgGIAEoBRIWCg5EaWFsb2dCZWZvcmVJZBgHIAEoBRIXCg9E\r\n            aWFsb2dCZWZvcmVJZDIYCCABKAUSFQoNRGlhbG9nQWZ0ZXJJZBgJIAEoBRIQ\r\n            CghEaWFsb2dJZBgKIAEoBRIUCgxDdXRJblZpZGVvSWQYCyABKAUSFAoMUHJl\r\n            U2VjdGlvbklkGAwgASgFEj0KEFVubG9ja0NvbmRpdGlvbnMYDSADKAsyIy5C\r\n            bGFja0phY2suQ29uZmlnRGF0YS5Db25kaXRpb25JbmZvEhwKFEZpcnN0UGxh\r\n            eWVyRXhwUmV3YXJkGA4gASgFEhcKD1BsYXllckV4cFJld2FyZBgPIAEoBRIZ\r\n            ChFGaXJzdFJld2FyZERyb3BJZBgQIAEoBRIhChlPcGVyYXRpb25hbEFjdGl2\r\n            aXR5RHJvcElEGBEgASgFEg0KBUltYWdlGBIgASgJEhYKDlNlY3Rpb25NYXBO\r\n            YW1lGBMgASgJEhAKCFN0cmF0ZWd5GBQgASgJEg4KBlNvcnRJZBgVIAEoBRIS\r\n            CgpOYW1lU3RyS2V5GBYgASgJEhUKDU5hbWVOdW1TdHJLZXkYFyABKAkSEgoK\r\n            RGVzY1N0cktleRgYIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRiftSectionInfo), ConfigDataRiftSectionInfo.Parser, new string[23]
			{
				"ID", "VersionTag", "SectionContentType", "SectionBehavieType", "RiftLevelId", "DialogBeforeId", "DialogBeforeId2", "DialogAfterId", "DialogId", "CutInVideoId",
				"PreSectionId", "UnlockConditions", "FirstPlayerExpReward", "PlayerExpReward", "FirstRewardDropId", "OperationalActivityDropID", "Image", "SectionMapName", "Strategy", "SortId",
				"NameStrKey", "NameNumStrKey", "DescStrKey"
			}, null, null, null)
		}));
	}
}
