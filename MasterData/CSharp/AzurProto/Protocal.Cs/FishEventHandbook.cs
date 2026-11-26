using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class FishEventHandbook : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__eventId;

	private uint? __pbn__historyCount;

	private bool? __pbn__read;

	[ProtoMember(1, Name = "event_id")]
	public uint eventId
	{
		get
		{
			return __pbn__eventId.GetValueOrDefault();
		}
		set
		{
			__pbn__eventId = value;
		}
	}

	[ProtoMember(2, Name = "history_count")]
	public uint historyCount
	{
		get
		{
			return __pbn__historyCount.GetValueOrDefault();
		}
		set
		{
			__pbn__historyCount = value;
		}
	}

	[ProtoMember(3, Name = "read")]
	public bool read
	{
		get
		{
			return __pbn__read == true;
		}
		set
		{
			__pbn__read = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetEventId(uint eventId)
	{
		if (!ProtoPoolBase.CheckDefault(eventId))
		{
			this.eventId = eventId;
		}
	}

	public bool ShouldSerializeEventId()
	{
		return __pbn__eventId.HasValue;
	}

	public void ResetEventId()
	{
		__pbn__eventId = null;
	}

	public void SetHistoryCount(uint historyCount)
	{
		if (!ProtoPoolBase.CheckDefault(historyCount))
		{
			this.historyCount = historyCount;
		}
	}

	public bool ShouldSerializeHistoryCount()
	{
		return __pbn__historyCount.HasValue;
	}

	public void ResetHistoryCount()
	{
		__pbn__historyCount = null;
	}

	public void SetRead(bool read)
	{
		if (!ProtoPoolBase.CheckDefault(read))
		{
			this.read = read;
		}
	}

	public bool ShouldSerializeRead()
	{
		return __pbn__read.HasValue;
	}

	public void ResetRead()
	{
		__pbn__read = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEventId();
		ResetHistoryCount();
		ResetRead();
	}
}
