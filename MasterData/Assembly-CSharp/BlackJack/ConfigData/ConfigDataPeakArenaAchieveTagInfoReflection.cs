using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPeakArenaAchieveTagInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPeakArenaAchieveTagInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhUGVha0FyZW5hQWNoaWV2ZVRhZ0luZm8ucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvInEKIUNvbmZpZ0RhdGFQZWFrQXJlbmFBY2hp\n            ZXZlVGFnSW5mbxIKCgJJRBgCIAEoBRIQCghUYWdJbWFnZRgDIAEoCRIUCgxP\n            dXRsaW5lQ29sb3IYBCABKAkSGAoQVGFnQ29udGVudFN0cktleRgFIAEoCWIG\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaAchieveTagInfo), ConfigDataPeakArenaAchieveTagInfo.Parser, new string[4] { "ID", "TagImage", "OutlineColor", "TagContentStrKey" }, null, null, null)
		}));
	}
}
