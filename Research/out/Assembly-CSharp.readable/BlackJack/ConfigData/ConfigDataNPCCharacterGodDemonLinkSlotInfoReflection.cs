using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataNPCCharacterGodDemonLinkSlotInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataNPCCharacterGodDemonLinkSlotInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjBDb25maWdEYXRhTlBDQ2hhcmFjdGVyR29kRGVtb25MaW5rU2xvdEluZm8u\r\n            cHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5l\r\n            LnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvItQBCipDb25maWdEYXRhTlBD\r\n            Q2hhcmFjdGVyR29kRGVtb25MaW5rU2xvdEluZm8SCgoCSUQYAiABKAUSMwoK\r\n            QXR0YWNrU2lnbhgDIAEoDjIfLkJsYWNrSmFjay5Db25maWdEYXRhLkFjdG9y\r\n            U2lnbhIXCg9BdHRhY2tMaW5rQ291bnQYBCABKAUSMwoKRGVmZW5kU2lnbhgF\r\n            IAEoDjIfLkJsYWNrSmFjay5Db25maWdEYXRhLkFjdG9yU2lnbhIXCg9EZWZl\r\n            bmRMaW5rQ291bnQYBiABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataNPCCharacterGodDemonLinkSlotInfo), ConfigDataNPCCharacterGodDemonLinkSlotInfo.Parser, new string[5] { "ID", "AttackSign", "AttackLinkCount", "DefendSign", "DefendLinkCount" }, null, null, null)
		}));
	}
}
