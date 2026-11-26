using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class FriendId : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private byte[] __pbn__remark;

	private ulong? __pbn__time;

	private bool? __pbn__isShield;

	private bool? __pbn__tarShield;

	[ProtoMember(1, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(2, Name = "remark")]
	public byte[] remark
	{
		get
		{
			return __pbn__remark;
		}
		set
		{
			__pbn__remark = value;
		}
	}

	[ProtoMember(3, Name = "time")]
	public ulong time
	{
		get
		{
			return __pbn__time.GetValueOrDefault();
		}
		set
		{
			__pbn__time = value;
		}
	}

	[ProtoMember(4, Name = "is_shield")]
	public bool isShield
	{
		get
		{
			return __pbn__isShield == true;
		}
		set
		{
			__pbn__isShield = value;
		}
	}

	[ProtoMember(5, Name = "tar_shield")]
	public bool tarShield
	{
		get
		{
			return __pbn__tarShield == true;
		}
		set
		{
			__pbn__tarShield = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public void SetRemark(byte[] remark)
	{
		if (!ProtoPoolBase.CheckDefault(remark))
		{
			this.remark = remark;
		}
	}

	public bool ShouldSerializeRemark()
	{
		return __pbn__remark != null;
	}

	public void ResetRemark()
	{
		__pbn__remark = null;
	}

	public void SetTime(ulong time)
	{
		if (!ProtoPoolBase.CheckDefault(time))
		{
			this.time = time;
		}
	}

	public bool ShouldSerializeTime()
	{
		return __pbn__time.HasValue;
	}

	public void ResetTime()
	{
		__pbn__time = null;
	}

	public void SetIsShield(bool isShield)
	{
		if (!ProtoPoolBase.CheckDefault(isShield))
		{
			this.isShield = isShield;
		}
	}

	public bool ShouldSerializeIsShield()
	{
		return __pbn__isShield.HasValue;
	}

	public void ResetIsShield()
	{
		__pbn__isShield = null;
	}

	public void SetTarShield(bool tarShield)
	{
		if (!ProtoPoolBase.CheckDefault(tarShield))
		{
			this.tarShield = tarShield;
		}
	}

	public bool ShouldSerializeTarShield()
	{
		return __pbn__tarShield.HasValue;
	}

	public void ResetTarShield()
	{
		__pbn__tarShield = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetRemark();
		ResetTime();
		ResetIsShield();
		ResetTarShield();
	}
}
