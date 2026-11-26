using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI.Home;

public class HomeRoleDailyTopicData : BaseStoreData
{
	private Dictionary<int, int> m_heroId2DailyTopicStoryIdDic = new Dictionary<int, int>();

	public override void Initialize()
	{
		NetManager.AddListener(CSProtoIDType.SCProtoHomeHeroStoryInfoNtf, OnSyncHomeDormRoleDailyTopicInfo);
	}

	public override void Clear()
	{
		m_heroId2DailyTopicStoryIdDic.Clear();
	}

	public void OnSyncHomeDormRoleDailyTopicInfo(int code, object rspData)
	{
		if (!(rspData is SCHomeHeroStoryInfo sCHomeHeroStoryInfo))
		{
			MJLog.LogError("OnSyncHomeDormRoleDailyTopicInfo 返回数据类型异常");
			return;
		}
		m_heroId2DailyTopicStoryIdDic.Clear();
		foreach (HomeHeroStoryInfo story in sCHomeHeroStoryInfo.storys)
		{
			int storyId = (int)story.storyId;
			int heorId = (int)story.heorId;
			m_heroId2DailyTopicStoryIdDic.set_Item(heorId, storyId);
		}
		AzurWorld.RedDotMgr.MarkDirtyTree("HomeDorm_RoleDailyTopic");
		EventAdapter<EHomeDormStoreEvent>.instance.Dispatch(EHomeDormStoreEvent.HomeRoleDailyTopicDataRefreshComplete);
	}

	public void ReqFinishHomeDormRoleDailyTopic(int dailyTopicStoryId, int heroId)
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoHomeHeroStoryReward, new CSHomeHeroStoryReward
		{
			storys = new HomeHeroStoryInfo
			{
				storyId = (uint)dailyTopicStoryId,
				heorId = (uint)heroId
			}
		}, FinishHomeDormRoleDailyTopicCallback);
	}

	private void FinishHomeDormRoleDailyTopicCallback(int code, object rspData)
	{
		if (!(rspData is SCHomeHeroStoryReward sCHomeHeroStoryReward))
		{
			MJLog.LogError("ReqFinishHomeDormRoleDailyTopic callback返回数据类型有误");
			return;
		}
		int favorability = (int)sCHomeHeroStoryReward.favorability;
		int heorId = (int)sCHomeHeroStoryReward.storys.heorId;
		if (m_heroId2DailyTopicStoryIdDic.ContainsKey(heorId))
		{
			m_heroId2DailyTopicStoryIdDic.Remove(heorId);
		}
		if (favorability > 0)
		{
			TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heorId);
			if (data != null)
			{
				FlymsgFavorability.FavorabilityMsg favorabilityMsg = new FlymsgFavorability.FavorabilityMsg();
				favorabilityMsg.targetTip = TDWordsTable.Get("ui_favor_add_target", data.name.value);
				favorabilityMsg.valueTip = TDWordsTable.Get("ui_favor_add_value", favorability);
				AzurWorld.FlymsgManager.Enqueue("favorability_flymsg", favorabilityMsg);
			}
		}
		AzurWorld.RedDotMgr.MarkDirtyTree("HomeDorm_RoleDailyTopic");
		EventAdapter<EHomeDormStoreEvent>.instance.Dispatch(EHomeDormStoreEvent.HomeRoleDailyTopicDataRefreshComplete);
	}

	public int GetDailyTopicStoryId(int roleId)
	{
		if (m_heroId2DailyTopicStoryIdDic.ContainsKey(roleId))
		{
			return m_heroId2DailyTopicStoryIdDic.get_Item(roleId);
		}
		return -1;
	}

	public bool IsHaveRoleDailyTopic()
	{
		HomeStore store = StoreManager.GetStore<HomeStore>();
		foreach (int key in m_heroId2DailyTopicStoryIdDic.Keys)
		{
			if (store.OnCheckPlayerIsInDormById(key))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsHaveDailyTopicOfRole(int roleId)
	{
		return GetDailyTopicStoryId(roleId) > 0;
	}

	public bool IsHaveDailyTopicOfRole(ulong heroGuid)
	{
		int roleId = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroGuid)?.configId ?? (-1);
		return GetDailyTopicStoryId(roleId) > 0;
	}
}
