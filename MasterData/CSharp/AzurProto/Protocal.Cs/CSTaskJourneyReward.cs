using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSTaskJourneyReward : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__subType;

	[ProtoMember(1, Name = "sub_type")]
	public uint subType
	{
		get
		{
			return __pbn__subType.GetValueOrDefault();
		}
		set
		{
			__pbn__subType = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSubType(uint subType)
	{
		if (!ProtoPoolBase.CheckDefault(subType))
		{
			this.subType = subType;
		}
	}

	public bool ShouldSerializeSubType()
	{
		return __pbn__subType.HasValue;
	}

	public void ResetSubType()
	{
		__pbn__subType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSubType();
	}
}
