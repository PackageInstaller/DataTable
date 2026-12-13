using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFishMoveInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFishMoveInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChxDb25maWdEYXRhRmlzaE1vdmVJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\n            ZS5wcm90byKIAgoWQ29uZmlnRGF0YUZpc2hNb3ZlSW5mbxIKCgJJRBgCIAEo\n            BRIOCgZFbmVyZ3kYAyABKAUSEQoJU3BlZWRSYXRlGAQgASgFEhQKDEFkZFNw\n            ZWVkUmF0ZRgFIAEoBRIRCglFbmVyZ3lNaW4YBiABKAUSEQoJRW5lcmd5TWF4\n            GAcgASgFEgoKAnAxGAggASgFEgoKAnAyGAkgASgFEjQKCE1vdmVUeXBlGAog\n            ASgOMiIuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuRmlzaE1vdmVUeXBlEhEKCVRv\n            dGFsVGltZRgLIAEoBRIQCghNb3ZlVGltZRgMIAEoBRIQCghDb29sVGltZRgN\n            IAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFishMoveInfo), ConfigDataFishMoveInfo.Parser, new string[12]
			{
				"ID", "Energy", "SpeedRate", "AddSpeedRate", "EnergyMin", "EnergyMax", "p1", "p2", "MoveType", "TotalTime",
				"MoveTime", "CoolTime"
			}, null, null, null)
		}));
	}
}
