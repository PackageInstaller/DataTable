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
			LatestPlayerBattleState(out var _, out var _, out var _3);
			return m_playerContext.GamePlayer._0024qYd(_3.MatchupId, m_userSummary.UserId);
		}
	}

	public int MatchIndexInGroup { get; private set; }

	public int PlayerIndexInMatch { get; private set; }

	public ArenaKnockoutsGroupType KnockoutsGroupType { get; private set; }

	public bool IsEmpty => m_userSummary == null;

	public UserSummary UserSummary => m_userSummary;

	public static ArenaKnockoutsPlayerInfo Create(ArenaKnockoutsGroupType _1, int _1, int _1)
	{
		return new ArenaKnockoutsPlayerInfo(_1, _1, _1);
	}

	private ArenaKnockoutsPlayerInfo(ArenaKnockoutsGroupType _1, int _1, int _1)
	{
		MatchIndexInGroup = _1;
		PlayerIndexInMatch = _1;
		KnockoutsGroupType = _1;
		m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (m_playerContext != null)
		{
			m_userSummary = m_playerContext.GamePlayer._0024LYd(_1, _1, _1);
			if (m_userSummary == null)
			{
				Debug.Log("UsrSummary 为空");
				return;
			}
			foreach (PeakArenaPlayOffMatchupInfo item in m_playerContext.GamePlayer._0024jYd(_1))
			{
				if ((_1 != ArenaKnockoutsGroupType.Finals || item.Round == 5) && (_1 == ArenaKnockoutsGroupType.Finals || item.Round == 1))
				{
					if (_1 == 0 && item.PlayerOnLeft.UserId == m_userSummary.UserId)
					{
						FirstRoundMatchUpInfo = item;
					}
					else if (_1 == 1 && item.PlayerOnRight.UserId == m_userSummary.UserId)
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

	public void LatestPlayerBattleState(out ArenaKnockoutsMatchState _1, out ArenaKnockoutsPlayerState _1, out PeakArenaPlayOffMatchupInfo _1)
	{
		if (FirstRoundMatchUpInfo == null)
		{
			Debug.Log("无法获取 ArenaKnockoutsPlayerState");
			_1 = ArenaKnockoutsMatchState.NoMatch;
			_1 = ArenaKnockoutsPlayerState.Empty;
			_1 = null;
			return;
		}
		_1 = FirstRoundMatchUpInfo;
		_1 = ArenaKnockoutsPlayerState.Empty;
		while (true)
		{
			_1 = m_playerContext.GamePlayer._0024kYd(_1.MatchupId);
			switch (_1)
			{
			case ArenaKnockoutsMatchState.NoMatch:
				return;
			case ArenaKnockoutsMatchState.NotStarted:
				if (_1.Round == 1 || _1.Round == 5)
				{
					_1 = ArenaKnockoutsPlayerState.NoResult;
				}
				return;
			case ArenaKnockoutsMatchState.Fighting:
				_1 = ArenaKnockoutsPlayerState.Fighting;
				return;
			case ArenaKnockoutsMatchState.HasResult:
				_1 = GetPlayerStateByMatch(_1.MatchupId);
				if (_1 == ArenaKnockoutsPlayerState.Fail || _1 == ArenaKnockoutsPlayerState.GiveUp)
				{
					return;
				}
				break;
			}
			if (!m_playerContext.GamePlayer._0024MYd(KnockoutsGroupType, _1.MatchupId))
			{
				_1 = GetMatchUpInfo(_1.NextMatchupId);
				continue;
			}
			break;
		}
	}

	public string LatestPlayerUIState(ArenaKnockoutsGroupType _1, out bool _1)
	{
		_1 = false;
		LatestPlayerBattleState(out var _2, out var _3, out var _4);
		switch (_2)
		{
		case ArenaKnockoutsMatchState.Fighting:
			if (_1 == ArenaKnockoutsGroupType.Finals)
			{
				_1 = true;
			}
			return "Champion1";
		case ArenaKnockoutsMatchState.HasResult:
			return _3 switch
			{
				ArenaKnockoutsPlayerState.Empty => "Empty", 
				ArenaKnockoutsPlayerState.Win => "Win", 
				ArenaKnockoutsPlayerState.Fail => "Fail", 
				ArenaKnockoutsPlayerState.GiveUp => "GiveUp", 
				_ => "Empty", 
			};
		case ArenaKnockoutsMatchState.NotStarted:
			if (_1 == ArenaKnockoutsGroupType.Finals)
			{
				if (ArenaKnockoutsHelper.CheckIsTodayMatch(_4))
				{
					if (ArenaKnockoutsHelper.IsTicketFuncActive())
					{
						_1 = true;
						string userId = UserSummary.UserId;
						m_playerContext.GamePlayer._0024vYd(_4.MatchupId, userId, 1, out var _5);
						if (_5 != 0)
						{
							return "Grey";
						}
						return "Champion";
					}
					return "Champion1";
				}
				if (_4.Round == 5)
				{
					return "Champion1";
				}
				return "Win";
			}
			return _3 switch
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

	public ArenaKnockoutsPlayerState GetPlayerStateByMatch(int _1)
	{
		return m_playerContext.GamePlayer._0024KYd(_1, m_userSummary.UserId);
	}

	public PeakArenaPlayOffMatchupInfo GetMatchUpInfo(int _1)
	{
		List<PeakArenaPlayOffMatchupInfo> list = m_playerContext.GamePlayer._0024jYd(KnockoutsGroupType);
		if (list == null)
		{
			return null;
		}
		foreach (PeakArenaPlayOffMatchupInfo item in list)
		{
			if (item.MatchupId == _1)
			{
				return item;
			}
		}
		return null;
	}

	public ArenaKnockoutsMatchState getMatchState(int _1)
	{
		return m_playerContext.GamePlayer._0024kYd(_1);
	}
}
