using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFaBaoEnergyRecoverRuleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFaBaoEnergyRecoverRuleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CipDb25maWdEYXRhRmFCYW9FbmVyZ3lSZWNvdmVyUnVsZUluZm8ucHJvdG8S\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIqUBCiRDb25maWdEYXRhRmFCYW9FbmVy\n            Z3lSZWNvdmVyUnVsZUluZm8SCgoCSUQYAiABKAUSOgoEVHlwZRgDIAEoDjIs\n            LkJsYWNrSmFjay5Db25maWdEYXRhLkZhQmFvRW5lcmd5UmVjb3ZlclR5cGUS\n            CgoCUDEYBCABKAUSCgoCUDIYBSADKAUSDQoFUG9pbnQYBiABKAUSDgoGQ2Fy\n            ZWVyGAcgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoEnergyRecoverRuleInfo), ConfigDataFaBaoEnergyRecoverRuleInfo.Parser, new string[6] { "ID", "Type", "P1", "P2", "Point", "Career" }, null, null, null)
		}));
	}
}
