using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MonsterCombineAttackState : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__breakStage;

	private ulong? __pbn__breakStageEndTime;

	private ulong? __pbn__breakStageBeginTriggerTime;

	[ProtoMember(1, Name = "break_stage")]
	public uint breakStage
	{
		get
		{
			return __pbn__breakStage.GetValueOrDefault();
		}
		set
		{
			__pbn__breakStage = value;
		}
	}

	[ProtoMember(2, Name = "break_stage_end_time")]
	public ulong breakStageEndTime
	{
		get
		{
			return __pbn__breakStageEndTime.GetValueOrDefault();
		}
		set
		{
			__pbn__breakStageEndTime = value;
		}
	}

	[ProtoMember(3, Name = "triggered_players")]
	public uint[] triggeredPlayers { get; set; }

	[ProtoMember(4, Name = "break_stage_begin_trigger_time")]
	public ulong breakStageBeginTriggerTime
	{
		get
		{
			return __pbn__breakStageBeginTriggerTime.GetValueOrDefault();
		}
		set
		{
			__pbn__breakStageBeginTriggerTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBreakStage(uint breakStage)
	{
		if (!ProtoPoolBase.CheckDefault(breakStage))
		{
			this.breakStage = breakStage;
		}
	}

	public bool ShouldSerializeBreakStage()
	{
		return __pbn__breakStage.HasValue;
	}

	public void ResetBreakStage()
	{
		__pbn__breakStage = null;
	}

	public void SetBreakStageEndTime(ulong breakStageEndTime)
	{
		if (!ProtoPoolBase.CheckDefault(breakStageEndTime))
		{
			this.breakStageEndTime = breakStageEndTime;
		}
	}

	public bool ShouldSerializeBreakStageEndTime()
	{
		return __pbn__breakStageEndTime.HasValue;
	}

	public void ResetBreakStageEndTime()
	{
		__pbn__breakStageEndTime = null;
	}

	public void SetBreakStageBeginTriggerTime(ulong breakStageBeginTriggerTime)
	{
		if (!ProtoPoolBase.CheckDefault(breakStageBeginTriggerTime))
		{
			this.breakStageBeginTriggerTime = breakStageBeginTriggerTime;
		}
	}

	public bool ShouldSerializeBreakStageBeginTriggerTime()
	{
		return __pbn__breakStageBeginTriggerTime.HasValue;
	}

	public void ResetBreakStageBeginTriggerTime()
	{
		__pbn__breakStageBeginTriggerTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBreakStage();
		ResetBreakStageEndTime();
		triggeredPlayers = null;
		ResetBreakStageBeginTriggerTime();
	}
}
