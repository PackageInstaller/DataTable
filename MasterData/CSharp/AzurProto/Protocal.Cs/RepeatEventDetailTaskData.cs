using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RepeatEventDetailTaskData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__value;

	private uint? __pbn__configValue;

	[ProtoMember(1, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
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

	[ProtoMember(3, Name = "config_value")]
	public uint configValue
	{
		get
		{
			return __pbn__configValue.GetValueOrDefault();
		}
		set
		{
			__pbn__configValue = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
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

	public void SetConfigValue(uint configValue)
	{
		if (!ProtoPoolBase.CheckDefault(configValue))
		{
			this.configValue = configValue;
		}
	}

	public bool ShouldSerializeConfigValue()
	{
		return __pbn__configValue.HasValue;
	}

	public void ResetConfigValue()
	{
		__pbn__configValue = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetValue();
		ResetConfigValue();
	}
}
