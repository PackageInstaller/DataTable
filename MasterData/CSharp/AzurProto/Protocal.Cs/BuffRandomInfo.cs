using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BuffRandomInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__seed;

	private int? __pbn__random;

	[ProtoMember(1, Name = "seed")]
	public uint seed
	{
		get
		{
			return __pbn__seed.GetValueOrDefault();
		}
		set
		{
			__pbn__seed = value;
		}
	}

	[ProtoMember(2, Name = "random")]
	public int random
	{
		get
		{
			return __pbn__random.GetValueOrDefault();
		}
		set
		{
			__pbn__random = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSeed(uint seed)
	{
		if (!ProtoPoolBase.CheckDefault(seed))
		{
			this.seed = seed;
		}
	}

	public bool ShouldSerializeSeed()
	{
		return __pbn__seed.HasValue;
	}

	public void ResetSeed()
	{
		__pbn__seed = null;
	}

	public void SetRandom(int random)
	{
		if (!ProtoPoolBase.CheckDefault(random))
		{
			this.random = random;
		}
	}

	public bool ShouldSerializeRandom()
	{
		return __pbn__random.HasValue;
	}

	public void ResetRandom()
	{
		__pbn__random = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSeed();
		ResetRandom();
	}
}
