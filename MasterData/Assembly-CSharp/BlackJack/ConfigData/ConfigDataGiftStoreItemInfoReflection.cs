using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGiftStoreItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGiftStoreItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhR2lmdFN0b3JlSXRlbUluZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvIqUIChtDb25maWdEYXRhR2lmdFN0b3JlSXRlbUluZm8S\n            CgoCSUQYAiABKAUSEwoLQ29tbW9kaXR5SUQYAyABKAkSFwoPR29vZHNSZWdp\n            c3RlcklkGAQgASgJEi4KB1N0b3JlSWQYBSABKA4yHS5CbGFja0phY2suQ29u\n            ZmlnRGF0YS5TdG9yZUlkEg0KBVByaWNlGAYgASgBEhAKCERpc2NvdW50GAcg\n            ASgBEjAKCEdpZnRUeXBlGAggASgOMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\n            R2lmdFR5cGUSEwoLR2lmdFBhcmFtczEYCSABKAUSEwoLR2lmdFBhcmFtczIY\n            CiABKAUSDQoFQ291bnQYCyABKAUSEAoITWF4Q291bnQYDCABKAUSLgoGUmV3\n            YXJkGA0gAygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8SFwoP\n            Q29sbGVjdGlvblBhcmFtGA4gASgFEkgKFFN0b3JlSXRlbVJlZnJlc2hUeXBl\n            GA8gASgOMiouQmxhY2tKYWNrLkNvbmZpZ0RhdGEuU3RvcmVJdGVtUmVmcmVz\n            aFR5cGUSHQoVU3RvcmVJdGVtUmVmcmVzaFBhcmFtGBAgASgFEhkKEVBsYXll\n            ckJ1eU1pbkxldmVsGBEgASgFEkIKD1NwZWNpYWxSZWRQb2ludBgSIAEoDjIp\n            LkJsYWNrSmFjay5Db25maWdEYXRhLlNwZWNpYWxSZWRQb2ludFR5cGUSQgoR\n            U3RvcmVJdGVtU2hvd1R5cGUYEyABKA4yJy5CbGFja0phY2suQ29uZmlnRGF0\n            YS5TdG9yZUl0ZW1TaG93VHlwZRIbChNTdG9yZUl0ZW1TaG93UGFyYW0xGBQg\n            ASgFEhsKE1N0b3JlSXRlbVNob3dQYXJhbTIYFSABKAUSRgoTU3RvcmVJdGVt\n            VW5sb2NrVHlwZRgWIAEoDjIpLkJsYWNrSmFjay5Db25maWdEYXRhLlN0b3Jl\n            SXRlbVVubG9ja1R5cGUSHQoVU3RvcmVJdGVtVW5sb2NrUGFyYW0xGBcgASgF\n            Eh0KFVN0b3JlSXRlbVVubG9ja1BhcmFtMhgYIAEoBRINCgVHcm91cBgZIAEo\n            BRIMCgRTb3J0GBogASgFEi4KBUxhYmxlGBsgASgOMh8uQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEuTGFiZWxUeXBlEhUKDVNob3dTdGFydFRpbWUYHCABKAkSEwoL\n            U2hvd0VuZFRpbWUYHSABKAkSEwoLU2hvd1ByZXZpZXcYHiABKAUSGwoTQmln\n            QWR2ZXJ0aXNpbmdJbWFnZRgfIAEoCRISCgpOYW1lU3RyS2V5GCAgASgJEhIK\n            CkRlc2NTdHJLZXkYISABKAkSFgoOTmFtZURlc2NTdHJLZXkYIiABKAliBnBy\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGiftStoreItemInfo), ConfigDataGiftStoreItemInfo.Parser, new string[33]
			{
				"ID", "CommodityID", "GoodsRegisterId", "StoreId", "Price", "Discount", "GiftType", "GiftParams1", "GiftParams2", "Count",
				"MaxCount", "Reward", "CollectionParam", "StoreItemRefreshType", "StoreItemRefreshParam", "PlayerBuyMinLevel", "SpecialRedPoint", "StoreItemShowType", "StoreItemShowParam1", "StoreItemShowParam2",
				"StoreItemUnlockType", "StoreItemUnlockParam1", "StoreItemUnlockParam2", "Group", "Sort", "Lable", "ShowStartTime", "ShowEndTime", "ShowPreview", "BigAdvertisingImage",
				"NameStrKey", "DescStrKey", "NameDescStrKey"
			}, null, null, null)
		}));
	}
}
