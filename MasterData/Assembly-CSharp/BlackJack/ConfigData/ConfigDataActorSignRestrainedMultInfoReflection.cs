using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataActorSignRestrainedMultInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataActorSignRestrainedMultInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CitDb25maWdEYXRhQWN0b3JTaWduUmVzdHJhaW5lZE11bHRJbmZvLnByb3Rv\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\n            bxoTU3ViRGF0YURlZmluZS5wcm90byKQAgolQ29uZmlnRGF0YUFjdG9yU2ln\n            blJlc3RyYWluZWRNdWx0SW5mbxIKCgJJRBgCIAEoBRIwCgdTcmNTaWduGAMg\n            ASgOMh8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQWN0b3JTaWduEhAKCE5vbmVN\n            dWx0GAQgASgFEhAKCEZpcmVNdWx0GAUgASgFEg8KB0ljZU11bHQYBiABKAUS\n            FwoPRWxlY3RyaWNpdHlNdWx0GAcgASgFEhEKCUxpZ2h0TXVsdBgIIAEoBRIS\n            CgpTaGFkb3dNdWx0GAkgASgFEhAKCER1c2tNdWx0GAogASgFEg8KB0dvZE11\n            bHQYCyABKAUSEQoJRGVtb25NdWx0GAwgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActorSignRestrainedMultInfo), ConfigDataActorSignRestrainedMultInfo.Parser, new string[11]
			{
				"ID", "SrcSign", "NoneMult", "FireMult", "IceMult", "ElectricityMult", "LightMult", "ShadowMult", "DuskMult", "GodMult",
				"DemonMult"
			}, null, null, null)
		}));
	}
}
