using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BattleDataContainerBase : IBattleDataContainerBase
{
	protected BattleInfoDataSectionBase m_battleInfoDs;

	public virtual void _0024cve(BattleInfoDataSectionBase p1)
	{
		m_battleInfoDs = p1;
	}

	public BattleProcessInfo _0024ZRd()
	{
		return m_battleInfoDs.m_battleInfo.m_battleProcessInfo;
	}

	public void _0024asd(BattleType p1, params int[] p2)
	{
		m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_battleType = p1;
		int num = m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_params.Length;
		if (p2.Length > num)
		{
			DebugUtility._0024WDb("GamePlayerCompBattleBase.GetProcessBattleParam length:{0}", p2.Length);
		}
		else
		{
			for (int i = 0; i < p2.Length; i++)
			{
				m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_params[i] = p2[i];
			}
			for (int j = p2.Length; j < num; j++)
			{
				m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_params[j] = 0;
			}
		}
		m_battleInfoDs._0024wHd();
	}

	public int _0024Asd()
	{
		return m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_randomSeed;
	}

	public void _0024bsd(int p1)
	{
		m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_randomSeed = p1;
		m_battleInfoDs._0024wHd();
	}

	public ControllerId _0024Bsd()
	{
		return m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_controllerId;
	}

	public void _0024csd(ControllerId p1)
	{
		m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_controllerId = p1;
		m_battleInfoDs._0024wHd();
	}

	public void _0024Csd(string p1, string p2, bool p3, CharInstanceInfo p4, long p5)
	{
		m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_friendAidBattleInfo = new FriendAidBattleInfo
		{
			m_userId = p1,
			m_userName = p2,
			m_isFriend = p3,
			m_charInfo = p4,
			m_headIcon = p5,
			m_isConfirm = false
		};
		m_battleInfoDs._0024wHd();
	}

	public void _0024Dsd()
	{
		FriendAidBattleInfo friendAidBattleInfo = m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_friendAidBattleInfo;
		if (friendAidBattleInfo != null && !friendAidBattleInfo.m_isConfirm)
		{
			friendAidBattleInfo.m_isConfirm = true;
			m_battleInfoDs._0024wHd();
		}
	}

	public FriendAidBattleInfo _0024dsd()
	{
		return m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_friendAidBattleInfo;
	}

	public void _0024esd()
	{
		if (m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_friendAidBattleInfo != null)
		{
			m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_friendAidBattleInfo = null;
			m_battleInfoDs._0024wHd();
		}
	}

	public void _0024Esd(string p1, int p2, CharInstanceInfo p3)
	{
		if (m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo == null)
		{
			m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo = new List<BotGameAidBattleInfo>();
		}
		foreach (BotGameAidBattleInfo item in m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo)
		{
			if (item.UserId == p1 && item._0024hgb() == p2)
			{
				m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo.Remove(item);
				break;
			}
		}
		if (p3 != null)
		{
			BotGameAidBattleInfo botGameAidBattleInfo = new BotGameAidBattleInfo();
			botGameAidBattleInfo.UserId = p1;
			botGameAidBattleInfo.CharInfo = p3;
			m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo.Add(botGameAidBattleInfo);
			_0024esd();
		}
		m_battleInfoDs._0024wHd();
	}

	public List<BotGameAidBattleInfo> _0024fsd()
	{
		if (m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo == null)
		{
			return new List<BotGameAidBattleInfo>();
		}
		return m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo;
	}

	public void _0024Fsd(string p1, int p2, bool p3)
	{
		if (m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo == null)
		{
			return;
		}
		foreach (BotGameAidBattleInfo item in m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo)
		{
			if (item.UserId == p1 && item._0024hgb() == p2)
			{
				item.IsConfirm = p3;
				m_battleInfoDs._0024wHd();
				break;
			}
		}
	}

	public void _0024gsd()
	{
		if (m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo != null)
		{
			m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_botGameAidBattleInfo.Clear();
			m_battleInfoDs._0024wHd();
		}
	}

	public void _0024Gsd()
	{
		m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_battleType = BattleType.BattleType_None;
		for (int i = 0; i < m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_params.Length; i++)
		{
			m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_params[i] = 0;
		}
		m_battleInfoDs.m_battleInfo.m_battleProcessInfo.m_friendAidBattleInfo = null;
		_0024bsd(0);
		_0024Msd(0uL);
		m_battleInfoDs._0024wHd();
	}

	public List<int> _0024hsd()
	{
		return m_battleInfoDs.m_battleInfo.m_completedAchievementIds;
	}

	public void _0024Hsd(int p1)
	{
		if (!m_battleInfoDs.m_battleInfo.m_completedAchievementIds.Contains(p1))
		{
			m_battleInfoDs.m_battleInfo.m_completedAchievementIds.Add(p1);
			m_battleInfoDs._0024wHd();
		}
	}

	public bool _0024isd(int p1)
	{
		return m_battleInfoDs.m_battleInfo.m_completedAchievementIds.Contains(p1);
	}

	public void _0024Isd(int p1)
	{
		if (m_battleInfoDs.m_battleInfo.m_completedAchievementIds.Contains(p1))
		{
			m_battleInfoDs.m_battleInfo.m_completedAchievementIds.Remove(p1);
			m_battleInfoDs._0024wHd();
		}
	}

	public List<int> _0024jsd()
	{
		return m_battleInfoDs.m_battleInfo.m_gainedTreasureBoxIds;
	}

	public void _0024Jsd(int p1)
	{
		if (!m_battleInfoDs.m_battleInfo.m_gainedTreasureBoxIds.Contains(p1))
		{
			m_battleInfoDs.m_battleInfo.m_gainedTreasureBoxIds.Add(p1);
			m_battleInfoDs._0024wHd();
		}
	}

	public bool _0024ksd(int p1)
	{
		return m_battleInfoDs.m_battleInfo.m_gainedTreasureBoxIds.Contains(p1);
	}

	public void _0024Ksd(int p1)
	{
		if (m_battleInfoDs.m_battleInfo.m_gainedTreasureBoxIds.Contains(p1))
		{
			m_battleInfoDs.m_battleInfo.m_gainedTreasureBoxIds.Remove(p1);
			m_battleInfoDs._0024wHd();
		}
	}

	public BattleFormationArchiveInfo _0024lsd(BattleFormationArchiveType p1)
	{
		if (m_battleInfoDs.m_battleInfo.m_archType2Info.ContainsKey(p1))
		{
			return m_battleInfoDs.m_battleInfo.m_archType2Info.get_Item(p1);
		}
		return BattleFormationArchiveInfo.Empty;
	}

	public void _0024Lsd(BattleFormationArchiveType p1, IEnumerable<int> p2, int p3, IEnumerable<int> p4, IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> p5)
	{
		BattleFormationArchiveInfo battleFormationArchiveInfo = new BattleFormationArchiveInfo
		{
			m_archiveType = p1
		};
		if (p2 != null)
		{
			battleFormationArchiveInfo.m_formationCharIds.Clear();
			battleFormationArchiveInfo.m_formationCharIds.AddRange(p2);
		}
		if (p4 != null)
		{
			battleFormationArchiveInfo.m_forceActionOrderCharIds.Clear();
			battleFormationArchiveInfo.m_forceActionOrderCharIds.AddRange(p4);
		}
		battleFormationArchiveInfo.m_battleAssistId = p3;
		if (p5 != null)
		{
			battleFormationArchiveInfo.m_reforceItems.Clear();
			battleFormationArchiveInfo.m_reforceItems.AddRange(p5);
		}
		if (m_battleInfoDs.m_battleInfo.m_archType2Info.ContainsKey(p1))
		{
			m_battleInfoDs.m_battleInfo.m_archType2Info.set_Item(p1, battleFormationArchiveInfo);
		}
		else
		{
			m_battleInfoDs.m_battleInfo.m_archType2Info.Add(p1, battleFormationArchiveInfo);
		}
		m_battleInfoDs._0024wHd();
	}

	public ulong _0024msd()
	{
		return m_battleInfoDs.m_battleInfo.GameSessionId;
	}

	public void _0024Msd(ulong p1)
	{
		m_battleInfoDs.m_battleInfo.GameSessionId = p1;
		m_battleInfoDs._0024wHd();
	}

	private static BattleFormationArchiveType _0024utc(BattleType p1)
	{
		foreach (KeyValuePair<int, ConfigDataBattleTypeRelationshipWithBattleFormationArchiveType> item in ConfigDataLoader.Instance.GetAllConfigDataBattleTypeRelationshipWithBattleFormationArchiveType())
		{
			if (item.Value.BattleType == p1)
			{
				return item.Value.BattleFormationArchiveType;
			}
		}
		return BattleFormationArchiveType.BattleFormationArchiveType_None;
	}
}
