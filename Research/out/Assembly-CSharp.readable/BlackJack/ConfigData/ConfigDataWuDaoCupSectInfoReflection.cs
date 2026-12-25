using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWuDaoCupSectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWuDaoCupSectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhV3VEYW9DdXBTZWN0SW5mby5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8izwEKGkNvbmZpZ0RhdGFXdURhb0N1cFNlY3RJbmZvEgoK\r\n            AklEGAIgASgFEhUKDUJhbm5lZENhcmVlcnMYAyADKAUSFgoOQ2FyZWVyQWN0\r\n            b3JNYXgYBCABKAUSEwoLSXNDaGFsbGVuZ2UYBSABKAgSEgoKUHJlU2VjdElk\r\n            cxgGIAMoBRIXCg9DaGFtcGlvbkJ1ZmZJZHMYByADKAUSDAoESWNvbhgIIAEo\r\n            CRISCgpOYW1lU3RyS2V5GAkgASgJEhIKCkRlc2NTdHJLZXkYCiABKAliBnBy\r\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWuDaoCupSectInfo), ConfigDataWuDaoCupSectInfo.Parser, new string[9] { "ID", "BannedCareers", "CareerActorMax", "IsChallenge", "PreSectIds", "ChampionBuffIds", "Icon", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
