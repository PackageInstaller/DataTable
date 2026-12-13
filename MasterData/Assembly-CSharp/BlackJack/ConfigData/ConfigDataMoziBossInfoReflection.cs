using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMoziBossInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMoziBossInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxDb25maWdEYXRhTW96aUJvc3NJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\r\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\r\n            ZS5wcm90byLqAQoWQ29uZmlnRGF0YU1vemlCb3NzSW5mbxIKCgJJRBgCIAEo\r\n            BRIRCglDb250ZW50SWQYAyABKAUSDAoEQ29yZRgEIAEoBRINCgVVbml0MRgF\r\n            IAEoBRINCgVVbml0MhgGIAEoBRINCgVVbml0MxgHIAEoBRIVCg1CYXR0bGVT\r\n            Y2VuZUlkGAggASgFEhQKDFNjb3JlR3JvdXBJRBgJIAEoBRIVCg1FbmVyZ3lT\r\n            dWNjZXNzGAogASgFEg8KB0NoYXJFeHAYCyABKAUSEQoJUGxheWVyRXhwGAwg\r\n            ASgFEg4KBkRyb3BJZBgNIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMoziBossInfo), ConfigDataMoziBossInfo.Parser, new string[12]
			{
				"ID", "ContentId", "Core", "Unit1", "Unit2", "Unit3", "BattleSceneId", "ScoreGroupID", "EnergySuccess", "CharExp",
				"PlayerExp", "DropId"
			}, null, null, null)
		}));
	}
}
