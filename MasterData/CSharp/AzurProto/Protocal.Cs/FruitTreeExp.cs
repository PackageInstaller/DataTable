using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class FruitTreeExp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__seedId;

	private uint? __pbn__exp;

	[ProtoMember(1, Name = "seed_id")]
	public uint seedId
	{
		get
		{
			return __pbn__seedId.GetValueOrDefault();
		}
		set
		{
			__pbn__seedId = value;
		}
	}

	[ProtoMember(2, Name = "exp")]
	public uint exp
	{
		get
		{
			return __pbn__exp.GetValueOrDefault();
		}
		set
		{
			__pbn__exp = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSeedId(uint seedId)
	{
		if (!ProtoPoolBase.CheckDefault(seedId))
		{
			this.seedId = seedId;
		}
	}

	public bool ShouldSerializeSeedId()
	{
		return __pbn__seedId.HasValue;
	}

	public void ResetSeedId()
	{
		__pbn__seedId = null;
	}

	public void SetExp(uint exp)
	{
		if (!ProtoPoolBase.CheckDefault(exp))
		{
			this.exp = exp;
		}
	}

	public bool ShouldSerializeExp()
	{
		return __pbn__exp.HasValue;
	}

	public void ResetExp()
	{
		__pbn__exp = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSeedId();
		ResetExp();
	}
}
