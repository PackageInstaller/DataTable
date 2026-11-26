using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerBirthdayInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__month;

	private uint? __pbn__day;

	[ProtoMember(1, Name = "month")]
	public uint month
	{
		get
		{
			return __pbn__month.GetValueOrDefault();
		}
		set
		{
			__pbn__month = value;
		}
	}

	[ProtoMember(2, Name = "day")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMonth(uint month)
	{
		if (!ProtoPoolBase.CheckDefault(month))
		{
			this.month = month;
		}
	}

	public bool ShouldSerializeMonth()
	{
		return __pbn__month.HasValue;
	}

	public void ResetMonth()
	{
		__pbn__month = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMonth();
		ResetDay();
	}
}
