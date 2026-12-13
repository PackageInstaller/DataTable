using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildBattleFetterInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildBattleFetterInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhR3VpbGRCYXR0bGVGZXR0ZXJJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byLeAQofQ29uZmlnRGF0YUd1aWxkQmF0dGxlRmV0\r\n            dGVySW5mbxIKCgJJRBgCIAEoBRJHCg5GZXR0ZXJBdHRyVHlwZRgDIAEoDjIv\r\n            LkJsYWNrSmFjay5Db25maWdEYXRhLkd1aWxkQmF0dGxlRmV0dGVyQXR0clR5\r\n            cGUSGAoQVW5sb2NrQWN0b3JDb3VudBgEIAEoBRIcChRCYXR0bGVFdmVudFRy\r\n            aWdnZXJJZBgFIAEoBRITCgtUaXRsZVN0cktleRgGIAEoCRIZChFEZXNjcmlw\r\n            dGlvblN0cktleRgHIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildBattleFetterInfo), ConfigDataGuildBattleFetterInfo.Parser, new string[6] { "ID", "FetterAttrType", "UnlockActorCount", "BattleEventTriggerId", "TitleStrKey", "DescriptionStrKey" }, null, null, null)
		}));
	}
}
