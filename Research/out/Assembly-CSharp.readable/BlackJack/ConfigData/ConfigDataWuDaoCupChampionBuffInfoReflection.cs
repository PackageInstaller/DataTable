using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWuDaoCupChampionBuffInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWuDaoCupChampionBuffInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhV3VEYW9DdXBDaGFtcGlvbkJ1ZmZJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byKPAQoiQ29uZmlnRGF0YVd1RGFvQ3VwQ2hh\r\n            bXBpb25CdWZmSW5mbxIKCgJJRBgCIAEoBRIwCgZDYXJlZXIYAyABKA4yIC5C\r\n            bGFja0phY2suQ29uZmlnRGF0YS5DYXJlZXJUeXBlEhcKD1BhcnRpY3VsYXJC\r\n            dWZJZBgEIAMoBRISCgpEZXNjU3RyS2V5GAUgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWuDaoCupChampionBuffInfo), ConfigDataWuDaoCupChampionBuffInfo.Parser, new string[4] { "ID", "Career", "ParticularBufId", "DescStrKey" }, null, null, null)
		}));
	}
}
