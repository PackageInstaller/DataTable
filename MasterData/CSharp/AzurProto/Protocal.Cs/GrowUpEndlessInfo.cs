using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpEndlessInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__rankId;

	private uint? __pbn__bestTime;

	private ulong? __pbn__bestScore;

	[ProtoMember(1, Name = "rank_id")]
	public uint rankId
	{
		get
		{
			return __pbn__rankId.GetValueOrDefault();
		}
		set
		{
			__pbn__rankId = value;
		}
	}

	[ProtoMember(2, Name = "best_time")]
	public uint bestTime
	{
		get
		{
			return __pbn__bestTime.GetValueOrDefault();
		}
		set
		{
			__pbn__bestTime = value;
		}
	}

	[ProtoMember(3, Name = "best_score")]
	public ulong bestScore
	{
		get
		{
			return __pbn__bestScore.GetValueOrDefault();
		}
		set
		{
			__pbn__bestScore = value;
		}
	}

	[ProtoMember(4, Name = "attr")]
	public GrowUpTrainAttr attr { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRankId(uint rankId)
	{
		if (!ProtoPoolBase.CheckDefault(rankId))
		{
			this.rankId = rankId;
		}
	}

	public bool ShouldSerializeRankId()
	{
		return __pbn__rankId.HasValue;
	}

	public void ResetRankId()
	{
		__pbn__rankId = null;
	}

	public void SetBestTime(uint bestTime)
	{
		if (!ProtoPoolBase.CheckDefault(bestTime))
		{
			this.bestTime = bestTime;
		}
	}

	public bool ShouldSerializeBestTime()
	{
		return __pbn__bestTime.HasValue;
	}

	public void ResetBestTime()
	{
		__pbn__bestTime = null;
	}

	public void SetBestScore(ulong bestScore)
	{
		if (!ProtoPoolBase.CheckDefault(bestScore))
		{
			this.bestScore = bestScore;
		}
	}

	public bool ShouldSerializeBestScore()
	{
		return __pbn__bestScore.HasValue;
	}

	public void ResetBestScore()
	{
		__pbn__bestScore = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetRankId();
		ResetBestTime();
		ResetBestScore();
		if (attr != null)
		{
			ProtoFactory.Recycle(attr);
			attr = null;
		}
	}
}
