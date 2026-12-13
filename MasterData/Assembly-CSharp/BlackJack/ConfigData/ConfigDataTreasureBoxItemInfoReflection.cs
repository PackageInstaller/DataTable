using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTreasureBoxItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTreasureBoxItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhVHJlYXN1cmVCb3hJdGVtSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8ibwodQ29uZmlnRGF0YVRyZWFzdXJlQm94SXRlbUlu\r\n            Zm8SCgoCSUQYAiABKAUSEwoLU2VsZWN0Q291bnQYAyABKAUSLQoFSXRlbXMY\r\n            BCADKAsyHi5CbGFja0phY2suQ29uZmlnRGF0YS5JdGVtSW5mb2IGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTreasureBoxItemInfo), ConfigDataTreasureBoxItemInfo.Parser, new string[3] { "ID", "SelectCount", "Items" }, null, null, null)
		}));
	}
}
