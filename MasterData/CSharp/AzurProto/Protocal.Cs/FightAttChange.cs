using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class FightAttChange : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__maxHp;

	private uint? __pbn__overTime;

	private ulong? __pbn__guid;

	private bool? __pbn__isAddMaxHp;

	[ProtoMember(1, Name = "max_hp")]
	public uint maxHp
	{
		get
		{
			return __pbn__maxHp.GetValueOrDefault();
		}
		set
		{
			__pbn__maxHp = value;
		}
	}

	[ProtoMember(2, Name = "over_time")]
	public uint overTime
	{
		get
		{
			return __pbn__overTime.GetValueOrDefault();
		}
		set
		{
			__pbn__overTime = value;
		}
	}

	[ProtoMember(3, Name = "guid")]
	public ulong guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
		}
	}

	[ProtoMember(4, Name = "is_add_max_hp")]
	public bool isAddMaxHp
	{
		get
		{
			return __pbn__isAddMaxHp == true;
		}
		set
		{
			__pbn__isAddMaxHp = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMaxHp(uint maxHp)
	{
		if (!ProtoPoolBase.CheckDefault(maxHp))
		{
			this.maxHp = maxHp;
		}
	}

	public bool ShouldSerializeMaxHp()
	{
		return __pbn__maxHp.HasValue;
	}

	public void ResetMaxHp()
	{
		__pbn__maxHp = null;
	}

	public void SetOverTime(uint overTime)
	{
		if (!ProtoPoolBase.CheckDefault(overTime))
		{
			this.overTime = overTime;
		}
	}

	public bool ShouldSerializeOverTime()
	{
		return __pbn__overTime.HasValue;
	}

	public void ResetOverTime()
	{
		__pbn__overTime = null;
	}

	public void SetGuid(ulong guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
	}

	public void SetIsAddMaxHp(bool isAddMaxHp)
	{
		if (!ProtoPoolBase.CheckDefault(isAddMaxHp))
		{
			this.isAddMaxHp = isAddMaxHp;
		}
	}

	public bool ShouldSerializeIsAddMaxHp()
	{
		return __pbn__isAddMaxHp.HasValue;
	}

	public void ResetIsAddMaxHp()
	{
		__pbn__isAddMaxHp = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMaxHp();
		ResetOverTime();
		ResetGuid();
		ResetIsAddMaxHp();
	}
}
