using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PopperParty : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__score;

	private uint? __pbn__scoreLimit;

	private uint? __pbn__pt;

	private uint? __pbn__ptLimit;

	private long? __pbn__lastTime;

	[ProtoMember(1, Name = "score")]
	public uint score
	{
		get
		{
			return __pbn__score.GetValueOrDefault();
		}
		set
		{
			__pbn__score = value;
		}
	}

	[ProtoMember(2, Name = "score_limit")]
	public uint scoreLimit
	{
		get
		{
			return __pbn__scoreLimit.GetValueOrDefault();
		}
		set
		{
			__pbn__scoreLimit = value;
		}
	}

	[ProtoMember(3, Name = "pt")]
	public uint pt
	{
		get
		{
			return __pbn__pt.GetValueOrDefault();
		}
		set
		{
			__pbn__pt = value;
		}
	}

	[ProtoMember(4, Name = "pt_limit")]
	public uint ptLimit
	{
		get
		{
			return __pbn__ptLimit.GetValueOrDefault();
		}
		set
		{
			__pbn__ptLimit = value;
		}
	}

	[ProtoMember(5, Name = "last_time")]
	public long lastTime
	{
		get
		{
			return __pbn__lastTime.GetValueOrDefault();
		}
		set
		{
			__pbn__lastTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetScore(uint score)
	{
		if (!ProtoPoolBase.CheckDefault(score))
		{
			this.score = score;
		}
	}

	public bool ShouldSerializeScore()
	{
		return __pbn__score.HasValue;
	}

	public void ResetScore()
	{
		__pbn__score = null;
	}

	public void SetScoreLimit(uint scoreLimit)
	{
		if (!ProtoPoolBase.CheckDefault(scoreLimit))
		{
			this.scoreLimit = scoreLimit;
		}
	}

	public bool ShouldSerializeScoreLimit()
	{
		return __pbn__scoreLimit.HasValue;
	}

	public void ResetScoreLimit()
	{
		__pbn__scoreLimit = null;
	}

	public void SetPt(uint pt)
	{
		if (!ProtoPoolBase.CheckDefault(pt))
		{
			this.pt = pt;
		}
	}

	public bool ShouldSerializePt()
	{
		return __pbn__pt.HasValue;
	}

	public void ResetPt()
	{
		__pbn__pt = null;
	}

	public void SetPtLimit(uint ptLimit)
	{
		if (!ProtoPoolBase.CheckDefault(ptLimit))
		{
			this.ptLimit = ptLimit;
		}
	}

	public bool ShouldSerializePtLimit()
	{
		return __pbn__ptLimit.HasValue;
	}

	public void ResetPtLimit()
	{
		__pbn__ptLimit = null;
	}

	public void SetLastTime(long lastTime)
	{
		if (!ProtoPoolBase.CheckDefault(lastTime))
		{
			this.lastTime = lastTime;
		}
	}

	public bool ShouldSerializeLastTime()
	{
		return __pbn__lastTime.HasValue;
	}

	public void ResetLastTime()
	{
		__pbn__lastTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetScore();
		ResetScoreLimit();
		ResetPt();
		ResetPtLimit();
		ResetLastTime();
	}
}
