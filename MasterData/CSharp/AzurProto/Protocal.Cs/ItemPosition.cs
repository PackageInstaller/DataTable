using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ItemPosition : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__px;

	private uint? __pbn__py;

	[ProtoMember(1, Name = "px")]
	public uint px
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

	[ProtoMember(2, Name = "py")]
	public uint py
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPx(uint px)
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

	public void SetPy(uint py)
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPx();
		ResetPy();
	}
}
