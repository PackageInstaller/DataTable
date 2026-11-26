using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ActivityGrowUpAttrChangeSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__activityId;

	private GrowupAttrChangeType? __pbn__changeType;

	private uint? __pbn__money;

	[ProtoMember(1, Name = "activity_id")]
	public uint activityId
	{
		get
		{
			return __pbn__activityId.GetValueOrDefault();
		}
		set
		{
			__pbn__activityId = value;
		}
	}

	[ProtoMember(2, Name = "change_type")]
	[DefaultValue(GrowupAttrChangeType.GrowupAttrChangeNone)]
	public GrowupAttrChangeType changeType
	{
		get
		{
			return __pbn__changeType.GetValueOrDefault();
		}
		set
		{
			__pbn__changeType = value;
		}
	}

	[ProtoMember(3, Name = "growup_attr_change")]
	public List<GrowUpAttrChange> growupAttrChanges { get; } = new List<GrowUpAttrChange>();

	[ProtoMember(4, Name = "money")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetActivityId(uint activityId)
	{
		if (!ProtoPoolBase.CheckDefault(activityId))
		{
			this.activityId = activityId;
		}
	}

	public bool ShouldSerializeActivityId()
	{
		return __pbn__activityId.HasValue;
	}

	public void ResetActivityId()
	{
		__pbn__activityId = null;
	}

	public void SetChangeType(GrowupAttrChangeType changeType)
	{
		if (!ProtoPoolBase.CheckDefault(in changeType))
		{
			this.changeType = changeType;
		}
	}

	public bool ShouldSerializeChangeType()
	{
		return __pbn__changeType.HasValue;
	}

	public void ResetChangeType()
	{
		__pbn__changeType = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetActivityId();
		ResetChangeType();
		foreach (GrowUpAttrChange growupAttrChange in growupAttrChanges)
		{
			if (growupAttrChange != null)
			{
				ProtoFactory.Recycle(growupAttrChange);
			}
		}
		growupAttrChanges.Clear();
		ResetMoney();
	}
}
