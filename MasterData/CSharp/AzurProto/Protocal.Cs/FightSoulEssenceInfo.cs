using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class FightSoulEssenceInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__wid;

	private uint? __pbn__pos;

	private uint? __pbn__wguid;

	private uint? __pbn__level;

	private uint? __pbn__advance;

	private uint? __pbn__rank;

	[ProtoMember(1, Name = "wid")]
	public uint wid
	{
		get
		{
			return __pbn__wid.GetValueOrDefault();
		}
		set
		{
			__pbn__wid = value;
		}
	}

	[ProtoMember(2, Name = "attrs")]
	public FightAttr attrs { get; set; }

	[ProtoMember(3, Name = "pos")]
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

	[ProtoMember(4, Name = "wguid")]
	public uint wguid
	{
		get
		{
			return __pbn__wguid.GetValueOrDefault();
		}
		set
		{
			__pbn__wguid = value;
		}
	}

	[ProtoMember(5, Name = "level")]
	public uint level
	{
		get
		{
			return __pbn__level.GetValueOrDefault();
		}
		set
		{
			__pbn__level = value;
		}
	}

	[ProtoMember(6, Name = "advance")]
	public uint advance
	{
		get
		{
			return __pbn__advance.GetValueOrDefault();
		}
		set
		{
			__pbn__advance = value;
		}
	}

	[ProtoMember(7, Name = "rank")]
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

	[ProtoMember(8, Name = "skills")]
	public HeroSkillInfos skills { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetWid(uint wid)
	{
		if (!ProtoPoolBase.CheckDefault(wid))
		{
			this.wid = wid;
		}
	}

	public bool ShouldSerializeWid()
	{
		return __pbn__wid.HasValue;
	}

	public void ResetWid()
	{
		__pbn__wid = null;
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

	public void SetWguid(uint wguid)
	{
		if (!ProtoPoolBase.CheckDefault(wguid))
		{
			this.wguid = wguid;
		}
	}

	public bool ShouldSerializeWguid()
	{
		return __pbn__wguid.HasValue;
	}

	public void ResetWguid()
	{
		__pbn__wguid = null;
	}

	public void SetLevel(uint level)
	{
		if (!ProtoPoolBase.CheckDefault(level))
		{
			this.level = level;
		}
	}

	public bool ShouldSerializeLevel()
	{
		return __pbn__level.HasValue;
	}

	public void ResetLevel()
	{
		__pbn__level = null;
	}

	public void SetAdvance(uint advance)
	{
		if (!ProtoPoolBase.CheckDefault(advance))
		{
			this.advance = advance;
		}
	}

	public bool ShouldSerializeAdvance()
	{
		return __pbn__advance.HasValue;
	}

	public void ResetAdvance()
	{
		__pbn__advance = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetWid();
		if (attrs != null)
		{
			ProtoFactory.Recycle(attrs);
			attrs = null;
		}
		ResetPos();
		ResetWguid();
		ResetLevel();
		ResetAdvance();
		ResetRank();
		if (skills != null)
		{
			ProtoFactory.Recycle(skills);
			skills = null;
		}
	}
}
