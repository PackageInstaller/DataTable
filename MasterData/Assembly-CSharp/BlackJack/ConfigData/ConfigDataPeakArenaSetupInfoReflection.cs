using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPeakArenaSetupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPeakArenaSetupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhUGVha0FyZW5hU2V0dXBJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byJpChxDb25maWdEYXRhUGVha0FyZW5hU2V0dXBJbmZv\r\n            EgoKAklEGAIgASgFEhsKE0JveEV4Y2x1c2l2ZUNoYXJJZHMYAyADKAUSIAoY\r\n            Qm94RXhjbHVzaXZlUmVpbmZvcmNlSWRzGAQgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaSetupInfo), ConfigDataPeakArenaSetupInfo.Parser, new string[3] { "ID", "BoxExclusiveCharIds", "BoxExclusiveReinforceIds" }, null, null, null)
		}));
	}
}
