using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFixedStoreItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFixedStoreItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiJDb25maWdEYXRhRml4ZWRTdG9yZUl0ZW1JbmZvLnByb3RvEhRCbGFja0ph\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\n            YURlZmluZS5wcm90byLHCQocQ29uZmlnRGF0YUZpeGVkU3RvcmVJdGVtSW5m\n            bxIKCgJJRBgCIAEoBRIuCgdTdG9yZUlEGAMgASgOMh0uQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEuU3RvcmVJZBIwCghJdGVtVHlwZRgEIAEoDjIeLkJsYWNrSmFj\n            ay5Db25maWdEYXRhLkl0ZW1UeXBlEg4KBkl0ZW1JZBgFIAEoBRINCgVDb3Vu\n            dBgGIAEoBRIYChBTaG93U3RhcnRUaW1lU3RyGAcgASgJEhYKDlNob3dFbmRU\n            aW1lU3RyGAggASgJEhoKEk5ld1N0YXRlRW5kVGltZVN0chgJIAEoCRJIChRT\n            dG9yZUl0ZW1SZWZyZXNoVHlwZRgKIAEoDjIqLkJsYWNrSmFjay5Db25maWdE\n            YXRhLlN0b3JlSXRlbVJlZnJlc2hUeXBlEhsKE1N0b3JlSXRlbVJlc2V0UGFy\n            YW0YCyABKAUSEgoKU2VsbE51bU1heBgMIAEoBRIUCgxCYXRjaFNlbGxNYXgY\n            DSABKAUSMwoLRmlyc3RSZXdhcmQYDiADKAsyHi5CbGFja0phY2suQ29uZmln\n            RGF0YS5JdGVtSW5mbxI4CgxDdXJyZW5jeVR5cGUYDyABKA4yIi5CbGFja0ph\n            Y2suQ29uZmlnRGF0YS5DdXJyZW5jeVR5cGUSEgoKRmlyc3RQcmljZRgQIAEo\n            BRIVCg1EaXNjb3VudFByaWNlGBEgASgFEhMKC05vcm1hbFByaWNlGBIgASgF\n            EhkKEUluY3JlbWVudGFsUHJpY2VzGBMgAygFEhwKFERpc2NvdW50U3RhcnRU\n            aW1lU3RyGBQgASgJEhoKEkRpc2NvdW50RW5kVGltZVN0chgVIAEoCRIxCglO\n            ZWVkSXRlbXMYFiADKAsyHi5CbGFja0phY2suQ29uZmlnRGF0YS5JdGVtSW5m\n            bxJEChJTdG9yZUl0ZW1MYWJlbFR5cGUYFyABKA4yKC5CbGFja0phY2suQ29u\n            ZmlnRGF0YS5TdG9yZUl0ZW1MYWJlbFR5cGUSFQoNSXNGaXJzdE9uU2FsZRgY\n            IAEoCBIOCgZVSVNvcnQYGSABKAUSGQoRUGxheWVyQnV5TWluTGV2ZWwYGiAB\n            KAUSQgoRU3RvcmVJdGVtU2hvd1R5cGUYGyABKA4yJy5CbGFja0phY2suQ29u\n            ZmlnRGF0YS5TdG9yZUl0ZW1TaG93VHlwZRIbChNTdG9yZUl0ZW1TaG93UGFy\n            YW0xGBwgASgFEhsKE1N0b3JlSXRlbVNob3dQYXJhbTIYHSABKAUSRgoTU3Rv\n            cmVJdGVtVW5sb2NrVHlwZRgeIAEoDjIpLkJsYWNrSmFjay5Db25maWdEYXRh\n            LlN0b3JlSXRlbVVubG9ja1R5cGUSHQoVU3RvcmVJdGVtVW5sb2NrUGFyYW0x\n            GB8gASgFEh0KFVN0b3JlSXRlbVVubG9ja1BhcmFtMhggIAEoBRITCgtTb2xk\n            T3V0U2hvdxghIAEoCBI3CgdSZWRNYXJrGCIgASgOMiYuQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEuU3RvcmVSZWRNYXJrVHlwZRIWCg5DYW5FeGNlZWRMaW1pdBgj\n            IAEoCBISCgpOYW1lU3RyS2V5GCQgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFixedStoreItemInfo), ConfigDataFixedStoreItemInfo.Parser, new string[35]
			{
				"ID", "StoreID", "ItemType", "ItemId", "Count", "ShowStartTimeStr", "ShowEndTimeStr", "NewStateEndTimeStr", "StoreItemRefreshType", "StoreItemResetParam",
				"SellNumMax", "BatchSellMax", "FirstReward", "CurrencyType", "FirstPrice", "DiscountPrice", "NormalPrice", "IncrementalPrices", "DiscountStartTimeStr", "DiscountEndTimeStr",
				"NeedItems", "StoreItemLabelType", "IsFirstOnSale", "UISort", "PlayerBuyMinLevel", "StoreItemShowType", "StoreItemShowParam1", "StoreItemShowParam2", "StoreItemUnlockType", "StoreItemUnlockParam1",
				"StoreItemUnlockParam2", "SoldOutShow", "RedMark", "CanExceedLimit", "NameStrKey"
			}, null, null, null)
		}));
	}
}
