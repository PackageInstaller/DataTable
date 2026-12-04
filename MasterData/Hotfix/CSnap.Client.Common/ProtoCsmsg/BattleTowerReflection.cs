using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class BattleTowerReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattleTowerReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChptZXNzYWdlL2JhdHRsZV90b3dlci5wcm90bxILcHJvdG9fY3Ntc2caGW9i" + "amVjdC9iYXR0bGVfdG93ZXIucHJvdG8iDwoNQ1NfVXNlclRvd2VycyJ2Cg1T" + "Q19Vc2VyVG93ZXJzEi4KBGRhdGEYASADKAsyIC5wcm90b19vYmplY3QuVXNl" + "clRvd2VyTGF5ZXJJbmZvEhwKFGhhc0dhaW5lZE1haW5Ub3dlcklkGAMgAygF" + "EhcKD2RhaWx5UmV3YXJkVGltZRgEIAEoAyJJChdTQ19VcGRhdGVVc2VyVG93" + "ZXJMYXllchIuCgRkYXRhGAEgASgLMiAucHJvdG9fb2JqZWN0LlVzZXJUb3dl" + "ckxheWVySW5mbyIsChVDU19Xb3JsZE1haW5Ub3dlckluZm8SEwoLbWFpblRv" + "d2VySWQYASABKAUiXQoVU0NfV29ybGRNYWluVG93ZXJJbmZvEhMKC21haW5U" + "b3dlcklkGAEgASgFEi8KBGRhdGEYAiADKAsyIS5wcm90b19vYmplY3QuV29y" + "bGRUb3dlckxheWVySW5mbyI0ChxDU19HYWluVG93ZXJGbG9vckZpcnN0UmV3" + "YXJkEhQKDHRvd2VyRmxvb3JJZBgBIAEoBSLAAQocU0NfR2FpblRvd2VyRmxv" + "b3JGaXJzdFJld2FyZBIUCgx0b3dlckZsb29ySWQYASABKAUSRwoHaXRlbU1h" + "cBgCIAMoCzI2LnByb3RvX2NzbXNnLlNDX0dhaW5Ub3dlckZsb29yRmlyc3RS" + "ZXdhcmQuSXRlbU1hcEVudHJ5EhEKCWVycm9yQ29kZRgDIAEoBRouCgxJdGVt" + "TWFwRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgDOgI4ASIyChtD" + "U19HYWluTWFpblRvd2VyRmlyc3RSZXdhcmQSEwoLbWFpblRvd2VySWQYASAB" + "KAUivQEKG1NDX0dhaW5NYWluVG93ZXJGaXJzdFJld2FyZBITCgttYWluVG93" + "ZXJJZBgBIAEoBRJGCgdpdGVtTWFwGAIgAygLMjUucHJvdG9fY3Ntc2cuU0Nf" + "R2Fpbk1haW5Ub3dlckZpcnN0UmV3YXJkLkl0ZW1NYXBFbnRyeRIRCgllcnJv" + "ckNvZGUYAyABKAUaLgoMSXRlbU1hcEVudHJ5EgsKA2tleRgBIAEoBRINCgV2" + "YWx1ZRgCIAEoAzoCOAEiHQobQ1NfR2FpbkRhaWx5TWFpblRvd2VyUmV3YXJk" + "IrwBChtTQ19HYWluRGFpbHlNYWluVG93ZXJSZXdhcmQSRgoHaXRlbU1hcBgC" + "IAMoCzI1LnByb3RvX2NzbXNnLlNDX0dhaW5EYWlseU1haW5Ub3dlclJld2Fy" + "ZC5JdGVtTWFwRW50cnkSEQoJZXJyb3JDb2RlGAMgASgFEhIKCnJld2FyZFRp" + "bWUYBCABKAMaLgoMSXRlbU1hcEVudHJ5EgsKA2tleRgBIAEoBRINCgV2YWx1" + "ZRgCIAEoAzoCOAFCFloUcHgvcHJvdG8vcHJvdG9fY3Ntc2diBnByb3RvMw=="), new FileDescriptor[1] { ProtoObject.BattleTowerReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[11]
		{
			new GeneratedClrTypeInfo(typeof(CS_UserTowers), CS_UserTowers.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_UserTowers), SC_UserTowers.Parser, new string[3] { "Data", "HasGainedMainTowerId", "DailyRewardTime" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_UpdateUserTowerLayer), SC_UpdateUserTowerLayer.Parser, new string[1] { "Data" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_WorldMainTowerInfo), CS_WorldMainTowerInfo.Parser, new string[1] { "MainTowerId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_WorldMainTowerInfo), SC_WorldMainTowerInfo.Parser, new string[2] { "MainTowerId", "Data" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_GainTowerFloorFirstReward), CS_GainTowerFloorFirstReward.Parser, new string[1] { "TowerFloorId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GainTowerFloorFirstReward), SC_GainTowerFloorFirstReward.Parser, new string[3] { "TowerFloorId", "ItemMap", "ErrorCode" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(CS_GainMainTowerFirstReward), CS_GainMainTowerFirstReward.Parser, new string[1] { "MainTowerId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GainMainTowerFirstReward), SC_GainMainTowerFirstReward.Parser, new string[3] { "MainTowerId", "ItemMap", "ErrorCode" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(CS_GainDailyMainTowerReward), CS_GainDailyMainTowerReward.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GainDailyMainTowerReward), SC_GainDailyMainTowerReward.Parser, new string[3] { "ItemMap", "ErrorCode", "RewardTime" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
