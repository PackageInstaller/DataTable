using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectChallengeInfo
{
	[CompilerGenerated]
	private ulong _0024FQA;

	[CompilerGenerated]
	private SBSectDefenceInfo _0024gQA;

	[CompilerGenerated]
	private SBSectDefencePlayerSummaryInfo _0024GQA;

	[CompilerGenerated]
	private SBSectChallengeStatus _0024hQA;

	[CompilerGenerated]
	private DateTime _0024HQA;

	[CompilerGenerated]
	private int _0024iQA;

	[CompilerGenerated]
	private int _0024IQA;

	[CompilerGenerated]
	private ulong _0024jQA;

	[CompilerGenerated]
	private int _0024JQA;

	[CompilerGenerated]
	private int _0024kQA;

	[CompilerGenerated]
	private int _0024KQA;

	public HashSet<int> DeadCharIds = new HashSet<int>();

	public Dictionary<int, SBSectCityChallengeInfo> CityChallengeInfos = new Dictionary<int, SBSectCityChallengeInfo>();

	public List<BagItem> RewardRecords = new List<BagItem>();

	public ulong InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024FQA;
		}
		[CompilerGenerated]
		set
		{
			_0024FQA = value;
		}
	}

	public SBSectDefenceInfo DefenderInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024gQA;
		}
		[CompilerGenerated]
		set
		{
			_0024gQA = value;
		}
	}

	public SBSectDefencePlayerSummaryInfo DefenderSummaryInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024GQA;
		}
		[CompilerGenerated]
		set
		{
			_0024GQA = value;
		}
	}

	public SBSectChallengeStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024hQA;
		}
		[CompilerGenerated]
		set
		{
			_0024hQA = value;
		}
	}

	public DateTime StatusTimeoutTime
	{
		[CompilerGenerated]
		get
		{
			return _0024HQA;
		}
		[CompilerGenerated]
		set
		{
			_0024HQA = value;
		}
	}

	public int MyForce
	{
		[CompilerGenerated]
		get
		{
			return _0024iQA;
		}
		[CompilerGenerated]
		set
		{
			_0024iQA = value;
		}
	}

	public int OtherForce
	{
		[CompilerGenerated]
		get
		{
			return _0024IQA;
		}
		[CompilerGenerated]
		set
		{
			_0024IQA = value;
		}
	}

	public ulong FromRevengeId
	{
		[CompilerGenerated]
		get
		{
			return _0024jQA;
		}
		[CompilerGenerated]
		set
		{
			_0024jQA = value;
		}
	}

	public int BattleTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024JQA;
		}
		[CompilerGenerated]
		set
		{
			_0024JQA = value;
		}
	}

	public int GetTotalMorale
	{
		[CompilerGenerated]
		get
		{
			return _0024kQA;
		}
		[CompilerGenerated]
		set
		{
			_0024kQA = value;
		}
	}

	public int GetTotalReputation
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

	public SBSectChallengeTimeoutInfo _0024amb()
	{
		return new SBSectChallengeTimeoutInfo
		{
			InstanceId = InstanceId,
			DefenceUserId = DefenderInfo.PlayerInfo.UserId,
			IsDefenceRobot = DefenderInfo.PlayerInfo.IsRobot,
			ChallengeEndTime = StatusTimeoutTime,
			MyForce = MyForce,
			OtherForce = OtherForce,
			FromRevengeId = FromRevengeId,
			GetTotalMorale = GetTotalMorale
		};
	}
}
