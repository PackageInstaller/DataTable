using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSHeroRankReward : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__heroId;

	private uint? __pbn__rankId;

	[ProtoMember(1, Name = "hero_id")]
	public ulong heroId
	{
		get
		{
			return __pbn__heroId.GetValueOrDefault();
		}
		set
		{
			__pbn__heroId = value;
		}
	}

	[ProtoMember(2, Name = "rank_id")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetHeroId(ulong heroId)
	{
		if (!ProtoPoolBase.CheckDefault(heroId))
		{
			this.heroId = heroId;
		}
	}

	public bool ShouldSerializeHeroId()
	{
		return __pbn__heroId.HasValue;
	}

	public void ResetHeroId()
	{
		__pbn__heroId = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetHeroId();
		ResetRankId();
	}
}
