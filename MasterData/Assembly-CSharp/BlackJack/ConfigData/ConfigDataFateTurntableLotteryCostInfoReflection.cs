using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFateTurntableLotteryCostInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFateTurntableLotteryCostInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CixDb25maWdEYXRhRmF0ZVR1cm50YWJsZUxvdHRlcnlDb3N0SW5mby5wcm90\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8ijQEKJkNvbmZpZ0RhdGFGYXRlVHVy\n            bnRhYmxlTG90dGVyeUNvc3RJbmZvEgoKAklEGAIgASgFEg8KB0xvdHRlcnkY\n            AyABKAkSOAoMQ3VycmVuY3lUeXBlGAQgASgOMiIuQmxhY2tKYWNrLkNvbmZp\n            Z0RhdGEuQ3VycmVuY3lUeXBlEgwKBENvc3QYBSABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFateTurntableLotteryCostInfo), ConfigDataFateTurntableLotteryCostInfo.Parser, new string[4] { "ID", "Lottery", "CurrencyType", "Cost" }, null, null, null)
		}));
	}
}
