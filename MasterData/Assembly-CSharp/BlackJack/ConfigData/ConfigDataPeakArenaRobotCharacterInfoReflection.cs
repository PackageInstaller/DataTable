using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPeakArenaRobotCharacterInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPeakArenaRobotCharacterInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhUGVha0FyZW5hUm9ib3RDaGFyYWN0ZXJJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byKXAQolQ29uZmlnRGF0YVBlYWtBcmVu\r\n            YVJvYm90Q2hhcmFjdGVySW5mbxIKCgJJRBgCIAEoBRIRCglGb3JhbXRpb24Y\r\n            AyABKAUSDQoFTGV2ZWwYBCABKAUSFAoMQ2hhcmFjdGVySWRzGAUgAygFEg0K\r\n            BUdyYWRlGAYgASgFEgwKBFN0YXIYByABKAUSDQoFU2NvcmUYCCABKAViBnBy\r\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaRobotCharacterInfo), ConfigDataPeakArenaRobotCharacterInfo.Parser, new string[7] { "ID", "Foramtion", "Level", "CharacterIds", "Grade", "Star", "Score" }, null, null, null)
		}));
	}
}
