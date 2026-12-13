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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhQ2hhcmFjdGVyQmFzZUdvZERlbW9uSW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8iuwMKI0NvbmZpZ0RhdGFDaGFyYWN0ZXJC\r\n            YXNlR29kRGVtb25JbmZvEgoKAklEGAIgASgFEjMKCkF0dGFja1NpZ24YAyAD\r\n            KA4yHy5CbGFja0phY2suQ29uZmlnRGF0YS5BY3RvclNpZ24SMgoMQXR0YWNr\r\n            UmFyaXR5GAQgAygOMhwuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuUmFyaXR5EhkK\r\n            EUF0dGFja0xpbmtTbG90SWRzGAUgAygFEj8KFEF0dGFja0xpbmtFeHRSYXRp\r\n            b2VzGAYgAygLMiEuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuTGlua0V4dEluZm8S\r\n            MwoKRGVmZW5kU2lnbhgHIAMoDjIfLkJsYWNrSmFjay5Db25maWdEYXRhLkFj\r\n            dG9yU2lnbhIyCgxEZWZlbmRSYXJpdHkYCCADKA4yHC5CbGFja0phY2suQ29u\r\n            ZmlnRGF0YS5SYXJpdHkSGQoRRGVmZW5kTGlua1Nsb3RJZHMYCSADKAUSPwoU\r\n            RGVmZW5kTGlua0V4dFJhdGlvZXMYCiADKAsyIS5CbGFja0phY2suQ29uZmln\r\n            RGF0YS5MaW5rRXh0SW5mb2IGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterBaseGodDemonInfo), ConfigDataCharacterBaseGodDemonInfo.Parser, new string[9] { "ID", "AttackSign", "AttackRarity", "AttackLinkSlotIds", "AttackLinkExtRatioes", "DefendSign", "DefendRarity", "DefendLinkSlotIds", "DefendLinkExtRatioes" }, null, null, null)
		}));
	}
}
