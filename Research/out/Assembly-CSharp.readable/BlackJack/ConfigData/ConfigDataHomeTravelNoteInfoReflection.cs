using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeTravelNoteInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeTravelNoteInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhSG9tZVRyYXZlbE5vdGVJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byKxAQocQ29uZmlnRGF0YUhvbWVUcmF2ZWxOb3RlSW5m\r\n            bxIKCgJJRBgCIAEoBRIUCgxBY2hpZXZlbWVudHMYAyADKAUSDgoGUmV3YXJk\r\n            GAQgASgFEg8KB0Jvb2tJbWcYBSABKAkSDwoHRGVzY0ltZxgGIAEoCRIPCgdO\r\n            YW1lTG9jGAcgASgJEhQKDERlc2NUaXRsZUxvYxgIIAEoCRIWCg5EZXNjQ29u\r\n            dGVudExvYxgJIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeTravelNoteInfo), ConfigDataHomeTravelNoteInfo.Parser, new string[8] { "ID", "Achievements", "Reward", "BookImg", "DescImg", "NameLoc", "DescTitleLoc", "DescContentLoc" }, null, null, null)
		}));
	}
}
