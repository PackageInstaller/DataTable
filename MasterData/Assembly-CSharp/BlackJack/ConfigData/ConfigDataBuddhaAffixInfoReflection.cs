using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBuddhaAffixInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBuddhaAffixInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch9Db25maWdEYXRhQnVkZGhhQWZmaXhJbmZvLnByb3RvEhRCbGFja0phY2su\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\n            ZmluZS5wcm90byKtAgoZQ29uZmlnRGF0YUJ1ZGRoYUFmZml4SW5mbxIKCgJJ\n            RBgCIAEoBRJDCgxFZmZlY3RUYXJnZXQYAyABKA4yLS5CbGFja0phY2suQ29u\n            ZmlnRGF0YS5CdWRkaGFBZmZpeEVmZmVjdFRhcmdldBIXCg9EaWZmaWN1bHR5\n            U2NvcmUYBCABKAUSMwoEVHlwZRgFIAEoDjIlLkJsYWNrSmFjay5Db25maWdE\n            YXRhLkJ1ZGRoYUFmZml4VHlwZRIRCglQYXJhbUxpc3QYBiADKAUSDQoFUHJp\n            Y2UYByABKAUSEwoLVW5sb2NrU2NvcmUYCCABKAUSDAoESWNvbhgJIAEoCRIN\n            CgVPcmRlchgKIAEoBRIdChVCdWRkaGFBZmZpeEluZm9TdHJLZXkYCyABKAli\n            BnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBuddhaAffixInfo), ConfigDataBuddhaAffixInfo.Parser, new string[10] { "ID", "EffectTarget", "DifficultyScore", "Type", "ParamList", "Price", "UnlockScore", "Icon", "Order", "BuddhaAffixInfoStrKey" }, null, null, null)
		}));
	}
}
