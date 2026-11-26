using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class Ornament : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__guid;

	private uint? __pbn__id;

	private uint? __pbn__lv;

	private ulong? __pbn__wearHero;

	private bool? __pbn__lock;

	private uint? __pbn__group;

	private bool? __pbn__del;

	private uint? __pbn__score;

	private uint? __pbn__eleGroup;

	private uint? __pbn__grade;

	private uint? __pbn__quality;

	[ProtoMember(1, Name = "guid")]
	public uint guid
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

	[ProtoMember(3, Name = "lv")]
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

	[ProtoMember(4, Name = "infos")]
	public List<OrnamentSecondAttr> infos { get; } = new List<OrnamentSecondAttr>();

	[ProtoMember(5, Name = "wear_hero")]
	public ulong wearHero
	{
		get
		{
			return __pbn__wearHero.GetValueOrDefault();
		}
		set
		{
			__pbn__wearHero = value;
		}
	}

	[ProtoMember(7, Name = "lock")]
	public bool @lock
	{
		get
		{
			return __pbn__lock == true;
		}
		set
		{
			__pbn__lock = value;
		}
	}

	[ProtoMember(9, Name = "group")]
	public uint group
	{
		get
		{
			return __pbn__group.GetValueOrDefault();
		}
		set
		{
			__pbn__group = value;
		}
	}

	[ProtoMember(10, Name = "del")]
	public bool del
	{
		get
		{
			return __pbn__del == true;
		}
		set
		{
			__pbn__del = value;
		}
	}

	[ProtoMember(11, Name = "decomposes")]
	public List<RewardItemInfo> decomposes { get; } = new List<RewardItemInfo>();

	[ProtoMember(12, Name = "score")]
	public uint score
	{
		get
		{
			return __pbn__score.GetValueOrDefault();
		}
		set
		{
			__pbn__score = value;
		}
	}

	[ProtoMember(13, Name = "affixes")]
	public List<OrnamentAffixInfo> affixes { get; } = new List<OrnamentAffixInfo>();

	[ProtoMember(14, Name = "ele_group")]
	public uint eleGroup
	{
		get
		{
			return __pbn__eleGroup.GetValueOrDefault();
		}
		set
		{
			__pbn__eleGroup = value;
		}
	}

	[ProtoMember(15, Name = "grade")]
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

	[ProtoMember(16, Name = "quality")]
	public uint quality
	{
		get
		{
			return __pbn__quality.GetValueOrDefault();
		}
		set
		{
			__pbn__quality = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuid(uint guid)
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

	public void SetWearHero(ulong wearHero)
	{
		if (!ProtoPoolBase.CheckDefault(wearHero))
		{
			this.wearHero = wearHero;
		}
	}

	public bool ShouldSerializeWearHero()
	{
		return __pbn__wearHero.HasValue;
	}

	public void ResetWearHero()
	{
		__pbn__wearHero = null;
	}

	public void SetLock(bool @lock)
	{
		if (!ProtoPoolBase.CheckDefault(@lock))
		{
			this.@lock = @lock;
		}
	}

	public bool ShouldSerializeLock()
	{
		return __pbn__lock.HasValue;
	}

	public void ResetLock()
	{
		__pbn__lock = null;
	}

	public void SetGroup(uint group)
	{
		if (!ProtoPoolBase.CheckDefault(group))
		{
			this.group = group;
		}
	}

	public bool ShouldSerializeGroup()
	{
		return __pbn__group.HasValue;
	}

	public void ResetGroup()
	{
		__pbn__group = null;
	}

	public void SetDel(bool del)
	{
		if (!ProtoPoolBase.CheckDefault(del))
		{
			this.del = del;
		}
	}

	public bool ShouldSerializeDel()
	{
		return __pbn__del.HasValue;
	}

	public void ResetDel()
	{
		__pbn__del = null;
	}

	public void SetScore(uint score)
	{
		if (!ProtoPoolBase.CheckDefault(score))
		{
			this.score = score;
		}
	}

	public bool ShouldSerializeScore()
	{
		return __pbn__score.HasValue;
	}

	public void ResetScore()
	{
		__pbn__score = null;
	}

	public void SetEleGroup(uint eleGroup)
	{
		if (!ProtoPoolBase.CheckDefault(eleGroup))
		{
			this.eleGroup = eleGroup;
		}
	}

	public bool ShouldSerializeEleGroup()
	{
		return __pbn__eleGroup.HasValue;
	}

	public void ResetEleGroup()
	{
		__pbn__eleGroup = null;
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

	public void SetQuality(uint quality)
	{
		if (!ProtoPoolBase.CheckDefault(quality))
		{
			this.quality = quality;
		}
	}

	public bool ShouldSerializeQuality()
	{
		return __pbn__quality.HasValue;
	}

	public void ResetQuality()
	{
		__pbn__quality = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetId();
		ResetLv();
		foreach (OrnamentSecondAttr info in infos)
		{
			if (info != null)
			{
				ProtoFactory.Recycle(info);
			}
		}
		infos.Clear();
		ResetWearHero();
		ResetLock();
		ResetGroup();
		ResetDel();
		foreach (RewardItemInfo decompose in decomposes)
		{
			if (decompose != null)
			{
				ProtoFactory.Recycle(decompose);
			}
		}
		decomposes.Clear();
		ResetScore();
		foreach (OrnamentAffixInfo affix in affixes)
		{
			if (affix != null)
			{
				ProtoFactory.Recycle(affix);
			}
		}
		affixes.Clear();
		ResetEleGroup();
		ResetGrade();
		ResetQuality();
	}
}
