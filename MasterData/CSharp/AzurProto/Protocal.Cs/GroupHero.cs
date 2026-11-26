using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GroupHero : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__heroId;

	private uint? __pbn__hp;

	private uint? __pbn__sp;

	private uint? __pbn__time;

	private uint? __pbn__aliveState;

	private uint? __pbn__rescueVal;

	[ProtoMember(1, Name = "hero_id")]
	public ulong heroId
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

	[ProtoMember(3, Name = "sp")]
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

	[ProtoMember(4, Name = "skills")]
	public List<SkillCD> skills { get; } = new List<SkillCD>();

	[ProtoMember(5, Name = "buffs")]
	public List<BuffInfo> buffs { get; } = new List<BuffInfo>();

	[ProtoMember(6, Name = "time")]
	public uint time
	{
		get
		{
			return __pbn__time.GetValueOrDefault();
		}
		set
		{
			__pbn__time = value;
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

	[ProtoMember(8, Name = "rescue_val")]
	public uint rescueVal
	{
		get
		{
			return __pbn__rescueVal.GetValueOrDefault();
		}
		set
		{
			__pbn__rescueVal = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetHeroId(ulong heroId)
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

	public void SetTime(uint time)
	{
		if (!ProtoPoolBase.CheckDefault(time))
		{
			this.time = time;
		}
	}

	public bool ShouldSerializeTime()
	{
		return __pbn__time.HasValue;
	}

	public void ResetTime()
	{
		__pbn__time = null;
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

	public void SetRescueVal(uint rescueVal)
	{
		if (!ProtoPoolBase.CheckDefault(rescueVal))
		{
			this.rescueVal = rescueVal;
		}
	}

	public bool ShouldSerializeRescueVal()
	{
		return __pbn__rescueVal.HasValue;
	}

	public void ResetRescueVal()
	{
		__pbn__rescueVal = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetHeroId();
		ResetHp();
		ResetSp();
		foreach (SkillCD skill in skills)
		{
			if (skill != null)
			{
				ProtoFactory.Recycle(skill);
			}
		}
		skills.Clear();
		foreach (BuffInfo buff in buffs)
		{
			if (buff != null)
			{
				ProtoFactory.Recycle(buff);
			}
		}
		buffs.Clear();
		ResetTime();
		ResetAliveState();
		ResetRescueVal();
	}
}
