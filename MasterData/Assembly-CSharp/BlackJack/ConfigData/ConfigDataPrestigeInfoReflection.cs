using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPrestigeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPrestigeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxDb25maWdEYXRhUHJlc3RpZ2VJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\r\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\r\n            ZS5wcm90byLOAQoWQ29uZmlnRGF0YVByZXN0aWdlSW5mbxIKCgJJRBgCIAEo\r\n            BRI0CghEaXN0cmljdBgDIAEoDjIiLkJsYWNrSmFjay5Db25maWdEYXRhLkRp\r\n            c3RyaWN0VHlwZRIyCgVMZXZlbBgEIAEoDjIjLkJsYWNrSmFjay5Db25maWdE\r\n            YXRhLlByZXN0aWdlTGV2ZWwSPgoWUHJlc3RpZ2VTaG9wSXRlbUxpc3RJZBgF\r\n            IAMoCzIeLkJsYWNrSmFjay5Db25maWdEYXRhLkl0ZW1JbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPrestigeInfo), ConfigDataPrestigeInfo.Parser, new string[4] { "ID", "District", "Level", "PrestigeShopItemListId" }, null, null, null)
		}));
	}
}
