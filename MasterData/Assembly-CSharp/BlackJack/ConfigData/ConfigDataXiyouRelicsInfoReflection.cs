using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouRelicsInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouRelicsInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhWGl5b3VSZWxpY3NJbmZvLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byL1AQoZQ29uZmlnRGF0YVhpeW91UmVsaWNzSW5mbxIKCgJJ\r\n            RBgCIAEoBRI5CgpSZWxpY3NUeXBlGAMgASgOMiUuQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEuWGl5b3VSZWxpY3NUeXBlEhIKClN0YWNrTGltaXQYBCABKAUSOwoI\r\n            RnVuY1R5cGUYBSABKA4yKS5CbGFja0phY2suQ29uZmlnRGF0YS5YaXlvdVJl\r\n            bGljc0Z1bmNUeXBlEgoKAlAxGAYgASgFEgoKAlAyGAcgASgFEg4KBkl0ZW1J\r\n            ZBgIIAEoBRIYChBVbmxvY2tEZXNjU3RyS2V5GAkgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouRelicsInfo), ConfigDataXiyouRelicsInfo.Parser, new string[8] { "ID", "RelicsType", "StackLimit", "FuncType", "P1", "P2", "ItemId", "UnlockDescStrKey" }, null, null, null)
		}));
	}
}
