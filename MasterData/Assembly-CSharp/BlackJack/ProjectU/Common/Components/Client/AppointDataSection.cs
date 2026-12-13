using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class AppointDataSection : AppointDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		AppointDataSectionNtf appointDataSectionNtf = _1 as AppointDataSectionNtf;
		_0024jcb((ushort)appointDataSectionNtf.Version, (ushort)appointDataSectionNtf.Version);
		CurAppointInfo = new AppointInfo
		{
			AppointInfoId = appointDataSectionNtf.AppointInfo.AppointInfoId,
			State = (AppointState)appointDataSectionNtf.AppointInfo.State,
			StartTime = new DateTime(appointDataSectionNtf.AppointInfo.StartTime),
			LeftCompleteTimeSec = appointDataSectionNtf.AppointInfo.LeftCompleteTimeSec,
			CompleteTimeSecPerRound = appointDataSectionNtf.AppointInfo.CompleteTimeSecPerRound,
			LeftRound = appointDataSectionNtf.AppointInfo.LeftRound,
			TotalRound = appointDataSectionNtf.AppointInfo.TotalRound,
			OriginPlayerLevel = appointDataSectionNtf.AppointInfo.OriginPlayerLevel,
			OriginPlayerExp = appointDataSectionNtf.AppointInfo.OriginPlayerExp,
			CompleteRound = appointDataSectionNtf.AppointInfo.CompleteRound
		};
		CurAppointInfo.CharIds.AddRange(appointDataSectionNtf.AppointInfo.CharIds);
		AutoUseEnergyFishCount = appointDataSectionNtf.AutoUseEnergyFishCount;
		AutoUseBoxEnergyCount = appointDataSectionNtf.AutoUseBoxEnergyCount;
		PreferUseDailyRewardTimesFunctionType = (GameFunctionType)appointDataSectionNtf.PreferUseDailyRewardTimesFunctionType;
		foreach (int useDailyRewardTimesFunctionType in appointDataSectionNtf.UseDailyRewardTimesFunctionTypeList)
		{
			UseDailyRewardTimesFunctionTypeList.Add((GameFunctionType)useDailyRewardTimesFunctionType);
		}
		foreach (KeyValuePair<ulong, int> item in appointDataSectionNtf.UniqueLevelId2PassRound)
		{
			UniqueLevelId2PassRound.Add(item.Key, item.Value);
		}
		foreach (ProAppointRewardInfo reward in appointDataSectionNtf.AppointInfo.RewardList)
		{
			AppointRewardInfo appointRewardInfo = new AppointRewardInfo();
			appointRewardInfo.IsDailyReward = reward.IsDailyReward;
			appointRewardInfo.Rewards.AddRange(PBTransformer._0024NVb(reward.Rewards));
			CurAppointInfo.RewardList.Add(appointRewardInfo);
		}
	}
}
