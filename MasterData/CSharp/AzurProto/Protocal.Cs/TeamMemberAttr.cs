using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamMemberAttr : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private uint? __pbn__hp;

	private uint? __pbn__maxHp;

	private uint? __pbn__sp;

	private uint? __pbn__maxSp;

	private uint? __pbn__heroId;

	private uint? __pbn__aliveState;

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

	[ProtoMember(2, Name = "hp")]
	public uint hp
	{
		get
		{
			return __pbn__hp.GetValueOrDefault();
		}
		set
		{
			__pbn__hp = value;
		}
	}

	[ProtoMember(3, Name = "max_hp")]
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

	[ProtoMember(4, Name = "sp")]
	public uint sp
	{
		get
		{
			return __pbn__sp.GetValueOrDefault();
		}
		set
		{
			__pbn__sp = value;
		}
	}

	[ProtoMember(5, Name = "max_sp")]
	public uint maxSp
	{
		get
		{
			return __pbn__maxSp.GetValueOrDefault();
		}
		set
		{
			__pbn__maxSp = value;
		}
	}

	[ProtoMember(6, Name = "hero_id")]
	public uint heroId
	{
		get
		{
			return __pbn__heroId.GetValueOrDefault();
		}
		set
		{
			__pbn__heroId = value;
		}
	}

	[ProtoMember(7, Name = "alive_state")]
	public uint aliveState
	{
		get
		{
			return __pbn__aliveState.GetValueOrDefault();
		}
		set
		{
			__pbn__aliveState = value;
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

	public void SetHp(uint hp)
	{
		if (!ProtoPoolBase.CheckDefault(hp))
		{
			this.hp = hp;
		}
	}

	public bool ShouldSerializeHp()
	{
		return __pbn__hp.HasValue;
	}

	public void ResetHp()
	{
		__pbn__hp = null;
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

	public void SetSp(uint sp)
	{
		if (!ProtoPoolBase.CheckDefault(sp))
		{
			this.sp = sp;
		}
	}

	public bool ShouldSerializeSp()
	{
		return __pbn__sp.HasValue;
	}

	public void ResetSp()
	{
		__pbn__sp = null;
	}

	public void SetMaxSp(uint maxSp)
	{
		if (!ProtoPoolBase.CheckDefault(maxSp))
		{
			this.maxSp = maxSp;
		}
	}

	public bool ShouldSerializeMaxSp()
	{
		return __pbn__maxSp.HasValue;
	}

	public void ResetMaxSp()
	{
		__pbn__maxSp = null;
	}

	public void SetHeroId(uint heroId)
	{
		if (!ProtoPoolBase.CheckDefault(heroId))
		{
			this.heroId = heroId;
		}
	}

	public bool ShouldSerializeHeroId()
	{
		return __pbn__heroId.HasValue;
	}

	public void ResetHeroId()
	{
		__pbn__heroId = null;
	}

	public void SetAliveState(uint aliveState)
	{
		if (!ProtoPoolBase.CheckDefault(aliveState))
		{
			this.aliveState = aliveState;
		}
	}

	public bool ShouldSerializeAliveState()
	{
		return __pbn__aliveState.HasValue;
	}

	public void ResetAliveState()
	{
		__pbn__aliveState = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetHp();
		ResetMaxHp();
		ResetSp();
		ResetMaxSp();
		ResetHeroId();
		ResetAliveState();
	}
}
