using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class BattlePassReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattlePassReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChBCYXR0bGVQYXNzLnByb3RvEhtCbGFja0phY2suUHJvamVjdFUuUHJvdG9j\r\n            b2waEkNvbW1vbkRlZmluZS5wcm90byIsChVCYXR0bGVQYXNzQnV5TGV2ZWxS\r\n            ZXESEwoLVGFyZ2V0TGV2ZWwYASABKAUiPAoVQmF0dGxlUGFzc0J1eUxldmVs\r\n            QWNrEg4KBlJlc3VsdBgBIAEoBRITCgtUYXJnZXRMZXZlbBgCIAEoBSIYChZC\r\n            YXR0bGVQYXNzR2V0UmV3YXJkUmVxIrMBChZCYXR0bGVQYXNzR2V0UmV3YXJk\r\n            QWNrEg4KBlJlc3VsdBgBIAEoBRJACgtCYWdJdGVtTGlzdBgCIAMoCzIrLkJs\r\n            YWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mbxIiChpM\r\n            ZXZlbE9mTm9ybWFsUmV3YXJkSW52YWxpZBgDIAEoBRIjChtMZXZlbE9mQWR2\r\n            YW5jZVJld2FyZEludmFsaWQYBCABKAUihgEKFEJhdHRsZVBhc3NCdXlHaWZ0\r\n            TnRmEhcKD0dpZnRTdG9yZUl0ZW1JZBgBIAEoBRITCgtJc0FjdGl2YXRlZBgC\r\n            IAEoCBJACgtCYWdJdGVtTGlzdBgDIAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0\r\n            VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mb2IGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[5]
		{
			new GeneratedClrTypeInfo(typeof(BattlePassBuyLevelReq), BattlePassBuyLevelReq.Parser, new string[1] { "TargetLevel" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BattlePassBuyLevelAck), BattlePassBuyLevelAck.Parser, new string[2] { "Result", "TargetLevel" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BattlePassGetRewardReq), BattlePassGetRewardReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(BattlePassGetRewardAck), BattlePassGetRewardAck.Parser, new string[4] { "Result", "BagItemList", "LevelOfNormalRewardInvalid", "LevelOfAdvanceRewardInvalid" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BattlePassBuyGiftNtf), BattlePassBuyGiftNtf.Parser, new string[3] { "GiftStoreItemId", "IsActivated", "BagItemList" }, null, null, null)
		}));
	}
}
