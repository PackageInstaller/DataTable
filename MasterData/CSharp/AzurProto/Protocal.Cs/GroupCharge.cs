using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GroupCharge : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__lastdaytime;

	private uint? __pbn__reduceTime;

	private uint? __pbn__banTime;

	private uint? __pbn__addHp;

	private uint? __pbn__curValue;

	[ProtoMember(3, Name = "lastdaytime")]
	public uint lastdaytime
	{
		get
		{
			return __pbn__lastdaytime.GetValueOrDefault();
		}
		set
		{
			__pbn__lastdaytime = value;
		}
	}

	[ProtoMember(4, Name = "reduce_time")]
	public uint reduceTime
	{
		get
		{
			return __pbn__reduceTime.GetValueOrDefault();
		}
		set
		{
			__pbn__reduceTime = value;
		}
	}

	[ProtoMember(5, Name = "ban_time")]
	public uint banTime
	{
		get
		{
			return __pbn__banTime.GetValueOrDefault();
		}
		set
		{
			__pbn__banTime = value;
		}
	}

	[ProtoMember(6, Name = "add_hp")]
	public uint addHp
	{
		get
		{
			return __pbn__addHp.GetValueOrDefault();
		}
		set
		{
			__pbn__addHp = value;
		}
	}

	[ProtoMember(7, Name = "cur_value")]
	public uint curValue
	{
		get
		{
			return __pbn__curValue.GetValueOrDefault();
		}
		set
		{
			__pbn__curValue = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetLastdaytime(uint lastdaytime)
	{
		if (!ProtoPoolBase.CheckDefault(lastdaytime))
		{
			this.lastdaytime = lastdaytime;
		}
	}

	public bool ShouldSerializeLastdaytime()
	{
		return __pbn__lastdaytime.HasValue;
	}

	public void ResetLastdaytime()
	{
		__pbn__lastdaytime = null;
	}

	public void SetReduceTime(uint reduceTime)
	{
		if (!ProtoPoolBase.CheckDefault(reduceTime))
		{
			this.reduceTime = reduceTime;
		}
	}

	public bool ShouldSerializeReduceTime()
	{
		return __pbn__reduceTime.HasValue;
	}

	public void ResetReduceTime()
	{
		__pbn__reduceTime = null;
	}

	public void SetBanTime(uint banTime)
	{
		if (!ProtoPoolBase.CheckDefault(banTime))
		{
			this.banTime = banTime;
		}
	}

	public bool ShouldSerializeBanTime()
	{
		return __pbn__banTime.HasValue;
	}

	public void ResetBanTime()
	{
		__pbn__banTime = null;
	}

	public void SetAddHp(uint addHp)
	{
		if (!ProtoPoolBase.CheckDefault(addHp))
		{
			this.addHp = addHp;
		}
	}

	public bool ShouldSerializeAddHp()
	{
		return __pbn__addHp.HasValue;
	}

	public void ResetAddHp()
	{
		__pbn__addHp = null;
	}

	public void SetCurValue(uint curValue)
	{
		if (!ProtoPoolBase.CheckDefault(curValue))
		{
			this.curValue = curValue;
		}
	}

	public bool ShouldSerializeCurValue()
	{
		return __pbn__curValue.HasValue;
	}

	public void ResetCurValue()
	{
		__pbn__curValue = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetLastdaytime();
		ResetReduceTime();
		ResetBanTime();
		ResetAddHp();
		ResetCurValue();
	}
}
