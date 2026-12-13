using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BattleDataContainerBase : IBattleDataContainerBase
{
	protected BattleInfoDataSectionBase m_battleInfoDs;

	public virtual void _0024tne(BattleInfoDataSectionBase _1)
	{
		m_battleInfoDs = _1;
	}

	public BattleProcessInfo _0024Tmd()
	{
		return m_battleInfoDs.m_battleInfo.m_battleProcessInfo;
	}

	public void _0024umd(BattleType _1, params int[] _1)
	{
		m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_battleType = _1;
		int num = m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_params.Length;
		if (_1.Length > num)
		{
			DebugUtility._0024Pdb("GamePlayerCompBattleBase.GetProcessBattleParam length:{0}", _1.Length);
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
		m_battleInfoDs._0024scd();
	}

	public int _0024Umd()
	{
		return m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_randomSeed;
	}

	public void _0024vmd(int _1)
	{
		m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_randomSeed = _1;
		m_battleInfoDs._0024scd();
	}

	public ControllerId _0024Vmd()
	{
		return m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_controllerId;
	}

	public void _0024wmd(ControllerId _1)
	{
		m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_controllerId = _1;
		m_battleInfoDs._0024scd();
	}

	public void _0024Wmd(string _1, string _1, bool _1, CharInstanceInfo _1, long _1)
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
		m_battleInfoDs._0024scd();
	}

	public void _0024Xmd()
	{
		FriendAidBattleInfo friendAidBattleInfo = m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_friendAidBattleInfo;
		if (friendAidBattleInfo != null && !friendAidBattleInfo.m_isConfirm)
		{
			friendAidBattleInfo.m_isConfirm = true;
			m_battleInfoDs._0024scd();
		}
	}

	public FriendAidBattleInfo _0024xmd()
	{
		return m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_friendAidBattleInfo;
	}

	public void _0024ymd()
	{
		if (m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_friendAidBattleInfo != null)
		{
			m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_friendAidBattleInfo = null;
			m_battleInfoDs._0024scd();
		}
	}

	public void _0024Ymd(string _1, int _1, CharInstanceInfo _1)
	{
		if (m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo == null)
		{
			m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo = new List<BotGameAidBattleInfo>();
		}
		foreach (BotGameAidBattleInfo item in m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo)
		{
			if (item.UserId == _1 && item._0024Zfb() == _1)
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
			_0024ymd();
		}
		m_battleInfoDs._0024scd();
	}

	public List<BotGameAidBattleInfo> _0024zmd()
	{
		if (m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo == null)
		{
			return new List<BotGameAidBattleInfo>();
		}
		return m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo;
	}

	public void _0024Zmd(string _1, int _1, bool _1)
	{
		if (m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo == null)
		{
			return;
		}
		foreach (BotGameAidBattleInfo item in m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo)
		{
			if (item.UserId == _1 && item._0024Zfb() == _1)
			{
				item.IsConfirm = _1;
				m_battleInfoDs._0024scd();
				break;
			}
		}
	}

	public void _0024aMd()
	{
		if (m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo != null)
		{
			m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo.Clear();
			m_battleInfoDs._0024scd();
		}
	}

	public void _0024AMd()
	{
		m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_battleType = BattleType.BattleType_None;
		for (int i = 0; i < m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_params.Length; i++)
		{
			m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_params[i] = 0;
		}
		m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_friendAidBattleInfo = null;
		_0024vmd(0);
		_0024GMd(0uL);
		m_battleInfoDs._0024scd();
	}

	public List<int> _0024bMd()
	{
		return m_battleInfoDs.m_battleInfo.m_completedAchievementIds;
	}

	public void _0024BMd(int _1)
	{
		if (!m_battleInfoDs.m_battleInfo.m_completedAchievementIds.Contains(_1))
		{
			m_battleInfoDs.m_battleInfo.m_completedAchievementIds.Add(_1);
			m_battleInfoDs._0024scd();
		}
	}

	public bool _0024cMd(int _1)
	{
		return m_battleInfoDs.m_battleInfo.m_completedAchievementIds.Contains(_1);
	}

	public void _0024CMd(int _1)
	{
		if (m_battleInfoDs.m_battleInfo.m_completedAchievementIds.Contains(_1))
		{
			m_battleInfoDs.m_battleInfo.m_completedAchievementIds.Remove(_1);
			m_battleInfoDs._0024scd();
		}
	}

	public List<int> _0024dMd()
	{
		return m_battleInfoDs.m_battleInfo.m_gainedTreasureBoxIds;
	}

	public void _0024DMd(int _1)
	{
		if (!m_battleInfoDs.m_battleInfo.m_gainedTreasureBoxIds.Contains(_1))
		{
			m_battleInfoDs.m_battleInfo.m_gainedTreasureBoxIds.Add(_1);
			m_battleInfoDs._0024scd();
		}
	}

	public bool _0024eMd(int _1)
	{
		return m_battleInfoDs.m_battleInfo.m_gainedTreasureBoxIds.Contains(_1);
	}

	public void _0024EMd(int _1)
	{
		if (m_battleInfoDs.m_battleInfo.m_gainedTreasureBoxIds.Contains(_1))
		{
			m_battleInfoDs.m_battleInfo.m_gainedTreasureBoxIds.Remove(_1);
			m_battleInfoDs._0024scd();
		}
	}

	public BattleFormationArchiveInfo _0024fMd(BattleFormationArchiveType _1)
	{
		if (m_battleInfoDs.m_battleInfo.m_archType2Info.ContainsKey(_1))
		{
			return m_battleInfoDs.m_battleInfo.m_archType2Info.get_Item(_1);
		}
		return BattleFormationArchiveInfo.Empty;
	}

	public void _0024FMd(BattleFormationArchiveType _1, IEnumerable<int> _1, int _1, IEnumerable<int> _1, IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> _1)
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
		m_battleInfoDs._0024scd();
	}

	public ulong _0024gMd()
	{
		return m_battleInfoDs.m_battleInfo.GameSessionId;
	}

	public void _0024GMd(ulong _1)
	{
		m_battleInfoDs.m_battleInfo.GameSessionId = _1;
		m_battleInfoDs._0024scd();
	}

	private static BattleFormationArchiveType _0024iOc(BattleType _1)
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
