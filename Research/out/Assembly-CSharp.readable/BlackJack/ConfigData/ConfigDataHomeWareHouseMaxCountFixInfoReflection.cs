using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeWareHouseMaxCountFixInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeWareHouseMaxCountFixInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhSG9tZVdhcmVIb3VzZU1heENvdW50Rml4SW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8ifAomQ29uZmlnRGF0YUhvbWVXYXJl\r\n            SG91c2VNYXhDb3VudEZpeEluZm8SCgoCSUQYAiABKAUSRgoRSXRlbUNvdW50\r\n            TGltaXRGaXgYAyADKAsyKy5CbGFja0phY2suQ29uZmlnRGF0YS5JdGVtQ291\r\n            bnRMaW1pdEZpeEluZm9iBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeWareHouseMaxCountFixInfo), ConfigDataHomeWareHouseMaxCountFixInfo.Parser, new string[2] { "ID", "ItemCountLimitFix" }, null, null, null)
		}));
	}
}
