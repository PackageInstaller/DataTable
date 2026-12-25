using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateFatigueCostRuleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateFatigueCostRuleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci9Db25maWdEYXRhVGVhcmxlc3NHYXRlRmF0aWd1ZUNvc3RSdWxlSW5mby5w\r\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\r\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8icQopQ29uZmlnRGF0YVRlYXJs\r\n            ZXNzR2F0ZUZhdGlndWVDb3N0UnVsZUluZm8SCgoCSUQYAiABKAUSFAoMQ29t\r\n            cGxldGVUdXJuGAMgASgFEhMKC0ZhdGlndWVDb3N0GAQgASgFEg0KBUdyb3Vw\r\n            GAUgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateFatigueCostRuleInfo), ConfigDataTearlessGateFatigueCostRuleInfo.Parser, new string[4] { "ID", "CompleteTurn", "FatigueCost", "Group" }, null, null, null)
		}));
	}
}
