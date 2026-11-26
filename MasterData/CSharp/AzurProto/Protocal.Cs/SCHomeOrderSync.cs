using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCHomeOrderSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__refreshTime;

	private ulong? __pbn__nextRefreshTime;

	private uint? __pbn__refreshCount;

	private bool? __pbn__isAll;

	private uint? __pbn__homeMoney;

	[ProtoMember(1, Name = "refresh_time")]
	public ulong refreshTime
	{
		get
		{
			return __pbn__refreshTime.GetValueOrDefault();
		}
		set
		{
			__pbn__refreshTime = value;
		}
	}

	[ProtoMember(2, Name = "next_refresh_time")]
	public ulong nextRefreshTime
	{
		get
		{
			return __pbn__nextRefreshTime.GetValueOrDefault();
		}
		set
		{
			__pbn__nextRefreshTime = value;
		}
	}

	[ProtoMember(3, Name = "orders")]
	public List<HomeOrder> orders { get; } = new List<HomeOrder>();

	[ProtoMember(4, Name = "events")]
	public List<HomeOrderEvent> events { get; } = new List<HomeOrderEvent>();

	[ProtoMember(5, Name = "future_events")]
	public List<HomeOrderEvent> futureEvents { get; } = new List<HomeOrderEvent>();

	[ProtoMember(6, Name = "del_orders")]
	public uint[] delOrders { get; set; }

	[ProtoMember(7, Name = "refresh_count")]
	public uint refreshCount
	{
		get
		{
			return __pbn__refreshCount.GetValueOrDefault();
		}
		set
		{
			__pbn__refreshCount = value;
		}
	}

	[ProtoMember(8, Name = "is_all")]
	public bool isAll
	{
		get
		{
			return __pbn__isAll == true;
		}
		set
		{
			__pbn__isAll = value;
		}
	}

	[ProtoMember(9, Name = "home_money")]
	public uint homeMoney
	{
		get
		{
			return __pbn__homeMoney.GetValueOrDefault();
		}
		set
		{
			__pbn__homeMoney = value;
		}
	}

	[ProtoMember(10, Name = "order_replace")]
	public List<HomeOrderReplace> orderReplaces { get; } = new List<HomeOrderReplace>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRefreshTime(ulong refreshTime)
	{
		if (!ProtoPoolBase.CheckDefault(refreshTime))
		{
			this.refreshTime = refreshTime;
		}
	}

	public bool ShouldSerializeRefreshTime()
	{
		return __pbn__refreshTime.HasValue;
	}

	public void ResetRefreshTime()
	{
		__pbn__refreshTime = null;
	}

	public void SetNextRefreshTime(ulong nextRefreshTime)
	{
		if (!ProtoPoolBase.CheckDefault(nextRefreshTime))
		{
			this.nextRefreshTime = nextRefreshTime;
		}
	}

	public bool ShouldSerializeNextRefreshTime()
	{
		return __pbn__nextRefreshTime.HasValue;
	}

	public void ResetNextRefreshTime()
	{
		__pbn__nextRefreshTime = null;
	}

	public void SetRefreshCount(uint refreshCount)
	{
		if (!ProtoPoolBase.CheckDefault(refreshCount))
		{
			this.refreshCount = refreshCount;
		}
	}

	public bool ShouldSerializeRefreshCount()
	{
		return __pbn__refreshCount.HasValue;
	}

	public void ResetRefreshCount()
	{
		__pbn__refreshCount = null;
	}

	public void SetIsAll(bool isAll)
	{
		if (!ProtoPoolBase.CheckDefault(isAll))
		{
			this.isAll = isAll;
		}
	}

	public bool ShouldSerializeIsAll()
	{
		return __pbn__isAll.HasValue;
	}

	public void ResetIsAll()
	{
		__pbn__isAll = null;
	}

	public void SetHomeMoney(uint homeMoney)
	{
		if (!ProtoPoolBase.CheckDefault(homeMoney))
		{
			this.homeMoney = homeMoney;
		}
	}

	public bool ShouldSerializeHomeMoney()
	{
		return __pbn__homeMoney.HasValue;
	}

	public void ResetHomeMoney()
	{
		__pbn__homeMoney = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetRefreshTime();
		ResetNextRefreshTime();
		foreach (HomeOrder order in orders)
		{
			if (order != null)
			{
				ProtoFactory.Recycle(order);
			}
		}
		orders.Clear();
		foreach (HomeOrderEvent @event in events)
		{
			if (@event != null)
			{
				ProtoFactory.Recycle(@event);
			}
		}
		events.Clear();
		foreach (HomeOrderEvent futureEvent in futureEvents)
		{
			if (futureEvent != null)
			{
				ProtoFactory.Recycle(futureEvent);
			}
		}
		futureEvents.Clear();
		delOrders = null;
		ResetRefreshCount();
		ResetIsAll();
		ResetHomeMoney();
		foreach (HomeOrderReplace orderReplace in orderReplaces)
		{
			if (orderReplace != null)
			{
				ProtoFactory.Recycle(orderReplace);
			}
		}
		orderReplaces.Clear();
	}
}
