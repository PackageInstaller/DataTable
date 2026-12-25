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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhR2lmdFN0b3JlSXRlbUluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIrsIChtDb25maWdEYXRhR2lmdFN0b3JlSXRlbUluZm8S\r\n            CgoCSUQYAiABKAUSEwoLQ29tbW9kaXR5SUQYAyABKAkSFwoPR29vZHNSZWdp\r\n            c3RlcklkGAQgASgJEi4KB1N0b3JlSWQYBSABKA4yHS5CbGFja0phY2suQ29u\r\n            ZmlnRGF0YS5TdG9yZUlkEg0KBVByaWNlGAYgASgBEhAKCERpc2NvdW50GAcg\r\n            ASgBEjAKCEdpZnRUeXBlGAggASgOMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\r\n            R2lmdFR5cGUSEwoLR2lmdFBhcmFtczEYCSABKAUSEwoLR2lmdFBhcmFtczIY\r\n            CiABKAUSDQoFQ291bnQYCyABKAUSEAoITWF4Q291bnQYDCABKAUSLgoGUmV3\r\n            YXJkGA0gAygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8SFwoP\r\n            Q29sbGVjdGlvblBhcmFtGA4gASgFEkgKFFN0b3JlSXRlbVJlZnJlc2hUeXBl\r\n            GA8gASgOMiouQmxhY2tKYWNrLkNvbmZpZ0RhdGEuU3RvcmVJdGVtUmVmcmVz\r\n            aFR5cGUSHQoVU3RvcmVJdGVtUmVmcmVzaFBhcmFtGBAgASgFEhkKEVBsYXll\r\n            ckJ1eU1pbkxldmVsGBEgASgFEkIKD1NwZWNpYWxSZWRQb2ludBgSIAEoDjIp\r\n            LkJsYWNrSmFjay5Db25maWdEYXRhLlNwZWNpYWxSZWRQb2ludFR5cGUSQgoR\r\n            U3RvcmVJdGVtU2hvd1R5cGUYEyABKA4yJy5CbGFja0phY2suQ29uZmlnRGF0\r\n            YS5TdG9yZUl0ZW1TaG93VHlwZRIbChNTdG9yZUl0ZW1TaG93UGFyYW0xGBQg\r\n            ASgFEhsKE1N0b3JlSXRlbVNob3dQYXJhbTIYFSABKAUSRgoTU3RvcmVJdGVt\r\n            VW5sb2NrVHlwZRgWIAEoDjIpLkJsYWNrSmFjay5Db25maWdEYXRhLlN0b3Jl\r\n            SXRlbVVubG9ja1R5cGUSHQoVU3RvcmVJdGVtVW5sb2NrUGFyYW0xGBcgASgF\r\n            Eh0KFVN0b3JlSXRlbVVubG9ja1BhcmFtMhgYIAEoBRINCgVHcm91cBgZIAEo\r\n            BRIMCgRTb3J0GBogASgFEi4KBUxhYmxlGBsgASgOMh8uQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEuTGFiZWxUeXBlEhUKDVNob3dTdGFydFRpbWUYHCABKAkSEwoL\r\n            U2hvd0VuZFRpbWUYHSABKAkSEwoLU2hvd1ByZXZpZXcYHiABKAUSGwoTQmln\r\n            QWR2ZXJ0aXNpbmdJbWFnZRgfIAEoCRIUCgxEaXNwbGF5R3JhZGUYICABKAUS\r\n            EgoKTmFtZVN0cktleRghIAEoCRISCgpEZXNjU3RyS2V5GCIgASgJEhYKDk5h\r\n            bWVEZXNjU3RyS2V5GCMgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGiftStoreItemInfo), ConfigDataGiftStoreItemInfo.Parser, new string[34]
			{
				"ID", "CommodityID", "GoodsRegisterId", "StoreId", "Price", "Discount", "GiftType", "GiftParams1", "GiftParams2", "Count",
				"MaxCount", "Reward", "CollectionParam", "StoreItemRefreshType", "StoreItemRefreshParam", "PlayerBuyMinLevel", "SpecialRedPoint", "StoreItemShowType", "StoreItemShowParam1", "StoreItemShowParam2",
				"StoreItemUnlockType", "StoreItemUnlockParam1", "StoreItemUnlockParam2", "Group", "Sort", "Lable", "ShowStartTime", "ShowEndTime", "ShowPreview", "BigAdvertisingImage",
				"DisplayGrade", "NameStrKey", "DescStrKey", "NameDescStrKey"
			}, null, null, null)
		}));
	}
}
