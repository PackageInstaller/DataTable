using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerSimpleInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__zoneId;

	private byte[] __pbn__name;

	private uint? __pbn__lv;

	private uint? __pbn__offlinetm;

	private uint? __pbn__onlinetm;

	private bool? __pbn__isBusy;

	private byte[] __pbn__head;

	private byte[] __pbn__sign;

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

	[ProtoMember(2, Name = "zone_id")]
	public uint zoneId
	{
		get
		{
			return __pbn__zoneId.GetValueOrDefault();
		}
		set
		{
			__pbn__zoneId = value;
		}
	}

	[ProtoMember(3, Name = "name")]
	public byte[] name
	{
		get
		{
			return __pbn__name;
		}
		set
		{
			__pbn__name = value;
		}
	}

	[ProtoMember(4, Name = "lv")]
	public uint lv
	{
		get
		{
			return __pbn__lv.GetValueOrDefault();
		}
		set
		{
			__pbn__lv = value;
		}
	}

	[ProtoMember(5, Name = "offlinetm")]
	public uint offlinetm
	{
		get
		{
			return __pbn__offlinetm.GetValueOrDefault();
		}
		set
		{
			__pbn__offlinetm = value;
		}
	}

	[ProtoMember(6, Name = "onlinetm")]
	public uint onlinetm
	{
		get
		{
			return __pbn__onlinetm.GetValueOrDefault();
		}
		set
		{
			__pbn__onlinetm = value;
		}
	}

	[ProtoMember(7, Name = "is_busy")]
	public bool isBusy
	{
		get
		{
			return __pbn__isBusy == true;
		}
		set
		{
			__pbn__isBusy = value;
		}
	}

	[ProtoMember(8, Name = "head")]
	public byte[] head
	{
		get
		{
			return __pbn__head;
		}
		set
		{
			__pbn__head = value;
		}
	}

	[ProtoMember(9, Name = "sign")]
	public byte[] sign
	{
		get
		{
			return __pbn__sign;
		}
		set
		{
			__pbn__sign = value;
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

	public void SetZoneId(uint zoneId)
	{
		if (!ProtoPoolBase.CheckDefault(zoneId))
		{
			this.zoneId = zoneId;
		}
	}

	public bool ShouldSerializeZoneId()
	{
		return __pbn__zoneId.HasValue;
	}

	public void ResetZoneId()
	{
		__pbn__zoneId = null;
	}

	public void SetName(byte[] name)
	{
		if (!ProtoPoolBase.CheckDefault(name))
		{
			this.name = name;
		}
	}

	public bool ShouldSerializeName()
	{
		return __pbn__name != null;
	}

	public void ResetName()
	{
		__pbn__name = null;
	}

	public void SetLv(uint lv)
	{
		if (!ProtoPoolBase.CheckDefault(lv))
		{
			this.lv = lv;
		}
	}

	public bool ShouldSerializeLv()
	{
		return __pbn__lv.HasValue;
	}

	public void ResetLv()
	{
		__pbn__lv = null;
	}

	public void SetOfflinetm(uint offlinetm)
	{
		if (!ProtoPoolBase.CheckDefault(offlinetm))
		{
			this.offlinetm = offlinetm;
		}
	}

	public bool ShouldSerializeOfflinetm()
	{
		return __pbn__offlinetm.HasValue;
	}

	public void ResetOfflinetm()
	{
		__pbn__offlinetm = null;
	}

	public void SetOnlinetm(uint onlinetm)
	{
		if (!ProtoPoolBase.CheckDefault(onlinetm))
		{
			this.onlinetm = onlinetm;
		}
	}

	public bool ShouldSerializeOnlinetm()
	{
		return __pbn__onlinetm.HasValue;
	}

	public void ResetOnlinetm()
	{
		__pbn__onlinetm = null;
	}

	public void SetIsBusy(bool isBusy)
	{
		if (!ProtoPoolBase.CheckDefault(isBusy))
		{
			this.isBusy = isBusy;
		}
	}

	public bool ShouldSerializeIsBusy()
	{
		return __pbn__isBusy.HasValue;
	}

	public void ResetIsBusy()
	{
		__pbn__isBusy = null;
	}

	public void SetHead(byte[] head)
	{
		if (!ProtoPoolBase.CheckDefault(head))
		{
			this.head = head;
		}
	}

	public bool ShouldSerializeHead()
	{
		return __pbn__head != null;
	}

	public void ResetHead()
	{
		__pbn__head = null;
	}

	public void SetSign(byte[] sign)
	{
		if (!ProtoPoolBase.CheckDefault(sign))
		{
			this.sign = sign;
		}
	}

	public bool ShouldSerializeSign()
	{
		return __pbn__sign != null;
	}

	public void ResetSign()
	{
		__pbn__sign = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetZoneId();
		ResetName();
		ResetLv();
		ResetOfflinetm();
		ResetOnlinetm();
		ResetIsBusy();
		ResetHead();
		ResetSign();
	}
}
