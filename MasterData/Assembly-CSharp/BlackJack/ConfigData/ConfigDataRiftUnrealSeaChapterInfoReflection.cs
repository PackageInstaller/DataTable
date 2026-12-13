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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CihDb25maWdEYXRhUmlmdFVucmVhbFNlYUNoYXB0ZXJJbmZvLnByb3RvEhRC\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\n            U3ViRGF0YURlZmluZS5wcm90byLoAQoiQ29uZmlnRGF0YVJpZnRVbnJlYWxT\n            ZWFDaGFwdGVySW5mbxIKCgJJRBgCIAEoBRIPCgdFbnRyeUlkGAMgASgFEg0K\n            BUltYWdlGAQgASgJEhMKC0ltYWdlQmVmb3JlGAUgASgJEhkKEURheXNTaW5j\n            ZUZ1bmNPcGVuGAYgASgFEjoKDUNvbXBsZXRlZENvbmQYByADKAsyIy5CbGFj\n            a0phY2suQ29uZmlnRGF0YS5Db25kaXRpb25JbmZvEhIKCk5hbWVTdHJLZXkY\n            CCABKAkSFgoOU2NlbmFyaW9TdHJLZXkYCSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRiftUnrealSeaChapterInfo), ConfigDataRiftUnrealSeaChapterInfo.Parser, new string[8] { "ID", "EntryId", "Image", "ImageBefore", "DaysSinceFuncOpen", "CompletedCond", "NameStrKey", "ScenarioStrKey" }, null, null, null)
		}));
	}
}
