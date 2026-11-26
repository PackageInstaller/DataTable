using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CommonMatchRank : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public enum MatchRankMode
	{
		[ProtoEnum(Name = "KIBODUEL_ARENA")]
		KiboduelArena = 1
	}

	private IExtension __pbn__extensionData;

	private uint? __pbn__mode;

	private long? __pbn__points;

	private uint? __pbn__rank;

	private uint? __pbn__season;

	private uint? __pbn__historyMaxRank;

	private uint? __pbn__streak;

	private long? __pbn__totalPoint;

	private byte[] __pbn__extend;

	[ProtoMember(1, Name = "mode")]
	public uint mode
	{
		get
		{
			return __pbn__mode.GetValueOrDefault();
		}
		set
		{
			__pbn__mode = value;
		}
	}

	[ProtoMember(2, Name = "points")]
	public long points
	{
		get
		{
			return __pbn__points.GetValueOrDefault();
		}
		set
		{
			__pbn__points = value;
		}
	}

	[ProtoMember(3, Name = "rank")]
	public uint rank
	{
		get
		{
			return __pbn__rank.GetValueOrDefault();
		}
		set
		{
			__pbn__rank = value;
		}
	}

	[ProtoMember(4, Name = "season")]
	public uint season
	{
		get
		{
			return __pbn__season.GetValueOrDefault();
		}
		set
		{
			__pbn__season = value;
		}
	}

	[ProtoMember(5, Name = "history_max_rank")]
	public uint historyMaxRank
	{
		get
		{
			return __pbn__historyMaxRank.GetValueOrDefault();
		}
		set
		{
			__pbn__historyMaxRank = value;
		}
	}

	[ProtoMember(6, Name = "streak")]
	public uint streak
	{
		get
		{
			return __pbn__streak.GetValueOrDefault();
		}
		set
		{
			__pbn__streak = value;
		}
	}

	[ProtoMember(7, Name = "rewarded_rank")]
	public uint[] rewardedRanks { get; set; }

	[ProtoMember(8, Name = "total_point")]
	public long totalPoint
	{
		get
		{
			return __pbn__totalPoint.GetValueOrDefault();
		}
		set
		{
			__pbn__totalPoint = value;
		}
	}

	[ProtoMember(9, Name = "extend")]
	public byte[] extend
	{
		get
		{
			return __pbn__extend;
		}
		set
		{
			__pbn__extend = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMode(uint mode)
	{
		if (!ProtoPoolBase.CheckDefault(mode))
		{
			this.mode = mode;
		}
	}

	public bool ShouldSerializeMode()
	{
		return __pbn__mode.HasValue;
	}

	public void ResetMode()
	{
		__pbn__mode = null;
	}

	public void SetPoints(long points)
	{
		if (!ProtoPoolBase.CheckDefault(points))
		{
			this.points = points;
		}
	}

	public bool ShouldSerializePoints()
	{
		return __pbn__points.HasValue;
	}

	public void ResetPoints()
	{
		__pbn__points = null;
	}

	public void SetRank(uint rank)
	{
		if (!ProtoPoolBase.CheckDefault(rank))
		{
			this.rank = rank;
		}
	}

	public bool ShouldSerializeRank()
	{
		return __pbn__rank.HasValue;
	}

	public void ResetRank()
	{
		__pbn__rank = null;
	}

	public void SetSeason(uint season)
	{
		if (!ProtoPoolBase.CheckDefault(season))
		{
			this.season = season;
		}
	}

	public bool ShouldSerializeSeason()
	{
		return __pbn__season.HasValue;
	}

	public void ResetSeason()
	{
		__pbn__season = null;
	}

	public void SetHistoryMaxRank(uint historyMaxRank)
	{
		if (!ProtoPoolBase.CheckDefault(historyMaxRank))
		{
			this.historyMaxRank = historyMaxRank;
		}
	}

	public bool ShouldSerializeHistoryMaxRank()
	{
		return __pbn__historyMaxRank.HasValue;
	}

	public void ResetHistoryMaxRank()
	{
		__pbn__historyMaxRank = null;
	}

	public void SetStreak(uint streak)
	{
		if (!ProtoPoolBase.CheckDefault(streak))
		{
			this.streak = streak;
		}
	}

	public bool ShouldSerializeStreak()
	{
		return __pbn__streak.HasValue;
	}

	public void ResetStreak()
	{
		__pbn__streak = null;
	}

	public void SetTotalPoint(long totalPoint)
	{
		if (!ProtoPoolBase.CheckDefault(totalPoint))
		{
			this.totalPoint = totalPoint;
		}
	}

	public bool ShouldSerializeTotalPoint()
	{
		return __pbn__totalPoint.HasValue;
	}

	public void ResetTotalPoint()
	{
		__pbn__totalPoint = null;
	}

	public void SetExtend(byte[] extend)
	{
		if (!ProtoPoolBase.CheckDefault(extend))
		{
			this.extend = extend;
		}
	}

	public bool ShouldSerializeExtend()
	{
		return __pbn__extend != null;
	}

	public void ResetExtend()
	{
		__pbn__extend = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMode();
		ResetPoints();
		ResetRank();
		ResetSeason();
		ResetHistoryMaxRank();
		ResetStreak();
		rewardedRanks = null;
		ResetTotalPoint();
		ResetExtend();
	}
}
