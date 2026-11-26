using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpStamina : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__stamina;

	private uint? __pbn__maxStamina;

	[ProtoMember(1, Name = "stamina")]
	public uint stamina
	{
		get
		{
			return __pbn__stamina.GetValueOrDefault();
		}
		set
		{
			__pbn__stamina = value;
		}
	}

	[ProtoMember(2, Name = "max_stamina")]
	public uint maxStamina
	{
		get
		{
			return __pbn__maxStamina.GetValueOrDefault();
		}
		set
		{
			__pbn__maxStamina = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetStamina(uint stamina)
	{
		if (!ProtoPoolBase.CheckDefault(stamina))
		{
			this.stamina = stamina;
		}
	}

	public bool ShouldSerializeStamina()
	{
		return __pbn__stamina.HasValue;
	}

	public void ResetStamina()
	{
		__pbn__stamina = null;
	}

	public void SetMaxStamina(uint maxStamina)
	{
		if (!ProtoPoolBase.CheckDefault(maxStamina))
		{
			this.maxStamina = maxStamina;
		}
	}

	public bool ShouldSerializeMaxStamina()
	{
		return __pbn__maxStamina.HasValue;
	}

	public void ResetMaxStamina()
	{
		__pbn__maxStamina = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetStamina();
		ResetMaxStamina();
	}
}
