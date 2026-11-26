using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CardBase : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__day;

	private uint? __pbn__stage;

	private uint? __pbn__money;

	private uint? __pbn__type;

	[ProtoMember(1, Name = "day")]
	public uint day
	{
		get
		{
			return __pbn__day.GetValueOrDefault();
		}
		set
		{
			__pbn__day = value;
		}
	}

	[ProtoMember(2, Name = "stage")]
	public uint stage
	{
		get
		{
			return __pbn__stage.GetValueOrDefault();
		}
		set
		{
			__pbn__stage = value;
		}
	}

	[ProtoMember(3, Name = "money")]
	public uint money
	{
		get
		{
			return __pbn__money.GetValueOrDefault();
		}
		set
		{
			__pbn__money = value;
		}
	}

	[ProtoMember(4, Name = "type")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetDay(uint day)
	{
		if (!ProtoPoolBase.CheckDefault(day))
		{
			this.day = day;
		}
	}

	public bool ShouldSerializeDay()
	{
		return __pbn__day.HasValue;
	}

	public void ResetDay()
	{
		__pbn__day = null;
	}

	public void SetStage(uint stage)
	{
		if (!ProtoPoolBase.CheckDefault(stage))
		{
			this.stage = stage;
		}
	}

	public bool ShouldSerializeStage()
	{
		return __pbn__stage.HasValue;
	}

	public void ResetStage()
	{
		__pbn__stage = null;
	}

	public void SetMoney(uint money)
	{
		if (!ProtoPoolBase.CheckDefault(money))
		{
			this.money = money;
		}
	}

	public bool ShouldSerializeMoney()
	{
		return __pbn__money.HasValue;
	}

	public void ResetMoney()
	{
		__pbn__money = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDay();
		ResetStage();
		ResetMoney();
		ResetType();
	}
}
