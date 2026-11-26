using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class DetailInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__eid;

	private double? __pbn__px;

	private double? __pbn__py;

	private double? __pbn__angle;

	private double? __pbn__maxa;

	private double? __pbn__maxb;

	private double? __pbn__mina;

	private double? __pbn__minb;

	private double? __pbn__type;

	private double? __pbn__scale;

	[ProtoMember(1, Name = "eid")]
	public uint eid
	{
		get
		{
			return __pbn__eid.GetValueOrDefault();
		}
		set
		{
			__pbn__eid = value;
		}
	}

	[ProtoMember(2, Name = "px")]
	public double px
	{
		get
		{
			return __pbn__px.GetValueOrDefault();
		}
		set
		{
			__pbn__px = value;
		}
	}

	[ProtoMember(3, Name = "py")]
	public double py
	{
		get
		{
			return __pbn__py.GetValueOrDefault();
		}
		set
		{
			__pbn__py = value;
		}
	}

	[ProtoMember(4, Name = "angle")]
	public double angle
	{
		get
		{
			return __pbn__angle.GetValueOrDefault();
		}
		set
		{
			__pbn__angle = value;
		}
	}

	[ProtoMember(5, Name = "maxa")]
	public double maxa
	{
		get
		{
			return __pbn__maxa.GetValueOrDefault();
		}
		set
		{
			__pbn__maxa = value;
		}
	}

	[ProtoMember(6, Name = "maxb")]
	public double maxb
	{
		get
		{
			return __pbn__maxb.GetValueOrDefault();
		}
		set
		{
			__pbn__maxb = value;
		}
	}

	[ProtoMember(7, Name = "mina")]
	public double mina
	{
		get
		{
			return __pbn__mina.GetValueOrDefault();
		}
		set
		{
			__pbn__mina = value;
		}
	}

	[ProtoMember(8, Name = "minb")]
	public double minb
	{
		get
		{
			return __pbn__minb.GetValueOrDefault();
		}
		set
		{
			__pbn__minb = value;
		}
	}

	[ProtoMember(9, Name = "type")]
	public double type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(10, Name = "scale")]
	public double scale
	{
		get
		{
			return __pbn__scale.GetValueOrDefault();
		}
		set
		{
			__pbn__scale = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetEid(uint eid)
	{
		if (!ProtoPoolBase.CheckDefault(eid))
		{
			this.eid = eid;
		}
	}

	public bool ShouldSerializeEid()
	{
		return __pbn__eid.HasValue;
	}

	public void ResetEid()
	{
		__pbn__eid = null;
	}

	public void SetPx(double px)
	{
		if (!ProtoPoolBase.CheckDefault(px))
		{
			this.px = px;
		}
	}

	public bool ShouldSerializePx()
	{
		return __pbn__px.HasValue;
	}

	public void ResetPx()
	{
		__pbn__px = null;
	}

	public void SetPy(double py)
	{
		if (!ProtoPoolBase.CheckDefault(py))
		{
			this.py = py;
		}
	}

	public bool ShouldSerializePy()
	{
		return __pbn__py.HasValue;
	}

	public void ResetPy()
	{
		__pbn__py = null;
	}

	public void SetAngle(double angle)
	{
		if (!ProtoPoolBase.CheckDefault(angle))
		{
			this.angle = angle;
		}
	}

	public bool ShouldSerializeAngle()
	{
		return __pbn__angle.HasValue;
	}

	public void ResetAngle()
	{
		__pbn__angle = null;
	}

	public void SetMaxa(double maxa)
	{
		if (!ProtoPoolBase.CheckDefault(maxa))
		{
			this.maxa = maxa;
		}
	}

	public bool ShouldSerializeMaxa()
	{
		return __pbn__maxa.HasValue;
	}

	public void ResetMaxa()
	{
		__pbn__maxa = null;
	}

	public void SetMaxb(double maxb)
	{
		if (!ProtoPoolBase.CheckDefault(maxb))
		{
			this.maxb = maxb;
		}
	}

	public bool ShouldSerializeMaxb()
	{
		return __pbn__maxb.HasValue;
	}

	public void ResetMaxb()
	{
		__pbn__maxb = null;
	}

	public void SetMina(double mina)
	{
		if (!ProtoPoolBase.CheckDefault(mina))
		{
			this.mina = mina;
		}
	}

	public bool ShouldSerializeMina()
	{
		return __pbn__mina.HasValue;
	}

	public void ResetMina()
	{
		__pbn__mina = null;
	}

	public void SetMinb(double minb)
	{
		if (!ProtoPoolBase.CheckDefault(minb))
		{
			this.minb = minb;
		}
	}

	public bool ShouldSerializeMinb()
	{
		return __pbn__minb.HasValue;
	}

	public void ResetMinb()
	{
		__pbn__minb = null;
	}

	public void SetType(double type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public void SetScale(double scale)
	{
		if (!ProtoPoolBase.CheckDefault(scale))
		{
			this.scale = scale;
		}
	}

	public bool ShouldSerializeScale()
	{
		return __pbn__scale.HasValue;
	}

	public void ResetScale()
	{
		__pbn__scale = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEid();
		ResetPx();
		ResetPy();
		ResetAngle();
		ResetMaxa();
		ResetMaxb();
		ResetMina();
		ResetMinb();
		ResetType();
		ResetScale();
	}
}
