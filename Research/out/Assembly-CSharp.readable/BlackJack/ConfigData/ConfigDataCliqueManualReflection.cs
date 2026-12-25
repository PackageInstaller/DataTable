using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCliqueManualReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCliqueManualReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxDb25maWdEYXRhQ2xpcXVlTWFudWFsLnByb3RvEhRCbGFja0phY2suQ29u\r\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\r\n            ZS5wcm90byLVAQoWQ29uZmlnRGF0YUNsaXF1ZU1hbnVhbBIKCgJJRBgCIAEo\r\n            BRIMCgRJY29uGAMgASgJEhUKDUJhY2tHcm91bmRJbWcYBCABKAkSEAoIUG9y\r\n            dHJhaXQYBSABKAkSEQoJTWVtYmVySURzGAYgAygFEhAKCEV2ZW50SURzGAcg\r\n            AygFEhEKCVNlY3JldElEcxgIIAMoBRISCgpOYW1lU3RyS2V5GAkgASgJEhUK\r\n            DVBvZXRyeTFTdHJLZXkYCiABKAkSFQoNUG9ldHJ5MlN0cktleRgLIAEoCWIG\r\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCliqueManual), ConfigDataCliqueManual.Parser, new string[10] { "ID", "Icon", "BackGroundImg", "Portrait", "MemberIDs", "EventIDs", "SecretIDs", "NameStrKey", "Poetry1StrKey", "Poetry2StrKey" }, null, null, null)
		}));
	}
}
