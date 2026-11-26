using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RankInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__rank;

	private uint? __pbn__card;

	[ProtoMember(1, Name = "rank")]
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

	[ProtoMember(2, Name = "card")]
	public uint card
	{
		get
		{
			return __pbn__card.GetValueOrDefault();
		}
		set
		{
			__pbn__card = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetCard(uint card)
	{
		if (!ProtoPoolBase.CheckDefault(card))
		{
			this.card = card;
		}
	}

	public bool ShouldSerializeCard()
	{
		return __pbn__card.HasValue;
	}

	public void ResetCard()
	{
		__pbn__card = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetRank();
		ResetCard();
	}
}
