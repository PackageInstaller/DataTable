using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRiftUnrealSeaChapterInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRiftUnrealSeaChapterInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhUmlmdFVucmVhbFNlYUNoYXB0ZXJJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byLoAQoiQ29uZmlnRGF0YVJpZnRVbnJlYWxT\r\n            ZWFDaGFwdGVySW5mbxIKCgJJRBgCIAEoBRIPCgdFbnRyeUlkGAMgASgFEg0K\r\n            BUltYWdlGAQgASgJEhMKC0ltYWdlQmVmb3JlGAUgASgJEhkKEURheXNTaW5j\r\n            ZUZ1bmNPcGVuGAYgASgFEjoKDUNvbXBsZXRlZENvbmQYByADKAsyIy5CbGFj\r\n            a0phY2suQ29uZmlnRGF0YS5Db25kaXRpb25JbmZvEhIKCk5hbWVTdHJLZXkY\r\n            CCABKAkSFgoOU2NlbmFyaW9TdHJLZXkYCSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRiftUnrealSeaChapterInfo), ConfigDataRiftUnrealSeaChapterInfo.Parser, new string[8] { "ID", "EntryId", "Image", "ImageBefore", "DaysSinceFuncOpen", "CompletedCond", "NameStrKey", "ScenarioStrKey" }, null, null, null)
		}));
	}
}
