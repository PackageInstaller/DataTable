using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class AbyssChallengeRoundInfo : AbyssChallengeRoundGlobalInfo
{
	[CompilerGenerated]
	private bool _0024xX;

	[CompilerGenerated]
	private bool _0024XX;

	[CompilerGenerated]
	private List<CharSimpleInfo> _0024yX;

	[CompilerGenerated]
	private List<int> _0024YX;

	[CompilerGenerated]
	private int _0024zX;

	[CompilerGenerated]
	private List<int> _0024ZX;

	[CompilerGenerated]
	private AbysslChallengeNewHardCompletedInfo _0024ay;

	[CompilerGenerated]
	private int _0024Ay;

	[CompilerGenerated]
	private int _0024by;

	[CompilerGenerated]
	private int _0024By;

	[CompilerGenerated]
	private DateTime _0024cy;

	public bool FirstHalfPass
	{
		[CompilerGenerated]
		get
		{
			return _0024xX;
		}
		[CompilerGenerated]
		set
		{
			_0024xX = value;
		}
	}

	public bool FirstHalfRewardGet
	{
		[CompilerGenerated]
		get
		{
			return _0024XX;
		}
		[CompilerGenerated]
		set
		{
			_0024XX = value;
		}
	}

	public List<CharSimpleInfo> FirstHalfCharSimpleInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024yX;
		}
		[CompilerGenerated]
		set
		{
			_0024yX = value;
		}
	}

	public List<int> FirstHalfAchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024YX;
		}
		[CompilerGenerated]
		set
		{
			_0024YX = value;
		}
	}

	public int SecondTopDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024zX;
		}
		[CompilerGenerated]
		set
		{
			_0024zX = value;
		}
	}

	public List<int> SecondFormationCharIds
	{
		[CompilerGenerated]
		get
		{
			return _0024ZX;
		}
		[CompilerGenerated]
		set
		{
			_0024ZX = value;
		}
	}

	public AbysslChallengeNewHardCompletedInfo SecondCompetedInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024ay;
		}
		[CompilerGenerated]
		set
		{
			_0024ay = value;
		}
	}

	public int WeekSweepTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024Ay;
		}
		[CompilerGenerated]
		set
		{
			_0024Ay = value;
		}
	}

	public int TotalSweepTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024by;
		}
		[CompilerGenerated]
		set
		{
			_0024by = value;
		}
	}

	public int SweepRewardNum
	{
		[CompilerGenerated]
		get
		{
			return _0024By;
		}
		[CompilerGenerated]
		set
		{
			_0024By = value;
		}
	}

	public DateTime NextWeeklyRefreshTime
	{
		[CompilerGenerated]
		get
		{
			return _0024cy;
		}
		[CompilerGenerated]
		set
		{
			_0024cy = value;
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

	public ConfigDataAbysslChallengeHalfPartInfo _0024ADb()
	{
		return ConfigDataLoader.Instance.GetConfigDataAbysslChallengeHalfPartInfo(FirstHalfConfId);
	}

	public ConfigDataAbysslChallengeHalfPartInfo _0024bDb()
	{
		return ConfigDataLoader.Instance.GetConfigDataAbysslChallengeHalfPartInfo(SecondHalfConfId);
	}
}
