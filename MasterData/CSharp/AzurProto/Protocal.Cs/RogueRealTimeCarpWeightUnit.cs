using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RogueRealTimeCarpWeightUnit : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__carpType;

	private uint? __pbn__carpWeight;

	[ProtoMember(1, Name = "carp_type")]
	public uint carpType
	{
		get
		{
			return __pbn__carpType.GetValueOrDefault();
		}
		set
		{
			__pbn__carpType = value;
		}
	}

	[ProtoMember(2, Name = "carp_weight")]
	public uint carpWeight
	{
		get
		{
			return __pbn__carpWeight.GetValueOrDefault();
		}
		set
		{
			__pbn__carpWeight = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCarpType(uint carpType)
	{
		if (!ProtoPoolBase.CheckDefault(carpType))
		{
			this.carpType = carpType;
		}
	}

	public bool ShouldSerializeCarpType()
	{
		return __pbn__carpType.HasValue;
	}

	public void ResetCarpType()
	{
		__pbn__carpType = null;
	}

	public void SetCarpWeight(uint carpWeight)
	{
		if (!ProtoPoolBase.CheckDefault(carpWeight))
		{
			this.carpWeight = carpWeight;
		}
	}

	public bool ShouldSerializeCarpWeight()
	{
		return __pbn__carpWeight.HasValue;
	}

	public void ResetCarpWeight()
	{
		__pbn__carpWeight = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCarpType();
		ResetCarpWeight();
	}
}
