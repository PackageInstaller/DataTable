using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SummonerBaseData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__topUnitId;

	private uint? __pbn__configId;

	private SummonType? __pbn__summonType;

	private uint? __pbn__skillId;

	private long? __pbn__skillTrackId;

	private uint? __pbn__elementId;

	private uint? __pbn__baseId;

	private uint? __pbn__summonCountType;

	private uint? __pbn__skillStartFrame;

	private ulong? __pbn__battleIndex;

	private ulong? __pbn__aliveDurationTime;

	[ProtoMember(1, Name = "top_unit_id")]
	public ulong topUnitId
	{
		get
		{
			return __pbn__topUnitId.GetValueOrDefault();
		}
		set
		{
			__pbn__topUnitId = value;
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

	[ProtoMember(3, Name = "summon_type")]
	[DefaultValue(SummonType.Monster)]
	public SummonType summonType
	{
		get
		{
			return __pbn__summonType ?? SummonType.Monster;
		}
		set
		{
			__pbn__summonType = value;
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

	[ProtoMember(5, Name = "skill_track_id", DataFormat = DataFormat.ZigZag)]
	public long skillTrackId
	{
		get
		{
			return __pbn__skillTrackId.GetValueOrDefault();
		}
		set
		{
			__pbn__skillTrackId = value;
		}
	}

	[ProtoMember(6, Name = "element_id")]
	public uint elementId
	{
		get
		{
			return __pbn__elementId.GetValueOrDefault();
		}
		set
		{
			__pbn__elementId = value;
		}
	}

	[ProtoMember(7, Name = "base_id")]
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

	[ProtoMember(9, Name = "skill_start_frame")]
	public uint skillStartFrame
	{
		get
		{
			return __pbn__skillStartFrame.GetValueOrDefault();
		}
		set
		{
			__pbn__skillStartFrame = value;
		}
	}

	[ProtoMember(10, Name = "battle_index")]
	public ulong battleIndex
	{
		get
		{
			return __pbn__battleIndex.GetValueOrDefault();
		}
		set
		{
			__pbn__battleIndex = value;
		}
	}

	[ProtoMember(11, Name = "alive_duration_time")]
	public ulong aliveDurationTime
	{
		get
		{
			return __pbn__aliveDurationTime.GetValueOrDefault();
		}
		set
		{
			__pbn__aliveDurationTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTopUnitId(ulong topUnitId)
	{
		if (!ProtoPoolBase.CheckDefault(topUnitId))
		{
			this.topUnitId = topUnitId;
		}
	}

	public bool ShouldSerializeTopUnitId()
	{
		return __pbn__topUnitId.HasValue;
	}

	public void ResetTopUnitId()
	{
		__pbn__topUnitId = null;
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

	public void SetSummonType(SummonType summonType)
	{
		if (!ProtoPoolBase.CheckDefault(in summonType))
		{
			this.summonType = summonType;
		}
	}

	public bool ShouldSerializeSummonType()
	{
		return __pbn__summonType.HasValue;
	}

	public void ResetSummonType()
	{
		__pbn__summonType = null;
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

	public void SetSkillTrackId(long skillTrackId)
	{
		if (!ProtoPoolBase.CheckDefault(skillTrackId))
		{
			this.skillTrackId = skillTrackId;
		}
	}

	public bool ShouldSerializeSkillTrackId()
	{
		return __pbn__skillTrackId.HasValue;
	}

	public void ResetSkillTrackId()
	{
		__pbn__skillTrackId = null;
	}

	public void SetElementId(uint elementId)
	{
		if (!ProtoPoolBase.CheckDefault(elementId))
		{
			this.elementId = elementId;
		}
	}

	public bool ShouldSerializeElementId()
	{
		return __pbn__elementId.HasValue;
	}

	public void ResetElementId()
	{
		__pbn__elementId = null;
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

	public void SetSkillStartFrame(uint skillStartFrame)
	{
		if (!ProtoPoolBase.CheckDefault(skillStartFrame))
		{
			this.skillStartFrame = skillStartFrame;
		}
	}

	public bool ShouldSerializeSkillStartFrame()
	{
		return __pbn__skillStartFrame.HasValue;
	}

	public void ResetSkillStartFrame()
	{
		__pbn__skillStartFrame = null;
	}

	public void SetBattleIndex(ulong battleIndex)
	{
		if (!ProtoPoolBase.CheckDefault(battleIndex))
		{
			this.battleIndex = battleIndex;
		}
	}

	public bool ShouldSerializeBattleIndex()
	{
		return __pbn__battleIndex.HasValue;
	}

	public void ResetBattleIndex()
	{
		__pbn__battleIndex = null;
	}

	public void SetAliveDurationTime(ulong aliveDurationTime)
	{
		if (!ProtoPoolBase.CheckDefault(aliveDurationTime))
		{
			this.aliveDurationTime = aliveDurationTime;
		}
	}

	public bool ShouldSerializeAliveDurationTime()
	{
		return __pbn__aliveDurationTime.HasValue;
	}

	public void ResetAliveDurationTime()
	{
		__pbn__aliveDurationTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTopUnitId();
		ResetConfigId();
		ResetSummonType();
		ResetSkillId();
		ResetSkillTrackId();
		ResetElementId();
		ResetBaseId();
		ResetSummonCountType();
		ResetSkillStartFrame();
		ResetBattleIndex();
		ResetAliveDurationTime();
	}
}
