using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectChallengeReportInfo
{
	[CompilerGenerated]
	private ulong _0024aqA;

	[CompilerGenerated]
	private ulong _0024AqA;

	[CompilerGenerated]
	private int _0024bqA;

	[CompilerGenerated]
	private SBSectPlayerSimpleInfo _0024BqA;

	[CompilerGenerated]
	private SBSectPlayerSimpleInfo _0024cqA;

	[CompilerGenerated]
	private bool _0024CqA;

	[CompilerGenerated]
	private DateTime _0024dqA;

	[CompilerGenerated]
	private DateTime _0024DqA;

	[CompilerGenerated]
	private bool _0024eqA;

	[CompilerGenerated]
	private int _0024EqA;

	[CompilerGenerated]
	private bool _0024fqA;

	[CompilerGenerated]
	private ulong _0024FqA;

	[CompilerGenerated]
	private List<SBSectChallengeReportCityInfo> _0024gqA;

	public ulong Id
	{
		[CompilerGenerated]
		get
		{
			return _0024aqA;
		}
		[CompilerGenerated]
		set
		{
			_0024aqA = value;
		}
	}

	public ulong ChallengeId
	{
		[CompilerGenerated]
		get
		{
			return _0024AqA;
		}
		[CompilerGenerated]
		set
		{
			_0024AqA = value;
		}
	}

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024bqA;
		}
		[CompilerGenerated]
		set
		{
			_0024bqA = value;
		}
	}

	public SBSectPlayerSimpleInfo AttackPlayer
	{
		[CompilerGenerated]
		get
		{
			return _0024BqA;
		}
		[CompilerGenerated]
		set
		{
			_0024BqA = value;
		}
	}

	public SBSectPlayerSimpleInfo DefencePlayer
	{
		[CompilerGenerated]
		get
		{
			return _0024cqA;
		}
		[CompilerGenerated]
		set
		{
			_0024cqA = value;
		}
	}

	public bool IsRobot
	{
		[CompilerGenerated]
		get
		{
			return _0024CqA;
		}
		[CompilerGenerated]
		set
		{
			_0024CqA = value;
		}
	}

	public DateTime BeginTime
	{
		[CompilerGenerated]
		get
		{
			return _0024dqA;
		}
		[CompilerGenerated]
		set
		{
			_0024dqA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024DqA;
		}
		[CompilerGenerated]
		set
		{
			_0024DqA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024eqA;
		}
		[CompilerGenerated]
		set
		{
			_0024eqA = value;
		}
	}

	public int ChangeForce
	{
		[CompilerGenerated]
		get
		{
			return _0024EqA;
		}
		[CompilerGenerated]
		set
		{
			_0024EqA = value;
		}
	}

	public bool IsRevenged
	{
		[CompilerGenerated]
		get
		{
			return _0024fqA;
		}
		[CompilerGenerated]
		set
		{
			_0024fqA = value;
		}
	}

	public ulong FromRevengeId
	{
		[CompilerGenerated]
		get
		{
			return _0024FqA;
		}
		[CompilerGenerated]
		set
		{
			_0024FqA = value;
		}
	}

	public List<SBSectChallengeReportCityInfo> CityReports
	{
		[CompilerGenerated]
		get
		{
			return _0024gqA;
		}
		[CompilerGenerated]
		set
		{
			_0024gqA = value;
		}
	}

	public bool _0024Rlb(string _1)
	{
		if (IsRobot)
		{
			return false;
		}
		if (FromRevengeId != 0)
		{
			return false;
		}
		if (_1 != DefencePlayer.UserId)
		{
			return false;
		}
		if (IsWin)
		{
			return false;
		}
		if (IsRevenged)
		{
			return false;
		}
		return true;
	}

	public string _0024slb(ulong _1, string _1)
	{
		SBSectChallengeReportCityInfo sBSectChallengeReportCityInfo = CityReports.Find((SBSectChallengeReportCityInfo sBSectChallengeReportCityInfo2) => sBSectChallengeReportCityInfo2.BattleReportId == _1);
		if (sBSectChallengeReportCityInfo == null)
		{
			return string.Empty;
		}
		if ((_1 == AttackPlayer.UserId) ^ sBSectChallengeReportCityInfo.IsWin)
		{
			return DefencePlayer.UserId;
		}
		return AttackPlayer.UserId;
	}

	public SBSectChallengeReportRevengeState _0024Slb(string _1)
	{
		if (IsRobot)
		{
			return SBSectChallengeReportRevengeState.None;
		}
		if (_0024Rlb(_1))
		{
			return SBSectChallengeReportRevengeState.CanRevenge;
		}
		if (IsRevenged)
		{
			return SBSectChallengeReportRevengeState.IsRevenged;
		}
		if (FromRevengeId != 0 && DefencePlayer.UserId == _1)
		{
			return SBSectChallengeReportRevengeState.BeRevenged;
		}
		return SBSectChallengeReportRevengeState.None;
	}
}
