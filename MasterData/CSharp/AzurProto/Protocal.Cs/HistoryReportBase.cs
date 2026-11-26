using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HistoryReportBase : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__historyTime;

	private uint? __pbn__profit;

	private uint? __pbn__settleNum;

	private uint? __pbn__extraNum;

	[ProtoMember(1, Name = "history_time")]
	public uint historyTime
	{
		get
		{
			return __pbn__historyTime.GetValueOrDefault();
		}
		set
		{
			__pbn__historyTime = value;
		}
	}

	[ProtoMember(2, Name = "profit")]
	public uint profit
	{
		get
		{
			return __pbn__profit.GetValueOrDefault();
		}
		set
		{
			__pbn__profit = value;
		}
	}

	[ProtoMember(3, Name = "settle_num")]
	public uint settleNum
	{
		get
		{
			return __pbn__settleNum.GetValueOrDefault();
		}
		set
		{
			__pbn__settleNum = value;
		}
	}

	[ProtoMember(4, Name = "extra_num")]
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

	public void SetHistoryTime(uint historyTime)
	{
		if (!ProtoPoolBase.CheckDefault(historyTime))
		{
			this.historyTime = historyTime;
		}
	}

	public bool ShouldSerializeHistoryTime()
	{
		return __pbn__historyTime.HasValue;
	}

	public void ResetHistoryTime()
	{
		__pbn__historyTime = null;
	}

	public void SetProfit(uint profit)
	{
		if (!ProtoPoolBase.CheckDefault(profit))
		{
			this.profit = profit;
		}
	}

	public bool ShouldSerializeProfit()
	{
		return __pbn__profit.HasValue;
	}

	public void ResetProfit()
	{
		__pbn__profit = null;
	}

	public void SetSettleNum(uint settleNum)
	{
		if (!ProtoPoolBase.CheckDefault(settleNum))
		{
			this.settleNum = settleNum;
		}
	}

	public bool ShouldSerializeSettleNum()
	{
		return __pbn__settleNum.HasValue;
	}

	public void ResetSettleNum()
	{
		__pbn__settleNum = null;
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
		ResetHistoryTime();
		ResetProfit();
		ResetSettleNum();
		ResetExtraNum();
	}
}
