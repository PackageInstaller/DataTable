using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCKiboDuelArenaCompetitionSeasonSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__season;

	private long? __pbn__startTime;

	private long? __pbn__endTime;

	private bool? __pbn__isNewSeason;

	[ProtoMember(1, Name = "season")]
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

	[ProtoMember(2, Name = "start_time")]
	public long startTime
	{
		get
		{
			return __pbn__startTime.GetValueOrDefault();
		}
		set
		{
			__pbn__startTime = value;
		}
	}

	[ProtoMember(3, Name = "end_time")]
	public long endTime
	{
		get
		{
			return __pbn__endTime.GetValueOrDefault();
		}
		set
		{
			__pbn__endTime = value;
		}
	}

	[ProtoMember(4, Name = "is_new_season")]
	public bool isNewSeason
	{
		get
		{
			return __pbn__isNewSeason == true;
		}
		set
		{
			__pbn__isNewSeason = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetStartTime(long startTime)
	{
		if (!ProtoPoolBase.CheckDefault(startTime))
		{
			this.startTime = startTime;
		}
	}

	public bool ShouldSerializeStartTime()
	{
		return __pbn__startTime.HasValue;
	}

	public void ResetStartTime()
	{
		__pbn__startTime = null;
	}

	public void SetEndTime(long endTime)
	{
		if (!ProtoPoolBase.CheckDefault(endTime))
		{
			this.endTime = endTime;
		}
	}

	public bool ShouldSerializeEndTime()
	{
		return __pbn__endTime.HasValue;
	}

	public void ResetEndTime()
	{
		__pbn__endTime = null;
	}

	public void SetIsNewSeason(bool isNewSeason)
	{
		if (!ProtoPoolBase.CheckDefault(isNewSeason))
		{
			this.isNewSeason = isNewSeason;
		}
	}

	public bool ShouldSerializeIsNewSeason()
	{
		return __pbn__isNewSeason.HasValue;
	}

	public void ResetIsNewSeason()
	{
		__pbn__isNewSeason = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSeason();
		ResetStartTime();
		ResetEndTime();
		ResetIsNewSeason();
	}
}
