#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Client;
using CSnap.Core;
using CSnap.Math;
using Google.Protobuf;
using Google.Protobuf.Collections;
using ProtoCsmsg;
using ProtoObject;
using cfg.common;

namespace Model;

public class ModelRank : ModelBase
{
	private int _gap = 5;

	public ActRankData m_curRankActData;

	public RankInfo m_curRankData;

	public int m_curRange;

	public bool m_isTop;

	private bool isTest;

	private int start;

	private int end;

	private int type;

	public int Gap => _gap;

	protected override void Ctor()
	{
		base.Ctor();
		BindProtocal();
	}

	protected override void Dtor()
	{
		UnbindProtocal();
	}

	protected override void OnReset()
	{
	}

	public void OpenRankWindow(int rankType)
	{
		RankWindowParam rankWindowParam = new RankWindowParam();
		rankWindowParam.rankType = rankType;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("RankMainWindowController", rankWindowParam);
	}

	public void GetRankTabCfgList(ref List<RankRule> tabList, int showType = 0)
	{
		if (tabList == null)
		{
			tabList = CollectionPool<List<RankRule>, RankRule>.Get();
		}
		else
		{
			tabList.Clear();
		}
		List<RankRule> dataList = PbConfigManager.GetTables().TbRankRule.DataList;
		tabList = (from r in dataList
			where r.IsShow == showType
			group r by r.RankGroupName into g
			select g.First() into r
			orderby r.Order descending
			select r).ToList();
		for (int num = tabList.Count - 1; num > 0; num--)
		{
			foreach (KeyValuePair<int, ActivityRankControl> item in PbConfigManager.GetTables().TbActivityRankControl.DataMap)
			{
				if (item.Value.RankId == tabList.get_Item(num).Id)
				{
					ACTIVITY_STATE actState = ModelFacade4Lobby.GetModel<ModelActivity>().GetActState(item.Value.ActivityId);
					if (actState == ACTIVITY_STATE.NotStart || actState == ACTIVITY_STATE.Closed)
					{
						tabList.RemoveAt(num);
					}
				}
			}
		}
	}

	public void GetRankSubTabCfgList(ref List<RankRule> tabList, int rankType)
	{
		if (tabList == null)
		{
			tabList = CollectionPool<List<RankRule>, RankRule>.Get();
		}
		else
		{
			tabList.Clear();
		}
		RankRule rankRuleCfg = PbConfigManager.GetTables().TbRankRule.Get(rankType);
		if (rankRuleCfg != null)
		{
			List<RankRule> dataList = PbConfigManager.GetTables().TbRankRule.DataList;
			tabList = dataList.Where((RankRule r) => r.RankGroupName == rankRuleCfg.RankGroupName && r.IsShow == rankRuleCfg.IsShow).ToList();
		}
	}

	public int GetRankTypeBySubType(int subType)
	{
		List<RankRule> dataList = PbConfigManager.GetTables().TbRankRule.DataList;
		RankRule subCfg = PbConfigManager.GetTables().TbRankRule.Get(subType);
		List<RankRule> list = dataList.Where((RankRule r) => r.RankGroupName == subCfg.RankGroupName).ToList();
		list.Sort(SortRankRule);
		return list.get_Item(0).Id;
	}

	private int SortRankRule(RankRule a, RankRule b)
	{
		return a.Id - b.Id;
	}

	public void ReqRankDataByNum(int rankType, int start, int gap)
	{
		int filters = PbConfigManager.GetTables().TbRankRule.Get(rankType).Filters;
		int num = math.min(start + gap - 1, filters);
		start = math.max(1, start);
		Req_RankByType(rankType, start, num);
	}

	public void SetTempData(RankInfo curRankData, ActRankData actRankData)
	{
		m_curRankData = curRankData;
		m_curRankActData = actRankData;
	}

	public void SetTempRange(int curRange, bool isTopThree)
	{
		m_curRange = curRange;
		m_isTop = isTopThree;
	}

	public void Req_RankByType(int rankType, int start, int end)
	{
		CS_GetRank cS_GetRank = GenericPool<CS_GetRank>.Get();
		cS_GetRank.RankType = rankType;
		cS_GetRank.Start = start;
		cS_GetRank.End = end;
		NetManager.Instance.Send(cS_GetRank);
		GenericPool<CS_GetRank>.Release(cS_GetRank, collectionCheck: false);
		if (isTest)
		{
			this.start = start;
			this.end = end;
			type = rankType;
		}
	}

	private void On_SC_GetRank(IMessage obj)
	{
		SC_GetRank sC_GetRank = obj as SC_GetRank;
		if (isTest)
		{
			sC_GetRank.Start = start;
			sC_GetRank.End = end;
			sC_GetRank.RankType = type;
			RepeatedField<RankData> repeatedField = new RepeatedField<RankData>();
			for (int i = start; i <= end; i++)
			{
				RankData rankData = new RankData();
				rankData.RankType = type;
				rankData.Score = i;
				rankData.RankIndex = i;
				repeatedField.Add(rankData);
			}
			sC_GetRank.SelfRankData = repeatedField.get_Item(0);
		}
		Signals.Get<RankServerDataUpdated>().Dispatch(sC_GetRank);
		if (sC_GetRank == null)
		{
			CSnapLogInstance.Error("SC_GetRank Error : msg == null");
		}
	}

	private void BindProtocal()
	{
		BindServerMessage(typeof(SC_GetRank), On_SC_GetRank);
	}

	private void UnbindProtocal()
	{
		UnbindServerMessage(typeof(SC_GetRank), On_SC_GetRank);
	}
}
