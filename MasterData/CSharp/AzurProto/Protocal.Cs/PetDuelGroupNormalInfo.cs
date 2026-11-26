using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PetDuelGroupNormalInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__hero;

	private uint? __pbn__heroSkinId;

	private uint? __pbn__spawnerId;

	[ProtoMember(1, Name = "pets")]
	public List<PetDuelPetInfo> pets { get; } = new List<PetDuelPetInfo>();

	[ProtoMember(2, Name = "hero")]
	public uint hero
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

	[ProtoMember(3, Name = "hero_skin_id")]
	public uint heroSkinId
	{
		get
		{
			return __pbn__heroSkinId.GetValueOrDefault();
		}
		set
		{
			__pbn__heroSkinId = value;
		}
	}

	[ProtoMember(4, Name = "spawner_id")]
	public uint spawnerId
	{
		get
		{
			return __pbn__spawnerId.GetValueOrDefault();
		}
		set
		{
			__pbn__spawnerId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetHero(uint hero)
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

	public void SetHeroSkinId(uint heroSkinId)
	{
		if (!ProtoPoolBase.CheckDefault(heroSkinId))
		{
			this.heroSkinId = heroSkinId;
		}
	}

	public bool ShouldSerializeHeroSkinId()
	{
		return __pbn__heroSkinId.HasValue;
	}

	public void ResetHeroSkinId()
	{
		__pbn__heroSkinId = null;
	}

	public void SetSpawnerId(uint spawnerId)
	{
		if (!ProtoPoolBase.CheckDefault(spawnerId))
		{
			this.spawnerId = spawnerId;
		}
	}

	public bool ShouldSerializeSpawnerId()
	{
		return __pbn__spawnerId.HasValue;
	}

	public void ResetSpawnerId()
	{
		__pbn__spawnerId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (PetDuelPetInfo pet in pets)
		{
			if (pet != null)
			{
				ProtoFactory.Recycle(pet);
			}
		}
		pets.Clear();
		ResetHero();
		ResetHeroSkinId();
		ResetSpawnerId();
	}
}
