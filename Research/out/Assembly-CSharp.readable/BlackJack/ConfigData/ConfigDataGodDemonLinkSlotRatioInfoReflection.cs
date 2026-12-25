using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGodDemonLinkSlotRatioInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGodDemonLinkSlotRatioInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhR29kRGVtb25MaW5rU2xvdFJhdGlvSW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8ifAojQ29uZmlnRGF0YUdvZERlbW9uTGlu\r\n            a1Nsb3RSYXRpb0luZm8SCgoCSUQYAiABKAUSLAoGUmFyaXR5GAMgASgOMhwu\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuUmFyaXR5EgwKBFN0YXIYBCABKAUSDQoF\r\n            UmF0aW8YBSABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGodDemonLinkSlotRatioInfo), ConfigDataGodDemonLinkSlotRatioInfo.Parser, new string[4] { "ID", "Rarity", "Star", "Ratio" }, null, null, null)
		}));
	}
}
