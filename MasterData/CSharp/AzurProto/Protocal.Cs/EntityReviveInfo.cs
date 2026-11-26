using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class EntityReviveInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__unitId;

	private uint? __pbn__hp;

	private uint? __pbn__hpPercent;

	[ProtoMember(1, Name = "unit_id")]
	public ulong unitId
	{
		get
		{
			return __pbn__unitId.GetValueOrDefault();
		}
		set
		{
			__pbn__unitId = value;
		}
	}

	[ProtoMember(2, Name = "hp")]
	public uint hp
	{
		get
		{
			return __pbn__hp.GetValueOrDefault();
		}
		set
		{
			__pbn__hp = value;
		}
	}

	[ProtoMember(3, Name = "hp_percent")]
	public uint hpPercent
	{
		get
		{
			return __pbn__hpPercent.GetValueOrDefault();
		}
		set
		{
			__pbn__hpPercent = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUnitId(ulong unitId)
	{
		if (!ProtoPoolBase.CheckDefault(unitId))
		{
			this.unitId = unitId;
		}
	}

	public bool ShouldSerializeUnitId()
	{
		return __pbn__unitId.HasValue;
	}

	public void ResetUnitId()
	{
		__pbn__unitId = null;
	}

	public void SetHp(uint hp)
	{
		if (!ProtoPoolBase.CheckDefault(hp))
		{
			this.hp = hp;
		}
	}

	public bool ShouldSerializeHp()
	{
		return __pbn__hp.HasValue;
	}

	public void ResetHp()
	{
		__pbn__hp = null;
	}

	public void SetHpPercent(uint hpPercent)
	{
		if (!ProtoPoolBase.CheckDefault(hpPercent))
		{
			this.hpPercent = hpPercent;
		}
	}

	public bool ShouldSerializeHpPercent()
	{
		return __pbn__hpPercent.HasValue;
	}

	public void ResetHpPercent()
	{
		__pbn__hpPercent = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUnitId();
		ResetHp();
		ResetHpPercent();
	}
}
