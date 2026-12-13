using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCelebrifyStoryEndInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCelebrifyStoryEndInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhQ2VsZWJyaWZ5U3RvcnlFbmRJbmZvLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byLyAQofQ29uZmlnRGF0YUNlbGVicmlmeVN0b3J5\n            RW5kSW5mbxIKCgJJRBgCIAEoBRI8CgdFbmRUeXBlGAMgASgOMisuQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEuQ2VsZWJyaWZ5U3RvcnlFbmRUeXBlEhAKCEVuZExl\n            dmVsGAQgASgFEiwKBlJhcml0eRgFIAEoDjIcLkJsYWNrSmFjay5Db25maWdE\n            YXRhLlJhcml0eRIPCgdFbmROYW1lGAYgASgJEg0KBVBpY0lkGAcgASgFEg4K\n            BlNvcnRJZBgIIAEoBRIVCg1FbmREZXNjU3RyS2V5GAkgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCelebrifyStoryEndInfo), ConfigDataCelebrifyStoryEndInfo.Parser, new string[8] { "ID", "EndType", "EndLevel", "Rarity", "EndName", "PicId", "SortId", "EndDescStrKey" }, null, null, null)
		}));
	}
}
