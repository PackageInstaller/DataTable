using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCBattleCreate : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__morale;

	private uint? __pbn__totalMorale;

	private uint? __pbn__battleConfId;

	private uint? __pbn__type;

	private uint? __pbn__battleId;

	private byte[] __pbn__ip;

	private uint? __pbn__port;

	private uint? __pbn__multiPlayerConfId;

	private uint? __pbn__entry;

	private uint? __pbn__backstab;

	private uint? __pbn__rogue;

	[ProtoMember(1, Name = "bt_info")]
	public FightInfo btInfo { get; set; }

	[ProtoMember(2, Name = "morale")]
	public uint morale
	{
		get
		{
			return __pbn__morale.GetValueOrDefault();
		}
		set
		{
			__pbn__morale = value;
		}
	}

	[ProtoMember(3, Name = "total_morale")]
	public uint totalMorale
	{
		get
		{
			return __pbn__totalMorale.GetValueOrDefault();
		}
		set
		{
			__pbn__totalMorale = value;
		}
	}

	[ProtoMember(4, Name = "battle_conf_id")]
	public uint battleConfId
	{
		get
		{
			return __pbn__battleConfId.GetValueOrDefault();
		}
		set
		{
			__pbn__battleConfId = value;
		}
	}

	[ProtoMember(6, Name = "battle_fomations")]
	public List<BattleFormation> battleFomations { get; } = new List<BattleFormation>();

	[ProtoMember(7, Name = "type")]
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

	[ProtoMember(8, Name = "battle_id")]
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

	[ProtoMember(9, Name = "ip")]
	public byte[] ip
	{
		get
		{
			return __pbn__ip;
		}
		set
		{
			__pbn__ip = value;
		}
	}

	[ProtoMember(10, Name = "port")]
	public uint port
	{
		get
		{
			return __pbn__port.GetValueOrDefault();
		}
		set
		{
			__pbn__port = value;
		}
	}

	[ProtoMember(11, Name = "multi_player_conf_id")]
	public uint multiPlayerConfId
	{
		get
		{
			return __pbn__multiPlayerConfId.GetValueOrDefault();
		}
		set
		{
			__pbn__multiPlayerConfId = value;
		}
	}

	[ProtoMember(12, Name = "entry")]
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

	[ProtoMember(13, Name = "backstab")]
	public uint backstab
	{
		get
		{
			return __pbn__backstab.GetValueOrDefault();
		}
		set
		{
			__pbn__backstab = value;
		}
	}

	[ProtoMember(14, Name = "rogue")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMorale(uint morale)
	{
		if (!ProtoPoolBase.CheckDefault(morale))
		{
			this.morale = morale;
		}
	}

	public bool ShouldSerializeMorale()
	{
		return __pbn__morale.HasValue;
	}

	public void ResetMorale()
	{
		__pbn__morale = null;
	}

	public void SetTotalMorale(uint totalMorale)
	{
		if (!ProtoPoolBase.CheckDefault(totalMorale))
		{
			this.totalMorale = totalMorale;
		}
	}

	public bool ShouldSerializeTotalMorale()
	{
		return __pbn__totalMorale.HasValue;
	}

	public void ResetTotalMorale()
	{
		__pbn__totalMorale = null;
	}

	public void SetBattleConfId(uint battleConfId)
	{
		if (!ProtoPoolBase.CheckDefault(battleConfId))
		{
			this.battleConfId = battleConfId;
		}
	}

	public bool ShouldSerializeBattleConfId()
	{
		return __pbn__battleConfId.HasValue;
	}

	public void ResetBattleConfId()
	{
		__pbn__battleConfId = null;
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

	public void SetIp(byte[] ip)
	{
		if (!ProtoPoolBase.CheckDefault(ip))
		{
			this.ip = ip;
		}
	}

	public bool ShouldSerializeIp()
	{
		return __pbn__ip != null;
	}

	public void ResetIp()
	{
		__pbn__ip = null;
	}

	public void SetPort(uint port)
	{
		if (!ProtoPoolBase.CheckDefault(port))
		{
			this.port = port;
		}
	}

	public bool ShouldSerializePort()
	{
		return __pbn__port.HasValue;
	}

	public void ResetPort()
	{
		__pbn__port = null;
	}

	public void SetMultiPlayerConfId(uint multiPlayerConfId)
	{
		if (!ProtoPoolBase.CheckDefault(multiPlayerConfId))
		{
			this.multiPlayerConfId = multiPlayerConfId;
		}
	}

	public bool ShouldSerializeMultiPlayerConfId()
	{
		return __pbn__multiPlayerConfId.HasValue;
	}

	public void ResetMultiPlayerConfId()
	{
		__pbn__multiPlayerConfId = null;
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

	public void SetBackstab(uint backstab)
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (btInfo != null)
		{
			ProtoFactory.Recycle(btInfo);
			btInfo = null;
		}
		ResetMorale();
		ResetTotalMorale();
		ResetBattleConfId();
		foreach (BattleFormation battleFomation in battleFomations)
		{
			if (battleFomation != null)
			{
				ProtoFactory.Recycle(battleFomation);
			}
		}
		battleFomations.Clear();
		ResetType();
		ResetBattleId();
		ResetIp();
		ResetPort();
		ResetMultiPlayerConfId();
		ResetEntry();
		ResetBackstab();
		ResetRogue();
	}
}
