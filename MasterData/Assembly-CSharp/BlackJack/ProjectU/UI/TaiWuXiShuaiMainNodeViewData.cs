using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

internal sealed class TaiWuXiShuaiMainNodeViewData
{
	private ConfigDataTaiWuXiShuaiNodeInfo m_nodeConfig;

	private ConfigDataTaiWuXiShuaiMasterNodeInfo m_masterConfig;

	private List<TaiWuXiShuaiCricketInfo> m_battleCricketDisplayInfos;

	public int LinkageMapClientId => TaiWuXiShuaiViewDataUtility.GetLinkageMapClientId(MapId);

	public int GridX => GetNodeConfig()?.GridX ?? 0;

	public int GridY => GetNodeConfig()?.GridY ?? 0;

	public int EntryId { get; private set; }

	public int MapId { get; private set; }

	public int NodeId { get; private set; }

	public TaiWuXiShuaiNodeType NodeType { get; private set; }

	public TaiWuXiShuaiMainNodeViewData(int _1, int _1, int _1, TaiWuXiShuaiNodeType _1)
	{
		EntryId = _1;
		MapId = _1;
		NodeId = _1;
		NodeType = _1;
	}

	public bool IsOpen(out int _1)
	{
		if (NodeType == TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Catch)
		{
			return GameStaticVar.gamePlayer._0024SEe(EntryId, MapId, NodeId, out _1);
		}
		if (NodeType == TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Master)
		{
			return GameStaticVar.gamePlayer._0024yEe(EntryId, MapId, NodeId, out _1);
		}
		if (NodeType == TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Treasure)
		{
			return GameStaticVar.gamePlayer._0024YEe(EntryId, MapId, NodeId, out _1);
		}
		return GameStaticVar.gamePlayer._0024sEe(EntryId, MapId, out _1);
	}

	public TaiWuXiShuaiMainNodeDisplayState GetDisplayState()
	{
		if (!IsOpen(out var _))
		{
			return TaiWuXiShuaiMainNodeDisplayState.Locked;
		}
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = GameStaticVar.gamePlayer._0024afe(EntryId);
		if (NodeType == TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Catch)
		{
			int catchNodeRemainCount = TaiWuXiShuaiViewDataUtility.GetCatchNodeRemainCount(EntryId, NodeId);
			if (catchNodeRemainCount <= 0)
			{
				return TaiWuXiShuaiMainNodeDisplayState.Empty;
			}
			ConfigDataTaiWuXiShuaiCatchNodeInfo configDataTaiWuXiShuaiCatchNodeInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCatchNodeInfo(NodeId);
			int num = ((configDataTaiWuXiShuaiCatchNodeInfo != null) ? Math.Max(0, configDataTaiWuXiShuaiCatchNodeInfo.MaxCatchCount) : 0);
			if (num <= 0 || catchNodeRemainCount * 2 >= num)
			{
				return TaiWuXiShuaiMainNodeDisplayState.Normal;
			}
			return TaiWuXiShuaiMainNodeDisplayState.LowCount;
		}
		if (NodeType == TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Master)
		{
			if (taiWuXiShuaiEntryInfo == null || taiWuXiShuaiEntryInfo.PassedMasterNodeIds == null || !taiWuXiShuaiEntryInfo.PassedMasterNodeIds.ContainsKey(NodeId))
			{
				return TaiWuXiShuaiMainNodeDisplayState.Normal;
			}
			return TaiWuXiShuaiMainNodeDisplayState.Completed;
		}
		if (NodeType == TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Treasure)
		{
			if (taiWuXiShuaiEntryInfo == null || taiWuXiShuaiEntryInfo.ReceivedTreasureNodeIds == null || !taiWuXiShuaiEntryInfo.ReceivedTreasureNodeIds.Contains(NodeId))
			{
				return TaiWuXiShuaiMainNodeDisplayState.Receivable;
			}
			return TaiWuXiShuaiMainNodeDisplayState.Completed;
		}
		return TaiWuXiShuaiMainNodeDisplayState.Normal;
	}

	public ConfigDataTaiWuXiShuaiNodeInfo GetNodeConfig()
	{
		if (m_nodeConfig == null)
		{
			m_nodeConfig = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiNodeInfo(NodeId);
		}
		return m_nodeConfig;
	}

	public ConfigDataTaiWuXiShuaiMasterNodeInfo GetMasterConfig()
	{
		if (NodeType != TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Master)
		{
			return null;
		}
		if (m_masterConfig == null)
		{
			m_masterConfig = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiMasterNodeInfo(NodeId);
		}
		return m_masterConfig;
	}

	public IReadOnlyList<TaiWuXiShuaiCricketInfo> GetBattleCricketDisplayInfos()
	{
		if (NodeType != TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Master)
		{
			return null;
		}
		if (m_battleCricketDisplayInfos == null)
		{
			m_battleCricketDisplayInfos = TaiWuXiShuaiViewDataUtility.BuildBattleCricketDisplayInfos(GetMasterConfig());
		}
		return m_battleCricketDisplayInfos;
	}

	public bool IsMasterPassed()
	{
		if (NodeType != TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Master)
		{
			return false;
		}
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = GameStaticVar.gamePlayer._0024afe(EntryId);
		if (taiWuXiShuaiEntryInfo != null && taiWuXiShuaiEntryInfo.PassedMasterNodeIds != null)
		{
			return taiWuXiShuaiEntryInfo.PassedMasterNodeIds.ContainsKey(NodeId);
		}
		return false;
	}
}
