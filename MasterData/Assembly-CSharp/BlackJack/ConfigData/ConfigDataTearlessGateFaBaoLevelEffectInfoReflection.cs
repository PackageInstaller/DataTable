using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateFaBaoLevelEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateFaBaoLevelEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjBDb25maWdEYXRhVGVhcmxlc3NHYXRlRmFCYW9MZXZlbEVmZmVjdEluZm8u\r\n            cHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5l\r\n            LnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIrABCipDb25maWdEYXRhVGVh\r\n            cmxlc3NHYXRlRmFCYW9MZXZlbEVmZmVjdEluZm8SCgoCSUQYAiABKAUSDwoH\r\n            RmFCYW9JZBgDIAEoBRINCgVMZXZlbBgEIAEoBRIQCghFZmZlY3RJZBgFIAEo\r\n            BRIOCgZJdGVtSWQYBiABKAUSDAoESWNvbhgHIAEoCRISCgpOYW1lU3RyS2V5\r\n            GAggASgJEhIKCkRlc2NTdHJLZXkYCSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateFaBaoLevelEffectInfo), ConfigDataTearlessGateFaBaoLevelEffectInfo.Parser, new string[8] { "ID", "FaBaoId", "Level", "EffectId", "ItemId", "Icon", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
