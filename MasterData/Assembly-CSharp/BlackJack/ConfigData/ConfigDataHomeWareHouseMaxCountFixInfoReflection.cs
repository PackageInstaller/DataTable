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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CixDb25maWdEYXRhSG9tZVdhcmVIb3VzZU1heENvdW50Rml4SW5mby5wcm90\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8ifAomQ29uZmlnRGF0YUhvbWVXYXJl\n            SG91c2VNYXhDb3VudEZpeEluZm8SCgoCSUQYAiABKAUSRgoRSXRlbUNvdW50\n            TGltaXRGaXgYAyADKAsyKy5CbGFja0phY2suQ29uZmlnRGF0YS5JdGVtQ291\n            bnRMaW1pdEZpeEluZm9iBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeWareHouseMaxCountFixInfo), ConfigDataHomeWareHouseMaxCountFixInfo.Parser, new string[2] { "ID", "ItemCountLimitFix" }, null, null, null)
		}));
	}
}
