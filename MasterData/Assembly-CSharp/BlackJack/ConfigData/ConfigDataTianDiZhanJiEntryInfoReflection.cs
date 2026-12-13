using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTianDiZhanJiEntryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTianDiZhanJiEntryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhVGlhbkRpWmhhbkppRW50cnlJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byKMAQofQ29uZmlnRGF0YVRpYW5EaVpoYW5KaUVu\r\n            dHJ5SW5mbxIKCgJJRBgCIAEoBRISCgpBY3Rpdml0eUlEGAMgASgFEhkKEUNo\r\n            YWxsZW5nZUxldmVsSWRzGAQgAygFEhkKEURheXNTaW5jZUZ1bmNPcGVuGAUg\r\n            ASgFEhMKC1VucmVhbFNlYUlkGAYgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTianDiZhanJiEntryInfo), ConfigDataTianDiZhanJiEntryInfo.Parser, new string[5] { "ID", "ActivityID", "ChallengeLevelIds", "DaysSinceFuncOpen", "UnrealSeaId" }, null, null, null)
		}));
	}
}
