using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeDecoration : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__guid;

	private uint? __pbn__itemId;

	private float? __pbn__px;

	private float? __pbn__py;

	private float? __pbn__pz;

	private float? __pbn__rotation;

	private uint? __pbn__fguid;

	[ProtoMember(1, Name = "guid")]
	public uint guid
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

	[ProtoMember(2, Name = "item_id")]
	public uint itemId
	{
		get
		{
			return __pbn__itemId.GetValueOrDefault();
		}
		set
		{
			__pbn__itemId = value;
		}
	}

	[ProtoMember(3, Name = "px")]
	public float px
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

	[ProtoMember(4, Name = "py")]
	public float py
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

	[ProtoMember(5, Name = "pz")]
	public float pz
	{
		get
		{
			return __pbn__pz.GetValueOrDefault();
		}
		set
		{
			__pbn__pz = value;
		}
	}

	[ProtoMember(6, Name = "rotation")]
	public float rotation
	{
		get
		{
			return __pbn__rotation.GetValueOrDefault();
		}
		set
		{
			__pbn__rotation = value;
		}
	}

	[ProtoMember(7, Name = "fguid")]
	public uint fguid
	{
		get
		{
			return __pbn__fguid.GetValueOrDefault();
		}
		set
		{
			__pbn__fguid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuid(uint guid)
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

	public void SetItemId(uint itemId)
	{
		if (!ProtoPoolBase.CheckDefault(itemId))
		{
			this.itemId = itemId;
		}
	}

	public bool ShouldSerializeItemId()
	{
		return __pbn__itemId.HasValue;
	}

	public void ResetItemId()
	{
		__pbn__itemId = null;
	}

	public void SetPx(float px)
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

	public void SetPy(float py)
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

	public void SetPz(float pz)
	{
		if (!ProtoPoolBase.CheckDefault(pz))
		{
			this.pz = pz;
		}
	}

	public bool ShouldSerializePz()
	{
		return __pbn__pz.HasValue;
	}

	public void ResetPz()
	{
		__pbn__pz = null;
	}

	public void SetRotation(float rotation)
	{
		if (!ProtoPoolBase.CheckDefault(rotation))
		{
			this.rotation = rotation;
		}
	}

	public bool ShouldSerializeRotation()
	{
		return __pbn__rotation.HasValue;
	}

	public void ResetRotation()
	{
		__pbn__rotation = null;
	}

	public void SetFguid(uint fguid)
	{
		if (!ProtoPoolBase.CheckDefault(fguid))
		{
			this.fguid = fguid;
		}
	}

	public bool ShouldSerializeFguid()
	{
		return __pbn__fguid.HasValue;
	}

	public void ResetFguid()
	{
		__pbn__fguid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetItemId();
		ResetPx();
		ResetPy();
		ResetPz();
		ResetRotation();
		ResetFguid();
	}
}
