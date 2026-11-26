using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCRandomSeedSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__seed;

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSeed();
	}
}
