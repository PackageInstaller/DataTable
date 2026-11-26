using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class EndlessCultTrial : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__activityId;

	private uint? __pbn__historyTrailStage;

	private ulong? __pbn__endlessMaxScore;

	private uint? __pbn__endlessMaxWave;

	private uint? __pbn__rankPermyriadMax;

	[ProtoMember(1, Name = "activity_id")]
	public uint activityId
	{
		get
		{
			return __pbn__activityId.GetValueOrDefault();
		}
		set
		{
			__pbn__activityId = value;
		}
	}

	[ProtoMember(2, Name = "history_trail_stage")]
	public uint historyTrailStage
	{
		get
		{
			return __pbn__historyTrailStage.GetValueOrDefault();
		}
		set
		{
			__pbn__historyTrailStage = value;
		}
	}

	[ProtoMember(3, Name = "archive")]
	public List<CultTrialArchive> archives { get; } = new List<CultTrialArchive>();

	[ProtoMember(4, Name = "endless_max_score")]
	public ulong endlessMaxScore
	{
		get
		{
			return __pbn__endlessMaxScore.GetValueOrDefault();
		}
		set
		{
			__pbn__endlessMaxScore = value;
		}
	}

	[ProtoMember(5, Name = "endless_max_wave")]
	public uint endlessMaxWave
	{
		get
		{
			return __pbn__endlessMaxWave.GetValueOrDefault();
		}
		set
		{
			__pbn__endlessMaxWave = value;
		}
	}

	[ProtoMember(6, Name = "rank_permyriad_max")]
	public uint rankPermyriadMax
	{
		get
		{
			return __pbn__rankPermyriadMax.GetValueOrDefault();
		}
		set
		{
			__pbn__rankPermyriadMax = value;
		}
	}

	[ProtoMember(7, Name = "trails")]
	public List<GrowUpTrailData> trails { get; } = new List<GrowUpTrailData>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetActivityId(uint activityId)
	{
		if (!ProtoPoolBase.CheckDefault(activityId))
		{
			this.activityId = activityId;
		}
	}

	public bool ShouldSerializeActivityId()
	{
		return __pbn__activityId.HasValue;
	}

	public void ResetActivityId()
	{
		__pbn__activityId = null;
	}

	public void SetHistoryTrailStage(uint historyTrailStage)
	{
		if (!ProtoPoolBase.CheckDefault(historyTrailStage))
		{
			this.historyTrailStage = historyTrailStage;
		}
	}

	public bool ShouldSerializeHistoryTrailStage()
	{
		return __pbn__historyTrailStage.HasValue;
	}

	public void ResetHistoryTrailStage()
	{
		__pbn__historyTrailStage = null;
	}

	public void SetEndlessMaxScore(ulong endlessMaxScore)
	{
		if (!ProtoPoolBase.CheckDefault(endlessMaxScore))
		{
			this.endlessMaxScore = endlessMaxScore;
		}
	}

	public bool ShouldSerializeEndlessMaxScore()
	{
		return __pbn__endlessMaxScore.HasValue;
	}

	public void ResetEndlessMaxScore()
	{
		__pbn__endlessMaxScore = null;
	}

	public void SetEndlessMaxWave(uint endlessMaxWave)
	{
		if (!ProtoPoolBase.CheckDefault(endlessMaxWave))
		{
			this.endlessMaxWave = endlessMaxWave;
		}
	}

	public bool ShouldSerializeEndlessMaxWave()
	{
		return __pbn__endlessMaxWave.HasValue;
	}

	public void ResetEndlessMaxWave()
	{
		__pbn__endlessMaxWave = null;
	}

	public void SetRankPermyriadMax(uint rankPermyriadMax)
	{
		if (!ProtoPoolBase.CheckDefault(rankPermyriadMax))
		{
			this.rankPermyriadMax = rankPermyriadMax;
		}
	}

	public bool ShouldSerializeRankPermyriadMax()
	{
		return __pbn__rankPermyriadMax.HasValue;
	}

	public void ResetRankPermyriadMax()
	{
		__pbn__rankPermyriadMax = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetActivityId();
		ResetHistoryTrailStage();
		foreach (CultTrialArchive archive in archives)
		{
			if (archive != null)
			{
				ProtoFactory.Recycle(archive);
			}
		}
		archives.Clear();
		ResetEndlessMaxScore();
		ResetEndlessMaxWave();
		ResetRankPermyriadMax();
		foreach (GrowUpTrailData trail in trails)
		{
			if (trail != null)
			{
				ProtoFactory.Recycle(trail);
			}
		}
		trails.Clear();
	}
}
