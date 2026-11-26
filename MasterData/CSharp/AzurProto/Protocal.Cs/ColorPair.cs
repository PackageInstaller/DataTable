using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ColorPair : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__index;

	private uint? __pbn__colorId;

	[ProtoMember(1, Name = "index")]
	public uint index
	{
		get
		{
			return __pbn__index.GetValueOrDefault();
		}
		set
		{
			__pbn__index = value;
		}
	}

	[ProtoMember(2, Name = "color_id")]
	public uint colorId
	{
		get
		{
			return __pbn__colorId.GetValueOrDefault();
		}
		set
		{
			__pbn__colorId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetIndex(uint index)
	{
		if (!ProtoPoolBase.CheckDefault(index))
		{
			this.index = index;
		}
	}

	public bool ShouldSerializeIndex()
	{
		return __pbn__index.HasValue;
	}

	public void ResetIndex()
	{
		__pbn__index = null;
	}

	public void SetColorId(uint colorId)
	{
		if (!ProtoPoolBase.CheckDefault(colorId))
		{
			this.colorId = colorId;
		}
	}

	public bool ShouldSerializeColorId()
	{
		return __pbn__colorId.HasValue;
	}

	public void ResetColorId()
	{
		__pbn__colorId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetIndex();
		ResetColorId();
	}
}
