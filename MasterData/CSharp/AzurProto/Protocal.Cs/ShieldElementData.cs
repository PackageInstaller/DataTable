using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ShieldElementData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__shieldVal;

	[ProtoMember(1, Name = "shield_val")]
	public uint shieldVal
	{
		get
		{
			return __pbn__shieldVal.GetValueOrDefault();
		}
		set
		{
			__pbn__shieldVal = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetShieldVal(uint shieldVal)
	{
		if (!ProtoPoolBase.CheckDefault(shieldVal))
		{
			this.shieldVal = shieldVal;
		}
	}

	public bool ShouldSerializeShieldVal()
	{
		return __pbn__shieldVal.HasValue;
	}

	public void ResetShieldVal()
	{
		__pbn__shieldVal = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetShieldVal();
	}
}
