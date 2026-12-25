using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ArenaKnockoutsPlayerInfo
{
	private readonly ProjectUPlayerContext m_playerContext;

	private readonly UserSummary m_userSummary;

	private string _serverName;

	public PeakArenaPlayOffMatchupInfo FirstRoundMatchUpInfo { get; private set; }

	public string m_playerName => m_userSummary.Name;

	public string m_serverName
	{
		get
		{
			if (_serverName == null && m_userSummary != null)
			{
				_serverName = FriendUtils.GetServerNameByUserId(m_userSummary.UserId);
			}
			return _serverName;
		}
	}

	public Sprite PlayerImg => AssetUtility.GetSprite(UIUtility.GetHeadSmallIconNameByHeadIcon(m_userSummary.HeadIcon));

	public long TicketNum
	{
		get
		{
			LatestPlayerBattleState(out var _, out var _, out var p3);
			return m_playerContext.GamePlayer._0024sZd(p3.MatchupId, m_userSummary.UserId);
		}
	}

	public int MatchIndexInGroup { get; private set; }

	public int PlayerIndexInMatch { get; private set; }

	public ArenaKnockoutsGroupType KnockoutsGroupType { get; private set; }

	public bool IsEmpty => m_userSummary == null;

	public UserSummary UserSummary => m_userSummary;

	public static ArenaKnockoutsPlayerInfo Create(ArenaKnockoutsGroupType p1, int p2, int p3)
	{
		return new ArenaKnockoutsPlayerInfo(p1, p2, p3);
	}

	private ArenaKnockoutsPlayerInfo(ArenaKnockoutsGroupType p1, int p2, int p3)
	{
		MatchIndexInGroup = p2;
		PlayerIndexInMatch = p3;
		KnockoutsGroupType = p1;
		m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (m_playerContext != null)
		{
			m_userSummary = m_playerContext.GamePlayer._0024NZd(p1, p2, p3);
			if (m_userSummary == null)
			{
				Debug.Log("UsrSummary 为空");
				return;
			}
			foreach (PeakArenaPlayOffMatchupInfo item in m_playerContext.GamePlayer._0024lZd(p1))
			{
				if ((p1 != ArenaKnockoutsGroupType.Finals || item.Round == 5) && (p1 == ArenaKnockoutsGroupType.Finals || item.Round == 1))
				{
					if (p3 == 0 && item.PlayerOnLeft.UserId == m_userSummary.UserId)
					{
						FirstRoundMatchUpInfo = item;
					}
					else if (p3 == 1 && item.PlayerOnRight.UserId == m_userSummary.UserId)
					{
						FirstRoundMatchUpInfo = item;
					}
				}
			}
			if (FirstRoundMatchUpInfo == null)
			{
				Debug.LogError("无法获取 firstRoundMatchUpInfo");
			}
		}
		else
		{
			Debug.LogError("无法获取 playerContext");
		}
	}

	public void LatestPlayerBattleState(out ArenaKnockoutsMatchState p1, out ArenaKnockoutsPlayerState p2, out PeakArenaPlayOffMatchupInfo p3)
	{
		if (FirstRoundMatchUpInfo == null)
		{
			Debug.Log("无法获取 ArenaKnockoutsPlayerState");
			p1 = ArenaKnockoutsMatchState.NoMatch;
			p2 = ArenaKnockoutsPlayerState.Empty;
			p3 = null;
			return;
		}
		p3 = FirstRoundMatchUpInfo;
		p2 = ArenaKnockoutsPlayerState.Empty;
		while (true)
		{
			p1 = m_playerContext.GamePlayer._0024mZd(p3.MatchupId);
			switch (p1)
			{
			case ArenaKnockoutsMatchState.NoMatch:
				return;
			case ArenaKnockoutsMatchState.NotStarted:
				if (p3.Round == 1 || p3.Round == 5)
				{
					p2 = ArenaKnockoutsPlayerState.NoResult;
				}
				return;
			case ArenaKnockoutsMatchState.Fighting:
				p2 = ArenaKnockoutsPlayerState.Fighting;
				return;
			case ArenaKnockoutsMatchState.HasResult:
				p2 = GetPlayerStateByMatch(p3.MatchupId);
				if (p2 == ArenaKnockoutsPlayerState.Fail || p2 == ArenaKnockoutsPlayerState.GiveUp)
				{
					return;
				}
				break;
			}
			if (!m_playerContext.GamePlayer._0024OZd(KnockoutsGroupType, p3.MatchupId))
			{
				p3 = GetMatchUpInfo(p3.NextMatchupId);
				continue;
			}
			break;
		}
	}

	public string LatestPlayerUIState(ArenaKnockoutsGroupType p1, out bool p2)
	{
		p2 = false;
		LatestPlayerBattleState(out var p3, out var p4, out var p5);
		switch (p3)
		{
		case ArenaKnockoutsMatchState.Fighting:
			if (p1 == ArenaKnockoutsGroupType.Finals)
			{
				p2 = true;
			}
			return "Champion1";
		case ArenaKnockoutsMatchState.HasResult:
			return p4 switch
			{
				ArenaKnockoutsPlayerState.Empty => "Empty", 
				ArenaKnockoutsPlayerState.Win => "Win", 
				ArenaKnockoutsPlayerState.Fail => "Fail", 
				ArenaKnockoutsPlayerState.GiveUp => "GiveUp", 
				_ => "Empty", 
			};
		case ArenaKnockoutsMatchState.NotStarted:
			if (p1 == ArenaKnockoutsGroupType.Finals)
			{
				if (ArenaKnockoutsHelper.CheckIsTodayMatch(p5))
				{
					if (ArenaKnockoutsHelper.IsTicketFuncActive())
					{
						p2 = true;
						string userId = UserSummary.UserId;
						m_playerContext.GamePlayer._0024xZd(p5.MatchupId, userId, 1, out var p6);
						if (p6 != 0)
						{
							return "Grey";
						}
						return "Champion";
					}
					return "Champion1";
				}
				if (p5.Round == 5)
				{
					return "Champion1";
				}
				return "Win";
			}
			return p4 switch
			{
				ArenaKnockoutsPlayerState.Empty => "Empty", 
				ArenaKnockoutsPlayerState.Win => "Win", 
				ArenaKnockoutsPlayerState.Fail => "Fail", 
				ArenaKnockoutsPlayerState.GiveUp => "GiveUp", 
				ArenaKnockoutsPlayerState.NoResult => "Champion1", 
				_ => "Empty", 
			};
		case ArenaKnockoutsMatchState.NoMatch:
			return "NoMatch Empty";
		default:
			return "Empty";
		}
	}

	public ArenaKnockoutsPlayerState GetPlayerStateByMatch(int p1)
	{
		return m_playerContext.GamePlayer._0024MZd(p1, m_userSummary.UserId);
	}

	public PeakArenaPlayOffMatchupInfo GetMatchUpInfo(int p1)
	{
		List<PeakArenaPlayOffMatchupInfo> list = m_playerContext.GamePlayer._0024lZd(KnockoutsGroupType);
		if (list == null)
		{
			return null;
		}
		foreach (PeakArenaPlayOffMatchupInfo item in list)
		{
			if (item.MatchupId == p1)
			{
				return item;
			}
		}
		return null;
	}

	public ArenaKnockoutsMatchState getMatchState(int p1)
	{
		return m_playerContext.GamePlayer._0024mZd(p1);
	}
}
