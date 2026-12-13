using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using ProjectU.LogicComp.Comp.Base.ClimbTower;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSwordTowerClimbData
{
	private ClimbTowerSingleGameInfo m_curGameInfo;

	private string m_curGameUserId;

	private static XuanYuanSwordTowerClimbData m_instance;

	public static XuanYuanSwordTowerClimbData Instance
	{
		get
		{
			if (m_instance == null)
			{
				m_instance = new XuanYuanSwordTowerClimbData();
			}
			return m_instance;
		}
	}

	public ClimbTowerSingleGameInfo LastGameInfo
	{
		get
		{
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
			{
				return null;
			}
			if (m_curGameUserId != projectUPlayerContext.GamePlayer._0024ojD())
			{
				m_curGameInfo = null;
				return null;
			}
			IClimbTowerGame climbTowerGame = projectUPlayerContext.GamePlayer._0024EoD(TowerId);
			if (climbTowerGame == null && m_curGameInfo != null)
			{
				return m_curGameInfo;
			}
			return null;
		}
	}

	public int TowerId { get; set; }

	public int SelectDifficulty { get; set; }

	public List<int> SelectHeroIds { get; set; }

	public List<int> SelectRestrictIds { get; set; }

	public int LastUnlockDifficulty { get; private set; }

	public bool OpenedTowerResultUITask { get; set; }

	public int CurUnlockDifficulty
	{
		get
		{
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
			{
				return 0;
			}
			return projectUPlayerContext.GamePlayer._0024ooD(TowerId);
		}
	}

	public int LastTalentPoint { get; private set; }

	public int CurTalentPoint
	{
		get
		{
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
			{
				return 0;
			}
			return projectUPlayerContext.GamePlayer._0024QUd();
		}
	}

	public void StartedNewGame(int _1)
	{
		TowerId = _1;
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			ClimbTowerSingleGameInfo climbTowerSingleGameInfo = projectUPlayerContext.GamePlayer._0024EoD(_1)?.GetGameInfo();
			if (m_curGameInfo == null || m_curGameInfo != climbTowerSingleGameInfo)
			{
				m_curGameInfo = climbTowerSingleGameInfo;
				LastUnlockDifficulty = CurUnlockDifficulty;
				LastTalentPoint = CurTalentPoint;
				OpenedTowerResultUITask = false;
				m_curGameUserId = projectUPlayerContext.GamePlayer._0024ojD();
				ResetSelectDatas();
			}
		}
	}

	public bool IsLastGameComplete()
	{
		ClimbTowerSingleGameInfo lastGameInfo = LastGameInfo;
		if (lastGameInfo == null)
		{
			return false;
		}
		ClimbTowerEventInfo currEventInfo = lastGameInfo.CurrEventInfo;
		ConfigDataClimbTowerGameInfo configDataClimbTowerGameInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(lastGameInfo.TowerId);
		if (currEventInfo != null && currEventInfo.IsCompleted && configDataClimbTowerGameInfo != null && configDataClimbTowerGameInfo.EndPoint.Contains(lastGameInfo.CurrWayPointId))
		{
			return true;
		}
		return false;
	}

	public bool NeedHideEventDesc(int _1)
	{
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(_1);
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo2 = ((configDataClimbTowerEventInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(configDataClimbTowerEventInfo.HardMysteryShow));
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024EoD(TowerId) : null)?.GetGameInfo();
		if (configDataClimbTowerEventInfo == null || configDataClimbTowerEventInfo2 == null || climbTowerSingleGameInfo == null)
		{
			return false;
		}
		return climbTowerSingleGameInfo.Difficulty >= ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_ClimbTowerHideDescDifficulty);
	}

	public bool ChangeRestrictId(int _1)
	{
		if (SelectRestrictIds == null)
		{
			SelectRestrictIds = new List<int>();
		}
		bool flag = SelectRestrictIds.Contains(_1);
		int num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_ClimbTowerMaxLimitatorsCount);
		if (!flag && SelectRestrictIds.Count >= num)
		{
			return false;
		}
		if (flag)
		{
			SelectRestrictIds.Remove(_1);
		}
		else
		{
			SelectRestrictIds.Add(_1);
		}
		return true;
	}

	public void SetRestrictIds(List<int> _1)
	{
		if (_1 != null && SelectRestrictIds == null)
		{
			SelectRestrictIds = new List<int>();
		}
		if (SelectRestrictIds != null)
		{
			SelectRestrictIds.Clear();
		}
		if (_1 != null)
		{
			SelectRestrictIds.AddRange(_1);
		}
	}

	public void ResetSelectDatas()
	{
		SelectDifficulty = 0;
		if (SelectRestrictIds != null)
		{
			SelectRestrictIds.Clear();
		}
		if (SelectHeroIds != null)
		{
			SelectHeroIds.Clear();
		}
	}

	private XuanYuanSwordTowerClimbData()
	{
	}
}
