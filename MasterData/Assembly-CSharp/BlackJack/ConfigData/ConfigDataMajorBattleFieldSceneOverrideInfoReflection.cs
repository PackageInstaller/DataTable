using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMajorBattleFieldSceneOverrideInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMajorBattleFieldSceneOverrideInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjFDb25maWdEYXRhTWFqb3JCYXR0bGVGaWVsZFNjZW5lT3ZlcnJpZGVJbmZv\r\n            LnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmlu\r\n            ZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byJRCitDb25maWdEYXRhTWFq\r\n            b3JCYXR0bGVGaWVsZFNjZW5lT3ZlcnJpZGVJbmZvEgoKAklEGAIgASgFEhYK\r\n            DkJhdHRsZVNjZW5lSWRzGAMgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMajorBattleFieldSceneOverrideInfo), ConfigDataMajorBattleFieldSceneOverrideInfo.Parser, new string[2] { "ID", "BattleSceneIds" }, null, null, null)
		}));
	}
}
