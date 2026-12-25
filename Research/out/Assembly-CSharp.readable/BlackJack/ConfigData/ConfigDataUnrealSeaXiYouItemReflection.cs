using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnrealSeaXiYouItemReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnrealSeaXiYouItemReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhVW5yZWFsU2VhWGlZb3VJdGVtLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byKqAQocQ29uZmlnRGF0YVVucmVhbFNlYVhpWW91SXRl\r\n            bRIKCgJJRBgCIAEoBRI+CghJdGVtVHlwZRgDIAEoDjIsLkJsYWNrSmFjay5D\r\n            b25maWdEYXRhLlVucmVhbFNlYVhpWW91SXRlbVR5cGUSDAoESWNvbhgEIAEo\r\n            CRINCgVTcGluZRgFIAEoCRINCgVTb3VuZBgGIAEoCRISCgpOYW1lU3RyS2V5\r\n            GAcgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaXiYouItem), ConfigDataUnrealSeaXiYouItem.Parser, new string[6] { "ID", "ItemType", "Icon", "Spine", "Sound", "NameStrKey" }, null, null, null)
		}));
	}
}
