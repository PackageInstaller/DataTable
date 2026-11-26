using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class EcologyEvent : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__templateId;

	private uint? __pbn__step;

	private uint? __pbn__status;

	private uint? __pbn__timestamp;

	private uint? __pbn__triggertimes;

	[ProtoMember(1, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(2, Name = "template_id")]
	public uint templateId
	{
		get
		{
			return __pbn__templateId.GetValueOrDefault();
		}
		set
		{
			__pbn__templateId = value;
		}
	}

	[ProtoMember(3, Name = "step")]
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

	[ProtoMember(4, Name = "status")]
	public uint status
	{
		get
		{
			return __pbn__status.GetValueOrDefault();
		}
		set
		{
			__pbn__status = value;
		}
	}

	[ProtoMember(5, Name = "timestamp")]
	public uint timestamp
	{
		get
		{
			return __pbn__timestamp.GetValueOrDefault();
		}
		set
		{
			__pbn__timestamp = value;
		}
	}

	[ProtoMember(6, Name = "triggertimes")]
	public uint triggertimes
	{
		get
		{
			return __pbn__triggertimes.GetValueOrDefault();
		}
		set
		{
			__pbn__triggertimes = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public void SetTemplateId(uint templateId)
	{
		if (!ProtoPoolBase.CheckDefault(templateId))
		{
			this.templateId = templateId;
		}
	}

	public bool ShouldSerializeTemplateId()
	{
		return __pbn__templateId.HasValue;
	}

	public void ResetTemplateId()
	{
		__pbn__templateId = null;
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

	public void SetStatus(uint status)
	{
		if (!ProtoPoolBase.CheckDefault(status))
		{
			this.status = status;
		}
	}

	public bool ShouldSerializeStatus()
	{
		return __pbn__status.HasValue;
	}

	public void ResetStatus()
	{
		__pbn__status = null;
	}

	public void SetTimestamp(uint timestamp)
	{
		if (!ProtoPoolBase.CheckDefault(timestamp))
		{
			this.timestamp = timestamp;
		}
	}

	public bool ShouldSerializeTimestamp()
	{
		return __pbn__timestamp.HasValue;
	}

	public void ResetTimestamp()
	{
		__pbn__timestamp = null;
	}

	public void SetTriggertimes(uint triggertimes)
	{
		if (!ProtoPoolBase.CheckDefault(triggertimes))
		{
			this.triggertimes = triggertimes;
		}
	}

	public bool ShouldSerializeTriggertimes()
	{
		return __pbn__triggertimes.HasValue;
	}

	public void ResetTriggertimes()
	{
		__pbn__triggertimes = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetTemplateId();
		ResetStep();
		ResetStatus();
		ResetTimestamp();
		ResetTriggertimes();
	}
}
