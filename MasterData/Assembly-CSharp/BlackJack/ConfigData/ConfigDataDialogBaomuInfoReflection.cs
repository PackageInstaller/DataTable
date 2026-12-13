using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDialogBaomuInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDialogBaomuInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhRGlhbG9nQmFvbXVJbmZvLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byJmChlDb25maWdEYXRhRGlhbG9nQmFvbXVJbmZvEgoKAklE\r\n            GAIgASgFEhAKCEljb25QYXRoGAMgASgJEhIKCk5hbWVTdHJLZXkYBCABKAkS\r\n            FwoPUGxhY2VOYW1lU3RyS2V5GAUgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDialogBaomuInfo), ConfigDataDialogBaomuInfo.Parser, new string[4] { "ID", "IconPath", "NameStrKey", "PlaceNameStrKey" }, null, null, null)
		}));
	}
}
