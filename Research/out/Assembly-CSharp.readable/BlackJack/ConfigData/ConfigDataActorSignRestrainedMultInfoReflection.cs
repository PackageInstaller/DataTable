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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhQWN0b3JTaWduUmVzdHJhaW5lZE11bHRJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byKQAgolQ29uZmlnRGF0YUFjdG9yU2ln\r\n            blJlc3RyYWluZWRNdWx0SW5mbxIKCgJJRBgCIAEoBRIwCgdTcmNTaWduGAMg\r\n            ASgOMh8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQWN0b3JTaWduEhAKCE5vbmVN\r\n            dWx0GAQgASgFEhAKCEZpcmVNdWx0GAUgASgFEg8KB0ljZU11bHQYBiABKAUS\r\n            FwoPRWxlY3RyaWNpdHlNdWx0GAcgASgFEhEKCUxpZ2h0TXVsdBgIIAEoBRIS\r\n            CgpTaGFkb3dNdWx0GAkgASgFEhAKCER1c2tNdWx0GAogASgFEg8KB0dvZE11\r\n            bHQYCyABKAUSEQoJRGVtb25NdWx0GAwgASgFYgZwcm90bzM="), new FileDescriptor[2]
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
