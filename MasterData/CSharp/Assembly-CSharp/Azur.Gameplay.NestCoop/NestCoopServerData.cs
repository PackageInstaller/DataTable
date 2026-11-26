using System.Collections.Generic;
using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Azur.Gameplay.NestCoop;

public class NestCoopServerData
{
	private NestCoopSummonInfo m_SummonInfo;

	private NestCoopInfo m_NestCoopInfo;

	private NestCoopStat m_NestCoopStat;

	private SCNestCoopCampaign m_NestCoopCampaign;

	private NestCoopPlayerStateInfo m_NestCoopPlayerStateInfo;

	private Dictionary<uint, NestCoopPlayerState> m_NestCoopPlayerStateDict;

	public NestCoopSummonInfo SummonInfo => m_SummonInfo;

	public NestCoopInfo NestCoopInfo => m_NestCoopInfo;

	public NestCoopStat NestCoopStat => m_NestCoopStat;

	public SCNestCoopCampaign NestCoopCampaign => m_NestCoopCampaign;

	public NestCoopPlayerStateInfo NestCoopPlayerInfo => m_NestCoopPlayerStateInfo;

	public int GetPlayerCount
	{
		get
		{
			if (m_NestCoopPlayerStateDict == null)
			{
				return 0;
			}
			return m_NestCoopPlayerStateDict.Count;
		}
	}

	public bool GetIsMultiple
	{
		get
		{
			if (NestCoopCampaign != null)
			{
				return NestCoopCampaign.playerStates.Count > 1;
			}
			return false;
		}
	}

	public NestCoopStatus GetServerStatus
	{
		get
		{
			if (m_NestCoopInfo != null)
			{
				return m_NestCoopInfo.status;
			}
			if (m_NestCoopCampaign.nestStatus != null)
			{
				return m_NestCoopCampaign.nestStatus.status;
			}
			return NestCoopStatus.NccsNone;
		}
	}

	public NestCoopFinReason GetFinReason
	{
		get
		{
			if (m_NestCoopInfo != null)
			{
				return m_NestCoopInfo.result;
			}
			return NestCoopFinReason.NcfrInvalid;
		}
	}

	public bool GetIsStarSettle
	{
		get
		{
			if (m_NestCoopCampaign == null)
			{
				return false;
			}
			if (m_NestCoopCampaign.starlinkLists == null || m_NestCoopCampaign.starlinkLists.Count == 0)
			{
				return false;
			}
			for (int i = 0; i < m_NestCoopCampaign.starlinkLists.Count; i++)
			{
				if (m_NestCoopCampaign.starlinkLists.get_Item(i).playerId == AzurWorld.playerMgr.myPlayerId && (NestCoopCampaign.starlinkLists.get_Item(i).result == NestCoopStarlinkStatus.NcslsAbort || NestCoopCampaign.starlinkLists.get_Item(i).result == NestCoopStarlinkStatus.NcslsSucc))
				{
					return true;
				}
			}
			return false;
		}
	}

	public void SetSummonInfo(NestCoopSummonInfo info)
	{
		m_SummonInfo = info;
	}

	public void SetNestCoopInfo(NestCoopInfo info)
	{
		m_NestCoopInfo = info;
	}

	public void SetNestCoopStat(NestCoopStat info)
	{
		m_NestCoopStat = info;
	}

	public void SetNestCoopCampaign(SCNestCoopCampaign info)
	{
		m_NestCoopCampaign = info;
		m_NestCoopInfo = info.nestStatus;
		if (m_NestCoopPlayerStateDict == null)
		{
			m_NestCoopPlayerStateDict = new Dictionary<uint, NestCoopPlayerState>();
		}
		for (int i = 0; i < info.playerStates.Count; i++)
		{
			NestCoopPlayerStateInfo nestCoopPlayerStateInfo = info.playerStates.get_Item(i);
			if (!m_NestCoopPlayerStateDict.TryGetValue(nestCoopPlayerStateInfo.playerId, out var value) || value != nestCoopPlayerStateInfo.state)
			{
				m_NestCoopPlayerStateDict.set_Item(nestCoopPlayerStateInfo.playerId, nestCoopPlayerStateInfo.state);
			}
		}
	}

	public void SetNestCoopPlayerStateInfo(NestCoopPlayerStateInfo info)
	{
		if (m_NestCoopPlayerStateDict == null)
		{
			m_NestCoopPlayerStateDict = new Dictionary<uint, NestCoopPlayerState>();
		}
		if (!m_NestCoopPlayerStateDict.TryGetValue(info.playerId, out var value) || value != info.state)
		{
			m_NestCoopPlayerStateDict.set_Item(info.playerId, info.state);
			AzurWorld.NestCoopMgr.Dispatch(ENestCoopEvent.ChangePlayerStatus, VarList.Get() < (int)info.playerId < info.state);
		}
	}

	public NestCoopPlayerState GetPlayerState(int playerId)
	{
		if (m_NestCoopPlayerStateDict == null)
		{
			return NestCoopPlayerState.NcpsNone;
		}
		return m_NestCoopPlayerStateDict.GetValueOrDefault((uint)playerId, NestCoopPlayerState.NcpsNone);
	}

	public void Clear()
	{
		m_SummonInfo = null;
		m_NestCoopInfo = null;
		m_NestCoopStat = null;
		m_NestCoopCampaign = null;
	}
}
