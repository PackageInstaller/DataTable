using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class AbyssChallengeRoundInfo : AbyssChallengeRoundGlobalInfo
{
	[CompilerGenerated]
	private bool _0024Ny;

	[CompilerGenerated]
	private bool _0024oy;

	[CompilerGenerated]
	private List<CharSimpleInfo> _0024Oy;

	[CompilerGenerated]
	private List<int> _0024py;

	[CompilerGenerated]
	private int _0024Py;

	[CompilerGenerated]
	private List<int> _0024qy;

	[CompilerGenerated]
	private AbysslChallengeNewHardCompletedInfo _0024Qy;

	[CompilerGenerated]
	private int _0024ry;

	[CompilerGenerated]
	private int _0024Ry;

	[CompilerGenerated]
	private int _0024sy;

	[CompilerGenerated]
	private DateTime _0024Sy;

	public bool FirstHalfPass
	{
		[CompilerGenerated]
		get
		{
			return _0024Ny;
		}
		[CompilerGenerated]
		set
		{
			_0024Ny = value;
		}
	}

	public bool FirstHalfRewardGet
	{
		[CompilerGenerated]
		get
		{
			return _0024oy;
		}
		[CompilerGenerated]
		set
		{
			_0024oy = value;
		}
	}

	public List<CharSimpleInfo> FirstHalfCharSimpleInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024Oy;
		}
		[CompilerGenerated]
		set
		{
			_0024Oy = value;
		}
	}

	public List<int> FirstHalfAchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024py;
		}
		[CompilerGenerated]
		set
		{
			_0024py = value;
		}
	}

	public int SecondTopDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024Py;
		}
		[CompilerGenerated]
		set
		{
			_0024Py = value;
		}
	}

	public List<int> SecondFormationCharIds
	{
		[CompilerGenerated]
		get
		{
			return _0024qy;
		}
		[CompilerGenerated]
		set
		{
			_0024qy = value;
		}
	}

	public AbysslChallengeNewHardCompletedInfo SecondCompetedInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024Qy;
		}
		[CompilerGenerated]
		set
		{
			_0024Qy = value;
		}
	}

	public int WeekSweepTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024ry;
		}
		[CompilerGenerated]
		set
		{
			_0024ry = value;
		}
	}

	public int TotalSweepTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024Ry;
		}
		[CompilerGenerated]
		set
		{
			_0024Ry = value;
		}
	}

	public int SweepRewardNum
	{
		[CompilerGenerated]
		get
		{
			return _0024sy;
		}
		[CompilerGenerated]
		set
		{
			_0024sy = value;
		}
	}

	public DateTime NextWeeklyRefreshTime
	{
		[CompilerGenerated]
		get
		{
			return _0024Sy;
		}
		[CompilerGenerated]
		set
		{
			_0024Sy = value;
		}
	}

	public AbyssChallengeRoundInfo()
	{
		FirstHalfCharSimpleInfos = new List<CharSimpleInfo>();
		FirstHalfAchievementIds = new List<int>();
		SecondFormationCharIds = new List<int>();
		SecondCompetedInfo = new AbysslChallengeNewHardCompletedInfo();
		NextWeeklyRefreshTime = DateTime.MinValue;
	}

	public ConfigDataAbysslChallengeHalfPartInfo _0024geb()
	{
		return ConfigDataLoader.Instance.GetConfigDataAbysslChallengeHalfPartInfo(FirstHalfConfId);
	}

	public ConfigDataAbysslChallengeHalfPartInfo _0024Geb()
	{
		return ConfigDataLoader.Instance.GetConfigDataAbysslChallengeHalfPartInfo(SecondHalfConfId);
	}
}
