using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class OrnamentSecondAttr : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__type;

	private int? __pbn__key;

	private int? __pbn__val;

	private uint? __pbn__sort;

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

	[ProtoMember(2, Name = "key")]
	public int key
	{
		get
		{
			return __pbn__key.GetValueOrDefault();
		}
		set
		{
			__pbn__key = value;
		}
	}

	[ProtoMember(3, Name = "val")]
	public int val
	{
		get
		{
			return __pbn__val.GetValueOrDefault();
		}
		set
		{
			__pbn__val = value;
		}
	}

	[ProtoMember(4, Name = "sort")]
	public uint sort
	{
		get
		{
			return __pbn__sort.GetValueOrDefault();
		}
		set
		{
			__pbn__sort = value;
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

	public void SetKey(int key)
	{
		if (!ProtoPoolBase.CheckDefault(key))
		{
			this.key = key;
		}
	}

	public bool ShouldSerializeKey()
	{
		return __pbn__key.HasValue;
	}

	public void ResetKey()
	{
		__pbn__key = null;
	}

	public void SetVal(int val)
	{
		if (!ProtoPoolBase.CheckDefault(val))
		{
			this.val = val;
		}
	}

	public bool ShouldSerializeVal()
	{
		return __pbn__val.HasValue;
	}

	public void ResetVal()
	{
		__pbn__val = null;
	}

	public void SetSort(uint sort)
	{
		if (!ProtoPoolBase.CheckDefault(sort))
		{
			this.sort = sort;
		}
	}

	public bool ShouldSerializeSort()
	{
		return __pbn__sort.HasValue;
	}

	public void ResetSort()
	{
		__pbn__sort = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetType();
		ResetKey();
		ResetVal();
		ResetSort();
	}
}
