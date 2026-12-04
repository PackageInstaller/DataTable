using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class ItemReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ItemReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChFvYmplY3QvaXRlbS5wcm90bxIMcHJvdG9fb2JqZWN0IjAKCFVzZXJJdGVt" + "EiQKBGl0ZW0YASADKAsyFi5wcm90b19vYmplY3QuSXRlbURhdGEirAEKCEl0" + "ZW1EYXRhEhAKCGl0ZW1HdWlkGAEgASgEEg0KBWNmZ0lkGAIgASgNEg0KBWNv" + "dW50GAMgASgDEg0KBWlzTmV3GAQgASgIEg8KB2lzX2xvY2sYBSABKAgSEgoK" + "ZXhwaXJlVGltZRgGIAEoAxI8ChRhdXRvSW5jcmVhc2VJdGVtSW5mbxgIIAEo" + "CzIeLnByb3RvX29iamVjdC5BdXRvZ3Jvd0l0ZW1EYXRhIkAKDkl0ZW1TaW1w" + "bGVEYXRhEg4KBkl0ZW1JZBgBIAEoDRINCgVDb3VudBgCIAEoBBIPCgdRdWFs" + "aXR5GAQgASgFIj4KD0l0ZW1TaW1wbGVEYXRhcxIrCgVpdGVtcxgBIAMoCzIc" + "LnByb3RvX29iamVjdC5JdGVtU2ltcGxlRGF0YSKuAQoQQXV0b2dyb3dJdGVt" + "RGF0YRIYChBsYXN0SW5jcmVhc2VUaW1lGAEgASgDEhsKE0xhc3RJbmNyZWFz" + "ZU1vZFRpbWUYAiABKAMSEAoIbWF4Q291bnQYAyABKAMSFQoNdG90YWxJbnRl" + "cnZhbBgEIAEoBRIeChZ0b3RhbEludGVydmFsR3Jvd0NvdW50GAUgASgFEhoK" + "EmludGVydmFsTWluR3Jvd051bRgGIAEoBSK1AQoORXhwaXJlSXRlbURhdGES" + "DgoGaXRlbUlkGAEgASgFEg0KBWNvdW50GAIgASgDEj4KCXRyYW5zZm9ybRgD" + "IAMoCzIrLnByb3RvX29iamVjdC5FeHBpcmVJdGVtRGF0YS5UcmFuc2Zvcm1F" + "bnRyeRISCgpleHBpcmVUeXBlGAQgASgFGjAKDlRyYW5zZm9ybUVudHJ5EgsK" + "A2tleRgBIAEoBRINCgV2YWx1ZRgCIAEoAzoCOAEqnAUKCUlURU1fVFlQRRIM" + "CghJX1RfTm9uZRAAEgwKCElfVF9HT0xEEAESDwoLSV9UX0RJQU1PTkQQAhIL" + "CgdJX1RfRXhwEAMSEwoPSV9UX0V4cG9ydF9Db2luEAUSFwoTSV9UX1JFU1VS" + "R0VOQ0VfQ09JThBjEgwKCElfVF9Sb2xlEGQSFQoRSV9UX1JvbGVfZnJhZ21l" + "bnQQZRIXChNJX1RfRGVjb3JhdGlvbl9IZWFkEGYSGAoUSV9UX0RlY29yYXRp" + "b25fRnJhbWUQZxIbChdJX1RfVGltZV9UcmVhc3VyZV9DaGVzdBBoEhEKDUlf" + "VF9Sb2xlX1NraW4QaRITCg9JX1RfV2VhcG9uX1NraW4QahIVChFJX1RfUGFz" + "c3dvcmRfQm9vaxBrEg4KCklfVF9EU19Cb3gQbBISCg5JX1RfRFNfQm94X0tl" + "eRBtEhsKF0lfVF9XZWFwb25fU2tpbl9WYXJpYW50EG4SDwoLSV9UX1JvbGVf" + "QmQQbxISCg5JX1RfU2tpbl9QaWVjZRBwEhAKDElfVF9BbW1vX0JveBBxEhYK" + "EklfVF9BY3Rpdml0eV9TY29yZRByEhwKGElfVF9Mb3R0ZXJ5X1RhYmxlX1Rp" + "Y2tldBBzEg4KCklfVF9CUF9FeHAQdBIeChpJX1RfVHJlYXN1cmVfQ2hlc3Rf" + "UXVpY2tlbhB1EhEKDUlfVF9Ta2luX0NhcmQQdhIZChVJX1RfQXZhdGFyX0Rl" + "Y29yYXRpb24QdxIVChBJX1RfUmVzb3VyY2VQYWNrEIkHEhIKDUlfVF9DaG9v" + "c2VCb3gQigcSDwoKSV9UX05vcm1hbBCLBxIYChNJX1RfQXV0b2dyb3dfTm9y" + "bWFsEIwHEhEKDElfVF9SZXNvdXJjZRCNB0IXWhVweC9wcm90by9wcm90b19v" + "YmplY3RiBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(new Type[1] { typeof(ITEM_TYPE) }, new GeneratedClrTypeInfo[6]
		{
			new GeneratedClrTypeInfo(typeof(UserItem), UserItem.Parser, new string[1] { "Item" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ItemData), ItemData.Parser, new string[7] { "ItemGuid", "CfgId", "Count", "IsNew", "IsLock", "ExpireTime", "AutoIncreaseItemInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ItemSimpleData), ItemSimpleData.Parser, new string[3] { "ItemId", "Count", "Quality" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ItemSimpleDatas), ItemSimpleDatas.Parser, new string[1] { "Items" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(AutogrowItemData), AutogrowItemData.Parser, new string[6] { "LastIncreaseTime", "LastIncreaseModTime", "MaxCount", "TotalInterval", "TotalIntervalGrowCount", "IntervalMinGrowNum" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ExpireItemData), ExpireItemData.Parser, new string[4] { "ItemId", "Count", "Transform", "ExpireType" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
