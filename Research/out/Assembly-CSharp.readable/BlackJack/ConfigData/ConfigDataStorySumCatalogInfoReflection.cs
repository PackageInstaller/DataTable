using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataStorySumCatalogInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataStorySumCatalogInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhU3RvcnlTdW1DYXRhbG9nSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8ivAEKHUNvbmZpZ0RhdGFTdG9yeVN1bUNhdGFsb2dJ\r\n            bmZvEgoKAklEGAIgASgFEhAKCENoaWxkSWRzGAMgAygFEg8KB0l0ZW1JZHMY\r\n            BCADKAUSPwoOQ2F0YUxvZ1Jld2FyZHMYBSADKAsyJy5CbGFja0phY2suQ29u\r\n            ZmlnRGF0YS5DYXRhbG9nUmV3YXJkSW5mbxISCgpUaXRsZVN0YXRlGAYgASgJ\r\n            EhcKD0lzTmV3Q29sbGVjdGlvbhgHIAEoCGIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataStorySumCatalogInfo), ConfigDataStorySumCatalogInfo.Parser, new string[6] { "ID", "ChildIds", "ItemIds", "CataLogRewards", "TitleState", "IsNewCollection" }, null, null, null)
		}));
	}
}
