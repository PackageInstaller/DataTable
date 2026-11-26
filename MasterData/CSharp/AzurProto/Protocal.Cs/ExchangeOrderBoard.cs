using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ExchangeOrderBoard : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__startTime;

	private uint? __pbn__endTime;

	private uint? __pbn__refreshTimes;

	[ProtoMember(1, Name = "start_time")]
	public uint startTime
	{
		get
		{
			return __pbn__startTime.GetValueOrDefault();
		}
		set
		{
			__pbn__startTime = value;
		}
	}

	[ProtoMember(2, Name = "end_time")]
	public uint endTime
	{
		get
		{
			return __pbn__endTime.GetValueOrDefault();
		}
		set
		{
			__pbn__endTime = value;
		}
	}

	[ProtoMember(3, Name = "refresh_times")]
	public uint refreshTimes
	{
		get
		{
			return __pbn__refreshTimes.GetValueOrDefault();
		}
		set
		{
			__pbn__refreshTimes = value;
		}
	}

	[ProtoMember(4, Name = "order_guid")]
	public List<OrderBase> orderGuids { get; } = new List<OrderBase>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetStartTime(uint startTime)
	{
		if (!ProtoPoolBase.CheckDefault(startTime))
		{
			this.startTime = startTime;
		}
	}

	public bool ShouldSerializeStartTime()
	{
		return __pbn__startTime.HasValue;
	}

	public void ResetStartTime()
	{
		__pbn__startTime = null;
	}

	public void SetEndTime(uint endTime)
	{
		if (!ProtoPoolBase.CheckDefault(endTime))
		{
			this.endTime = endTime;
		}
	}

	public bool ShouldSerializeEndTime()
	{
		return __pbn__endTime.HasValue;
	}

	public void ResetEndTime()
	{
		__pbn__endTime = null;
	}

	public void SetRefreshTimes(uint refreshTimes)
	{
		if (!ProtoPoolBase.CheckDefault(refreshTimes))
		{
			this.refreshTimes = refreshTimes;
		}
	}

	public bool ShouldSerializeRefreshTimes()
	{
		return __pbn__refreshTimes.HasValue;
	}

	public void ResetRefreshTimes()
	{
		__pbn__refreshTimes = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetStartTime();
		ResetEndTime();
		ResetRefreshTimes();
		foreach (OrderBase orderGuid in orderGuids)
		{
			if (orderGuid != null)
			{
				ProtoFactory.Recycle(orderGuid);
			}
		}
		orderGuids.Clear();
	}
}
