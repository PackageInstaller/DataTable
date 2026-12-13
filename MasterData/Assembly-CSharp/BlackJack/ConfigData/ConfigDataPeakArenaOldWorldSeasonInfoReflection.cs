using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPeakArenaOldWorldSeasonInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPeakArenaOldWorldSeasonInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CitDb25maWdEYXRhUGVha0FyZW5hT2xkV29ybGRTZWFzb25JbmZvLnByb3Rv\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\n            bxoTU3ViRGF0YURlZmluZS5wcm90byJ8CiVDb25maWdEYXRhUGVha0FyZW5h\n            T2xkV29ybGRTZWFzb25JbmZvEgoKAklEGAIgASgFEhYKDlN1cHBvcnRDaGFy\n            SWRzGAMgAygFEhcKD09sZFdvcmxkVGFza0lkcxgEIAMoBRIWCg5PbGRXb3Js\n            ZE1haWxJZBgFIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaOldWorldSeasonInfo), ConfigDataPeakArenaOldWorldSeasonInfo.Parser, new string[4] { "ID", "SupportCharIds", "OldWorldTaskIds", "OldWorldMailId" }, null, null, null)
		}));
	}
}
