using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PetSimpleInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private byte[] __pbn__petName;

	private uint? __pbn__configId;

	private uint? __pbn__lv;

	private uint? __pbn__rank;

	private ulong? __pbn__guid;

	private uint? __pbn__geneState;

	private uint? __pbn__urPos;

	private uint? __pbn__feature;

	private ulong? __pbn__soulLinkLevel;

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

	[ProtoMember(2, Name = "config_id")]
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

	[ProtoMember(5, Name = "comprehension")]
	public FightAttr comprehension { get; set; }

	[ProtoMember(6, Name = "rank")]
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

	[ProtoMember(7, Name = "guid")]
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

	[ProtoMember(8, Name = "gene_infos")]
	public List<NewGeneInfo> geneInfos { get; } = new List<NewGeneInfo>();

	[ProtoMember(9, Name = "gene_state")]
	public uint geneState
	{
		get
		{
			return __pbn__geneState.GetValueOrDefault();
		}
		set
		{
			__pbn__geneState = value;
		}
	}

	[ProtoMember(10, Name = "ur_pos")]
	public uint urPos
	{
		get
		{
			return __pbn__urPos.GetValueOrDefault();
		}
		set
		{
			__pbn__urPos = value;
		}
	}

	[ProtoMember(11, Name = "feature")]
	public uint feature
	{
		get
		{
			return __pbn__feature.GetValueOrDefault();
		}
		set
		{
			__pbn__feature = value;
		}
	}

	[ProtoMember(12, Name = "soul_link_level")]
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

	public void SetGeneState(uint geneState)
	{
		if (!ProtoPoolBase.CheckDefault(geneState))
		{
			this.geneState = geneState;
		}
	}

	public bool ShouldSerializeGeneState()
	{
		return __pbn__geneState.HasValue;
	}

	public void ResetGeneState()
	{
		__pbn__geneState = null;
	}

	public void SetUrPos(uint urPos)
	{
		if (!ProtoPoolBase.CheckDefault(urPos))
		{
			this.urPos = urPos;
		}
	}

	public bool ShouldSerializeUrPos()
	{
		return __pbn__urPos.HasValue;
	}

	public void ResetUrPos()
	{
		__pbn__urPos = null;
	}

	public void SetFeature(uint feature)
	{
		if (!ProtoPoolBase.CheckDefault(feature))
		{
			this.feature = feature;
		}
	}

	public bool ShouldSerializeFeature()
	{
		return __pbn__feature.HasValue;
	}

	public void ResetFeature()
	{
		__pbn__feature = null;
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
		ResetPetName();
		ResetConfigId();
		ResetLv();
		if (comprehension != null)
		{
			ProtoFactory.Recycle(comprehension);
			comprehension = null;
		}
		ResetRank();
		ResetGuid();
		foreach (NewGeneInfo geneInfo in geneInfos)
		{
			if (geneInfo != null)
			{
				ProtoFactory.Recycle(geneInfo);
			}
		}
		geneInfos.Clear();
		ResetGeneState();
		ResetUrPos();
		ResetFeature();
		ResetSoulLinkLevel();
	}
}
