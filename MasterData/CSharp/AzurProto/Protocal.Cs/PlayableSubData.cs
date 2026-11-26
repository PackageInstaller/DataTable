using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayableSubData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__subId;

	private uint? __pbn__finishStep;

	private bool? __pbn__complete;

	[ProtoMember(1, Name = "sub_id")]
	public uint subId
	{
		get
		{
			return __pbn__subId.GetValueOrDefault();
		}
		set
		{
			__pbn__subId = value;
		}
	}

	[ProtoMember(3, Name = "finish_step")]
	public uint finishStep
	{
		get
		{
			return __pbn__finishStep.GetValueOrDefault();
		}
		set
		{
			__pbn__finishStep = value;
		}
	}

	[ProtoMember(4, Name = "complete")]
	public bool complete
	{
		get
		{
			return __pbn__complete == true;
		}
		set
		{
			__pbn__complete = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSubId(uint subId)
	{
		if (!ProtoPoolBase.CheckDefault(subId))
		{
			this.subId = subId;
		}
	}

	public bool ShouldSerializeSubId()
	{
		return __pbn__subId.HasValue;
	}

	public void ResetSubId()
	{
		__pbn__subId = null;
	}

	public void SetFinishStep(uint finishStep)
	{
		if (!ProtoPoolBase.CheckDefault(finishStep))
		{
			this.finishStep = finishStep;
		}
	}

	public bool ShouldSerializeFinishStep()
	{
		return __pbn__finishStep.HasValue;
	}

	public void ResetFinishStep()
	{
		__pbn__finishStep = null;
	}

	public void SetComplete(bool complete)
	{
		if (!ProtoPoolBase.CheckDefault(complete))
		{
			this.complete = complete;
		}
	}

	public bool ShouldSerializeComplete()
	{
		return __pbn__complete.HasValue;
	}

	public void ResetComplete()
	{
		__pbn__complete = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSubId();
		ResetFinishStep();
		ResetComplete();
	}
}
