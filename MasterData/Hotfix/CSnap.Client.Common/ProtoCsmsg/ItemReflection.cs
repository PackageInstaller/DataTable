using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class ItemReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ItemReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChJtZXNzYWdlL2l0ZW0ucHJvdG8SC3Byb3RvX2NzbXNnGhFvYmplY3QvaXRl" + "bS5wcm90byI8CgpDU19JdGVtVXNlEhAKCGl0ZW1HdWlkGAEgASgEEg0KBWNv" + "dW50GAIgASgEEg0KBWluZGV4GAMgASgNIp8BCgpTQ19JdGVtVXNlEhEKCWVy" + "cm9yQ29kZRgBIAEoBRIRCgl1c2VJdGVtSWQYAiABKAUSOQoJZ2Fpbkl0ZW1z" + "GAMgAygLMiYucHJvdG9fY3Ntc2cuU0NfSXRlbVVzZS5HYWluSXRlbXNFbnRy" + "eRowCg5HYWluSXRlbXNFbnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiAB" + "KAM6AjgBIlEKE1NDX0l0ZW1VcGRhdGVOb3RpZnkSJAoEaXRlbRgBIAMoCzIW" + "LnByb3RvX29iamVjdC5JdGVtRGF0YRIUCgxyZXdhcmRTb3VyY2UYAiABKAUi" + "MgoMQ1NfUmVhZEl0ZW1zEhAKCGl0ZW1UeXBlGAEgAygFEhAKCGl0ZW1HdWlk" + "GAIgAygEIjQKDFNDX1JlYWRJdGVtcxIkCgRpdGVtGAEgAygLMhYucHJvdG9f" + "b2JqZWN0Lkl0ZW1EYXRhIj4KFlNDX0l0ZW1Mb2dpbkRhdGFOb3RpZnkSJAoE" + "aXRlbRgBIAEoCzIWLnByb3RvX29iamVjdC5Vc2VySXRlbSI2ChNDU19Mb2Nr" + "T3JVbmxvY2tJdGVtEg4KBml0ZW1JZBgBIAEoBBIPCgdpc19sb2NrGAIgASgI" + "IkkKE1NDX0xvY2tPclVubG9ja0l0ZW0SEQoJZXJyb3JDb2RlGAEgASgFEg4K" + "Bml0ZW1JZBgCIAEoBBIPCgdpc19sb2NrGAMgASgIIk0KE1NDX05vdGlmeUV4" + "cGlyZUl0ZW0SNgoQZXhwaXJlX2l0ZW1fZGF0YRgBIAMoCzIcLnByb3RvX29i" + "amVjdC5FeHBpcmVJdGVtRGF0YSJkChZTQ19Ob3RpZnlSZXdhcmRDYnNJdGVt" + "Eg4KBml0ZW1JZBgBIAEoBRIPCgdpdGVtTnVtGAIgASgDEhMKC3RyYW5zSXRl" + "bUlkGAMgASgFEhQKDHRyYW5zSXRlbU51bRgEIAEoAyI/Cg9DU19FeGNoYW5n" + "ZUl0ZW0SDgoGaXRlbUlkGAEgASgFEg0KBWluZGV4GAIgASgFEg0KBWNvdW50" + "GAMgASgFIr4BCg9TQ19FeGNoYW5nZUl0ZW0SEQoJZXJyb3JDb2RlGAEgASgF" + "Eg4KBml0ZW1JZBgCIAEoBRINCgVpbmRleBgDIAEoBRINCgVjb3VudBgEIAEo" + "BRI6CgdpdGVtTWFwGAUgAygLMikucHJvdG9fY3Ntc2cuU0NfRXhjaGFuZ2VJ" + "dGVtLkl0ZW1NYXBFbnRyeRouCgxJdGVtTWFwRW50cnkSCwoDa2V5GAEgASgF" + "Eg0KBXZhbHVlGAIgASgDOgI4AUIWWhRweC9wcm90by9wcm90b19jc21zZ2IG" + "cHJvdG8z"), new FileDescriptor[1] { ProtoObject.ItemReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[12]
		{
			new GeneratedClrTypeInfo(typeof(CS_ItemUse), CS_ItemUse.Parser, new string[3] { "ItemGuid", "Count", "Index" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ItemUse), SC_ItemUse.Parser, new string[3] { "ErrorCode", "UseItemId", "GainItems" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SC_ItemUpdateNotify), SC_ItemUpdateNotify.Parser, new string[2] { "Item", "RewardSource" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_ReadItems), CS_ReadItems.Parser, new string[2] { "ItemType", "ItemGuid" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ReadItems), SC_ReadItems.Parser, new string[1] { "Item" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ItemLoginDataNotify), SC_ItemLoginDataNotify.Parser, new string[1] { "Item" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_LockOrUnlockItem), CS_LockOrUnlockItem.Parser, new string[2] { "ItemId", "IsLock" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_LockOrUnlockItem), SC_LockOrUnlockItem.Parser, new string[3] { "ErrorCode", "ItemId", "IsLock" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NotifyExpireItem), SC_NotifyExpireItem.Parser, new string[1] { "ExpireItemData" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NotifyRewardCbsItem), SC_NotifyRewardCbsItem.Parser, new string[4] { "ItemId", "ItemNum", "TransItemId", "TransItemNum" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_ExchangeItem), CS_ExchangeItem.Parser, new string[3] { "ItemId", "Index", "Count" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ExchangeItem), SC_ExchangeItem.Parser, new string[5] { "ErrorCode", "ItemId", "Index", "Count", "ItemMap" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
