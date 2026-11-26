using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TimelinePlayNtf : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__start;

	private uint? __pbn__timelineId;

	private uint? __pbn__playerId;

	private uint? __pbn__ts;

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
	public uint timelineId
	{
		get
		{
			return __pbn__timelineId.GetValueOrDefault();
		}
		set
		{
			__pbn__timelineId = value;
		}
	}

	[ProtoMember(3)]
	public uint playerId
	{
		get
		{
			return __pbn__playerId.GetValueOrDefault();
		}
		set
		{
			__pbn__playerId = value;
		}
	}

	[ProtoMember(4, Name = "ts")]
	public uint ts
	{
		get
		{
			return __pbn__ts.GetValueOrDefault();
		}
		set
		{
			__pbn__ts = value;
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

	public void SetTimelineId(uint timelineId)
	{
		if (!ProtoPoolBase.CheckDefault(timelineId))
		{
			this.timelineId = timelineId;
		}
	}

	public bool ShouldSerializeTimelineId()
	{
		return __pbn__timelineId.HasValue;
	}

	public void ResetTimelineId()
	{
		__pbn__timelineId = null;
	}

	public void SetPlayerId(uint playerId)
	{
		if (!ProtoPoolBase.CheckDefault(playerId))
		{
			this.playerId = playerId;
		}
	}

	public bool ShouldSerializePlayerId()
	{
		return __pbn__playerId.HasValue;
	}

	public void ResetPlayerId()
	{
		__pbn__playerId = null;
	}

	public void SetTs(uint ts)
	{
		if (!ProtoPoolBase.CheckDefault(ts))
		{
			this.ts = ts;
		}
	}

	public bool ShouldSerializeTs()
	{
		return __pbn__ts.HasValue;
	}

	public void ResetTs()
	{
		__pbn__ts = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetStart();
		ResetTimelineId();
		ResetPlayerId();
		ResetTs();
	}
}
