using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboDuelHeroAttrInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__heroGuid;

	private uint? __pbn__heroConfId;

	private uint? __pbn__heroLv;

	private uint? __pbn__heroStar;

	private uint? __pbn__heroGrade;

	[ProtoMember(1, Name = "hero_guid")]
	public ulong heroGuid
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

	[ProtoMember(2, Name = "attrs")]
	public FightAttr attrs { get; set; }

	[ProtoMember(3, Name = "skills")]
	public List<UnitSkillInfo> skills { get; } = new List<UnitSkillInfo>();

	[ProtoMember(4, Name = "hero_conf_id")]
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

	[ProtoMember(5, Name = "hero_lv")]
	public uint heroLv
	{
		get
		{
			return __pbn__heroLv.GetValueOrDefault();
		}
		set
		{
			__pbn__heroLv = value;
		}
	}

	[ProtoMember(6, Name = "hero_star")]
	public uint heroStar
	{
		get
		{
			return __pbn__heroStar.GetValueOrDefault();
		}
		set
		{
			__pbn__heroStar = value;
		}
	}

	[ProtoMember(7, Name = "hero_grade")]
	public uint heroGrade
	{
		get
		{
			return __pbn__heroGrade.GetValueOrDefault();
		}
		set
		{
			__pbn__heroGrade = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetHeroGuid(ulong heroGuid)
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

	public void SetHeroLv(uint heroLv)
	{
		if (!ProtoPoolBase.CheckDefault(heroLv))
		{
			this.heroLv = heroLv;
		}
	}

	public bool ShouldSerializeHeroLv()
	{
		return __pbn__heroLv.HasValue;
	}

	public void ResetHeroLv()
	{
		__pbn__heroLv = null;
	}

	public void SetHeroStar(uint heroStar)
	{
		if (!ProtoPoolBase.CheckDefault(heroStar))
		{
			this.heroStar = heroStar;
		}
	}

	public bool ShouldSerializeHeroStar()
	{
		return __pbn__heroStar.HasValue;
	}

	public void ResetHeroStar()
	{
		__pbn__heroStar = null;
	}

	public void SetHeroGrade(uint heroGrade)
	{
		if (!ProtoPoolBase.CheckDefault(heroGrade))
		{
			this.heroGrade = heroGrade;
		}
	}

	public bool ShouldSerializeHeroGrade()
	{
		return __pbn__heroGrade.HasValue;
	}

	public void ResetHeroGrade()
	{
		__pbn__heroGrade = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetHeroGuid();
		if (attrs != null)
		{
			ProtoFactory.Recycle(attrs);
			attrs = null;
		}
		foreach (UnitSkillInfo skill in skills)
		{
			if (skill != null)
			{
				ProtoFactory.Recycle(skill);
			}
		}
		skills.Clear();
		ResetHeroConfId();
		ResetHeroLv();
		ResetHeroStar();
		ResetHeroGrade();
	}
}
