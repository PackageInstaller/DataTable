using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class FightHeroInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__heroGuid;

	private uint? __pbn__heroConfId;

	private uint? __pbn__strategy;

	private uint? __pbn__hp;

	private uint? __pbn__sp;

	private uint? __pbn__lv;

	private uint? __pbn__rank;

	private uint? __pbn__star;

	private uint? __pbn__favorLv;

	private uint? __pbn__time;

	[ProtoMember(1, Name = "hero_guid")]
	public uint heroGuid
	{
		get
		{
			return __pbn__heroGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__heroGuid = value;
		}
	}

	[ProtoMember(2, Name = "hero_conf_id")]
	public uint heroConfId
	{
		get
		{
			return __pbn__heroConfId.GetValueOrDefault();
		}
		set
		{
			__pbn__heroConfId = value;
		}
	}

	[ProtoMember(3, Name = "winfo")]
	public FightSoulEssenceInfo winfo { get; set; }

	[ProtoMember(4, Name = "pinfo")]
	public FightPetInfo pinfo { get; set; }

	[ProtoMember(5, Name = "strategy")]
	public uint strategy
	{
		get
		{
			return __pbn__strategy.GetValueOrDefault();
		}
		set
		{
			__pbn__strategy = value;
		}
	}

	[ProtoMember(6, Name = "attrs")]
	public FightAttr attrs { get; set; }

	[ProtoMember(7, Name = "hp")]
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

	[ProtoMember(8, Name = "sp")]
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

	[ProtoMember(9, Name = "lv")]
	public uint lv
	{
		get
		{
			return __pbn__lv.GetValueOrDefault();
		}
		set
		{
			__pbn__lv = value;
		}
	}

	[ProtoMember(10, Name = "rank")]
	public uint rank
	{
		get
		{
			return __pbn__rank.GetValueOrDefault();
		}
		set
		{
			__pbn__rank = value;
		}
	}

	[ProtoMember(11, Name = "star")]
	public uint star
	{
		get
		{
			return __pbn__star.GetValueOrDefault();
		}
		set
		{
			__pbn__star = value;
		}
	}

	[ProtoMember(12, Name = "wardrobeinfos")]
	public WardrobeInfo wardrobeinfos { get; set; }

	[ProtoMember(13, Name = "oinfo")]
	public List<FightOrnamentInfo> oinfoes { get; } = new List<FightOrnamentInfo>();

	[ProtoMember(14, Name = "wainfo")]
	public FightWeaponAppInfo wainfo { get; set; }

	[ProtoMember(15)]
	public FightOrnamentSuitInfo suitSkills { get; set; }

	[ProtoMember(16, Name = "star_gifts")]
	public uint[] starGifts { get; set; }

	[ProtoMember(17, Name = "favor_lv")]
	public uint favorLv
	{
		get
		{
			return __pbn__favorLv.GetValueOrDefault();
		}
		set
		{
			__pbn__favorLv = value;
		}
	}

	[ProtoMember(18, Name = "skills")]
	public HeroSkillInfos skills { get; set; }

	[ProtoMember(19, Name = "time")]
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

	[ProtoMember(20, Name = "buffs")]
	public FightAttr buffs { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetHeroGuid(uint heroGuid)
	{
		if (!ProtoPoolBase.CheckDefault(heroGuid))
		{
			this.heroGuid = heroGuid;
		}
	}

	public bool ShouldSerializeHeroGuid()
	{
		return __pbn__heroGuid.HasValue;
	}

	public void ResetHeroGuid()
	{
		__pbn__heroGuid = null;
	}

	public void SetHeroConfId(uint heroConfId)
	{
		if (!ProtoPoolBase.CheckDefault(heroConfId))
		{
			this.heroConfId = heroConfId;
		}
	}

	public bool ShouldSerializeHeroConfId()
	{
		return __pbn__heroConfId.HasValue;
	}

	public void ResetHeroConfId()
	{
		__pbn__heroConfId = null;
	}

	public void SetStrategy(uint strategy)
	{
		if (!ProtoPoolBase.CheckDefault(strategy))
		{
			this.strategy = strategy;
		}
	}

	public bool ShouldSerializeStrategy()
	{
		return __pbn__strategy.HasValue;
	}

	public void ResetStrategy()
	{
		__pbn__strategy = null;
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

	public void SetLv(uint lv)
	{
		if (!ProtoPoolBase.CheckDefault(lv))
		{
			this.lv = lv;
		}
	}

	public bool ShouldSerializeLv()
	{
		return __pbn__lv.HasValue;
	}

	public void ResetLv()
	{
		__pbn__lv = null;
	}

	public void SetRank(uint rank)
	{
		if (!ProtoPoolBase.CheckDefault(rank))
		{
			this.rank = rank;
		}
	}

	public bool ShouldSerializeRank()
	{
		return __pbn__rank.HasValue;
	}

	public void ResetRank()
	{
		__pbn__rank = null;
	}

	public void SetStar(uint star)
	{
		if (!ProtoPoolBase.CheckDefault(star))
		{
			this.star = star;
		}
	}

	public bool ShouldSerializeStar()
	{
		return __pbn__star.HasValue;
	}

	public void ResetStar()
	{
		__pbn__star = null;
	}

	public void SetFavorLv(uint favorLv)
	{
		if (!ProtoPoolBase.CheckDefault(favorLv))
		{
			this.favorLv = favorLv;
		}
	}

	public bool ShouldSerializeFavorLv()
	{
		return __pbn__favorLv.HasValue;
	}

	public void ResetFavorLv()
	{
		__pbn__favorLv = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetHeroGuid();
		ResetHeroConfId();
		if (winfo != null)
		{
			ProtoFactory.Recycle(winfo);
			winfo = null;
		}
		if (pinfo != null)
		{
			ProtoFactory.Recycle(pinfo);
			pinfo = null;
		}
		ResetStrategy();
		if (attrs != null)
		{
			ProtoFactory.Recycle(attrs);
			attrs = null;
		}
		ResetHp();
		ResetSp();
		ResetLv();
		ResetRank();
		ResetStar();
		if (wardrobeinfos != null)
		{
			ProtoFactory.Recycle(wardrobeinfos);
			wardrobeinfos = null;
		}
		foreach (FightOrnamentInfo oinfo in oinfoes)
		{
			if (oinfo != null)
			{
				ProtoFactory.Recycle(oinfo);
			}
		}
		oinfoes.Clear();
		if (wainfo != null)
		{
			ProtoFactory.Recycle(wainfo);
			wainfo = null;
		}
		if (suitSkills != null)
		{
			ProtoFactory.Recycle(suitSkills);
			suitSkills = null;
		}
		starGifts = null;
		ResetFavorLv();
		if (skills != null)
		{
			ProtoFactory.Recycle(skills);
			skills = null;
		}
		ResetTime();
		if (buffs != null)
		{
			ProtoFactory.Recycle(buffs);
			buffs = null;
		}
	}
}
