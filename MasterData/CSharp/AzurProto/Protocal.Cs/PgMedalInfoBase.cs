using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PgMedalInfoBase : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__kindid;

	private uint? __pbn__val;

	private uint? __pbn__rank;

	private uint? __pbn__time;

	[ProtoMember(1, Name = "kindid")]
	public uint kindid
	{
		get
		{
			return __pbn__kindid.GetValueOrDefault();
		}
		set
		{
			__pbn__kindid = value;
		}
	}

	[ProtoMember(2, Name = "val")]
	public uint val
	{
		get
		{
			return __pbn__val.GetValueOrDefault();
		}
		set
		{
			__pbn__val = value;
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

	[ProtoMember(4, Name = "time")]
	public uint time
	{
		get
		{
			return __pbn__time.GetValueOrDefault();
		}
		set
		{
			__pbn__time = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetKindid(uint kindid)
	{
		if (!ProtoPoolBase.CheckDefault(kindid))
		{
			this.kindid = kindid;
		}
	}

	public bool ShouldSerializeKindid()
	{
		return __pbn__kindid.HasValue;
	}

	public void ResetKindid()
	{
		__pbn__kindid = null;
	}

	public void SetVal(uint val)
	{
		if (!ProtoPoolBase.CheckDefault(val))
		{
			this.val = val;
		}
	}

	public bool ShouldSerializeVal()
	{
		return __pbn__val.HasValue;
	}

	public void ResetVal()
	{
		__pbn__val = null;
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

	public void SetTime(uint time)
	{
		if (!ProtoPoolBase.CheckDefault(time))
		{
			this.time = time;
		}
	}

	public bool ShouldSerializeTime()
	{
		return __pbn__time.HasValue;
	}

	public void ResetTime()
	{
		__pbn__time = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetKindid();
		ResetVal();
		ResetRank();
		ResetTime();
	}
}
