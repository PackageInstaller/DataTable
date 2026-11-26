using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSJourneyTrace : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__journeyId;

	private bool? __pbn__isTrace;

	[ProtoMember(1, Name = "journey_id")]
	public uint journeyId
	{
		get
		{
			return __pbn__journeyId.GetValueOrDefault();
		}
		set
		{
			__pbn__journeyId = value;
		}
	}

	[ProtoMember(2, Name = "is_trace")]
	public bool isTrace
	{
		get
		{
			return __pbn__isTrace == true;
		}
		set
		{
			__pbn__isTrace = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetJourneyId(uint journeyId)
	{
		if (!ProtoPoolBase.CheckDefault(journeyId))
		{
			this.journeyId = journeyId;
		}
	}

	public bool ShouldSerializeJourneyId()
	{
		return __pbn__journeyId.HasValue;
	}

	public void ResetJourneyId()
	{
		__pbn__journeyId = null;
	}

	public void SetIsTrace(bool isTrace)
	{
		if (!ProtoPoolBase.CheckDefault(isTrace))
		{
			this.isTrace = isTrace;
		}
	}

	public bool ShouldSerializeIsTrace()
	{
		return __pbn__isTrace.HasValue;
	}

	public void ResetIsTrace()
	{
		__pbn__isTrace = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetJourneyId();
		ResetIsTrace();
	}
}
