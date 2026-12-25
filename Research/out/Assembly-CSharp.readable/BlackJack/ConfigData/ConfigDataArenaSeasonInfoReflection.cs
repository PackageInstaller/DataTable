using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataArenaSeasonInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataArenaSeasonInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhQXJlbmFTZWFzb25JbmZvLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byLPAgoZQ29uZmlnRGF0YUFyZW5hU2Vhc29uSW5mbxIKCgJJ\r\n            RBgCIAEoBRIfChdFbmRUaW1lRnJvbVNlcnZlckNyZWF0ZRgDIAEoBRIYChBE\r\n            ZWZhdWx0T3duTWFwSWRzGAQgAygFEhAKCEN1ck1hcElkGAUgASgFEg4KBk1h\r\n            cElkcxgGIAMoBRITCgtTdGFydE1haWxJZBgHIAEoBRIXCg9FbmROb3RpY2VN\r\n            YWlsSWQYCCABKAUSGwoTTm90aWNlVGltZUJlZm9yZUVuZBgJIAEoBRIRCglF\r\n            bmRNYWlsSWQYCiABKAUSFgoOU2Vhc29uVGFza0xpc3QYCyADKAUSUwoSQ29w\r\n            cmVhdGlvblRhc2tMaXN0GAwgAygLMjcuQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\r\n            QXJlbmFTZWFzb25JbmZvQ29wcmVhdGlvblRhc2tMaXN0YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataArenaSeasonInfo), ConfigDataArenaSeasonInfo.Parser, new string[11]
			{
				"ID", "EndTimeFromServerCreate", "DefaultOwnMapIds", "CurMapId", "MapIds", "StartMailId", "EndNoticeMailId", "NoticeTimeBeforeEnd", "EndMailId", "SeasonTaskList",
				"CopreationTaskList"
			}, null, null, null)
		}));
	}
}
