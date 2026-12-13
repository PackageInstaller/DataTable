using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectChallengeReportInfo
{
	[CompilerGenerated]
	private ulong _0024KQA;

	[CompilerGenerated]
	private ulong _0024lQA;

	[CompilerGenerated]
	private int _0024LQA;

	[CompilerGenerated]
	private SBSectPlayerSimpleInfo _0024mQA;

	[CompilerGenerated]
	private SBSectPlayerSimpleInfo _0024MQA;

	[CompilerGenerated]
	private bool _0024nQA;

	[CompilerGenerated]
	private DateTime _0024NQA;

	[CompilerGenerated]
	private DateTime _0024oQA;

	[CompilerGenerated]
	private bool _0024OQA;

	[CompilerGenerated]
	private int _0024pQA;

	[CompilerGenerated]
	private bool _0024PQA;

	[CompilerGenerated]
	private ulong _0024qQA;

	[CompilerGenerated]
	private List<SBSectChallengeReportCityInfo> _0024QQA;

	public ulong Id
	{
		[CompilerGenerated]
		get
		{
			return _0024KQA;
		}
		[CompilerGenerated]
		set
		{
			_0024KQA = value;
		}
	}

	public ulong ChallengeId
	{
		[CompilerGenerated]
		get
		{
			return _0024lQA;
		}
		[CompilerGenerated]
		set
		{
			_0024lQA = value;
		}
	}

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024LQA;
		}
		[CompilerGenerated]
		set
		{
			_0024LQA = value;
		}
	}

	public SBSectPlayerSimpleInfo AttackPlayer
	{
		[CompilerGenerated]
		get
		{
			return _0024mQA;
		}
		[CompilerGenerated]
		set
		{
			_0024mQA = value;
		}
	}

	public SBSectPlayerSimpleInfo DefencePlayer
	{
		[CompilerGenerated]
		get
		{
			return _0024MQA;
		}
		[CompilerGenerated]
		set
		{
			_0024MQA = value;
		}
	}

	public bool IsRobot
	{
		[CompilerGenerated]
		get
		{
			return _0024nQA;
		}
		[CompilerGenerated]
		set
		{
			_0024nQA = value;
		}
	}

	public DateTime BeginTime
	{
		[CompilerGenerated]
		get
		{
			return _0024NQA;
		}
		[CompilerGenerated]
		set
		{
			_0024NQA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024oQA;
		}
		[CompilerGenerated]
		set
		{
			_0024oQA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024OQA;
		}
		[CompilerGenerated]
		set
		{
			_0024OQA = value;
		}
	}

	public int ChangeForce
	{
		[CompilerGenerated]
		get
		{
			return _0024pQA;
		}
		[CompilerGenerated]
		set
		{
			_0024pQA = value;
		}
	}

	public bool IsRevenged
	{
		[CompilerGenerated]
		get
		{
			return _0024PQA;
		}
		[CompilerGenerated]
		set
		{
			_0024PQA = value;
		}
	}

	public ulong FromRevengeId
	{
		[CompilerGenerated]
		get
		{
			return _0024qQA;
		}
		[CompilerGenerated]
		set
		{
			_0024qQA = value;
		}
	}

	public List<SBSectChallengeReportCityInfo> CityReports
	{
		[CompilerGenerated]
		get
		{
			return _0024QQA;
		}
		[CompilerGenerated]
		set
		{
			_0024QQA = value;
		}
	}

	public bool _0024vlb(string _1)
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

	public string _0024Vlb(ulong _1, string _1)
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

	public SBSectChallengeReportRevengeState _0024wlb(string _1)
	{
		if (IsRobot)
		{
			return SBSectChallengeReportRevengeState.None;
		}
		if (_0024vlb(_1))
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
