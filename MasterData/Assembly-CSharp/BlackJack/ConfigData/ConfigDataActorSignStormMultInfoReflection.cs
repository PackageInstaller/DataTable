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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhQWN0b3JTaWduU3Rvcm1NdWx0SW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8iiwIKIENvbmZpZ0RhdGFBY3RvclNpZ25TdG9y\n            bU11bHRJbmZvEgoKAklEGAIgASgFEjAKB1NyY1NpZ24YAyABKA4yHy5CbGFj\n            a0phY2suQ29uZmlnRGF0YS5BY3RvclNpZ24SEAoITm9uZU11bHQYBCABKAUS\n            EAoIRmlyZU11bHQYBSABKAUSDwoHSWNlTXVsdBgGIAEoBRIXCg9FbGVjdHJp\n            Y2l0eU11bHQYByABKAUSEQoJTGlnaHRNdWx0GAggASgFEhIKClNoYWRvd011\n            bHQYCSABKAUSEAoIRHVza011bHQYCiABKAUSDwoHR29kTXVsdBgLIAEoBRIR\n            CglEZW1vbk11bHQYDCABKAViBnByb3RvMw=="), new FileDescriptor[2]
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
