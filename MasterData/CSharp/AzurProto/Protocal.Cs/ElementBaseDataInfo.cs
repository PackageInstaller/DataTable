using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ElementBaseDataInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__elementConfId;

	private uint? __pbn__layer;

	private uint? __pbn__runMsec;

	private uint? __pbn__skillId;

	private ulong? __pbn__attackerUid;

	private ulong? __pbn__sourceUid;

	private ulong? __pbn__creatorUid;

	private ulong? __pbn__pauseStartTime;

	[ProtoMember(1, Name = "element_conf_id")]
	public uint elementConfId
	{
		get
		{
			return __pbn__elementConfId.GetValueOrDefault();
		}
		set
		{
			__pbn__elementConfId = value;
		}
	}

	[ProtoMember(2, Name = "layer")]
	public uint layer
	{
		get
		{
			return __pbn__layer.GetValueOrDefault();
		}
		set
		{
			__pbn__layer = value;
		}
	}

	[ProtoMember(3, Name = "run_msec")]
	public uint runMsec
	{
		get
		{
			return __pbn__runMsec.GetValueOrDefault();
		}
		set
		{
			__pbn__runMsec = value;
		}
	}

	[ProtoMember(4, Name = "skill_id")]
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

	[ProtoMember(5, Name = "attacker_uid")]
	public ulong attackerUid
	{
		get
		{
			return __pbn__attackerUid.GetValueOrDefault();
		}
		set
		{
			__pbn__attackerUid = value;
		}
	}

	[ProtoMember(6, Name = "source_uid")]
	public ulong sourceUid
	{
		get
		{
			return __pbn__sourceUid.GetValueOrDefault();
		}
		set
		{
			__pbn__sourceUid = value;
		}
	}

	[ProtoMember(7, Name = "creator_uid")]
	public ulong creatorUid
	{
		get
		{
			return __pbn__creatorUid.GetValueOrDefault();
		}
		set
		{
			__pbn__creatorUid = value;
		}
	}

	[ProtoMember(8, Name = "pause_start_time")]
	public ulong pauseStartTime
	{
		get
		{
			return __pbn__pauseStartTime.GetValueOrDefault();
		}
		set
		{
			__pbn__pauseStartTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetElementConfId(uint elementConfId)
	{
		if (!ProtoPoolBase.CheckDefault(elementConfId))
		{
			this.elementConfId = elementConfId;
		}
	}

	public bool ShouldSerializeElementConfId()
	{
		return __pbn__elementConfId.HasValue;
	}

	public void ResetElementConfId()
	{
		__pbn__elementConfId = null;
	}

	public void SetLayer(uint layer)
	{
		if (!ProtoPoolBase.CheckDefault(layer))
		{
			this.layer = layer;
		}
	}

	public bool ShouldSerializeLayer()
	{
		return __pbn__layer.HasValue;
	}

	public void ResetLayer()
	{
		__pbn__layer = null;
	}

	public void SetRunMsec(uint runMsec)
	{
		if (!ProtoPoolBase.CheckDefault(runMsec))
		{
			this.runMsec = runMsec;
		}
	}

	public bool ShouldSerializeRunMsec()
	{
		return __pbn__runMsec.HasValue;
	}

	public void ResetRunMsec()
	{
		__pbn__runMsec = null;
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

	public void SetAttackerUid(ulong attackerUid)
	{
		if (!ProtoPoolBase.CheckDefault(attackerUid))
		{
			this.attackerUid = attackerUid;
		}
	}

	public bool ShouldSerializeAttackerUid()
	{
		return __pbn__attackerUid.HasValue;
	}

	public void ResetAttackerUid()
	{
		__pbn__attackerUid = null;
	}

	public void SetSourceUid(ulong sourceUid)
	{
		if (!ProtoPoolBase.CheckDefault(sourceUid))
		{
			this.sourceUid = sourceUid;
		}
	}

	public bool ShouldSerializeSourceUid()
	{
		return __pbn__sourceUid.HasValue;
	}

	public void ResetSourceUid()
	{
		__pbn__sourceUid = null;
	}

	public void SetCreatorUid(ulong creatorUid)
	{
		if (!ProtoPoolBase.CheckDefault(creatorUid))
		{
			this.creatorUid = creatorUid;
		}
	}

	public bool ShouldSerializeCreatorUid()
	{
		return __pbn__creatorUid.HasValue;
	}

	public void ResetCreatorUid()
	{
		__pbn__creatorUid = null;
	}

	public void SetPauseStartTime(ulong pauseStartTime)
	{
		if (!ProtoPoolBase.CheckDefault(pauseStartTime))
		{
			this.pauseStartTime = pauseStartTime;
		}
	}

	public bool ShouldSerializePauseStartTime()
	{
		return __pbn__pauseStartTime.HasValue;
	}

	public void ResetPauseStartTime()
	{
		__pbn__pauseStartTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetElementConfId();
		ResetLayer();
		ResetRunMsec();
		ResetSkillId();
		ResetAttackerUid();
		ResetSourceUid();
		ResetCreatorUid();
		ResetPauseStartTime();
	}
}
