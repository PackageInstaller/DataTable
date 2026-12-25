using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataActorSignStormMultInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataActorSignStormMultInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhQWN0b3JTaWduU3Rvcm1NdWx0SW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8iiwIKIENvbmZpZ0RhdGFBY3RvclNpZ25TdG9y\r\n            bU11bHRJbmZvEgoKAklEGAIgASgFEjAKB1NyY1NpZ24YAyABKA4yHy5CbGFj\r\n            a0phY2suQ29uZmlnRGF0YS5BY3RvclNpZ24SEAoITm9uZU11bHQYBCABKAUS\r\n            EAoIRmlyZU11bHQYBSABKAUSDwoHSWNlTXVsdBgGIAEoBRIXCg9FbGVjdHJp\r\n            Y2l0eU11bHQYByABKAUSEQoJTGlnaHRNdWx0GAggASgFEhIKClNoYWRvd011\r\n            bHQYCSABKAUSEAoIRHVza011bHQYCiABKAUSDwoHR29kTXVsdBgLIAEoBRIR\r\n            CglEZW1vbk11bHQYDCABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActorSignStormMultInfo), ConfigDataActorSignStormMultInfo.Parser, new string[11]
			{
				"ID", "SrcSign", "NoneMult", "FireMult", "IceMult", "ElectricityMult", "LightMult", "ShadowMult", "DuskMult", "GodMult",
				"DemonMult"
			}, null, null, null)
		}));
	}
}
