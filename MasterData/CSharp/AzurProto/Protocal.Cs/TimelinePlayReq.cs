using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TimelinePlayReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__start;

	private string __pbn__timelineId;

	[ProtoMember(1, Name = "start")]
	public bool start
	{
		get
		{
			return __pbn__start == true;
		}
		set
		{
			__pbn__start = value;
		}
	}

	[ProtoMember(2, Name = "timeline_id")]
	[DefaultValue("")]
	public string timelineId
	{
		get
		{
			return __pbn__timelineId ?? "";
		}
		set
		{
			__pbn__timelineId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetStart(bool start)
	{
		if (!ProtoPoolBase.CheckDefault(start))
		{
			this.start = start;
		}
	}

	public bool ShouldSerializeStart()
	{
		return __pbn__start.HasValue;
	}

	public void ResetStart()
	{
		__pbn__start = null;
	}

	public void SetTimelineId(string timelineId)
	{
		if (!ProtoPoolBase.CheckDefault(timelineId))
		{
			this.timelineId = timelineId;
		}
	}

	public bool ShouldSerializeTimelineId()
	{
		return __pbn__timelineId != null;
	}

	public void ResetTimelineId()
	{
		__pbn__timelineId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetStart();
		ResetTimelineId();
	}
}
