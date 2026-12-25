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
			if (m_curGameUserId != projectUPlayerContext.GamePlayer._0024qkD())
			{
				m_curGameInfo = null;
				return null;
			}
			IClimbTowerGame climbTowerGame = projectUPlayerContext.GamePlayer._0024GpD(TowerId);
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
			return projectUPlayerContext.GamePlayer._0024qpD(TowerId);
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
			return projectUPlayerContext.GamePlayer._0024SVd();
		}
	}

	public void StartedNewGame(int p1)
	{
		TowerId = p1;
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			ClimbTowerSingleGameInfo climbTowerSingleGameInfo = projectUPlayerContext.GamePlayer._0024GpD(p1)?.GetGameInfo();
			if (m_curGameInfo == null || m_curGameInfo != climbTowerSingleGameInfo)
			{
				m_curGameInfo = climbTowerSingleGameInfo;
				LastUnlockDifficulty = CurUnlockDifficulty;
				LastTalentPoint = CurTalentPoint;
				OpenedTowerResultUITask = false;
				m_curGameUserId = projectUPlayerContext.GamePlayer._0024qkD();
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

	public bool NeedHideEventDesc(int p1)
	{
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(p1);
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo2 = ((configDataClimbTowerEventInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(configDataClimbTowerEventInfo.HardMysteryShow));
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024GpD(TowerId) : null)?.GetGameInfo();
		if (configDataClimbTowerEventInfo == null || configDataClimbTowerEventInfo2 == null || climbTowerSingleGameInfo == null)
		{
			return false;
		}
		return climbTowerSingleGameInfo.Difficulty >= ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_ClimbTowerHideDescDifficulty);
	}

	public bool ChangeRestrictId(int p1)
	{
		if (SelectRestrictIds == null)
		{
			SelectRestrictIds = new List<int>();
		}
		bool flag = SelectRestrictIds.Contains(p1);
		int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_ClimbTowerMaxLimitatorsCount);
		if (!flag && SelectRestrictIds.Count >= num)
		{
			return false;
		}
		if (flag)
		{
			SelectRestrictIds.Remove(p1);
		}
		else
		{
			SelectRestrictIds.Add(p1);
		}
		return true;
	}

	public void SetRestrictIds(List<int> p1)
	{
		if (p1 != null && SelectRestrictIds == null)
		{
			SelectRestrictIds = new List<int>();
		}
		if (SelectRestrictIds != null)
		{
			SelectRestrictIds.Clear();
		}
		if (p1 != null)
		{
			SelectRestrictIds.AddRange(p1);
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
