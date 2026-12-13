using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSwordCompetitionPointInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSwordCompetitionPointInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhU3dvcmRDb21wZXRpdGlvblBvaW50SW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8irAMKI0NvbmZpZ0RhdGFTd29yZENvbXBl\r\n            dGl0aW9uUG9pbnRJbmZvEgoKAklEGAIgASgFEhIKClZlcnNpb25UYWcYAyAB\r\n            KAUSEAoITmFtZU51bXMYBCADKAUSFgoOVW5sb2NrUG9pbnRJZHMYBSADKAUS\r\n            SAoUU3dvcmRDb21wZXRpdGlvblR5cGUYBiABKA4yKi5CbGFja0phY2suQ29u\r\n            ZmlnRGF0YS5Td29yZENvbXBldGl0aW9uVHlwZRIRCglIZWFkSW1hZ2UYByAB\r\n            KAkSEgoKUG9pbnRTdGF0ZRgIIAEoCRIgChhTd29yZENvbXBldGl0aW9uQmF0\r\n            dGxlSWQYCSABKAUSFQoNRGlhbG9nUG9pbnRJZBgKIAEoBRIfChdEaWFsb2dQ\r\n            b2ludFJld2FyZERyb3BJZBgLIAEoBRIWCg5EaWFsb2dCZWZvcmVJZBgMIAEo\r\n            BRIVCg1EaWFsb2dBZnRlcklkGA0gASgFEhUKDUxvYWRJblZpZGVvSWQYDiAB\r\n            KAUSFgoOTG9hZE91dFZpZGVvSWQYDyABKAUSEgoKTmFtZVN0cktleRgQIAEo\r\n            CWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSwordCompetitionPointInfo), ConfigDataSwordCompetitionPointInfo.Parser, new string[15]
			{
				"ID", "VersionTag", "NameNums", "UnlockPointIds", "SwordCompetitionType", "HeadImage", "PointState", "SwordCompetitionBattleId", "DialogPointId", "DialogPointRewardDropId",
				"DialogBeforeId", "DialogAfterId", "LoadInVideoId", "LoadOutVideoId", "NameStrKey"
			}, null, null, null)
		}));
	}
}
