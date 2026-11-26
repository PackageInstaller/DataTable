using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class FightPetInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private byte[] __pbn__petName;

	private uint? __pbn__lv;

	private uint? __pbn__configId;

	private uint? __pbn__rank;

	private uint? __pbn__guid;

	[ProtoMember(1, Name = "pet_name")]
	public byte[] petName
	{
		get
		{
			return __pbn__petName;
		}
		set
		{
			__pbn__petName = value;
		}
	}

	[ProtoMember(2, Name = "lv")]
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

	[ProtoMember(3, Name = "config_id")]
	public uint configId
	{
		get
		{
			return __pbn__configId.GetValueOrDefault();
		}
		set
		{
			__pbn__configId = value;
		}
	}

	[ProtoMember(4, Name = "rank")]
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

	[ProtoMember(5, Name = "inherent_skills")]
	public List<PetSkillInfo> inherentSkills { get; } = new List<PetSkillInfo>();

	[ProtoMember(6, Name = "gene_skills")]
	public List<HeroSkillInfo> geneSkills { get; } = new List<HeroSkillInfo>();

	[ProtoMember(7, Name = "attrs")]
	public FightAttr attrs { get; set; }

	[ProtoMember(8, Name = "guid")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPetName(byte[] petName)
	{
		if (!ProtoPoolBase.CheckDefault(petName))
		{
			this.petName = petName;
		}
	}

	public bool ShouldSerializePetName()
	{
		return __pbn__petName != null;
	}

	public void ResetPetName()
	{
		__pbn__petName = null;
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

	public void SetConfigId(uint configId)
	{
		if (!ProtoPoolBase.CheckDefault(configId))
		{
			this.configId = configId;
		}
	}

	public bool ShouldSerializeConfigId()
	{
		return __pbn__configId.HasValue;
	}

	public void ResetConfigId()
	{
		__pbn__configId = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPetName();
		ResetLv();
		ResetConfigId();
		ResetRank();
		foreach (PetSkillInfo inherentSkill in inherentSkills)
		{
			if (inherentSkill != null)
			{
				ProtoFactory.Recycle(inherentSkill);
			}
		}
		inherentSkills.Clear();
		foreach (HeroSkillInfo geneSkill in geneSkills)
		{
			if (geneSkill != null)
			{
				ProtoFactory.Recycle(geneSkill);
			}
		}
		geneSkills.Clear();
		if (attrs != null)
		{
			ProtoFactory.Recycle(attrs);
			attrs = null;
		}
		ResetGuid();
	}
}
