using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFaBaoRuleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFaBaoRuleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhRmFCYW9SdWxlSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8ifAoXQ29uZmlnRGF0YUZhQmFvUnVsZUluZm8SCgoCSUQYAiAB\r\n            KAUSHAoURW5lcmd5UmVjb3ZlclJ1bGVJZHMYAyADKAUSGgoSRmFCYW9FbmVy\r\n            Z3lQb29sTWF4GAQgASgFEhsKE0ZhQmFvRW5lcmd5UG9vbEluaXQYBSABKAVi\r\n            BnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoRuleInfo), ConfigDataFaBaoRuleInfo.Parser, new string[4] { "ID", "EnergyRecoverRuleIds", "FaBaoEnergyPoolMax", "FaBaoEnergyPoolInit" }, null, null, null)
		}));
	}
}
