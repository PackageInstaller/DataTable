using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ObjBattlePhaseInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__uuid;

	private uint? __pbn__phase;

	private uint? __pbn__baseHp;

	private uint? __pbn__extraHp;

	private uint? __pbn__maxHp;

	private ulong? __pbn__fromId;

	[ProtoMember(1, Name = "uuid")]
	public ulong uuid
	{
		get
		{
			return __pbn__uuid.GetValueOrDefault();
		}
		set
		{
			__pbn__uuid = value;
		}
	}

	[ProtoMember(2, Name = "phase")]
	public uint phase
	{
		get
		{
			return __pbn__phase.GetValueOrDefault();
		}
		set
		{
			__pbn__phase = value;
		}
	}

	[ProtoMember(3, Name = "base_hp")]
	public uint baseHp
	{
		get
		{
			return __pbn__baseHp.GetValueOrDefault();
		}
		set
		{
			__pbn__baseHp = value;
		}
	}

	[ProtoMember(4, Name = "extra_hp")]
	public uint extraHp
	{
		get
		{
			return __pbn__extraHp.GetValueOrDefault();
		}
		set
		{
			__pbn__extraHp = value;
		}
	}

	[ProtoMember(5, Name = "max_hp")]
	public uint maxHp
	{
		get
		{
			return __pbn__maxHp.GetValueOrDefault();
		}
		set
		{
			__pbn__maxHp = value;
		}
	}

	[ProtoMember(6, Name = "from_id")]
	public ulong fromId
	{
		get
		{
			return __pbn__fromId.GetValueOrDefault();
		}
		set
		{
			__pbn__fromId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUuid(ulong uuid)
	{
		if (!ProtoPoolBase.CheckDefault(uuid))
		{
			this.uuid = uuid;
		}
	}

	public bool ShouldSerializeUuid()
	{
		return __pbn__uuid.HasValue;
	}

	public void ResetUuid()
	{
		__pbn__uuid = null;
	}

	public void SetPhase(uint phase)
	{
		if (!ProtoPoolBase.CheckDefault(phase))
		{
			this.phase = phase;
		}
	}

	public bool ShouldSerializePhase()
	{
		return __pbn__phase.HasValue;
	}

	public void ResetPhase()
	{
		__pbn__phase = null;
	}

	public void SetBaseHp(uint baseHp)
	{
		if (!ProtoPoolBase.CheckDefault(baseHp))
		{
			this.baseHp = baseHp;
		}
	}

	public bool ShouldSerializeBaseHp()
	{
		return __pbn__baseHp.HasValue;
	}

	public void ResetBaseHp()
	{
		__pbn__baseHp = null;
	}

	public void SetExtraHp(uint extraHp)
	{
		if (!ProtoPoolBase.CheckDefault(extraHp))
		{
			this.extraHp = extraHp;
		}
	}

	public bool ShouldSerializeExtraHp()
	{
		return __pbn__extraHp.HasValue;
	}

	public void ResetExtraHp()
	{
		__pbn__extraHp = null;
	}

	public void SetMaxHp(uint maxHp)
	{
		if (!ProtoPoolBase.CheckDefault(maxHp))
		{
			this.maxHp = maxHp;
		}
	}

	public bool ShouldSerializeMaxHp()
	{
		return __pbn__maxHp.HasValue;
	}

	public void ResetMaxHp()
	{
		__pbn__maxHp = null;
	}

	public void SetFromId(ulong fromId)
	{
		if (!ProtoPoolBase.CheckDefault(fromId))
		{
			this.fromId = fromId;
		}
	}

	public bool ShouldSerializeFromId()
	{
		return __pbn__fromId.HasValue;
	}

	public void ResetFromId()
	{
		__pbn__fromId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUuid();
		ResetPhase();
		ResetBaseHp();
		ResetExtraHp();
		ResetMaxHp();
		ResetFromId();
	}
}
