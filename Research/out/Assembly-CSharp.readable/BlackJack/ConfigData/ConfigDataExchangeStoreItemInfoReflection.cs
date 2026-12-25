using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataExchangeStoreItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataExchangeStoreItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhRXhjaGFuZ2VTdG9yZUl0ZW1JbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byL0BAofQ29uZmlnRGF0YUV4Y2hhbmdlU3RvcmVJ\r\n            dGVtSW5mbxIKCgJJRBgCIAEoBRIXCg9TdG9yZUluc3RhbmNlSUQYAyABKAUS\r\n            MAoISXRlbVR5cGUYBCABKA4yHi5CbGFja0phY2suQ29uZmlnRGF0YS5JdGVt\r\n            VHlwZRIOCgZJdGVtSWQYBSABKAUSDQoFQ291bnQYBiABKAUSEgoKU2VsbE51\r\n            bU1heBgHIAEoBRIUCgxCYXRjaFNlbGxNYXgYCCABKAUSMQoJTmVlZEl0ZW1z\r\n            GAkgAygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8SRgoTU3Rv\r\n            cmVJdGVtVW5sb2NrVHlwZRgKIAEoDjIpLkJsYWNrSmFjay5Db25maWdEYXRh\r\n            LlN0b3JlSXRlbVVubG9ja1R5cGUSHQoVU3RvcmVJdGVtVW5sb2NrUGFyYW0x\r\n            GAsgASgFEh0KFVN0b3JlSXRlbVVubG9ja1BhcmFtMhgMIAEoBRIaChJTdG9y\r\n            ZUl0ZW1VbmxvY2tUaXAYDSABKAkSEwoLU29sZE91dFNob3cYDiABKAgSGQoR\r\n            UGxheWVyQnV5TWluTGV2ZWwYDyABKAUSQgoRU3RvcmVJdGVtU2hvd1R5cGUY\r\n            ECABKA4yJy5CbGFja0phY2suQ29uZmlnRGF0YS5TdG9yZUl0ZW1TaG93VHlw\r\n            ZRIbChNTdG9yZUl0ZW1TaG93UGFyYW0xGBEgASgFEhsKE1N0b3JlSXRlbVNo\r\n            b3dQYXJhbTIYEiABKAUSEgoKTmFtZVN0cktleRgTIAEoCRIaChJTdG9yZUl0\r\n            ZW1UaXBTdHJLZXkYFCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataExchangeStoreItemInfo), ConfigDataExchangeStoreItemInfo.Parser, new string[19]
			{
				"ID", "StoreInstanceID", "ItemType", "ItemId", "Count", "SellNumMax", "BatchSellMax", "NeedItems", "StoreItemUnlockType", "StoreItemUnlockParam1",
				"StoreItemUnlockParam2", "StoreItemUnlockTip", "SoldOutShow", "PlayerBuyMinLevel", "StoreItemShowType", "StoreItemShowParam1", "StoreItemShowParam2", "NameStrKey", "StoreItemTipStrKey"
			}, null, null, null)
		}));
	}
}
