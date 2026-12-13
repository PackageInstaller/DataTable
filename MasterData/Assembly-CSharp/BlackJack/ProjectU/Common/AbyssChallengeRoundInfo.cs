using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class AbyssChallengeRoundInfo : AbyssChallengeRoundGlobalInfo
{
	[CompilerGenerated]
	private bool _0024uX;

	[CompilerGenerated]
	private bool _0024UX;

	[CompilerGenerated]
	private List<CharSimpleInfo> _0024vX;

	[CompilerGenerated]
	private List<int> _0024VX;

	[CompilerGenerated]
	private int _0024wX;

	[CompilerGenerated]
	private List<int> _0024WX;

	[CompilerGenerated]
	private AbysslChallengeNewHardCompletedInfo _0024xX;

	[CompilerGenerated]
	private int _0024XX;

	[CompilerGenerated]
	private int _0024yX;

	[CompilerGenerated]
	private int _0024YX;

	[CompilerGenerated]
	private DateTime _0024zX;

	public bool FirstHalfPass
	{
		[CompilerGenerated]
		get
		{
			return _0024uX;
		}
		[CompilerGenerated]
		set
		{
			_0024uX = value;
		}
	}

	public bool FirstHalfRewardGet
	{
		[CompilerGenerated]
		get
		{
			return _0024UX;
		}
		[CompilerGenerated]
		set
		{
			_0024UX = value;
		}
	}

	public List<CharSimpleInfo> FirstHalfCharSimpleInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024vX;
		}
		[CompilerGenerated]
		set
		{
			_0024vX = value;
		}
	}

	public List<int> FirstHalfAchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024VX;
		}
		[CompilerGenerated]
		set
		{
			_0024VX = value;
		}
	}

	public int SecondTopDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024wX;
		}
		[CompilerGenerated]
		set
		{
			_0024wX = value;
		}
	}

	public List<int> SecondFormationCharIds
	{
		[CompilerGenerated]
		get
		{
			return _0024WX;
		}
		[CompilerGenerated]
		set
		{
			_0024WX = value;
		}
	}

	public AbysslChallengeNewHardCompletedInfo SecondCompetedInfo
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

	public int WeekSweepTimes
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

	public int TotalSweepTimes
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

	public int SweepRewardNum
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

	public DateTime NextWeeklyRefreshTime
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

	public AbyssChallengeRoundInfo()
	{
		FirstHalfCharSimpleInfos = new List<CharSimpleInfo>();
		FirstHalfAchievementIds = new List<int>();
		SecondFormationCharIds = new List<int>();
		SecondCompetedInfo = new AbysslChallengeNewHardCompletedInfo();
		NextWeeklyRefreshTime = DateTime.MinValue;
	}

	public ConfigDataAbysslChallengeHalfPartInfo _0024zdb()
	{
		return ConfigDataLoader.Instance.GetConfigDataAbysslChallengeHalfPartInfo(FirstHalfConfId);
	}

	public ConfigDataAbysslChallengeHalfPartInfo _0024Zdb()
	{
		return ConfigDataLoader.Instance.GetConfigDataAbysslChallengeHalfPartInfo(SecondHalfConfId);
	}
}
