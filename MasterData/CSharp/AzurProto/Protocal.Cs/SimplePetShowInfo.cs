using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SimplePetShowInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__guid;

	private uint? __pbn__id;

	private uint? __pbn__rank;

	private uint? __pbn__lv;

	private uint? __pbn__special;

	private uint? __pbn__color;

	private uint? __pbn__grade;

	private uint? __pbn__pos;

	private uint? __pbn__colorful;

	private ulong? __pbn__soulLinkLevel;

	[ProtoMember(1, Name = "guid")]
	public ulong guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
		}
	}

	[ProtoMember(2, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(3, Name = "rank")]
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

	[ProtoMember(4, Name = "lv")]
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

	[ProtoMember(5, Name = "special")]
	public uint special
	{
		get
		{
			return __pbn__special.GetValueOrDefault();
		}
		set
		{
			__pbn__special = value;
		}
	}

	[ProtoMember(6, Name = "color")]
	public uint color
	{
		get
		{
			return __pbn__color.GetValueOrDefault();
		}
		set
		{
			__pbn__color = value;
		}
	}

	[ProtoMember(7, Name = "grade")]
	public uint grade
	{
		get
		{
			return __pbn__grade.GetValueOrDefault();
		}
		set
		{
			__pbn__grade = value;
		}
	}

	[ProtoMember(8, Name = "pos")]
	public uint pos
	{
		get
		{
			return __pbn__pos.GetValueOrDefault();
		}
		set
		{
			__pbn__pos = value;
		}
	}

	[ProtoMember(9, Name = "colorful")]
	public uint colorful
	{
		get
		{
			return __pbn__colorful.GetValueOrDefault();
		}
		set
		{
			__pbn__colorful = value;
		}
	}

	[ProtoMember(10, Name = "soul_link_level")]
	public ulong soulLinkLevel
	{
		get
		{
			return __pbn__soulLinkLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__soulLinkLevel = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuid(ulong guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
	}

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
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

	public void SetSpecial(uint special)
	{
		if (!ProtoPoolBase.CheckDefault(special))
		{
			this.special = special;
		}
	}

	public bool ShouldSerializeSpecial()
	{
		return __pbn__special.HasValue;
	}

	public void ResetSpecial()
	{
		__pbn__special = null;
	}

	public void SetColor(uint color)
	{
		if (!ProtoPoolBase.CheckDefault(color))
		{
			this.color = color;
		}
	}

	public bool ShouldSerializeColor()
	{
		return __pbn__color.HasValue;
	}

	public void ResetColor()
	{
		__pbn__color = null;
	}

	public void SetGrade(uint grade)
	{
		if (!ProtoPoolBase.CheckDefault(grade))
		{
			this.grade = grade;
		}
	}

	public bool ShouldSerializeGrade()
	{
		return __pbn__grade.HasValue;
	}

	public void ResetGrade()
	{
		__pbn__grade = null;
	}

	public void SetPos(uint pos)
	{
		if (!ProtoPoolBase.CheckDefault(pos))
		{
			this.pos = pos;
		}
	}

	public bool ShouldSerializePos()
	{
		return __pbn__pos.HasValue;
	}

	public void ResetPos()
	{
		__pbn__pos = null;
	}

	public void SetColorful(uint colorful)
	{
		if (!ProtoPoolBase.CheckDefault(colorful))
		{
			this.colorful = colorful;
		}
	}

	public bool ShouldSerializeColorful()
	{
		return __pbn__colorful.HasValue;
	}

	public void ResetColorful()
	{
		__pbn__colorful = null;
	}

	public void SetSoulLinkLevel(ulong soulLinkLevel)
	{
		if (!ProtoPoolBase.CheckDefault(soulLinkLevel))
		{
			this.soulLinkLevel = soulLinkLevel;
		}
	}

	public bool ShouldSerializeSoulLinkLevel()
	{
		return __pbn__soulLinkLevel.HasValue;
	}

	public void ResetSoulLinkLevel()
	{
		__pbn__soulLinkLevel = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetId();
		ResetRank();
		ResetLv();
		ResetSpecial();
		ResetColor();
		ResetGrade();
		ResetPos();
		ResetColorful();
		ResetSoulLinkLevel();
	}
}
