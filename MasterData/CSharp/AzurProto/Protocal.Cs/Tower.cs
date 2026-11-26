using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class Tower : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__towerId;

	private uint? __pbn__towerTime;

	[ProtoMember(1, Name = "tower_id")]
	public uint towerId
	{
		get
		{
			return __pbn__towerId.GetValueOrDefault();
		}
		set
		{
			__pbn__towerId = value;
		}
	}

	[ProtoMember(2, Name = "tower_time")]
	public uint towerTime
	{
		get
		{
			return __pbn__towerTime.GetValueOrDefault();
		}
		set
		{
			__pbn__towerTime = value;
		}
	}

	[ProtoMember(3, Name = "first_reward_record")]
	public uint[] firstRewardRecords { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTowerId(uint towerId)
	{
		if (!ProtoPoolBase.CheckDefault(towerId))
		{
			this.towerId = towerId;
		}
	}

	public bool ShouldSerializeTowerId()
	{
		return __pbn__towerId.HasValue;
	}

	public void ResetTowerId()
	{
		__pbn__towerId = null;
	}

	public void SetTowerTime(uint towerTime)
	{
		if (!ProtoPoolBase.CheckDefault(towerTime))
		{
			this.towerTime = towerTime;
		}
	}

	public bool ShouldSerializeTowerTime()
	{
		return __pbn__towerTime.HasValue;
	}

	public void ResetTowerTime()
	{
		__pbn__towerTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTowerId();
		ResetTowerTime();
		firstRewardRecords = null;
	}
}
