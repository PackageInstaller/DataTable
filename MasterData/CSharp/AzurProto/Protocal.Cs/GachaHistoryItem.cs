using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GachaHistoryItem : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__recordId;

	private uint? __pbn__poolId;

	private ulong? __pbn__gachaTime;

	[ProtoMember(1, Name = "record_id")]
	public ulong recordId
	{
		get
		{
			return __pbn__recordId.GetValueOrDefault();
		}
		set
		{
			__pbn__recordId = value;
		}
	}

	[ProtoMember(2, Name = "item")]
	public List<RewardItemInfo> items { get; } = new List<RewardItemInfo>();

	[ProtoMember(3, Name = "pool_id")]
	public uint poolId
	{
		get
		{
			return __pbn__poolId.GetValueOrDefault();
		}
		set
		{
			__pbn__poolId = value;
		}
	}

	[ProtoMember(4, Name = "gacha_time")]
	public ulong gachaTime
	{
		get
		{
			return __pbn__gachaTime.GetValueOrDefault();
		}
		set
		{
			__pbn__gachaTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRecordId(ulong recordId)
	{
		if (!ProtoPoolBase.CheckDefault(recordId))
		{
			this.recordId = recordId;
		}
	}

	public bool ShouldSerializeRecordId()
	{
		return __pbn__recordId.HasValue;
	}

	public void ResetRecordId()
	{
		__pbn__recordId = null;
	}

	public void SetPoolId(uint poolId)
	{
		if (!ProtoPoolBase.CheckDefault(poolId))
		{
			this.poolId = poolId;
		}
	}

	public bool ShouldSerializePoolId()
	{
		return __pbn__poolId.HasValue;
	}

	public void ResetPoolId()
	{
		__pbn__poolId = null;
	}

	public void SetGachaTime(ulong gachaTime)
	{
		if (!ProtoPoolBase.CheckDefault(gachaTime))
		{
			this.gachaTime = gachaTime;
		}
	}

	public bool ShouldSerializeGachaTime()
	{
		return __pbn__gachaTime.HasValue;
	}

	public void ResetGachaTime()
	{
		__pbn__gachaTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetRecordId();
		foreach (RewardItemInfo item in items)
		{
			if (item != null)
			{
				ProtoFactory.Recycle(item);
			}
		}
		items.Clear();
		ResetPoolId();
		ResetGachaTime();
	}
}
