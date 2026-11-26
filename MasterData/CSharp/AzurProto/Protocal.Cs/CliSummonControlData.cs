using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CliSummonControlData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__campType;

	private uint? __pbn__summonInherittype;

	private uint? __pbn__statusMask;

	private uint? __pbn__dieOutTimeSkill;

	private uint? __pbn__dieOutMaxCountSkill;

	private uint? __pbn__dieWithChangeHeroSkill;

	private uint? __pbn__dieWithOwnerSkill;

	private uint? __pbn__summonCountType;

	private int? __pbn__summonLifeTime;

	private uint? __pbn__baseId;

	private uint? __pbn__summonLevel;

	[ProtoMember(1, Name = "camp_type")]
	public uint campType
	{
		get
		{
			return __pbn__campType.GetValueOrDefault();
		}
		set
		{
			__pbn__campType = value;
		}
	}

	[ProtoMember(2, Name = "summonInherit_type")]
	public uint summonInherittype
	{
		get
		{
			return __pbn__summonInherittype.GetValueOrDefault();
		}
		set
		{
			__pbn__summonInherittype = value;
		}
	}

	[ProtoMember(3, Name = "status_mask")]
	public uint statusMask
	{
		get
		{
			return __pbn__statusMask.GetValueOrDefault();
		}
		set
		{
			__pbn__statusMask = value;
		}
	}

	[ProtoMember(4, Name = "die_out_time_skill")]
	public uint dieOutTimeSkill
	{
		get
		{
			return __pbn__dieOutTimeSkill.GetValueOrDefault();
		}
		set
		{
			__pbn__dieOutTimeSkill = value;
		}
	}

	[ProtoMember(5, Name = "die_out_max_count_skill")]
	public uint dieOutMaxCountSkill
	{
		get
		{
			return __pbn__dieOutMaxCountSkill.GetValueOrDefault();
		}
		set
		{
			__pbn__dieOutMaxCountSkill = value;
		}
	}

	[ProtoMember(6, Name = "die_with_change_hero_skill")]
	public uint dieWithChangeHeroSkill
	{
		get
		{
			return __pbn__dieWithChangeHeroSkill.GetValueOrDefault();
		}
		set
		{
			__pbn__dieWithChangeHeroSkill = value;
		}
	}

	[ProtoMember(7, Name = "die_with_owner_skill")]
	public uint dieWithOwnerSkill
	{
		get
		{
			return __pbn__dieWithOwnerSkill.GetValueOrDefault();
		}
		set
		{
			__pbn__dieWithOwnerSkill = value;
		}
	}

	[ProtoMember(8, Name = "summon_count_type")]
	public uint summonCountType
	{
		get
		{
			return __pbn__summonCountType.GetValueOrDefault();
		}
		set
		{
			__pbn__summonCountType = value;
		}
	}

	[ProtoMember(9, Name = "summon_life_time", DataFormat = DataFormat.ZigZag)]
	public int summonLifeTime
	{
		get
		{
			return __pbn__summonLifeTime.GetValueOrDefault();
		}
		set
		{
			__pbn__summonLifeTime = value;
		}
	}

	[ProtoMember(10, Name = "base_id")]
	public uint baseId
	{
		get
		{
			return __pbn__baseId.GetValueOrDefault();
		}
		set
		{
			__pbn__baseId = value;
		}
	}

	[ProtoMember(11, Name = "summon_level")]
	public uint summonLevel
	{
		get
		{
			return __pbn__summonLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__summonLevel = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCampType(uint campType)
	{
		if (!ProtoPoolBase.CheckDefault(campType))
		{
			this.campType = campType;
		}
	}

	public bool ShouldSerializeCampType()
	{
		return __pbn__campType.HasValue;
	}

	public void ResetCampType()
	{
		__pbn__campType = null;
	}

	public void SetSummonInherittype(uint summonInherittype)
	{
		if (!ProtoPoolBase.CheckDefault(summonInherittype))
		{
			this.summonInherittype = summonInherittype;
		}
	}

	public bool ShouldSerializeSummonInherittype()
	{
		return __pbn__summonInherittype.HasValue;
	}

	public void ResetSummonInherittype()
	{
		__pbn__summonInherittype = null;
	}

	public void SetStatusMask(uint statusMask)
	{
		if (!ProtoPoolBase.CheckDefault(statusMask))
		{
			this.statusMask = statusMask;
		}
	}

	public bool ShouldSerializeStatusMask()
	{
		return __pbn__statusMask.HasValue;
	}

	public void ResetStatusMask()
	{
		__pbn__statusMask = null;
	}

	public void SetDieOutTimeSkill(uint dieOutTimeSkill)
	{
		if (!ProtoPoolBase.CheckDefault(dieOutTimeSkill))
		{
			this.dieOutTimeSkill = dieOutTimeSkill;
		}
	}

	public bool ShouldSerializeDieOutTimeSkill()
	{
		return __pbn__dieOutTimeSkill.HasValue;
	}

	public void ResetDieOutTimeSkill()
	{
		__pbn__dieOutTimeSkill = null;
	}

	public void SetDieOutMaxCountSkill(uint dieOutMaxCountSkill)
	{
		if (!ProtoPoolBase.CheckDefault(dieOutMaxCountSkill))
		{
			this.dieOutMaxCountSkill = dieOutMaxCountSkill;
		}
	}

	public bool ShouldSerializeDieOutMaxCountSkill()
	{
		return __pbn__dieOutMaxCountSkill.HasValue;
	}

	public void ResetDieOutMaxCountSkill()
	{
		__pbn__dieOutMaxCountSkill = null;
	}

	public void SetDieWithChangeHeroSkill(uint dieWithChangeHeroSkill)
	{
		if (!ProtoPoolBase.CheckDefault(dieWithChangeHeroSkill))
		{
			this.dieWithChangeHeroSkill = dieWithChangeHeroSkill;
		}
	}

	public bool ShouldSerializeDieWithChangeHeroSkill()
	{
		return __pbn__dieWithChangeHeroSkill.HasValue;
	}

	public void ResetDieWithChangeHeroSkill()
	{
		__pbn__dieWithChangeHeroSkill = null;
	}

	public void SetDieWithOwnerSkill(uint dieWithOwnerSkill)
	{
		if (!ProtoPoolBase.CheckDefault(dieWithOwnerSkill))
		{
			this.dieWithOwnerSkill = dieWithOwnerSkill;
		}
	}

	public bool ShouldSerializeDieWithOwnerSkill()
	{
		return __pbn__dieWithOwnerSkill.HasValue;
	}

	public void ResetDieWithOwnerSkill()
	{
		__pbn__dieWithOwnerSkill = null;
	}

	public void SetSummonCountType(uint summonCountType)
	{
		if (!ProtoPoolBase.CheckDefault(summonCountType))
		{
			this.summonCountType = summonCountType;
		}
	}

	public bool ShouldSerializeSummonCountType()
	{
		return __pbn__summonCountType.HasValue;
	}

	public void ResetSummonCountType()
	{
		__pbn__summonCountType = null;
	}

	public void SetSummonLifeTime(int summonLifeTime)
	{
		if (!ProtoPoolBase.CheckDefault(summonLifeTime))
		{
			this.summonLifeTime = summonLifeTime;
		}
	}

	public bool ShouldSerializeSummonLifeTime()
	{
		return __pbn__summonLifeTime.HasValue;
	}

	public void ResetSummonLifeTime()
	{
		__pbn__summonLifeTime = null;
	}

	public void SetBaseId(uint baseId)
	{
		if (!ProtoPoolBase.CheckDefault(baseId))
		{
			this.baseId = baseId;
		}
	}

	public bool ShouldSerializeBaseId()
	{
		return __pbn__baseId.HasValue;
	}

	public void ResetBaseId()
	{
		__pbn__baseId = null;
	}

	public void SetSummonLevel(uint summonLevel)
	{
		if (!ProtoPoolBase.CheckDefault(summonLevel))
		{
			this.summonLevel = summonLevel;
		}
	}

	public bool ShouldSerializeSummonLevel()
	{
		return __pbn__summonLevel.HasValue;
	}

	public void ResetSummonLevel()
	{
		__pbn__summonLevel = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCampType();
		ResetSummonInherittype();
		ResetStatusMask();
		ResetDieOutTimeSkill();
		ResetDieOutMaxCountSkill();
		ResetDieWithChangeHeroSkill();
		ResetDieWithOwnerSkill();
		ResetSummonCountType();
		ResetSummonLifeTime();
		ResetBaseId();
		ResetSummonLevel();
	}
}
