using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSWorldEventStep : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__cfgId;

	private uint? __pbn__step;

	private uint? __pbn__eventType;

	private bool? __pbn__resetStart;

	[ProtoMember(1, Name = "cfg_id")]
	public uint cfgId
	{
		get
		{
			return __pbn__cfgId.GetValueOrDefault();
		}
		set
		{
			__pbn__cfgId = value;
		}
	}

	[ProtoMember(2, Name = "step")]
	public uint step
	{
		get
		{
			return __pbn__step.GetValueOrDefault();
		}
		set
		{
			__pbn__step = value;
		}
	}

	[ProtoMember(3, Name = "event_type")]
	public uint eventType
	{
		get
		{
			return __pbn__eventType.GetValueOrDefault();
		}
		set
		{
			__pbn__eventType = value;
		}
	}

	[ProtoMember(4, Name = "pos")]
	public Position3f pos { get; set; }

	[ProtoMember(5, Name = "reset_start")]
	public bool resetStart
	{
		get
		{
			return __pbn__resetStart == true;
		}
		set
		{
			__pbn__resetStart = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCfgId(uint cfgId)
	{
		if (!ProtoPoolBase.CheckDefault(cfgId))
		{
			this.cfgId = cfgId;
		}
	}

	public bool ShouldSerializeCfgId()
	{
		return __pbn__cfgId.HasValue;
	}

	public void ResetCfgId()
	{
		__pbn__cfgId = null;
	}

	public void SetStep(uint step)
	{
		if (!ProtoPoolBase.CheckDefault(step))
		{
			this.step = step;
		}
	}

	public bool ShouldSerializeStep()
	{
		return __pbn__step.HasValue;
	}

	public void ResetStep()
	{
		__pbn__step = null;
	}

	public void SetEventType(uint eventType)
	{
		if (!ProtoPoolBase.CheckDefault(eventType))
		{
			this.eventType = eventType;
		}
	}

	public bool ShouldSerializeEventType()
	{
		return __pbn__eventType.HasValue;
	}

	public void ResetEventType()
	{
		__pbn__eventType = null;
	}

	public void SetResetStart(bool resetStart)
	{
		if (!ProtoPoolBase.CheckDefault(resetStart))
		{
			this.resetStart = resetStart;
		}
	}

	public bool ShouldSerializeResetStart()
	{
		return __pbn__resetStart.HasValue;
	}

	public void ResetResetStart()
	{
		__pbn__resetStart = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCfgId();
		ResetStep();
		ResetEventType();
		if (pos != null)
		{
			ProtoFactory.Recycle(pos);
			pos = null;
		}
		ResetResetStart();
	}
}
