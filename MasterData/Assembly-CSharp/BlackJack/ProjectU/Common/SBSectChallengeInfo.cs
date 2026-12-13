using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectChallengeInfo
{
	[CompilerGenerated]
	private ulong _0024MqA;

	[CompilerGenerated]
	private SBSectDefenceInfo _0024nqA;

	[CompilerGenerated]
	private SBSectDefencePlayerSummaryInfo _0024NqA;

	[CompilerGenerated]
	private SBSectChallengeStatus _0024oqA;

	[CompilerGenerated]
	private DateTime _0024OqA;

	[CompilerGenerated]
	private int _0024pqA;

	[CompilerGenerated]
	private int _0024PqA;

	[CompilerGenerated]
	private ulong _0024qqA;

	[CompilerGenerated]
	private int _0024QqA;

	[CompilerGenerated]
	private int _0024rqA;

	[CompilerGenerated]
	private int _0024RqA;

	public HashSet<int> DeadCharIds = new HashSet<int>();

	public Dictionary<int, SBSectCityChallengeInfo> CityChallengeInfos = new Dictionary<int, SBSectCityChallengeInfo>();

	public List<BagItem> RewardRecords = new List<BagItem>();

	public ulong InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024MqA;
		}
		[CompilerGenerated]
		set
		{
			_0024MqA = value;
		}
	}

	public SBSectDefenceInfo DefenderInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024nqA;
		}
		[CompilerGenerated]
		set
		{
			_0024nqA = value;
		}
	}

	public SBSectDefencePlayerSummaryInfo DefenderSummaryInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024NqA;
		}
		[CompilerGenerated]
		set
		{
			_0024NqA = value;
		}
	}

	public SBSectChallengeStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024oqA;
		}
		[CompilerGenerated]
		set
		{
			_0024oqA = value;
		}
	}

	public DateTime StatusTimeoutTime
	{
		[CompilerGenerated]
		get
		{
			return _0024OqA;
		}
		[CompilerGenerated]
		set
		{
			_0024OqA = value;
		}
	}

	public int MyForce
	{
		[CompilerGenerated]
		get
		{
			return _0024pqA;
		}
		[CompilerGenerated]
		set
		{
			_0024pqA = value;
		}
	}

	public int OtherForce
	{
		[CompilerGenerated]
		get
		{
			return _0024PqA;
		}
		[CompilerGenerated]
		set
		{
			_0024PqA = value;
		}
	}

	public ulong FromRevengeId
	{
		[CompilerGenerated]
		get
		{
			return _0024qqA;
		}
		[CompilerGenerated]
		set
		{
			_0024qqA = value;
		}
	}

	public int BattleTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024QqA;
		}
		[CompilerGenerated]
		set
		{
			_0024QqA = value;
		}
	}

	public int GetTotalMorale
	{
		[CompilerGenerated]
		get
		{
			return _0024rqA;
		}
		[CompilerGenerated]
		set
		{
			_0024rqA = value;
		}
	}

	public int GetTotalReputation
	{
		[CompilerGenerated]
		get
		{
			return _0024RqA;
		}
		[CompilerGenerated]
		set
		{
			_0024RqA = value;
		}
	}

	public SBSectChallengeTimeoutInfo _0024ulb()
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
