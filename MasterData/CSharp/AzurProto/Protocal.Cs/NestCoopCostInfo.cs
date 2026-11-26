using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class NestCoopCostInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private ulong? __pbn__npcGuid;

	private uint? __pbn__costValue;

	private uint? __pbn__costValueMax;

	private uint? __pbn__costRecoverSpeed;

	private uint? __pbn__costUpdateTime;

	[ProtoMember(1, Name = "player_id")]
	public uint playerId
	{
		get
		{
			return __pbn__playerId.GetValueOrDefault();
		}
		set
		{
			__pbn__playerId = value;
		}
	}

	[ProtoMember(2, Name = "npc_guid")]
	public ulong npcGuid
	{
		get
		{
			return __pbn__npcGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__npcGuid = value;
		}
	}

	[ProtoMember(3, Name = "cost_value")]
	public uint costValue
	{
		get
		{
			return __pbn__costValue.GetValueOrDefault();
		}
		set
		{
			__pbn__costValue = value;
		}
	}

	[ProtoMember(4, Name = "cost_value_max")]
	public uint costValueMax
	{
		get
		{
			return __pbn__costValueMax.GetValueOrDefault();
		}
		set
		{
			__pbn__costValueMax = value;
		}
	}

	[ProtoMember(5, Name = "cost_recover_speed")]
	public uint costRecoverSpeed
	{
		get
		{
			return __pbn__costRecoverSpeed.GetValueOrDefault();
		}
		set
		{
			__pbn__costRecoverSpeed = value;
		}
	}

	[ProtoMember(6, Name = "cost_update_time")]
	public uint costUpdateTime
	{
		get
		{
			return __pbn__costUpdateTime.GetValueOrDefault();
		}
		set
		{
			__pbn__costUpdateTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPlayerId(uint playerId)
	{
		if (!ProtoPoolBase.CheckDefault(playerId))
		{
			this.playerId = playerId;
		}
	}

	public bool ShouldSerializePlayerId()
	{
		return __pbn__playerId.HasValue;
	}

	public void ResetPlayerId()
	{
		__pbn__playerId = null;
	}

	public void SetNpcGuid(ulong npcGuid)
	{
		if (!ProtoPoolBase.CheckDefault(npcGuid))
		{
			this.npcGuid = npcGuid;
		}
	}

	public bool ShouldSerializeNpcGuid()
	{
		return __pbn__npcGuid.HasValue;
	}

	public void ResetNpcGuid()
	{
		__pbn__npcGuid = null;
	}

	public void SetCostValue(uint costValue)
	{
		if (!ProtoPoolBase.CheckDefault(costValue))
		{
			this.costValue = costValue;
		}
	}

	public bool ShouldSerializeCostValue()
	{
		return __pbn__costValue.HasValue;
	}

	public void ResetCostValue()
	{
		__pbn__costValue = null;
	}

	public void SetCostValueMax(uint costValueMax)
	{
		if (!ProtoPoolBase.CheckDefault(costValueMax))
		{
			this.costValueMax = costValueMax;
		}
	}

	public bool ShouldSerializeCostValueMax()
	{
		return __pbn__costValueMax.HasValue;
	}

	public void ResetCostValueMax()
	{
		__pbn__costValueMax = null;
	}

	public void SetCostRecoverSpeed(uint costRecoverSpeed)
	{
		if (!ProtoPoolBase.CheckDefault(costRecoverSpeed))
		{
			this.costRecoverSpeed = costRecoverSpeed;
		}
	}

	public bool ShouldSerializeCostRecoverSpeed()
	{
		return __pbn__costRecoverSpeed.HasValue;
	}

	public void ResetCostRecoverSpeed()
	{
		__pbn__costRecoverSpeed = null;
	}

	public void SetCostUpdateTime(uint costUpdateTime)
	{
		if (!ProtoPoolBase.CheckDefault(costUpdateTime))
		{
			this.costUpdateTime = costUpdateTime;
		}
	}

	public bool ShouldSerializeCostUpdateTime()
	{
		return __pbn__costUpdateTime.HasValue;
	}

	public void ResetCostUpdateTime()
	{
		__pbn__costUpdateTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetNpcGuid();
		ResetCostValue();
		ResetCostValueMax();
		ResetCostRecoverSpeed();
		ResetCostUpdateTime();
	}
}
