using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataOptionalSkinTreasuresTagReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataOptionalSkinTreasuresTagReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhT3B0aW9uYWxTa2luVHJlYXN1cmVzVGFnLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byKLAQoiQ29uZmlnRGF0YU9wdGlvbmFsU2tp\r\n            blRyZWFzdXJlc1RhZxIKCgJJRBgCIAEoBRIZChFUcmVhc3VyZUJveEl0ZW1J\r\n            ZBgDIAEoBRIXCg9DaGFyYWN0ZXJTa2luSWQYBCABKAUSDgoGU29ydElkGAUg\r\n            ASgFEhUKDVRhZ05hbWVTdHJLZXkYBiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataOptionalSkinTreasuresTag), ConfigDataOptionalSkinTreasuresTag.Parser, new string[5] { "ID", "TreasureBoxItemId", "CharacterSkinId", "SortId", "TagNameStrKey" }, null, null, null)
		}));
	}
}
