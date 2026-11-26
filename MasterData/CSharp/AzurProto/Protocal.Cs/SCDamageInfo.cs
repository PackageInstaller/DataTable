using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCDamageInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__fromId;

	private ulong? __pbn__tarId;

	private uint? __pbn__val;

	private uint? __pbn__tarHp;

	private uint? __pbn__mask;

	private uint? __pbn__elementConfId;

	[ProtoMember(1, Name = "from_id")]
	public ulong fromId
	{
		get
		{
			return __pbn__fromId.GetValueOrDefault();
		}
		set
		{
			__pbn__fromId = value;
		}
	}

	[ProtoMember(2, Name = "tar_id")]
	public ulong tarId
	{
		get
		{
			return __pbn__tarId.GetValueOrDefault();
		}
		set
		{
			__pbn__tarId = value;
		}
	}

	[ProtoMember(3, Name = "val")]
	public uint val
	{
		get
		{
			return __pbn__val.GetValueOrDefault();
		}
		set
		{
			__pbn__val = value;
		}
	}

	[ProtoMember(5, Name = "tar_hp")]
	public uint tarHp
	{
		get
		{
			return __pbn__tarHp.GetValueOrDefault();
		}
		set
		{
			__pbn__tarHp = value;
		}
	}

	[ProtoMember(6, Name = "mask")]
	public uint mask
	{
		get
		{
			return __pbn__mask.GetValueOrDefault();
		}
		set
		{
			__pbn__mask = value;
		}
	}

	[ProtoMember(7, Name = "element_conf_id")]
	public uint elementConfId
	{
		get
		{
			return __pbn__elementConfId.GetValueOrDefault();
		}
		set
		{
			__pbn__elementConfId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetFromId(ulong fromId)
	{
		if (!ProtoPoolBase.CheckDefault(fromId))
		{
			this.fromId = fromId;
		}
	}

	public bool ShouldSerializeFromId()
	{
		return __pbn__fromId.HasValue;
	}

	public void ResetFromId()
	{
		__pbn__fromId = null;
	}

	public void SetTarId(ulong tarId)
	{
		if (!ProtoPoolBase.CheckDefault(tarId))
		{
			this.tarId = tarId;
		}
	}

	public bool ShouldSerializeTarId()
	{
		return __pbn__tarId.HasValue;
	}

	public void ResetTarId()
	{
		__pbn__tarId = null;
	}

	public void SetVal(uint val)
	{
		if (!ProtoPoolBase.CheckDefault(val))
		{
			this.val = val;
		}
	}

	public bool ShouldSerializeVal()
	{
		return __pbn__val.HasValue;
	}

	public void ResetVal()
	{
		__pbn__val = null;
	}

	public void SetTarHp(uint tarHp)
	{
		if (!ProtoPoolBase.CheckDefault(tarHp))
		{
			this.tarHp = tarHp;
		}
	}

	public bool ShouldSerializeTarHp()
	{
		return __pbn__tarHp.HasValue;
	}

	public void ResetTarHp()
	{
		__pbn__tarHp = null;
	}

	public void SetMask(uint mask)
	{
		if (!ProtoPoolBase.CheckDefault(mask))
		{
			this.mask = mask;
		}
	}

	public bool ShouldSerializeMask()
	{
		return __pbn__mask.HasValue;
	}

	public void ResetMask()
	{
		__pbn__mask = null;
	}

	public void SetElementConfId(uint elementConfId)
	{
		if (!ProtoPoolBase.CheckDefault(elementConfId))
		{
			this.elementConfId = elementConfId;
		}
	}

	public bool ShouldSerializeElementConfId()
	{
		return __pbn__elementConfId.HasValue;
	}

	public void ResetElementConfId()
	{
		__pbn__elementConfId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetFromId();
		ResetTarId();
		ResetVal();
		ResetTarHp();
		ResetMask();
		ResetElementConfId();
	}
}
