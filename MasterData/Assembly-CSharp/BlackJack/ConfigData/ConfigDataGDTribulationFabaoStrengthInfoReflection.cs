using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGDTribulationFabaoStrengthInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGDTribulationFabaoStrengthInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci5Db25maWdEYXRhR0RUcmlidWxhdGlvbkZhYmFvU3RyZW5ndGhJbmZvLnBy\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byKgAgooQ29uZmlnRGF0YUdEVHJp\n            YnVsYXRpb25GYWJhb1N0cmVuZ3RoSW5mbxIKCgJJRBgCIAEoBRJDCgVTVHlw\n            ZRgDIAEoDjI0LkJsYWNrSmFjay5Db25maWdEYXRhLkdEVHJpYnVsYXRpb25G\n            YWJhb1N0cmVuZ3RoVHlwZRITCgtEZXNjRWZmZWN0cxgEIAMoBRJACgpMZXZl\n            bEluZm9zGAUgAygLMiwuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuRmFCYW9TdHJl\n            bmd0aExldmVsSW5mbxIMCgRJY29uGAYgASgJEhIKCkRlc2NTdHJLZXkYByAB\n            KAkSFgoORGVzY0Z1bGxTdHJLZXkYCCABKAkSEgoKTmFtZVN0cktleRgJIAEo\n            CWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGDTribulationFabaoStrengthInfo), ConfigDataGDTribulationFabaoStrengthInfo.Parser, new string[8] { "ID", "SType", "DescEffects", "LevelInfos", "Icon", "DescStrKey", "DescFullStrKey", "NameStrKey" }, null, null, null)
		}));
	}
}
