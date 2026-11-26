using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MonsterControlData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__breakStageBeginTriggerTime;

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
		ResetBreakStageBeginTriggerTime();
	}
}
