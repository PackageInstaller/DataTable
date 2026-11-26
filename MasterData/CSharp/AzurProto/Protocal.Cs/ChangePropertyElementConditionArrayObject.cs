using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ChangePropertyElementConditionArrayObject : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__changeValue;

	private ulong? __pbn__lastOutPut;

	private int? __pbn__changeCount;

	private uint? __pbn__layer;

	private uint? __pbn__index;

	[ProtoMember(1, Name = "change_value")]
	public ulong changeValue
	{
		get
		{
			return __pbn__changeValue.GetValueOrDefault();
		}
		set
		{
			__pbn__changeValue = value;
		}
	}

	[ProtoMember(2, Name = "last_out_put")]
	public ulong lastOutPut
	{
		get
		{
			return __pbn__lastOutPut.GetValueOrDefault();
		}
		set
		{
			__pbn__lastOutPut = value;
		}
	}

	[ProtoMember(3, Name = "change_count", DataFormat = DataFormat.ZigZag)]
	public int changeCount
	{
		get
		{
			return __pbn__changeCount.GetValueOrDefault();
		}
		set
		{
			__pbn__changeCount = value;
		}
	}

	[ProtoMember(4, Name = "layer")]
	public uint layer
	{
		get
		{
			return __pbn__layer.GetValueOrDefault();
		}
		set
		{
			__pbn__layer = value;
		}
	}

	[ProtoMember(5, Name = "index")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetChangeValue(ulong changeValue)
	{
		if (!ProtoPoolBase.CheckDefault(changeValue))
		{
			this.changeValue = changeValue;
		}
	}

	public bool ShouldSerializeChangeValue()
	{
		return __pbn__changeValue.HasValue;
	}

	public void ResetChangeValue()
	{
		__pbn__changeValue = null;
	}

	public void SetLastOutPut(ulong lastOutPut)
	{
		if (!ProtoPoolBase.CheckDefault(lastOutPut))
		{
			this.lastOutPut = lastOutPut;
		}
	}

	public bool ShouldSerializeLastOutPut()
	{
		return __pbn__lastOutPut.HasValue;
	}

	public void ResetLastOutPut()
	{
		__pbn__lastOutPut = null;
	}

	public void SetChangeCount(int changeCount)
	{
		if (!ProtoPoolBase.CheckDefault(changeCount))
		{
			this.changeCount = changeCount;
		}
	}

	public bool ShouldSerializeChangeCount()
	{
		return __pbn__changeCount.HasValue;
	}

	public void ResetChangeCount()
	{
		__pbn__changeCount = null;
	}

	public void SetLayer(uint layer)
	{
		if (!ProtoPoolBase.CheckDefault(layer))
		{
			this.layer = layer;
		}
	}

	public bool ShouldSerializeLayer()
	{
		return __pbn__layer.HasValue;
	}

	public void ResetLayer()
	{
		__pbn__layer = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetChangeValue();
		ResetLastOutPut();
		ResetChangeCount();
		ResetLayer();
		ResetIndex();
	}
}
