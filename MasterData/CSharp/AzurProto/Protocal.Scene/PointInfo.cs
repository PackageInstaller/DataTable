using ProtoBuf;

namespace Protocal.Scene;

[ProtoContract]
public class PointInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__posx;

	private uint? __pbn__posy;

	private uint? __pbn__posz;

	private uint? __pbn__angle;

	[ProtoMember(1, Name = "posx")]
	public uint posx
	{
		get
		{
			return __pbn__posx.GetValueOrDefault();
		}
		set
		{
			__pbn__posx = value;
		}
	}

	[ProtoMember(2, Name = "posy")]
	public uint posy
	{
		get
		{
			return __pbn__posy.GetValueOrDefault();
		}
		set
		{
			__pbn__posy = value;
		}
	}

	[ProtoMember(3, Name = "posz")]
	public uint posz
	{
		get
		{
			return __pbn__posz.GetValueOrDefault();
		}
		set
		{
			__pbn__posz = value;
		}
	}

	[ProtoMember(4, Name = "angle")]
	public uint angle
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPosx(uint posx)
	{
		if (!ProtoPoolBase.CheckDefault(posx))
		{
			this.posx = posx;
		}
	}

	public bool ShouldSerializePosx()
	{
		return __pbn__posx.HasValue;
	}

	public void ResetPosx()
	{
		__pbn__posx = null;
	}

	public void SetPosy(uint posy)
	{
		if (!ProtoPoolBase.CheckDefault(posy))
		{
			this.posy = posy;
		}
	}

	public bool ShouldSerializePosy()
	{
		return __pbn__posy.HasValue;
	}

	public void ResetPosy()
	{
		__pbn__posy = null;
	}

	public void SetPosz(uint posz)
	{
		if (!ProtoPoolBase.CheckDefault(posz))
		{
			this.posz = posz;
		}
	}

	public bool ShouldSerializePosz()
	{
		return __pbn__posz.HasValue;
	}

	public void ResetPosz()
	{
		__pbn__posz = null;
	}

	public void SetAngle(uint angle)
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPosx();
		ResetPosy();
		ResetPosz();
		ResetAngle();
	}
}
