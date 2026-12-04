using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class BattlePassReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattlePassReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChltZXNzYWdlL2JhdHRsZV9wYXNzLnByb3RvEgtwcm90b19jc21zZxoYb2Jq" + "ZWN0L2JhdHRsZV9wYXNzLnByb3RvIhYKFENTX0dldEJhdHRsZVBhc3NJbmZv" + "IkwKFFNDX0dldEJhdHRsZVBhc3NJbmZvEhEKCWVycm9yQ29kZRgBIAEoBRIh" + "CgRpbmZvGAIgASgLMhMucHJvdG9fb2JqZWN0LkJQYXNzIhYKFENTX0dldEJh" + "dHRsZVBhc3NUYXNrIk8KFFNDX0dldEJhdHRsZVBhc3NUYXNrEhEKCWVycm9y" + "Q29kZRgBIAEoBRIkCgh0YXNrTGlzdBgCIAMoCzISLnByb3RvX29iamVjdC5U" + "YXNrIjEKE1NDX05vdGlmeUJhdHRsZVBhc3MSDQoFbGV2ZWwYASABKAUSCwoD" + "ZXhwGAMgASgFIjMKE0NTX0JhdHRsZVBhc3NSZXdhcmQSDQoFbGV2ZWwYASAB" + "KAUSDQoFc3RhZ2UYAiABKAUitgEKE1NDX0JhdHRsZVBhc3NSZXdhcmQSEQoJ" + "ZXJyb3JDb2RlGAEgASgFEg0KBWxldmVsGAIgASgFEg0KBXN0YWdlGAMgASgF" + "Ej4KB2l0ZW1NYXAYBCADKAsyLS5wcm90b19jc21zZy5TQ19CYXR0bGVQYXNz" + "UmV3YXJkLkl0ZW1NYXBFbnRyeRouCgxJdGVtTWFwRW50cnkSCwoDa2V5GAEg" + "ASgFEg0KBXZhbHVlGAIgASgDOgI4ASIYChZDU19CYXR0bGVQYXNzQWxsUmV3" + "YXJkIp4BChZTQ19CYXR0bGVQYXNzQWxsUmV3YXJkEhEKCWVycm9yQ29kZRgB" + "IAEoBRJBCgdpdGVtTWFwGAIgAygLMjAucHJvdG9fY3Ntc2cuU0NfQmF0dGxl" + "UGFzc0FsbFJld2FyZC5JdGVtTWFwRW50cnkaLgoMSXRlbU1hcEVudHJ5EgsK" + "A2tleRgBIAEoBRINCgV2YWx1ZRgCIAEoAzoCOAEiIQoQQ1NfQmF0dGxlUGFz" + "c0J1eRINCgVzdGFnZRgBIAEoBSKwAQoQU0NfQmF0dGxlUGFzc0J1eRIRCgll" + "cnJvckNvZGUYASABKAUSDQoFc3RhZ2UYAiABKAUSDQoFbGV2ZWwYAyABKAUS" + "OwoHaXRlbU1hcBgEIAMoCzIqLnByb3RvX2NzbXNnLlNDX0JhdHRsZVBhc3NC" + "dXkuSXRlbU1hcEVudHJ5Gi4KDEl0ZW1NYXBFbnRyeRILCgNrZXkYASABKAUS" + "DQoFdmFsdWUYAiABKAM6AjgBIiYKFUNTX0JhdHRsZVBhc3NCdXlMZXZlbBIN" + "CgVsZXZlbBgBIAEoBSKrAQoVU0NfQmF0dGxlUGFzc0J1eUxldmVsEhEKCWVy" + "cm9yQ29kZRgBIAEoBRINCgVsZXZlbBgCIAEoBRJACgdpdGVtTWFwGAMgAygL" + "Mi8ucHJvdG9fY3Ntc2cuU0NfQmF0dGxlUGFzc0J1eUxldmVsLkl0ZW1NYXBF" + "bnRyeRouCgxJdGVtTWFwRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIg" + "ASgDOgI4AUIWWhRweC9wcm90by9wcm90b19jc21zZ2IGcHJvdG8z"), new FileDescriptor[1] { ProtoObject.BattlePassReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[13]
		{
			new GeneratedClrTypeInfo(typeof(CS_GetBattlePassInfo), CS_GetBattlePassInfo.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GetBattlePassInfo), SC_GetBattlePassInfo.Parser, new string[2] { "ErrorCode", "Info" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_GetBattlePassTask), CS_GetBattlePassTask.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GetBattlePassTask), SC_GetBattlePassTask.Parser, new string[2] { "ErrorCode", "TaskList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NotifyBattlePass), SC_NotifyBattlePass.Parser, new string[2] { "Level", "Exp" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_BattlePassReward), CS_BattlePassReward.Parser, new string[2] { "Level", "Stage" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_BattlePassReward), SC_BattlePassReward.Parser, new string[4] { "ErrorCode", "Level", "Stage", "ItemMap" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(CS_BattlePassAllReward), CS_BattlePassAllReward.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_BattlePassAllReward), SC_BattlePassAllReward.Parser, new string[2] { "ErrorCode", "ItemMap" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(CS_BattlePassBuy), CS_BattlePassBuy.Parser, new string[1] { "Stage" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_BattlePassBuy), SC_BattlePassBuy.Parser, new string[4] { "ErrorCode", "Stage", "Level", "ItemMap" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(CS_BattlePassBuyLevel), CS_BattlePassBuyLevel.Parser, new string[1] { "Level" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_BattlePassBuyLevel), SC_BattlePassBuyLevel.Parser, new string[3] { "ErrorCode", "Level", "ItemMap" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
