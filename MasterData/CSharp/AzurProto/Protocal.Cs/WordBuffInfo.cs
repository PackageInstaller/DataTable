using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WordBuffInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__guid;

	private uint? __pbn__buffId;

	private uint? __pbn__addTime;

	private uint? __pbn__lastTime;

	private uint? __pbn__triggerTime;

	private ulong? __pbn__targetId;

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

	[ProtoMember(2, Name = "buff_id")]
	public uint buffId
	{
		get
		{
			return __pbn__buffId.GetValueOrDefault();
		}
		set
		{
			__pbn__buffId = value;
		}
	}

	[ProtoMember(3, Name = "add_time")]
	public uint addTime
	{
		get
		{
			return __pbn__addTime.GetValueOrDefault();
		}
		set
		{
			__pbn__addTime = value;
		}
	}

	[ProtoMember(4, Name = "last_time")]
	public uint lastTime
	{
		get
		{
			return __pbn__lastTime.GetValueOrDefault();
		}
		set
		{
			__pbn__lastTime = value;
		}
	}

	[ProtoMember(5, Name = "trigger_time")]
	public uint triggerTime
	{
		get
		{
			return __pbn__triggerTime.GetValueOrDefault();
		}
		set
		{
			__pbn__triggerTime = value;
		}
	}

	[ProtoMember(6, Name = "target_id")]
	public ulong targetId
	{
		get
		{
			return __pbn__targetId.GetValueOrDefault();
		}
		set
		{
			__pbn__targetId = value;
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

	public void SetBuffId(uint buffId)
	{
		if (!ProtoPoolBase.CheckDefault(buffId))
		{
			this.buffId = buffId;
		}
	}

	public bool ShouldSerializeBuffId()
	{
		return __pbn__buffId.HasValue;
	}

	public void ResetBuffId()
	{
		__pbn__buffId = null;
	}

	public void SetAddTime(uint addTime)
	{
		if (!ProtoPoolBase.CheckDefault(addTime))
		{
			this.addTime = addTime;
		}
	}

	public bool ShouldSerializeAddTime()
	{
		return __pbn__addTime.HasValue;
	}

	public void ResetAddTime()
	{
		__pbn__addTime = null;
	}

	public void SetLastTime(uint lastTime)
	{
		if (!ProtoPoolBase.CheckDefault(lastTime))
		{
			this.lastTime = lastTime;
		}
	}

	public bool ShouldSerializeLastTime()
	{
		return __pbn__lastTime.HasValue;
	}

	public void ResetLastTime()
	{
		__pbn__lastTime = null;
	}

	public void SetTriggerTime(uint triggerTime)
	{
		if (!ProtoPoolBase.CheckDefault(triggerTime))
		{
			this.triggerTime = triggerTime;
		}
	}

	public bool ShouldSerializeTriggerTime()
	{
		return __pbn__triggerTime.HasValue;
	}

	public void ResetTriggerTime()
	{
		__pbn__triggerTime = null;
	}

	public void SetTargetId(ulong targetId)
	{
		if (!ProtoPoolBase.CheckDefault(targetId))
		{
			this.targetId = targetId;
		}
	}

	public bool ShouldSerializeTargetId()
	{
		return __pbn__targetId.HasValue;
	}

	public void ResetTargetId()
	{
		__pbn__targetId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetBuffId();
		ResetAddTime();
		ResetLastTime();
		ResetTriggerTime();
		ResetTargetId();
	}
}
