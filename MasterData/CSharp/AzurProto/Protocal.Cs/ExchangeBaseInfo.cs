using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ExchangeBaseInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__isUpdate;

	private uint? __pbn__curtime;

	private uint? __pbn__lasttime;

	private bool? __pbn__settleFlag;

	private uint? __pbn__curdaySettleNum;

	private uint? __pbn__allNum;

	private uint? __pbn__allSettleNum;

	private uint? __pbn__maxGuid;

	private uint? __pbn__extraNum;

	[ProtoMember(1, Name = "is_update")]
	public bool isUpdate
	{
		get
		{
			return __pbn__isUpdate == true;
		}
		set
		{
			__pbn__isUpdate = value;
		}
	}

	[ProtoMember(2, Name = "curtime")]
	public uint curtime
	{
		get
		{
			return __pbn__curtime.GetValueOrDefault();
		}
		set
		{
			__pbn__curtime = value;
		}
	}

	[ProtoMember(3, Name = "lasttime")]
	public uint lasttime
	{
		get
		{
			return __pbn__lasttime.GetValueOrDefault();
		}
		set
		{
			__pbn__lasttime = value;
		}
	}

	[ProtoMember(4, Name = "settle_flag")]
	public bool settleFlag
	{
		get
		{
			return __pbn__settleFlag == true;
		}
		set
		{
			__pbn__settleFlag = value;
		}
	}

	[ProtoMember(5, Name = "curday_settle_num")]
	public uint curdaySettleNum
	{
		get
		{
			return __pbn__curdaySettleNum.GetValueOrDefault();
		}
		set
		{
			__pbn__curdaySettleNum = value;
		}
	}

	[ProtoMember(6, Name = "all_num")]
	public uint allNum
	{
		get
		{
			return __pbn__allNum.GetValueOrDefault();
		}
		set
		{
			__pbn__allNum = value;
		}
	}

	[ProtoMember(7, Name = "all_settle_num")]
	public uint allSettleNum
	{
		get
		{
			return __pbn__allSettleNum.GetValueOrDefault();
		}
		set
		{
			__pbn__allSettleNum = value;
		}
	}

	[ProtoMember(8, Name = "extra_award")]
	public ExchangeExtraAward extraAward { get; set; }

	[ProtoMember(9, Name = "max_guid")]
	public uint maxGuid
	{
		get
		{
			return __pbn__maxGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__maxGuid = value;
		}
	}

	[ProtoMember(10, Name = "extra_num")]
	public uint extraNum
	{
		get
		{
			return __pbn__extraNum.GetValueOrDefault();
		}
		set
		{
			__pbn__extraNum = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetIsUpdate(bool isUpdate)
	{
		if (!ProtoPoolBase.CheckDefault(isUpdate))
		{
			this.isUpdate = isUpdate;
		}
	}

	public bool ShouldSerializeIsUpdate()
	{
		return __pbn__isUpdate.HasValue;
	}

	public void ResetIsUpdate()
	{
		__pbn__isUpdate = null;
	}

	public void SetCurtime(uint curtime)
	{
		if (!ProtoPoolBase.CheckDefault(curtime))
		{
			this.curtime = curtime;
		}
	}

	public bool ShouldSerializeCurtime()
	{
		return __pbn__curtime.HasValue;
	}

	public void ResetCurtime()
	{
		__pbn__curtime = null;
	}

	public void SetLasttime(uint lasttime)
	{
		if (!ProtoPoolBase.CheckDefault(lasttime))
		{
			this.lasttime = lasttime;
		}
	}

	public bool ShouldSerializeLasttime()
	{
		return __pbn__lasttime.HasValue;
	}

	public void ResetLasttime()
	{
		__pbn__lasttime = null;
	}

	public void SetSettleFlag(bool settleFlag)
	{
		if (!ProtoPoolBase.CheckDefault(settleFlag))
		{
			this.settleFlag = settleFlag;
		}
	}

	public bool ShouldSerializeSettleFlag()
	{
		return __pbn__settleFlag.HasValue;
	}

	public void ResetSettleFlag()
	{
		__pbn__settleFlag = null;
	}

	public void SetCurdaySettleNum(uint curdaySettleNum)
	{
		if (!ProtoPoolBase.CheckDefault(curdaySettleNum))
		{
			this.curdaySettleNum = curdaySettleNum;
		}
	}

	public bool ShouldSerializeCurdaySettleNum()
	{
		return __pbn__curdaySettleNum.HasValue;
	}

	public void ResetCurdaySettleNum()
	{
		__pbn__curdaySettleNum = null;
	}

	public void SetAllNum(uint allNum)
	{
		if (!ProtoPoolBase.CheckDefault(allNum))
		{
			this.allNum = allNum;
		}
	}

	public bool ShouldSerializeAllNum()
	{
		return __pbn__allNum.HasValue;
	}

	public void ResetAllNum()
	{
		__pbn__allNum = null;
	}

	public void SetAllSettleNum(uint allSettleNum)
	{
		if (!ProtoPoolBase.CheckDefault(allSettleNum))
		{
			this.allSettleNum = allSettleNum;
		}
	}

	public bool ShouldSerializeAllSettleNum()
	{
		return __pbn__allSettleNum.HasValue;
	}

	public void ResetAllSettleNum()
	{
		__pbn__allSettleNum = null;
	}

	public void SetMaxGuid(uint maxGuid)
	{
		if (!ProtoPoolBase.CheckDefault(maxGuid))
		{
			this.maxGuid = maxGuid;
		}
	}

	public bool ShouldSerializeMaxGuid()
	{
		return __pbn__maxGuid.HasValue;
	}

	public void ResetMaxGuid()
	{
		__pbn__maxGuid = null;
	}

	public void SetExtraNum(uint extraNum)
	{
		if (!ProtoPoolBase.CheckDefault(extraNum))
		{
			this.extraNum = extraNum;
		}
	}

	public bool ShouldSerializeExtraNum()
	{
		return __pbn__extraNum.HasValue;
	}

	public void ResetExtraNum()
	{
		__pbn__extraNum = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetIsUpdate();
		ResetCurtime();
		ResetLasttime();
		ResetSettleFlag();
		ResetCurdaySettleNum();
		ResetAllNum();
		ResetAllSettleNum();
		if (extraAward != null)
		{
			ProtoFactory.Recycle(extraAward);
			extraAward = null;
		}
		ResetMaxGuid();
		ResetExtraNum();
	}
}
