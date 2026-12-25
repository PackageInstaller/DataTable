using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBotGameBattleHelperSetupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBotGameBattleHelperSetupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhQm90R2FtZUJhdHRsZUhlbHBlclNldHVwSW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8ilwEKJkNvbmZpZ0RhdGFCb3RHYW1l\r\n            QmF0dGxlSGVscGVyU2V0dXBJbmZvEgoKAklEGAIgASgFEg8KB0VudHJ5SWQY\r\n            AyABKAUSEwoLUmFua0hlbHBOdW0YBCABKAUSFQoNU2VsZWN0Q2hhck51bRgF\r\n            IAEoBRIRCglBc3Npc3ROdW0YBiABKAUSEQoJQWlkTG9nTWF4GAcgASgFYgZw\r\n            cm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBotGameBattleHelperSetupInfo), ConfigDataBotGameBattleHelperSetupInfo.Parser, new string[6] { "ID", "EntryId", "RankHelpNum", "SelectCharNum", "AssistNum", "AidLogMax" }, null, null, null)
		}));
	}
}
