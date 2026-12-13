using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCustomPeakArenaPublicHeroPoolInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCustomPeakArenaPublicHeroPoolInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjFDb25maWdEYXRhQ3VzdG9tUGVha0FyZW5hUHVibGljSGVyb1Bvb2xJbmZv\n            LnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmlu\n            ZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byKLAQorQ29uZmlnRGF0YUN1\n            c3RvbVBlYWtBcmVuYVB1YmxpY0hlcm9Qb29sSW5mbxIKCgJJRBgCIAEoBRIS\n            CgpTZWxlY3RUaW1lGAMgASgJEhAKCFNlYXNvbklkGAQgASgFEhEKCU9mZnNl\n            dERheRgFIAEoBRIXCg9TZWxlY3RlZENoYXJJZHMYBiADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCustomPeakArenaPublicHeroPoolInfo), ConfigDataCustomPeakArenaPublicHeroPoolInfo.Parser, new string[5] { "ID", "SelectTime", "SeasonId", "OffsetDay", "SelectedCharIds" }, null, null, null)
		}));
	}
}
