using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RelativeScale3D : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private float? __pbn__scaleX;

	private float? __pbn__scaleY;

	private float? __pbn__scaleZ;

	[ProtoMember(1, Name = "scale_x")]
	public float scaleX
	{
		get
		{
			return __pbn__scaleX.GetValueOrDefault();
		}
		set
		{
			__pbn__scaleX = value;
		}
	}

	[ProtoMember(2, Name = "scale_y")]
	public float scaleY
	{
		get
		{
			return __pbn__scaleY.GetValueOrDefault();
		}
		set
		{
			__pbn__scaleY = value;
		}
	}

	[ProtoMember(3, Name = "scale_z")]
	public float scaleZ
	{
		get
		{
			return __pbn__scaleZ.GetValueOrDefault();
		}
		set
		{
			__pbn__scaleZ = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetScaleX(float scaleX)
	{
		if (!ProtoPoolBase.CheckDefault(scaleX))
		{
			this.scaleX = scaleX;
		}
	}

	public bool ShouldSerializeScaleX()
	{
		return __pbn__scaleX.HasValue;
	}

	public void ResetScaleX()
	{
		__pbn__scaleX = null;
	}

	public void SetScaleY(float scaleY)
	{
		if (!ProtoPoolBase.CheckDefault(scaleY))
		{
			this.scaleY = scaleY;
		}
	}

	public bool ShouldSerializeScaleY()
	{
		return __pbn__scaleY.HasValue;
	}

	public void ResetScaleY()
	{
		__pbn__scaleY = null;
	}

	public void SetScaleZ(float scaleZ)
	{
		if (!ProtoPoolBase.CheckDefault(scaleZ))
		{
			this.scaleZ = scaleZ;
		}
	}

	public bool ShouldSerializeScaleZ()
	{
		return __pbn__scaleZ.HasValue;
	}

	public void ResetScaleZ()
	{
		__pbn__scaleZ = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetScaleX();
		ResetScaleY();
		ResetScaleZ();
	}
}
