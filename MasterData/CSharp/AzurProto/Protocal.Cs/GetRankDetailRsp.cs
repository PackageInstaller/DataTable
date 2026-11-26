using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GetRankDetailRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private long? __pbn__rank;

	private long? __pbn__rankSize;

	private long? __pbn__permyriad;

	[ProtoMember(1, Name = "rank_key")]
	public RankKey rankKey { get; set; }

	[ProtoMember(2, Name = "rank")]
	public long rank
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

	[ProtoMember(3, Name = "rank_size")]
	public long rankSize
	{
		get
		{
			return __pbn__rankSize.GetValueOrDefault();
		}
		set
		{
			__pbn__rankSize = value;
		}
	}

	[ProtoMember(4, Name = "permyriad")]
	public long permyriad
	{
		get
		{
			return __pbn__permyriad.GetValueOrDefault();
		}
		set
		{
			__pbn__permyriad = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRank(long rank)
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

	public void SetRankSize(long rankSize)
	{
		if (!ProtoPoolBase.CheckDefault(rankSize))
		{
			this.rankSize = rankSize;
		}
	}

	public bool ShouldSerializeRankSize()
	{
		return __pbn__rankSize.HasValue;
	}

	public void ResetRankSize()
	{
		__pbn__rankSize = null;
	}

	public void SetPermyriad(long permyriad)
	{
		if (!ProtoPoolBase.CheckDefault(permyriad))
		{
			this.permyriad = permyriad;
		}
	}

	public bool ShouldSerializePermyriad()
	{
		return __pbn__permyriad.HasValue;
	}

	public void ResetPermyriad()
	{
		__pbn__permyriad = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (rankKey != null)
		{
			ProtoFactory.Recycle(rankKey);
			rankKey = null;
		}
		ResetRank();
		ResetRankSize();
		ResetPermyriad();
	}
}
