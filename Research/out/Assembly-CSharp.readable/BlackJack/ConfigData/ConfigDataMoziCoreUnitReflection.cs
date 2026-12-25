using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMoziCoreUnitReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMoziCoreUnitReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxDb25maWdEYXRhTW96aUNvcmVVbml0LnByb3RvEhRCbGFja0phY2suQ29u\r\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\r\n            ZS5wcm90byKjAgoWQ29uZmlnRGF0YU1vemlDb3JlVW5pdBIKCgJJRBgCIAEo\r\n            BRIVCg1JbmhlcmVudEJ1ZklEGAMgASgFEhEKCUJvc3NMZXZlbBgEIAEoBRIU\r\n            CgxCb3NzU2tpbGxOdW0YBSABKAUSDAoESWNvbhgGIAEoCRISCgpTa2lsbFN0\r\n            YWdlGAcgASgFEhMKC0NvcmVRdWFsaXR5GAggASgFEhIKCk5hbWVTdHJLZXkY\r\n            CSABKAkSGwoTVW5sb2NrTWVzc2FnZVN0cktleRgKIAEoCRIZChFXYXJuaW5n\r\n            SW5mb1N0cktleRgLIAEoCRIaChJDb3JlVGlwc0luZm9TdHJLZXkYDCABKAkS\r\n            HgoWQ29yZUl0ZW1UaXBzSW5mb1N0cktleRgNIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMoziCoreUnit), ConfigDataMoziCoreUnit.Parser, new string[12]
			{
				"ID", "InherentBufID", "BossLevel", "BossSkillNum", "Icon", "SkillStage", "CoreQuality", "NameStrKey", "UnlockMessageStrKey", "WarningInfoStrKey",
				"CoreTipsInfoStrKey", "CoreItemTipsInfoStrKey"
			}, null, null, null)
		}));
	}
}
