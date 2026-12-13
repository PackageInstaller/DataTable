using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFaBaoCarryProcessInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFaBaoCarryProcessInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhRmFCYW9DYXJyeVByb2Nlc3NJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byKUAQofQ29uZmlnRGF0YUZhQmFvQ2FycnlQcm9j\r\n            ZXNzSW5mbxIKCgJJRBgCIAEoBRIUCgxVbmxvY2tTb3J0SWQYAyABKAUSOAoL\r\n            VW5sb2NrQ29uZHMYBCADKAsyIy5CbGFja0phY2suQ29uZmlnRGF0YS5Db25k\r\n            aXRpb25JbmZvEhUKDVVubG9ja0NvbmRTdHIYBSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoCarryProcessInfo), ConfigDataFaBaoCarryProcessInfo.Parser, new string[4] { "ID", "UnlockSortId", "UnlockConds", "UnlockCondStr" }, null, null, null)
		}));
	}
}
