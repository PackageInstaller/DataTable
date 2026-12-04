#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using ProtoCsmsg;
using cfg.common;

namespace Model;

public class ModelAchievement : ModelBase
{
	private Dictionary<int, List<int>> _canGainIdDic;

	protected override void Ctor()
	{
		base.Ctor();
		BindProtocal();
		_canGainIdDic = CollectionPool<Dictionary<int, List<int>>, KeyValuePair<int, List<int>>>.Get();
	}

	protected override void Dtor()
	{
		UnbindProtocal();
	}

	protected override void OnReset()
	{
	}

	public List<RewardData> GetRewardList(int achiId)
	{
		return null;
	}

	public void Req_ViewAchievementList(int systemId)
	{
		CS_LookAchievementList cS_LookAchievementList = GenericPool<CS_LookAchievementList>.Get();
		cS_LookAchievementList.SystemId = systemId;
		NetManager.Instance.Send(cS_LookAchievementList);
		GenericPool<CS_LookAchievementList>.Release(cS_LookAchievementList, collectionCheck: false);
	}

	public void Req_GetAchievementReward(int systemId, int achievementId)
	{
		CS_GetAchievementReward cS_GetAchievementReward = GenericPool<CS_GetAchievementReward>.Get();
		cS_GetAchievementReward.SystemId = systemId;
		cS_GetAchievementReward.AchievementId = achievementId;
		NetManager.Instance.Send(cS_GetAchievementReward);
		GenericPool<CS_GetAchievementReward>.Release(cS_GetAchievementReward, collectionCheck: false);
	}

	private void On_SC_NotifyAchievementList(IMessage obj)
	{
		if (!(obj is SC_NotifyAchievementList msg))
		{
			CSnapLogInstance.Error("SC_GetRank Error : msg == null");
		}
		else
		{
			UpdateCanGetDic(msg);
		}
	}

	private void On_SC_LookAchievementList(IMessage obj)
	{
		if (!(obj is SC_LookAchievementList arg))
		{
			CSnapLogInstance.Error("SC_LookAchievementList Error : msg == null");
		}
		else
		{
			Signals.Get<AchievementListUpdated>().Dispatch(arg);
		}
	}

	private void On_SC_GetAchievementReward(IMessage obj)
	{
		if (!(obj is SC_GetAchievementReward sC_GetAchievementReward))
		{
			CSnapLogInstance.Error("SC_GetAchievementReward Error : msg == null");
		}
		else
		{
			if (sC_GetAchievementReward.ErrorCode != 0)
			{
				return;
			}
			Achievement achievement = PbConfigManager.GetTables().TbAchievement.Get(sC_GetAchievementReward.AchievementId);
			if (achievement != null)
			{
				int systemId = achievement.SystemId;
				if (_canGainIdDic.ContainsKey(systemId) && _canGainIdDic.get_Item(systemId).Contains(sC_GetAchievementReward.AchievementId))
				{
					_canGainIdDic.get_Item(systemId).Remove(sC_GetAchievementReward.AchievementId);
					Signals.Get<AchievementStatusChanged>().Dispatch(sC_GetAchievementReward.AchievementId);
				}
			}
		}
	}

	private void UpdateCanGetDic(SC_NotifyAchievementList msg)
	{
		foreach (int achievementId in msg.AchievementIdList)
		{
			Achievement achievement = PbConfigManager.GetTables().TbAchievement.Get(achievementId);
			if (achievement != null)
			{
				if (!_canGainIdDic.ContainsKey(achievement.SystemId))
				{
					_canGainIdDic.set_Item(achievement.SystemId, CollectionPool<List<int>, int>.Get());
				}
				if (!_canGainIdDic.get_Item(achievement.SystemId).Contains(achievementId))
				{
					_canGainIdDic.get_Item(achievement.SystemId).Add(achievementId);
				}
			}
		}
	}

	private void BindProtocal()
	{
		BindServerMessage(typeof(SC_NotifyAchievementList), On_SC_NotifyAchievementList);
		BindServerMessage(typeof(SC_LookAchievementList), On_SC_LookAchievementList);
		BindServerMessage(typeof(SC_GetAchievementReward), On_SC_GetAchievementReward);
	}

	private void UnbindProtocal()
	{
		UnbindServerMessage(typeof(SC_NotifyAchievementList), On_SC_NotifyAchievementList);
		UnbindServerMessage(typeof(SC_LookAchievementList), On_SC_LookAchievementList);
		UnbindServerMessage(typeof(SC_GetAchievementReward), On_SC_GetAchievementReward);
	}
}
