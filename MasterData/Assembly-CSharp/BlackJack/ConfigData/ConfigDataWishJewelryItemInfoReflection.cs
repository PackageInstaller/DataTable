using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWishJewelryItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWishJewelryItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhV2lzaEpld2VscnlJdGVtSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8iaAodQ29uZmlnRGF0YVdpc2hKZXdlbHJ5SXRlbUlu\r\n            Zm8SCgoCSUQYAiABKAUSLQoFSXRlbXMYAyADKAsyHi5CbGFja0phY2suQ29u\r\n            ZmlnRGF0YS5JdGVtSW5mbxIMCgRTb3J0GAQgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWishJewelryItemInfo), ConfigDataWishJewelryItemInfo.Parser, new string[3] { "ID", "Items", "Sort" }, null, null, null)
		}));
	}
}
