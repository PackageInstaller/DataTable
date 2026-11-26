using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PetDuelGroupInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__slot;

	private ulong? __pbn__hero;

	private uint? __pbn__duelId;

	private uint? __pbn__index;

	[ProtoMember(1, Name = "slot")]
	public uint slot
	{
		get
		{
			return __pbn__slot.GetValueOrDefault();
		}
		set
		{
			__pbn__slot = value;
		}
	}

	[ProtoMember(2, Name = "pet_guids")]
	public List<TrialPet> petGuids { get; } = new List<TrialPet>();

	[ProtoMember(3, Name = "hero")]
	public ulong hero
	{
		get
		{
			return __pbn__hero.GetValueOrDefault();
		}
		set
		{
			__pbn__hero = value;
		}
	}

	[ProtoMember(4, Name = "hero_skills")]
	public List<UnitSkillInfo> heroSkills { get; } = new List<UnitSkillInfo>();

	[ProtoMember(5, Name = "duel_id")]
	public uint duelId
	{
		get
		{
			return __pbn__duelId.GetValueOrDefault();
		}
		set
		{
			__pbn__duelId = value;
		}
	}

	[ProtoMember(6, Name = "index")]
	public uint index
	{
		get
		{
			return __pbn__index.GetValueOrDefault();
		}
		set
		{
			__pbn__index = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSlot(uint slot)
	{
		if (!ProtoPoolBase.CheckDefault(slot))
		{
			this.slot = slot;
		}
	}

	public bool ShouldSerializeSlot()
	{
		return __pbn__slot.HasValue;
	}

	public void ResetSlot()
	{
		__pbn__slot = null;
	}

	public void SetHero(ulong hero)
	{
		if (!ProtoPoolBase.CheckDefault(hero))
		{
			this.hero = hero;
		}
	}

	public bool ShouldSerializeHero()
	{
		return __pbn__hero.HasValue;
	}

	public void ResetHero()
	{
		__pbn__hero = null;
	}

	public void SetDuelId(uint duelId)
	{
		if (!ProtoPoolBase.CheckDefault(duelId))
		{
			this.duelId = duelId;
		}
	}

	public bool ShouldSerializeDuelId()
	{
		return __pbn__duelId.HasValue;
	}

	public void ResetDuelId()
	{
		__pbn__duelId = null;
	}

	public void SetIndex(uint index)
	{
		if (!ProtoPoolBase.CheckDefault(index))
		{
			this.index = index;
		}
	}

	public bool ShouldSerializeIndex()
	{
		return __pbn__index.HasValue;
	}

	public void ResetIndex()
	{
		__pbn__index = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSlot();
		foreach (TrialPet petGuid in petGuids)
		{
			if (petGuid != null)
			{
				ProtoFactory.Recycle(petGuid);
			}
		}
		petGuids.Clear();
		ResetHero();
		foreach (UnitSkillInfo heroSkill in heroSkills)
		{
			if (heroSkill != null)
			{
				ProtoFactory.Recycle(heroSkill);
			}
		}
		heroSkills.Clear();
		ResetDuelId();
		ResetIndex();
	}
}
