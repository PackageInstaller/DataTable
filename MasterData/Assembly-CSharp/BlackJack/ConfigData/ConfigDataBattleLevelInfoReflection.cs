using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhQmF0dGxlTGV2ZWxJbmZvLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byLeAQoZQ29uZmlnRGF0YUJhdHRsZUxldmVsSW5mbxIKCgJJ\r\n            RBgCIAEoBRIVCg1CYXR0bGVTY2VuZUlEGAMgASgFEi4KBUdyb3VwGAQgASgO\r\n            Mh8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuR3JvdXBUeXBlEhYKDkRpYWxvZ0Jl\r\n            Zm9yZUlkGAUgASgFEhcKD0RpYWxvZ0JlZm9yZUlkMhgGIAEoBRIVCg1EaWFs\r\n            b2dBZnRlcklkGAcgASgFEhIKCk5hbWVTdHJLZXkYCCABKAkSEgoKRGVzY1N0\r\n            cktleRgJIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleLevelInfo), ConfigDataBattleLevelInfo.Parser, new string[8] { "ID", "BattleSceneID", "Group", "DialogBeforeId", "DialogBeforeId2", "DialogAfterId", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
