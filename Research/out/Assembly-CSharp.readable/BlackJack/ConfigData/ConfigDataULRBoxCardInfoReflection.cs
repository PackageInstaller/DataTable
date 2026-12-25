using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataULRBoxCardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataULRBoxCardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhVUxSQm94Q2FyZEluZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIpYCChhDb25maWdEYXRhVUxSQm94Q2FyZEluZm8SCgoCSUQY\r\n            AiABKAUSOAoLVW5sb2NrQ29uZHMYAyADKAsyIy5CbGFja0phY2suQ29uZmln\r\n            RGF0YS5Db25kaXRpb25JbmZvEhEKCUNhcmRBc3NldBgEIAEoCRIOCgZDaGFy\r\n            SWQYBSABKAUSFQoNU2xvdER1bW15TmFtZRgGIAEoCRISCgpNaW5SYW90YXRl\r\n            GAcgASgFEhAKCE1heFNjYWxlGAggASgFEhAKCE1JblNjYWxlGAkgASgFEhoK\r\n            Ek5vcm1hbFVubG9ja1N0cktleRgKIAEoCRISCgpOYW1lU3RyS2V5GAsgASgJ\r\n            EhIKCkRlc2NTdHJLZXkYDCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataULRBoxCardInfo), ConfigDataULRBoxCardInfo.Parser, new string[11]
			{
				"ID", "UnlockConds", "CardAsset", "CharId", "SlotDummyName", "MinRaotate", "MaxScale", "MInScale", "NormalUnlockStrKey", "NameStrKey",
				"DescStrKey"
			}, null, null, null)
		}));
	}
}
