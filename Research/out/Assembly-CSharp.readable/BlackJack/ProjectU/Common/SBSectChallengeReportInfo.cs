using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectChallengeReportInfo
{
	[CompilerGenerated]
	private ulong _0024DrA;

	[CompilerGenerated]
	private ulong _0024erA;

	[CompilerGenerated]
	private int _0024ErA;

	[CompilerGenerated]
	private SBSectPlayerSimpleInfo _0024frA;

	[CompilerGenerated]
	private SBSectPlayerSimpleInfo _0024FrA;

	[CompilerGenerated]
	private bool _0024grA;

	[CompilerGenerated]
	private DateTime _0024GrA;

	[CompilerGenerated]
	private DateTime _0024hrA;

	[CompilerGenerated]
	private bool _0024HrA;

	[CompilerGenerated]
	private int _0024irA;

	[CompilerGenerated]
	private bool _0024IrA;

	[CompilerGenerated]
	private ulong _0024jrA;

	[CompilerGenerated]
	private List<SBSectChallengeReportCityInfo> _0024JrA;

	public ulong Id
	{
		[CompilerGenerated]
		get
		{
			return _0024DrA;
		}
		[CompilerGenerated]
		set
		{
			_0024DrA = value;
		}
	}

	public ulong ChallengeId
	{
		[CompilerGenerated]
		get
		{
			return _0024erA;
		}
		[CompilerGenerated]
		set
		{
			_0024erA = value;
		}
	}

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024ErA;
		}
		[CompilerGenerated]
		set
		{
			_0024ErA = value;
		}
	}

	public SBSectPlayerSimpleInfo AttackPlayer
	{
		[CompilerGenerated]
		get
		{
			return _0024frA;
		}
		[CompilerGenerated]
		set
		{
			_0024frA = value;
		}
	}

	public SBSectPlayerSimpleInfo DefencePlayer
	{
		[CompilerGenerated]
		get
		{
			return _0024FrA;
		}
		[CompilerGenerated]
		set
		{
			_0024FrA = value;
		}
	}

	public bool IsRobot
	{
		[CompilerGenerated]
		get
		{
			return _0024grA;
		}
		[CompilerGenerated]
		set
		{
			_0024grA = value;
		}
	}

	public DateTime BeginTime
	{
		[CompilerGenerated]
		get
		{
			return _0024GrA;
		}
		[CompilerGenerated]
		set
		{
			_0024GrA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024hrA;
		}
		[CompilerGenerated]
		set
		{
			_0024hrA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024HrA;
		}
		[CompilerGenerated]
		set
		{
			_0024HrA = value;
		}
	}

	public int ChangeForce
	{
		[CompilerGenerated]
		get
		{
			return _0024irA;
		}
		[CompilerGenerated]
		set
		{
			_0024irA = value;
		}
	}

	public bool IsRevenged
	{
		[CompilerGenerated]
		get
		{
			return _0024IrA;
		}
		[CompilerGenerated]
		set
		{
			_0024IrA = value;
		}
	}

	public ulong FromRevengeId
	{
		[CompilerGenerated]
		get
		{
			return _0024jrA;
		}
		[CompilerGenerated]
		set
		{
			_0024jrA = value;
		}
	}

	public List<SBSectChallengeReportCityInfo> CityReports
	{
		[CompilerGenerated]
		get
		{
			return _0024JrA;
		}
		[CompilerGenerated]
		set
		{
			_0024JrA = value;
		}
	}

	public bool _0024bmb(string p1)
	{
		if (IsRobot)
		{
			return false;
		}
		if (FromRevengeId != 0)
		{
			return false;
		}
		if (p1 != DefencePlayer.UserId)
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

	public string _0024Bmb(ulong p1, string p2)
	{
		SBSectChallengeReportCityInfo sBSectChallengeReportCityInfo = CityReports.Find((SBSectChallengeReportCityInfo sBSectChallengeReportCityInfo2) => sBSectChallengeReportCityInfo2.BattleReportId == p1);
		if (sBSectChallengeReportCityInfo == null)
		{
			return string.Empty;
		}
		if ((p2 == AttackPlayer.UserId) ^ sBSectChallengeReportCityInfo.IsWin)
		{
			return DefencePlayer.UserId;
		}
		return AttackPlayer.UserId;
	}

	public SBSectChallengeReportRevengeState _0024cmb(string p1)
	{
		if (IsRobot)
		{
			return SBSectChallengeReportRevengeState.None;
		}
		if (_0024bmb(p1))
		{
			return SBSectChallengeReportRevengeState.CanRevenge;
		}
		if (IsRevenged)
		{
			return SBSectChallengeReportRevengeState.IsRevenged;
		}
		if (FromRevengeId != 0 && DefencePlayer.UserId == p1)
		{
			return SBSectChallengeReportRevengeState.BeRevenged;
		}
		return SBSectChallengeReportRevengeState.None;
	}
}
