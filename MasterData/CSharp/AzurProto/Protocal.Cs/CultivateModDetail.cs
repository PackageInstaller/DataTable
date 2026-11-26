using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CultivateModDetail : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__modId;

	private float? __pbn__modValue;

	[ProtoMember(1, Name = "mod_id")]
	public uint modId
	{
		get
		{
			return __pbn__modId.GetValueOrDefault();
		}
		set
		{
			__pbn__modId = value;
		}
	}

	[ProtoMember(2, Name = "mod_value")]
	public float modValue
	{
		get
		{
			return __pbn__modValue.GetValueOrDefault();
		}
		set
		{
			__pbn__modValue = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetModId(uint modId)
	{
		if (!ProtoPoolBase.CheckDefault(modId))
		{
			this.modId = modId;
		}
	}

	public bool ShouldSerializeModId()
	{
		return __pbn__modId.HasValue;
	}

	public void ResetModId()
	{
		__pbn__modId = null;
	}

	public void SetModValue(float modValue)
	{
		if (!ProtoPoolBase.CheckDefault(modValue))
		{
			this.modValue = modValue;
		}
	}

	public bool ShouldSerializeModValue()
	{
		return __pbn__modValue.HasValue;
	}

	public void ResetModValue()
	{
		__pbn__modValue = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetModId();
		ResetModValue();
	}
}
