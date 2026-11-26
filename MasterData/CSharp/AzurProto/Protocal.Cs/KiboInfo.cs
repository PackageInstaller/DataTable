using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private int? __pbn__id;

	private int? __pbn__level;

	private float? __pbn__cost;

	private int? __pbn__index;

	private ulong? __pbn__cardUid;

	[ProtoMember(1, Name = "id")]
	public int id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(2, Name = "level")]
	public int level
	{
		get
		{
			return __pbn__level.GetValueOrDefault();
		}
		set
		{
			__pbn__level = value;
		}
	}

	[ProtoMember(3, Name = "cost")]
	public float cost
	{
		get
		{
			return __pbn__cost.GetValueOrDefault();
		}
		set
		{
			__pbn__cost = value;
		}
	}

	[ProtoMember(4, Name = "index")]
	public int index
	{
		get
		{
			return __pbn__index.GetValueOrDefault();
		}
		set
		{
			__pbn__index = value;
		}
	}

	[ProtoMember(5)]
	public ulong cardUid
	{
		get
		{
			return __pbn__cardUid.GetValueOrDefault();
		}
		set
		{
			__pbn__cardUid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(int id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public void SetLevel(int level)
	{
		if (!ProtoPoolBase.CheckDefault(level))
		{
			this.level = level;
		}
	}

	public bool ShouldSerializeLevel()
	{
		return __pbn__level.HasValue;
	}

	public void ResetLevel()
	{
		__pbn__level = null;
	}

	public void SetCost(float cost)
	{
		if (!ProtoPoolBase.CheckDefault(cost))
		{
			this.cost = cost;
		}
	}

	public bool ShouldSerializeCost()
	{
		return __pbn__cost.HasValue;
	}

	public void ResetCost()
	{
		__pbn__cost = null;
	}

	public void SetIndex(int index)
	{
		if (!ProtoPoolBase.CheckDefault(index))
		{
			this.index = index;
		}
	}

	public bool ShouldSerializeIndex()
	{
		return __pbn__index.HasValue;
	}

	public void ResetIndex()
	{
		__pbn__index = null;
	}

	public void SetCardUid(ulong cardUid)
	{
		if (!ProtoPoolBase.CheckDefault(cardUid))
		{
			this.cardUid = cardUid;
		}
	}

	public bool ShouldSerializeCardUid()
	{
		return __pbn__cardUid.HasValue;
	}

	public void ResetCardUid()
	{
		__pbn__cardUid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetLevel();
		ResetCost();
		ResetIndex();
		ResetCardUid();
	}
}
