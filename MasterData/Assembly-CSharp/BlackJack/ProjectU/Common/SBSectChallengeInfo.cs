using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectChallengeInfo
{
	[CompilerGenerated]
	private ulong _0024cPA;

	[CompilerGenerated]
	private SBSectDefenceInfo _0024CPA;

	[CompilerGenerated]
	private SBSectDefencePlayerSummaryInfo _0024dPA;

	[CompilerGenerated]
	private SBSectChallengeStatus _0024DPA;

	[CompilerGenerated]
	private DateTime _0024ePA;

	[CompilerGenerated]
	private int _0024EPA;

	[CompilerGenerated]
	private int _0024fPA;

	[CompilerGenerated]
	private ulong _0024FPA;

	[CompilerGenerated]
	private int _0024gPA;

	[CompilerGenerated]
	private int _0024GPA;

	[CompilerGenerated]
	private int _0024hPA;

	public HashSet<int> DeadCharIds = new HashSet<int>();

	public Dictionary<int, SBSectCityChallengeInfo> CityChallengeInfos = new Dictionary<int, SBSectCityChallengeInfo>();

	public List<BagItem> RewardRecords = new List<BagItem>();

	public ulong InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024cPA;
		}
		[CompilerGenerated]
		set
		{
			_0024cPA = value;
		}
	}

	public SBSectDefenceInfo DefenderInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024CPA;
		}
		[CompilerGenerated]
		set
		{
			_0024CPA = value;
		}
	}

	public SBSectDefencePlayerSummaryInfo DefenderSummaryInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024dPA;
		}
		[CompilerGenerated]
		set
		{
			_0024dPA = value;
		}
	}

	public SBSectChallengeStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024DPA;
		}
		[CompilerGenerated]
		set
		{
			_0024DPA = value;
		}
	}

	public DateTime StatusTimeoutTime
	{
		[CompilerGenerated]
		get
		{
			return _0024ePA;
		}
		[CompilerGenerated]
		set
		{
			_0024ePA = value;
		}
	}

	public int MyForce
	{
		[CompilerGenerated]
		get
		{
			return _0024EPA;
		}
		[CompilerGenerated]
		set
		{
			_0024EPA = value;
		}
	}

	public int OtherForce
	{
		[CompilerGenerated]
		get
		{
			return _0024fPA;
		}
		[CompilerGenerated]
		set
		{
			_0024fPA = value;
		}
	}

	public ulong FromRevengeId
	{
		[CompilerGenerated]
		get
		{
			return _0024FPA;
		}
		[CompilerGenerated]
		set
		{
			_0024FPA = value;
		}
	}

	public int BattleTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024gPA;
		}
		[CompilerGenerated]
		set
		{
			_0024gPA = value;
		}
	}

	public int GetTotalMorale
	{
		[CompilerGenerated]
		get
		{
			return _0024GPA;
		}
		[CompilerGenerated]
		set
		{
			_0024GPA = value;
		}
	}

	public int GetTotalReputation
	{
		[CompilerGenerated]
		get
		{
			return _0024hPA;
		}
		[CompilerGenerated]
		set
		{
			_0024hPA = value;
		}
	}

	public SBSectChallengeTimeoutInfo _0024Qlb()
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
