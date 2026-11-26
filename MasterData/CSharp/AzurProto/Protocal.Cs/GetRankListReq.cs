using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GetRankListReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private long? __pbn__from;

	private long? __pbn__to;

	[ProtoMember(1, Name = "rank_key")]
	public RankKey rankKey { get; set; }

	[ProtoMember(2, Name = "from")]
	public long from
	{
		get
		{
			return __pbn__from.GetValueOrDefault();
		}
		set
		{
			__pbn__from = value;
		}
	}

	[ProtoMember(3, Name = "to")]
	public long to
	{
		get
		{
			return __pbn__to.GetValueOrDefault();
		}
		set
		{
			__pbn__to = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetFrom(long from)
	{
		if (!ProtoPoolBase.CheckDefault(from))
		{
			this.from = from;
		}
	}

	public bool ShouldSerializeFrom()
	{
		return __pbn__from.HasValue;
	}

	public void ResetFrom()
	{
		__pbn__from = null;
	}

	public void SetTo(long to)
	{
		if (!ProtoPoolBase.CheckDefault(to))
		{
			this.to = to;
		}
	}

	public bool ShouldSerializeTo()
	{
		return __pbn__to.HasValue;
	}

	public void ResetTo()
	{
		__pbn__to = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (rankKey != null)
		{
			ProtoFactory.Recycle(rankKey);
			rankKey = null;
		}
		ResetFrom();
		ResetTo();
	}
}
