using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterBaseGodDemonInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterBaseGodDemonInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CilDb25maWdEYXRhQ2hhcmFjdGVyQmFzZUdvZERlbW9uSW5mby5wcm90bxIU\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\n            E1N1YkRhdGFEZWZpbmUucHJvdG8iuwMKI0NvbmZpZ0RhdGFDaGFyYWN0ZXJC\n            YXNlR29kRGVtb25JbmZvEgoKAklEGAIgASgFEjMKCkF0dGFja1NpZ24YAyAD\n            KA4yHy5CbGFja0phY2suQ29uZmlnRGF0YS5BY3RvclNpZ24SMgoMQXR0YWNr\n            UmFyaXR5GAQgAygOMhwuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuUmFyaXR5EhkK\n            EUF0dGFja0xpbmtTbG90SWRzGAUgAygFEj8KFEF0dGFja0xpbmtFeHRSYXRp\n            b2VzGAYgAygLMiEuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuTGlua0V4dEluZm8S\n            MwoKRGVmZW5kU2lnbhgHIAMoDjIfLkJsYWNrSmFjay5Db25maWdEYXRhLkFj\n            dG9yU2lnbhIyCgxEZWZlbmRSYXJpdHkYCCADKA4yHC5CbGFja0phY2suQ29u\n            ZmlnRGF0YS5SYXJpdHkSGQoRRGVmZW5kTGlua1Nsb3RJZHMYCSADKAUSPwoU\n            RGVmZW5kTGlua0V4dFJhdGlvZXMYCiADKAsyIS5CbGFja0phY2suQ29uZmln\n            RGF0YS5MaW5rRXh0SW5mb2IGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterBaseGodDemonInfo), ConfigDataCharacterBaseGodDemonInfo.Parser, new string[9] { "ID", "AttackSign", "AttackRarity", "AttackLinkSlotIds", "AttackLinkExtRatioes", "DefendSign", "DefendRarity", "DefendLinkSlotIds", "DefendLinkExtRatioes" }, null, null, null)
		}));
	}
}
