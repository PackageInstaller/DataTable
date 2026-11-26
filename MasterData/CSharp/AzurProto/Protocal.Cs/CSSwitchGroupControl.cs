using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSSwitchGroupControl : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__type;

	private ulong? __pbn__control;

	private int? __pbn__angle;

	private int? __pbn__switchType;

	[ProtoMember(1, Name = "type")]
	public uint type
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

	[ProtoMember(2, Name = "control")]
	public ulong control
	{
		get
		{
			return __pbn__control.GetValueOrDefault();
		}
		set
		{
			__pbn__control = value;
		}
	}

	[ProtoMember(3, Name = "pos")]
	public Position pos { get; set; }

	[ProtoMember(4, Name = "angle")]
	public int angle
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

	[ProtoMember(5, Name = "switch_type")]
	public int switchType
	{
		get
		{
			return __pbn__switchType.GetValueOrDefault();
		}
		set
		{
			__pbn__switchType = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetType(uint type)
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

	public void SetControl(ulong control)
	{
		if (!ProtoPoolBase.CheckDefault(control))
		{
			this.control = control;
		}
	}

	public bool ShouldSerializeControl()
	{
		return __pbn__control.HasValue;
	}

	public void ResetControl()
	{
		__pbn__control = null;
	}

	public void SetAngle(int angle)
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

	public void SetSwitchType(int switchType)
	{
		if (!ProtoPoolBase.CheckDefault(switchType))
		{
			this.switchType = switchType;
		}
	}

	public bool ShouldSerializeSwitchType()
	{
		return __pbn__switchType.HasValue;
	}

	public void ResetSwitchType()
	{
		__pbn__switchType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetType();
		ResetControl();
		if (pos != null)
		{
			ProtoFactory.Recycle(pos);
			pos = null;
		}
		ResetAngle();
		ResetSwitchType();
	}
}
