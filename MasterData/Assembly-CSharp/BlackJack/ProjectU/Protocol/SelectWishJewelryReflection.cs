using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class SelectWishJewelryReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static SelectWishJewelryReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChdTZWxlY3RXaXNoSmV3ZWxyeS5wcm90bxIbQmxhY2tKYWNrLlByb2plY3RV\r\n            LlByb3RvY29sGhJDb21tb25EZWZpbmUucHJvdG8ihgMKFlByb1dpc2hKZXdl\r\n            bHJ5UG9vbEluZm8SCgoCSWQYASABKAUSGwoTU2luZ2xlU2VsZWN0ZWRUaW1l\r\n            cxgCIAEoBRIZChFGaXZlU2VsZWN0ZWRUaW1lcxgDIAEoBRIaChJDdXJHdWFy\r\n            YW50ZWVkVGltZXMYBCABKAUSGQoRRG9uZUdldFRyYWNrVGltZXMYBSABKAUS\r\n            FgoOQ3VyVHJhY2tJdGVtSWQYBiABKAUSGAoQQ3VyVHJhY2tTU1JUaW1lcxgH\r\n            IAEoBRIbChNTZWxlY3RlZENvcmVJdGVtSWRzGAggAygFEhwKFFNlbGVjdGVk\r\n            VHJhY2tJdGVtSWRzGAkgAygFElgKE1NlbGVjdGVkUmVjb3JkSW5mb3MYCiAD\r\n            KAsyOy5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvV2lzaEpld2Vs\r\n            cnlTZWxlY3RSZWNvcmRJbmZvEhgKEExhc3RTZWxlY3RlZFRpbWUYCyABKAMS\r\n            EAoISXNDbG9zZWQYDCABKAgiYgoeUHJvV2lzaEpld2VscnlTZWxlY3RSZWNv\r\n            cmRJbmZvEhkKEVdpc2hKZXdlbHJ5SXRlbUlkGAEgASgFEg8KB0dyb3VwSWQY\r\n            AiABKAUSFAoMU2VsZWN0ZWRUaW1lGAMgASgDIpoDCh5Qcm9XaXNoSmV3ZWxy\r\n            eVNlbGVjdFJlc3VsdEluZm8SGgoSQ3VyR3VhcmFudGVlZFRpbWVzGAEgASgF\r\n            EhkKEURvbmVHZXRUcmFja1RpbWVzGAIgASgFEhgKEEN1clRyYWNrU1NSVGlt\r\n            ZXMYAyABKAUSHgoWSW5jU2VsZWN0ZWRDb3JlSXRlbUlkcxgEIAMoBRIfChdJ\r\n            bmNTZWxlY3RlZFRyYWNrSXRlbUlkcxgFIAMoBRIeChZJbmNTZWxlY3RlZEZp\r\n            bGxJdGVtSWRzGAYgAygFElsKFkluY1NlbGVjdGVkUmVjb3JkSW5mb3MYByAD\r\n            KAsyOy5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvV2lzaEpld2Vs\r\n            cnlTZWxlY3RSZWNvcmRJbmZvEhAKCElzQ2xvc2VkGAggASgIEhgKEExhc3RT\r\n            ZWxlY3RlZFRpbWUYCSABKAMSPQoIR2V0SXRlbXMYCiADKAsyKy5CbGFja0ph\r\n            Y2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmFnSXRlbUluZm8iTAoUU2VsZWN0\r\n            V2lzaEpld2VscnlSZXESEgoKQWN0aXZpdHlJZBgCIAEoBRIOCgZQb29sSWQY\r\n            AyABKAUSEAoISXNTaW5nbGUYBCABKAgirQEKFFNlbGVjdFdpc2hKZXdlbHJ5\r\n            QWNrEg4KBlJlc3VsdBgBIAEoBRISCgpBY3Rpdml0eUlkGAIgASgFEg4KBlBv\r\n            b2xJZBgDIAEoBRIQCghJc1NpbmdsZRgEIAEoCBJPCgpSZXN1bHRJbmZvGAUg\r\n            ASgLMjsuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb1dpc2hKZXdl\r\n            bHJ5U2VsZWN0UmVzdWx0SW5mbyJbCiBTZWxlY3RXaXNoSmV3ZWxyeVNldFRy\r\n            YWNrSXRlbVJlcRISCgpBY3Rpdml0eUlkGAIgASgFEg4KBlBvb2xJZBgDIAEo\r\n            BRITCgtUcmFja0l0ZW1JZBgEIAEoBSJrCiBTZWxlY3RXaXNoSmV3ZWxyeVNl\r\n            dFRyYWNrSXRlbUFjaxIOCgZSZXN1bHQYASABKAUSEgoKQWN0aXZpdHlJZBgC\r\n            IAEoBRIOCgZQb29sSWQYAyABKAUSEwoLVHJhY2tJdGVtSWQYBCABKAUiOAoi\r\n            U2VsZWN0V2lzaEpld2VscnlDbGFpbUdpZnRJdGVtc1JlcRISCgpJbnN0YW5j\r\n            ZUlkGAIgASgEIoQBCiJTZWxlY3RXaXNoSmV3ZWxyeUNsYWltR2lmdEl0ZW1z\r\n            QWNrEg4KBlJlc3VsdBgBIAEoBRISCgpJbnN0YW5jZUlkGAIgASgEEjoKBUl0\r\n            ZW1zGAMgAygLMisuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0Jh\r\n            Z0l0ZW1JbmZvYgZwcm90bzM="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[9]
		{
			new GeneratedClrTypeInfo(typeof(ProWishJewelryPoolInfo), ProWishJewelryPoolInfo.Parser, new string[12]
			{
				"Id", "SingleSelectedTimes", "FiveSelectedTimes", "CurGuaranteedTimes", "DoneGetTrackTimes", "CurTrackItemId", "CurTrackSSRTimes", "SelectedCoreItemIds", "SelectedTrackItemIds", "SelectedRecordInfos",
				"LastSelectedTime", "IsClosed"
			}, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProWishJewelrySelectRecordInfo), ProWishJewelrySelectRecordInfo.Parser, new string[3] { "WishJewelryItemId", "GroupId", "SelectedTime" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProWishJewelrySelectResultInfo), ProWishJewelrySelectResultInfo.Parser, new string[10] { "CurGuaranteedTimes", "DoneGetTrackTimes", "CurTrackSSRTimes", "IncSelectedCoreItemIds", "IncSelectedTrackItemIds", "IncSelectedFillItemIds", "IncSelectedRecordInfos", "IsClosed", "LastSelectedTime", "GetItems" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SelectWishJewelryReq), SelectWishJewelryReq.Parser, new string[3] { "ActivityId", "PoolId", "IsSingle" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SelectWishJewelryAck), SelectWishJewelryAck.Parser, new string[5] { "Result", "ActivityId", "PoolId", "IsSingle", "ResultInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SelectWishJewelrySetTrackItemReq), SelectWishJewelrySetTrackItemReq.Parser, new string[3] { "ActivityId", "PoolId", "TrackItemId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SelectWishJewelrySetTrackItemAck), SelectWishJewelrySetTrackItemAck.Parser, new string[4] { "Result", "ActivityId", "PoolId", "TrackItemId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SelectWishJewelryClaimGiftItemsReq), SelectWishJewelryClaimGiftItemsReq.Parser, new string[1] { "InstanceId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SelectWishJewelryClaimGiftItemsAck), SelectWishJewelryClaimGiftItemsAck.Parser, new string[3] { "Result", "InstanceId", "Items" }, null, null, null)
		}));
	}
}
