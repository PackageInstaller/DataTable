using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BattleDataContainerBase : IBattleDataContainerBase
{
	protected BattleInfoDataSectionBase m_battleInfoDs;

	public virtual void _0024nTe(BattleInfoDataSectionBase _1)
	{
		m_battleInfoDs = _1;
	}

	public BattleProcessInfo _0024XQd()
	{
		return m_battleInfoDs.m_battleInfo.m_battleProcessInfo;
	}

	public void _0024yQd(BattleType _1, params int[] _1)
	{
		m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_battleType = _1;
		int num = m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_params.Length;
		if (_1.Length > num)
		{
			DebugUtility._0024rdb("GamePlayerCompBattleBase.GetProcessBattleParam length:{0}", _1.Length);
		}
		else
		{
			for (int i = 0; i < _1.Length; i++)
			{
				m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_params[i] = _1[i];
			}
			for (int j = _1.Length; j < num; j++)
			{
				m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_params[j] = 0;
			}
		}
		m_battleInfoDs._0024uGd();
	}

	public int _0024YQd()
	{
		return m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_randomSeed;
	}

	public void _0024zQd(int _1)
	{
		m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_randomSeed = _1;
		m_battleInfoDs._0024uGd();
	}

	public ControllerId _0024ZQd()
	{
		return m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_controllerId;
	}

	public void _0024ard(ControllerId _1)
	{
		m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_controllerId = _1;
		m_battleInfoDs._0024uGd();
	}

	public void _0024Ard(string _1, string _1, bool _1, CharInstanceInfo _1, long _1)
	{
		m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_friendAidBattleInfo = new FriendAidBattleInfo
		{
			m_userId = _1,
			m_userName = _1,
			m_isFriend = _1,
			m_charInfo = _1,
			m_headIcon = _1,
			m_isConfirm = false
		};
		m_battleInfoDs._0024uGd();
	}

	public void _0024Brd()
	{
		FriendAidBattleInfo friendAidBattleInfo = m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_friendAidBattleInfo;
		if (friendAidBattleInfo != null && !friendAidBattleInfo.m_isConfirm)
		{
			friendAidBattleInfo.m_isConfirm = true;
			m_battleInfoDs._0024uGd();
		}
	}

	public FriendAidBattleInfo _0024brd()
	{
		return m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_friendAidBattleInfo;
	}

	public void _0024crd()
	{
		if (m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_friendAidBattleInfo != null)
		{
			m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_friendAidBattleInfo = null;
			m_battleInfoDs._0024uGd();
		}
	}

	public void _0024Crd(string _1, int _1, CharInstanceInfo _1)
	{
		if (m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo == null)
		{
			m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo = new List<BotGameAidBattleInfo>();
		}
		foreach (BotGameAidBattleInfo item in m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo)
		{
			if (item.UserId == _1 && item._0024bFb() == _1)
			{
				m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo.Remove(item);
				break;
			}
		}
		if (_1 != null)
		{
			BotGameAidBattleInfo botGameAidBattleInfo = new BotGameAidBattleInfo();
			botGameAidBattleInfo.UserId = _1;
			botGameAidBattleInfo.CharInfo = _1;
			m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo.Add(botGameAidBattleInfo);
			_0024crd();
		}
		m_battleInfoDs._0024uGd();
	}

	public List<BotGameAidBattleInfo> _0024drd()
	{
		if (m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo == null)
		{
			return new List<BotGameAidBattleInfo>();
		}
		return m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo;
	}

	public void _0024Drd(string _1, int _1, bool _1)
	{
		if (m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo == null)
		{
			return;
		}
		foreach (BotGameAidBattleInfo item in m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo)
		{
			if (item.UserId == _1 && item._0024bFb() == _1)
			{
				item.IsConfirm = _1;
				m_battleInfoDs._0024uGd();
				break;
			}
		}
	}

	public void _0024erd()
	{
		if (m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo != null)
		{
			m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo.Clear();
			m_battleInfoDs._0024uGd();
		}
	}

	public void _0024Erd()
	{
		m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_battleType = BattleType.BattleType_None;
		for (int i = 0; i < m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_params.Length; i++)
		{
			m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_params[i] = 0;
		}
		m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_friendAidBattleInfo = null;
		_0024zQd(0);
		_0024Krd(0uL);
		m_battleInfoDs._0024uGd();
	}

	public List<int> _0024frd()
	{
		return m_battleInfoDs.m_battleInfo.m_completedAchievementIds;
	}

	public void _0024Frd(int _1)
	{
		if (!m_battleInfoDs.m_battleInfo.m_completedAchievementIds.Contains(_1))
		{
			m_battleInfoDs.m_battleInfo.m_completedAchievementIds.Add(_1);
			m_battleInfoDs._0024uGd();
		}
	}

	public bool _0024grd(int _1)
	{
		return m_battleInfoDs.m_battleInfo.m_completedAchievementIds.Contains(_1);
	}

	public void _0024Grd(int _1)
	{
		if (m_battleInfoDs.m_battleInfo.m_completedAchievementIds.Contains(_1))
		{
			m_battleInfoDs.m_battleInfo.m_completedAchievementIds.Remove(_1);
			m_battleInfoDs._0024uGd();
		}
	}

	public List<int> _0024hrd()
	{
		return m_battleInfoDs.m_battleInfo.m_gainedTreasureBoxIds;
	}

	public void _0024Hrd(int _1)
	{
		if (!m_battleInfoDs.m_battleInfo.m_gainedTreasureBoxIds.Contains(_1))
		{
			m_battleInfoDs.m_battleInfo.m_gainedTreasureBoxIds.Add(_1);
			m_battleInfoDs._0024uGd();
		}
	}

	public bool _0024ird(int _1)
	{
		return m_battleInfoDs.m_battleInfo.m_gainedTreasureBoxIds.Contains(_1);
	}

	public void _0024Ird(int _1)
	{
		if (m_battleInfoDs.m_battleInfo.m_gainedTreasureBoxIds.Contains(_1))
		{
			m_battleInfoDs.m_battleInfo.m_gainedTreasureBoxIds.Remove(_1);
			m_battleInfoDs._0024uGd();
		}
	}

	public BattleFormationArchiveInfo _0024jrd(BattleFormationArchiveType _1)
	{
		if (m_battleInfoDs.m_battleInfo.m_archType2Info.ContainsKey(_1))
		{
			return m_battleInfoDs.m_battleInfo.m_archType2Info.get_Item(_1);
		}
		return BattleFormationArchiveInfo.Empty;
	}

	public void _0024Jrd(BattleFormationArchiveType _1, IEnumerable<int> _1, int _1, IEnumerable<int> _1, IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> _1)
	{
		BattleFormationArchiveInfo battleFormationArchiveInfo = new BattleFormationArchiveInfo
		{
			m_archiveType = _1
		};
		if (_1 != null)
		{
			battleFormationArchiveInfo.m_formationCharIds.Clear();
			battleFormationArchiveInfo.m_formationCharIds.AddRange(_1);
		}
		if (_1 != null)
		{
			battleFormationArchiveInfo.m_forceActionOrderCharIds.Clear();
			battleFormationArchiveInfo.m_forceActionOrderCharIds.AddRange(_1);
		}
		battleFormationArchiveInfo.m_battleAssistId = _1;
		if (_1 != null)
		{
			battleFormationArchiveInfo.m_reforceItems.Clear();
			battleFormationArchiveInfo.m_reforceItems.AddRange(_1);
		}
		if (m_battleInfoDs.m_battleInfo.m_archType2Info.ContainsKey(_1))
		{
			m_battleInfoDs.m_battleInfo.m_archType2Info.set_Item(_1, battleFormationArchiveInfo);
		}
		else
		{
			m_battleInfoDs.m_battleInfo.m_archType2Info.Add(_1, battleFormationArchiveInfo);
		}
		m_battleInfoDs._0024uGd();
	}

	public ulong _0024krd()
	{
		return m_battleInfoDs.m_battleInfo.GameSessionId;
	}

	public void _0024Krd(ulong _1)
	{
		m_battleInfoDs.m_battleInfo.GameSessionId = _1;
		m_battleInfoDs._0024uGd();
	}

	private static BattleFormationArchiveType _0024aSc(BattleType _1)
	{
		foreach (KeyValuePair<int, ConfigDataBattleTypeRelationshipWithBattleFormationArchiveType> item in ConfigDataLoader.Instance.GetAllConfigDataBattleTypeRelationshipWithBattleFormationArchiveType())
		{
			if (item.Value.BattleType == _1)
			{
				return item.Value.BattleFormationArchiveType;
			}
		}
		return BattleFormationArchiveType.BattleFormationArchiveType_None;
	}
}
