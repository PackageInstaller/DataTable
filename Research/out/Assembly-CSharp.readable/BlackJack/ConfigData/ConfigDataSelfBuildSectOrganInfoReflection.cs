using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSelfBuildSectOrganInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSelfBuildSectOrganInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhU2VsZkJ1aWxkU2VjdE9yZ2FuSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8i6wIKIENvbmZpZ0RhdGFTZWxmQnVpbGRTZWN0\r\n            T3JnYW5JbmZvEgoKAklEGAIgASgFEjMKBFR5cGUYAyABKA4yJS5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5TQlNlY3RPcmdhblR5cGUSFQoNRGVmYXVsdFVubG9j\r\n            axgEIAEoCBI9ChBVbmxvY2tDb25kaXRpb25zGAUgAygLMiMuQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxIMCgRDb3N0GAYgASgFEhIKCklz\r\n            R2lhbnRpc20YByABKAgSFwoPRGVmYXVsdE1heExldmVsGAggASgFEhsKE0Rl\r\n            ZmF1bHREZWZlbmNlQ291bnQYCSABKAUSDQoFUmFuZ2UYCiABKAUSDAoESWNv\r\n            bhgLIAEoCRIcChRJc0R5bmFtaWNJbnZva2VSYW5nZRgMIAEoCBIdChVJbnZv\r\n            a2VSYW5nZVRleHRTdHJLZXkYDSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelfBuildSectOrganInfo), ConfigDataSelfBuildSectOrganInfo.Parser, new string[12]
			{
				"ID", "Type", "DefaultUnlock", "UnlockConditions", "Cost", "IsGiantism", "DefaultMaxLevel", "DefaultDefenceCount", "Range", "Icon",
				"IsDynamicInvokeRange", "InvokeRangeTextStrKey"
			}, null, null, null)
		}));
	}
}
