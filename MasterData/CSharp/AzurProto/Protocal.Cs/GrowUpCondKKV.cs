using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpCondKKV : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__key1;

	private uint? __pbn__key2;

	private uint? __pbn__value;

	[ProtoMember(1, Name = "key1")]
	public uint key1
	{
		get
		{
			return __pbn__key1.GetValueOrDefault();
		}
		set
		{
			__pbn__key1 = value;
		}
	}

	[ProtoMember(2, Name = "key2")]
	public uint key2
	{
		get
		{
			return __pbn__key2.GetValueOrDefault();
		}
		set
		{
			__pbn__key2 = value;
		}
	}

	[ProtoMember(3, Name = "value")]
	public uint value
	{
		get
		{
			return __pbn__value.GetValueOrDefault();
		}
		set
		{
			__pbn__value = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetKey1(uint key1)
	{
		if (!ProtoPoolBase.CheckDefault(key1))
		{
			this.key1 = key1;
		}
	}

	public bool ShouldSerializeKey1()
	{
		return __pbn__key1.HasValue;
	}

	public void ResetKey1()
	{
		__pbn__key1 = null;
	}

	public void SetKey2(uint key2)
	{
		if (!ProtoPoolBase.CheckDefault(key2))
		{
			this.key2 = key2;
		}
	}

	public bool ShouldSerializeKey2()
	{
		return __pbn__key2.HasValue;
	}

	public void ResetKey2()
	{
		__pbn__key2 = null;
	}

	public void SetValue(uint value)
	{
		if (!ProtoPoolBase.CheckDefault(value))
		{
			this.value = value;
		}
	}

	public bool ShouldSerializeValue()
	{
		return __pbn__value.HasValue;
	}

	public void ResetValue()
	{
		__pbn__value = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetKey1();
		ResetKey2();
		ResetValue();
	}
}
