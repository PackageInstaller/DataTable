using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeAutoProductFoodRateReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeAutoProductFoodRateReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhSG9tZUF1dG9Qcm9kdWN0Rm9vZFJhdGUucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvIqgBCiFDb25maWdEYXRhSG9tZUF1dG9Qcm9k\n            dWN0Rm9vZFJhdGUSCgoCSUQYAiABKAUSEgoKUGxhbnRMZXZlbBgDIAEoBRIR\n            CglDb29rTGV2ZWwYBCABKAUSMwoLUmF0ZVByb2R1Y3QYBSADKAsyHi5CbGFj\n            a0phY2suQ29uZmlnRGF0YS5JdGVtSW5mbxIbChNQcm9kdWN0SW50ZXJ2YWxU\n            aW1lGAYgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeAutoProductFoodRate), ConfigDataHomeAutoProductFoodRate.Parser, new string[5] { "ID", "PlantLevel", "CookLevel", "RateProduct", "ProductIntervalTime" }, null, null, null)
		}));
	}
}
