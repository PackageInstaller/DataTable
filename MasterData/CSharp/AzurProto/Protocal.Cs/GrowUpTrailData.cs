using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpTrailData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__trailId;

	private uint? __pbn__star;

	private ulong? __pbn__score;

	private uint? __pbn__rate;

	private string __pbn__guid;

	[ProtoMember(1, Name = "trail_id")]
	public uint trailId
	{
		get
		{
			return __pbn__trailId.GetValueOrDefault();
		}
		set
		{
			__pbn__trailId = value;
		}
	}

	[ProtoMember(2, Name = "star")]
	public uint star
	{
		get
		{
			return __pbn__star.GetValueOrDefault();
		}
		set
		{
			__pbn__star = value;
		}
	}

	[ProtoMember(3, Name = "score")]
	public ulong score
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

	[ProtoMember(4, Name = "rate")]
	public uint rate
	{
		get
		{
			return __pbn__rate.GetValueOrDefault();
		}
		set
		{
			__pbn__rate = value;
		}
	}

	[ProtoMember(5, Name = "guid")]
	[DefaultValue("")]
	public string guid
	{
		get
		{
			return __pbn__guid ?? "";
		}
		set
		{
			__pbn__guid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTrailId(uint trailId)
	{
		if (!ProtoPoolBase.CheckDefault(trailId))
		{
			this.trailId = trailId;
		}
	}

	public bool ShouldSerializeTrailId()
	{
		return __pbn__trailId.HasValue;
	}

	public void ResetTrailId()
	{
		__pbn__trailId = null;
	}

	public void SetStar(uint star)
	{
		if (!ProtoPoolBase.CheckDefault(star))
		{
			this.star = star;
		}
	}

	public bool ShouldSerializeStar()
	{
		return __pbn__star.HasValue;
	}

	public void ResetStar()
	{
		__pbn__star = null;
	}

	public void SetScore(ulong score)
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

	public void SetRate(uint rate)
	{
		if (!ProtoPoolBase.CheckDefault(rate))
		{
			this.rate = rate;
		}
	}

	public bool ShouldSerializeRate()
	{
		return __pbn__rate.HasValue;
	}

	public void ResetRate()
	{
		__pbn__rate = null;
	}

	public void SetGuid(string guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid != null;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTrailId();
		ResetStar();
		ResetScore();
		ResetRate();
		ResetGuid();
	}
}
