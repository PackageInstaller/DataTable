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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChxDb25maWdEYXRhTW96aUNvcmVVbml0LnByb3RvEhRCbGFja0phY2suQ29u\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\n            ZS5wcm90byKjAgoWQ29uZmlnRGF0YU1vemlDb3JlVW5pdBIKCgJJRBgCIAEo\n            BRIVCg1JbmhlcmVudEJ1ZklEGAMgASgFEhEKCUJvc3NMZXZlbBgEIAEoBRIU\n            CgxCb3NzU2tpbGxOdW0YBSABKAUSDAoESWNvbhgGIAEoCRISCgpTa2lsbFN0\n            YWdlGAcgASgFEhMKC0NvcmVRdWFsaXR5GAggASgFEhIKCk5hbWVTdHJLZXkY\n            CSABKAkSGwoTVW5sb2NrTWVzc2FnZVN0cktleRgKIAEoCRIZChFXYXJuaW5n\n            SW5mb1N0cktleRgLIAEoCRIaChJDb3JlVGlwc0luZm9TdHJLZXkYDCABKAkS\n            HgoWQ29yZUl0ZW1UaXBzSW5mb1N0cktleRgNIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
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
