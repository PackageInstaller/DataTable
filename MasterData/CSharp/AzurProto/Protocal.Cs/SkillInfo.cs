using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SkillInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__skillId;

	private int? __pbn__angle;

	private int? __pbn__posx;

	private int? __pbn__posy;

	private int? __pbn__posz;

	private int? __pbn__slot;

	private ulong? __pbn__beginTime;

	private ulong? __pbn__cdTimeP;

	private ulong? __pbn__lockId;

	private uint? __pbn__segment;

	private uint? __pbn__index;

	private ulong? __pbn__selfCd;

	private ulong? __pbn__publicCd;

	private ulong? __pbn__gcd;

	private uint? __pbn__castMask;

	private bool? __pbn__playTimeline;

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

	[ProtoMember(2, Name = "angle", DataFormat = DataFormat.ZigZag)]
	public int angle
	{
		get
		{
			return __pbn__angle.GetValueOrDefault();
		}
		set
		{
			__pbn__angle = value;
		}
	}

	[ProtoMember(3, Name = "posx", DataFormat = DataFormat.ZigZag)]
	public int posx
	{
		get
		{
			return __pbn__posx.GetValueOrDefault();
		}
		set
		{
			__pbn__posx = value;
		}
	}

	[ProtoMember(4, Name = "posy", DataFormat = DataFormat.ZigZag)]
	public int posy
	{
		get
		{
			return __pbn__posy.GetValueOrDefault();
		}
		set
		{
			__pbn__posy = value;
		}
	}

	[ProtoMember(5, Name = "posz", DataFormat = DataFormat.ZigZag)]
	public int posz
	{
		get
		{
			return __pbn__posz.GetValueOrDefault();
		}
		set
		{
			__pbn__posz = value;
		}
	}

	[ProtoMember(8, Name = "slot")]
	public int slot
	{
		get
		{
			return __pbn__slot.GetValueOrDefault();
		}
		set
		{
			__pbn__slot = value;
		}
	}

	[ProtoMember(9, Name = "begin_time")]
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

	[ProtoMember(10, Name = "cd_time_p")]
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

	[ProtoMember(11, Name = "lock_id")]
	public ulong lockId
	{
		get
		{
			return __pbn__lockId.GetValueOrDefault();
		}
		set
		{
			__pbn__lockId = value;
		}
	}

	[ProtoMember(12, Name = "segment")]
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

	[ProtoMember(13, Name = "index")]
	public uint index
	{
		get
		{
			return __pbn__index.GetValueOrDefault();
		}
		set
		{
			__pbn__index = value;
		}
	}

	[ProtoMember(14, Name = "self_cd")]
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

	[ProtoMember(15, Name = "public_cd")]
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

	[ProtoMember(16, Name = "gcd")]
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

	[ProtoMember(17, Name = "cast_mask")]
	public uint castMask
	{
		get
		{
			return __pbn__castMask.GetValueOrDefault();
		}
		set
		{
			__pbn__castMask = value;
		}
	}

	[ProtoMember(18, Name = "play_timeline")]
	public bool playTimeline
	{
		get
		{
			return __pbn__playTimeline == true;
		}
		set
		{
			__pbn__playTimeline = value;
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

	public void SetAngle(int angle)
	{
		if (!ProtoPoolBase.CheckDefault(angle))
		{
			this.angle = angle;
		}
	}

	public bool ShouldSerializeAngle()
	{
		return __pbn__angle.HasValue;
	}

	public void ResetAngle()
	{
		__pbn__angle = null;
	}

	public void SetPosx(int posx)
	{
		if (!ProtoPoolBase.CheckDefault(posx))
		{
			this.posx = posx;
		}
	}

	public bool ShouldSerializePosx()
	{
		return __pbn__posx.HasValue;
	}

	public void ResetPosx()
	{
		__pbn__posx = null;
	}

	public void SetPosy(int posy)
	{
		if (!ProtoPoolBase.CheckDefault(posy))
		{
			this.posy = posy;
		}
	}

	public bool ShouldSerializePosy()
	{
		return __pbn__posy.HasValue;
	}

	public void ResetPosy()
	{
		__pbn__posy = null;
	}

	public void SetPosz(int posz)
	{
		if (!ProtoPoolBase.CheckDefault(posz))
		{
			this.posz = posz;
		}
	}

	public bool ShouldSerializePosz()
	{
		return __pbn__posz.HasValue;
	}

	public void ResetPosz()
	{
		__pbn__posz = null;
	}

	public void SetSlot(int slot)
	{
		if (!ProtoPoolBase.CheckDefault(slot))
		{
			this.slot = slot;
		}
	}

	public bool ShouldSerializeSlot()
	{
		return __pbn__slot.HasValue;
	}

	public void ResetSlot()
	{
		__pbn__slot = null;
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

	public void SetLockId(ulong lockId)
	{
		if (!ProtoPoolBase.CheckDefault(lockId))
		{
			this.lockId = lockId;
		}
	}

	public bool ShouldSerializeLockId()
	{
		return __pbn__lockId.HasValue;
	}

	public void ResetLockId()
	{
		__pbn__lockId = null;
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

	public void SetIndex(uint index)
	{
		if (!ProtoPoolBase.CheckDefault(index))
		{
			this.index = index;
		}
	}

	public bool ShouldSerializeIndex()
	{
		return __pbn__index.HasValue;
	}

	public void ResetIndex()
	{
		__pbn__index = null;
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

	public void SetCastMask(uint castMask)
	{
		if (!ProtoPoolBase.CheckDefault(castMask))
		{
			this.castMask = castMask;
		}
	}

	public bool ShouldSerializeCastMask()
	{
		return __pbn__castMask.HasValue;
	}

	public void ResetCastMask()
	{
		__pbn__castMask = null;
	}

	public void SetPlayTimeline(bool playTimeline)
	{
		if (!ProtoPoolBase.CheckDefault(playTimeline))
		{
			this.playTimeline = playTimeline;
		}
	}

	public bool ShouldSerializePlayTimeline()
	{
		return __pbn__playTimeline.HasValue;
	}

	public void ResetPlayTimeline()
	{
		__pbn__playTimeline = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSkillId();
		ResetAngle();
		ResetPosx();
		ResetPosy();
		ResetPosz();
		ResetSlot();
		ResetBeginTime();
		ResetCdTimeP();
		ResetLockId();
		ResetSegment();
		ResetIndex();
		ResetSelfCd();
		ResetPublicCd();
		ResetGcd();
		ResetCastMask();
		ResetPlayTimeline();
	}
}
