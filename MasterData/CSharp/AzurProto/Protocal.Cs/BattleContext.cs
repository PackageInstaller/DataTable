using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BattleContext : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__confId;

	private uint? __pbn__type;

	private uint? __pbn__entry;

	private bool? __pbn__inBattle;

	private uint? __pbn__battleId;

	private uint? __pbn__towerId;

	private uint? __pbn__order;

	private uint? __pbn__startTime;

	private bool? __pbn__backstab;

	private uint? __pbn__rogue;

	private uint? __pbn__battleCampaignObj;

	[ProtoMember(1, Name = "conf_id")]
	public uint confId
	{
		get
		{
			return __pbn__confId.GetValueOrDefault();
		}
		set
		{
			__pbn__confId = value;
		}
	}

	[ProtoMember(2, Name = "type")]
	public uint type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(3, Name = "entry")]
	public uint entry
	{
		get
		{
			return __pbn__entry.GetValueOrDefault();
		}
		set
		{
			__pbn__entry = value;
		}
	}

	[ProtoMember(4, Name = "in_battle")]
	public bool inBattle
	{
		get
		{
			return __pbn__inBattle == true;
		}
		set
		{
			__pbn__inBattle = value;
		}
	}

	[ProtoMember(5, Name = "battle_id")]
	public uint battleId
	{
		get
		{
			return __pbn__battleId.GetValueOrDefault();
		}
		set
		{
			__pbn__battleId = value;
		}
	}

	[ProtoMember(7, Name = "tower_id")]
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

	[ProtoMember(8, Name = "order")]
	public uint order
	{
		get
		{
			return __pbn__order.GetValueOrDefault();
		}
		set
		{
			__pbn__order = value;
		}
	}

	[ProtoMember(9, Name = "start_time")]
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

	[ProtoMember(10, Name = "backstab")]
	public bool backstab
	{
		get
		{
			return __pbn__backstab == true;
		}
		set
		{
			__pbn__backstab = value;
		}
	}

	[ProtoMember(11, Name = "rogue")]
	public uint rogue
	{
		get
		{
			return __pbn__rogue.GetValueOrDefault();
		}
		set
		{
			__pbn__rogue = value;
		}
	}

	[ProtoMember(12, Name = "battle_campaign_obj")]
	public uint battleCampaignObj
	{
		get
		{
			return __pbn__battleCampaignObj.GetValueOrDefault();
		}
		set
		{
			__pbn__battleCampaignObj = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetConfId(uint confId)
	{
		if (!ProtoPoolBase.CheckDefault(confId))
		{
			this.confId = confId;
		}
	}

	public bool ShouldSerializeConfId()
	{
		return __pbn__confId.HasValue;
	}

	public void ResetConfId()
	{
		__pbn__confId = null;
	}

	public void SetType(uint type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public void SetEntry(uint entry)
	{
		if (!ProtoPoolBase.CheckDefault(entry))
		{
			this.entry = entry;
		}
	}

	public bool ShouldSerializeEntry()
	{
		return __pbn__entry.HasValue;
	}

	public void ResetEntry()
	{
		__pbn__entry = null;
	}

	public void SetInBattle(bool inBattle)
	{
		if (!ProtoPoolBase.CheckDefault(inBattle))
		{
			this.inBattle = inBattle;
		}
	}

	public bool ShouldSerializeInBattle()
	{
		return __pbn__inBattle.HasValue;
	}

	public void ResetInBattle()
	{
		__pbn__inBattle = null;
	}

	public void SetBattleId(uint battleId)
	{
		if (!ProtoPoolBase.CheckDefault(battleId))
		{
			this.battleId = battleId;
		}
	}

	public bool ShouldSerializeBattleId()
	{
		return __pbn__battleId.HasValue;
	}

	public void ResetBattleId()
	{
		__pbn__battleId = null;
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

	public void SetOrder(uint order)
	{
		if (!ProtoPoolBase.CheckDefault(order))
		{
			this.order = order;
		}
	}

	public bool ShouldSerializeOrder()
	{
		return __pbn__order.HasValue;
	}

	public void ResetOrder()
	{
		__pbn__order = null;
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

	public void SetBackstab(bool backstab)
	{
		if (!ProtoPoolBase.CheckDefault(backstab))
		{
			this.backstab = backstab;
		}
	}

	public bool ShouldSerializeBackstab()
	{
		return __pbn__backstab.HasValue;
	}

	public void ResetBackstab()
	{
		__pbn__backstab = null;
	}

	public void SetRogue(uint rogue)
	{
		if (!ProtoPoolBase.CheckDefault(rogue))
		{
			this.rogue = rogue;
		}
	}

	public bool ShouldSerializeRogue()
	{
		return __pbn__rogue.HasValue;
	}

	public void ResetRogue()
	{
		__pbn__rogue = null;
	}

	public void SetBattleCampaignObj(uint battleCampaignObj)
	{
		if (!ProtoPoolBase.CheckDefault(battleCampaignObj))
		{
			this.battleCampaignObj = battleCampaignObj;
		}
	}

	public bool ShouldSerializeBattleCampaignObj()
	{
		return __pbn__battleCampaignObj.HasValue;
	}

	public void ResetBattleCampaignObj()
	{
		__pbn__battleCampaignObj = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetConfId();
		ResetType();
		ResetEntry();
		ResetInBattle();
		ResetBattleId();
		ResetTowerId();
		ResetOrder();
		ResetStartTime();
		ResetBackstab();
		ResetRogue();
		ResetBattleCampaignObj();
	}
}
