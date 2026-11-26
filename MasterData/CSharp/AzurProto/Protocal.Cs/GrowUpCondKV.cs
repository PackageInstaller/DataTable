using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpCondKV : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__key;

	private uint? __pbn__value;

	[ProtoMember(1, Name = "key")]
	public uint key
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

	[ProtoMember(2, Name = "value")]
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

	public void SetKey(uint key)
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
		ResetKey();
		ResetValue();
	}
}
