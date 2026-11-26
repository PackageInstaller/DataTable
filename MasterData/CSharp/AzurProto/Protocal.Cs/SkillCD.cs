using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SkillCD : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__skillId;

	private ulong? __pbn__beginTime;

	private uint? __pbn__cd;

	private ulong? __pbn__cdTimeP;

	private uint? __pbn__segment;

	private ulong? __pbn__selfCd;

	private ulong? __pbn__publicCd;

	private ulong? __pbn__gcd;

	[ProtoMember(1, Name = "skill_id")]
	public uint skillId
	{
		get
		{
			return __pbn__skillId.GetValueOrDefault();
		}
		set
		{
			__pbn__skillId = value;
		}
	}

	[ProtoMember(2, Name = "begin_time")]
	public ulong beginTime
	{
		get
		{
			return __pbn__beginTime.GetValueOrDefault();
		}
		set
		{
			__pbn__beginTime = value;
		}
	}

	[ProtoMember(3, Name = "cd")]
	public uint cd
	{
		get
		{
			return __pbn__cd.GetValueOrDefault();
		}
		set
		{
			__pbn__cd = value;
		}
	}

	[ProtoMember(4, Name = "cd_time_p")]
	public ulong cdTimeP
	{
		get
		{
			return __pbn__cdTimeP.GetValueOrDefault();
		}
		set
		{
			__pbn__cdTimeP = value;
		}
	}

	[ProtoMember(5, Name = "segment")]
	public uint segment
	{
		get
		{
			return __pbn__segment.GetValueOrDefault();
		}
		set
		{
			__pbn__segment = value;
		}
	}

	[ProtoMember(6, Name = "self_cd")]
	public ulong selfCd
	{
		get
		{
			return __pbn__selfCd.GetValueOrDefault();
		}
		set
		{
			__pbn__selfCd = value;
		}
	}

	[ProtoMember(7, Name = "public_cd")]
	public ulong publicCd
	{
		get
		{
			return __pbn__publicCd.GetValueOrDefault();
		}
		set
		{
			__pbn__publicCd = value;
		}
	}

	[ProtoMember(8, Name = "gcd")]
	public ulong gcd
	{
		get
		{
			return __pbn__gcd.GetValueOrDefault();
		}
		set
		{
			__pbn__gcd = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSkillId(uint skillId)
	{
		if (!ProtoPoolBase.CheckDefault(skillId))
		{
			this.skillId = skillId;
		}
	}

	public bool ShouldSerializeSkillId()
	{
		return __pbn__skillId.HasValue;
	}

	public void ResetSkillId()
	{
		__pbn__skillId = null;
	}

	public void SetBeginTime(ulong beginTime)
	{
		if (!ProtoPoolBase.CheckDefault(beginTime))
		{
			this.beginTime = beginTime;
		}
	}

	public bool ShouldSerializeBeginTime()
	{
		return __pbn__beginTime.HasValue;
	}

	public void ResetBeginTime()
	{
		__pbn__beginTime = null;
	}

	public void SetCd(uint cd)
	{
		if (!ProtoPoolBase.CheckDefault(cd))
		{
			this.cd = cd;
		}
	}

	public bool ShouldSerializeCd()
	{
		return __pbn__cd.HasValue;
	}

	public void ResetCd()
	{
		__pbn__cd = null;
	}

	public void SetCdTimeP(ulong cdTimeP)
	{
		if (!ProtoPoolBase.CheckDefault(cdTimeP))
		{
			this.cdTimeP = cdTimeP;
		}
	}

	public bool ShouldSerializeCdTimeP()
	{
		return __pbn__cdTimeP.HasValue;
	}

	public void ResetCdTimeP()
	{
		__pbn__cdTimeP = null;
	}

	public void SetSegment(uint segment)
	{
		if (!ProtoPoolBase.CheckDefault(segment))
		{
			this.segment = segment;
		}
	}

	public bool ShouldSerializeSegment()
	{
		return __pbn__segment.HasValue;
	}

	public void ResetSegment()
	{
		__pbn__segment = null;
	}

	public void SetSelfCd(ulong selfCd)
	{
		if (!ProtoPoolBase.CheckDefault(selfCd))
		{
			this.selfCd = selfCd;
		}
	}

	public bool ShouldSerializeSelfCd()
	{
		return __pbn__selfCd.HasValue;
	}

	public void ResetSelfCd()
	{
		__pbn__selfCd = null;
	}

	public void SetPublicCd(ulong publicCd)
	{
		if (!ProtoPoolBase.CheckDefault(publicCd))
		{
			this.publicCd = publicCd;
		}
	}

	public bool ShouldSerializePublicCd()
	{
		return __pbn__publicCd.HasValue;
	}

	public void ResetPublicCd()
	{
		__pbn__publicCd = null;
	}

	public void SetGcd(ulong gcd)
	{
		if (!ProtoPoolBase.CheckDefault(gcd))
		{
			this.gcd = gcd;
		}
	}

	public bool ShouldSerializeGcd()
	{
		return __pbn__gcd.HasValue;
	}

	public void ResetGcd()
	{
		__pbn__gcd = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSkillId();
		ResetBeginTime();
		ResetCd();
		ResetCdTimeP();
		ResetSegment();
		ResetSelfCd();
		ResetPublicCd();
		ResetGcd();
	}
}
