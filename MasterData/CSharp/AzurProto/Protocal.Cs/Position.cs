using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class Position : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private int? __pbn__x;

	private int? __pbn__y;

	private int? __pbn__z;

	[ProtoMember(1, Name = "x", DataFormat = DataFormat.ZigZag)]
	public int x
	{
		get
		{
			return __pbn__x.GetValueOrDefault();
		}
		set
		{
			__pbn__x = value;
		}
	}

	[ProtoMember(2, Name = "y", DataFormat = DataFormat.ZigZag)]
	public int y
	{
		get
		{
			return __pbn__y.GetValueOrDefault();
		}
		set
		{
			__pbn__y = value;
		}
	}

	[ProtoMember(3, Name = "z", DataFormat = DataFormat.ZigZag)]
	public int z
	{
		get
		{
			return __pbn__z.GetValueOrDefault();
		}
		set
		{
			__pbn__z = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetX(int x)
	{
		if (!ProtoPoolBase.CheckDefault(x))
		{
			this.x = x;
		}
	}

	public bool ShouldSerializeX()
	{
		return __pbn__x.HasValue;
	}

	public void ResetX()
	{
		__pbn__x = null;
	}

	public void SetY(int y)
	{
		if (!ProtoPoolBase.CheckDefault(y))
		{
			this.y = y;
		}
	}

	public bool ShouldSerializeY()
	{
		return __pbn__y.HasValue;
	}

	public void ResetY()
	{
		__pbn__y = null;
	}

	public void SetZ(int z)
	{
		if (!ProtoPoolBase.CheckDefault(z))
		{
			this.z = z;
		}
	}

	public bool ShouldSerializeZ()
	{
		return __pbn__z.HasValue;
	}

	public void ResetZ()
	{
		__pbn__z = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetX();
		ResetY();
		ResetZ();
	}
}
